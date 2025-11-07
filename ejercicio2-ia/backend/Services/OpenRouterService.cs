using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using Backend.DTOs;
using Backend.Interfaces;
using System.Net.Http.Headers;

namespace Backend.Services
{
    public class OpenRouterService : IOpenRouterService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<OpenRouterService> _logger;
        private readonly string _apiKey;
        private readonly string _baseUrl;
        private readonly string _model;
        private readonly double _temperature;
        private readonly int _maxTokens;
        private readonly string _httpReferer;
        private readonly string _xTitle;

        public OpenRouterService(
            HttpClient httpClient,
            ILogger<OpenRouterService> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            // Prioridad: .env > appsettings.json
            _apiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY") 
                ?? configuration["OpenRouter:ApiKey"] 
                ?? throw new InvalidOperationException("OpenRouter API Key no configurada. Configúrela en .env o appsettings.json");
            _baseUrl = configuration["OpenRouter:BaseUrl"] ?? "https://openrouter.ai/api/v1";
            _model = configuration["OpenRouter:Model"] ?? "deepseek/deepseek-chat:free";
            _temperature = double.Parse(configuration["OpenRouter:Temperature"] ?? "0.7", CultureInfo.InvariantCulture);
            _maxTokens = int.Parse(configuration["OpenRouter:MaxTokens"] ?? "4000", CultureInfo.InvariantCulture);
            _httpReferer = configuration["OpenRouter:HttpReferer"] ?? "http://localhost:3001";
            _xTitle = configuration["OpenRouter:XTitle"] ?? "Análisis de Requerimientos";
        }

        public async Task<AnalisisIADto> AnalizarConIAAsync(string especificacion)
        {
            try
            {
                var prompt = CrearPrompt(especificacion);

                var requestBody = new
                {
                    model = _model,
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    },
                    temperature = _temperature,
                    max_tokens = _maxTokens,
                    stream = false
                };

                var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/chat/completions")
                {
                    Content = new StringContent(
                        JsonSerializer.Serialize(requestBody),
                        Encoding.UTF8,
                        "application/json"
                    )
                };

                if (!request.Headers.Accept.Any())
                {
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                }

                request.Headers.Add("Authorization", $"Bearer {_apiKey}");

                var sanitizedReferer = SanitizeHeaderValue(_httpReferer);
                if (!string.IsNullOrEmpty(sanitizedReferer))
                {
                    request.Headers.Add("HTTP-Referer", sanitizedReferer);
                }

                var sanitizedTitle = SanitizeHeaderValue(_xTitle);
                if (!string.IsNullOrEmpty(sanitizedTitle))
                {
                    request.Headers.Add("X-Title", sanitizedTitle);
                }

                var response = await _httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                _logger.LogWarning("OpenRouter raw response: {Response}", responseContent);

                var normalizedContent = NormalizarRespuestaOpenRouter(responseContent);
                normalizedContent = ExtraerJson(normalizedContent);
                normalizedContent = LimpiarCaracteresNoImprimibles(normalizedContent);

                _logger.LogWarning("OpenRouter normalized response: {Response}", normalizedContent);

                if (string.IsNullOrWhiteSpace(normalizedContent))
                {
                    _logger.LogError("OpenRouter API devolvió una respuesta vacía. Raw: {RawResponse}", responseContent);
                    throw new InvalidOperationException("Respuesta vacía de OpenRouter");
                }

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"OpenRouter API Error: {response.StatusCode} - {responseContent}");
                    throw new HttpRequestException($"Error al comunicarse con OpenRouter: {response.StatusCode}");
                }

                string rawContent;

                try
                {
                    using var jsonDoc = JsonDocument.Parse(normalizedContent);

                    var root = jsonDoc.RootElement;
                    if (!root.TryGetProperty("choices", out var choicesElement) || choicesElement.ValueKind != JsonValueKind.Array || choicesElement.GetArrayLength() == 0)
                    {
                        throw new InvalidOperationException("La respuesta de OpenRouter no contiene el arreglo 'choices'.");
                    }

                    var firstChoice = choicesElement[0];

                    string? finishReason = null;
                    if (firstChoice.TryGetProperty("finish_reason", out var finishReasonElement) && finishReasonElement.ValueKind == JsonValueKind.String)
                    {
                        finishReason = finishReasonElement.GetString();
                    }

                    string? nativeFinishReason = null;
                    if (firstChoice.TryGetProperty("native_finish_reason", out var nativeFinishReasonElement) && nativeFinishReasonElement.ValueKind == JsonValueKind.String)
                    {
                        nativeFinishReason = nativeFinishReasonElement.GetString();
                    }

                    if (string.Equals(finishReason, "length", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(nativeFinishReason, "length", StringComparison.OrdinalIgnoreCase))
                    {
                        var message = "La respuesta del modelo se truncó por límite de tokens. Ajusta la especificación o reduce la cantidad de elementos solicitados.";
                        _logger.LogError(message + " finish_reason={FinishReason} native_finish_reason={NativeFinishReason}", finishReason, nativeFinishReason);
                        throw new InvalidOperationException(message);
                    }

                    if (!firstChoice.TryGetProperty("message", out var messageElement))
                    {
                        throw new InvalidOperationException("La respuesta de OpenRouter no contiene 'message'.");
                    }

                    if (!messageElement.TryGetProperty("content", out var contentElement))
                    {
                        throw new InvalidOperationException("La respuesta de OpenRouter no contiene 'content'.");
                    }

                    rawContent = contentElement.GetString() ?? string.Empty;
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogError(jsonEx, "Error al parsear la respuesta JSON de OpenRouter. Contenido: {Response}", normalizedContent);
                    throw new InvalidOperationException("No se pudo interpretar la respuesta de OpenRouter", jsonEx);
                }

                if (string.IsNullOrWhiteSpace(rawContent))
                {
                    throw new InvalidOperationException("La respuesta de la IA no contiene información utilizable. Ajusta el prompt o verifica el modelo seleccionado.");
                }

                // Limpiar el JSON de posibles markdown o texto adicional
                rawContent = LimpiarRespuestaJSON(rawContent);

                var analisis = JsonSerializer.Deserialize<AnalisisIADto>(rawContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return analisis ?? throw new InvalidOperationException("No se pudo parsear la respuesta de la IA");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al llamar a OpenRouter API");
                throw;
            }
        }

        private string CrearPrompt(string especificacion)
        {
            return $@"Analiza la siguiente especificación de software y genera un análisis estructurado con procesos, subprocesos y casos de uso.

ESPECIFICACIÓN:
{especificacion}

Por favor, genera un JSON con el siguiente formato:
{{
  ""procesos"": [
    {{
      ""nombre"": ""Nombre del proceso"",
      ""descripcion"": ""Descripción del proceso"",
      ""subprocesos"": [
        {{
          ""nombre"": ""Nombre del subproceso"",
          ""descripcion"": ""Descripción del subproceso"",
          ""casosUso"": [
            {{
              ""nombre"": ""Nombre del caso de uso"",
              ""descripcion"": ""Descripción del caso de uso"",
              ""actorPrincipal"": ""Actor principal"",
              ""tipoCasoUso"": 1,
              ""precondiciones"": ""Precondiciones"",
              ""postcondiciones"": ""Postcondiciones"",
              ""criteriosDeAceptacion"": ""Criterios de aceptación""
            }}
          ]
        }}
      ]
    }}
  ]
}}

NOTAS:
- tipoCasoUso: 1=Funcional, 2=No Funcional, 3=Sistema
- Genera EXACTAMENTE 2 procesos principales
- Cada proceso debe tener EXACTAMENTE 2 subprocesos
- Cada subproceso debe tener EXACTAMENTE 2 casos de uso
- Asegúrate de que el JSON sea válido y compacto
- Mantén la respuesta dentro de los límites de tokens disponibles
- Responde SOLO con el JSON, sin texto adicional";
        }

        private static string NormalizarRespuestaOpenRouter(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return content;
            }

            var trimmed = content.TrimStart();
            if (trimmed.StartsWith("data:"))
            {
                string? lastJsonPayload = null;
                using var reader = new StringReader(content);
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    line = line.Trim();
                    if (!line.StartsWith("data:"))
                    {
                        continue;
                    }

                    var payload = line.Substring("data:".Length).Trim();
                    if (string.Equals(payload, "[DONE]", StringComparison.OrdinalIgnoreCase))
                    {
                        break;
                    }

                    if (!string.IsNullOrWhiteSpace(payload))
                    {
                        lastJsonPayload = payload;
                    }
                }

                return lastJsonPayload ?? string.Empty;
            }

            return content;
        }

        private static string ExtraerJson(string content)
        {
            if (string.IsNullOrEmpty(content))
            {
                return string.Empty;
            }

            var trimmed = content.Trim();
            var start = trimmed.IndexOf('{');
            var end = trimmed.LastIndexOf('}');

            if (start >= 0 && end >= start)
            {
                return trimmed.Substring(start, end - start + 1);
            }

            return trimmed;
        }

        private static string SanitizeHeaderValue(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            var sanitizedChars = value.Where(c => c <= sbyte.MaxValue).ToArray();
            return new string(sanitizedChars);
        }

        private string LimpiarRespuestaJSON(string content)
        {
            // Remover markdown code blocks si existen
            content = System.Text.RegularExpressions.Regex.Replace(content, @"```json\s*", "");
            content = System.Text.RegularExpressions.Regex.Replace(content, @"```\s*", "");
            
            // Buscar el primer { y último }
            var inicio = content.IndexOf('{');
            var fin = content.LastIndexOf('}');
            
            if (inicio >= 0 && fin > inicio)
            {
                return content.Substring(inicio, fin - inicio + 1);
            }
            
            return content.Trim();
        }

        private static string LimpiarCaracteresNoImprimibles(string content)
        {
            if (string.IsNullOrEmpty(content))
            {
                return string.Empty;
            }

            var cleaned = new string(content.Where(c => !char.IsControl(c) || c == '\n' || c == '\r' || c == '\t').ToArray());
            return cleaned.Trim();
        }
    }

    internal class OpenRouterResponse
    {
        public List<Choice>? Choices { get; set; }
    }

    internal class Choice
    {
        public Message? Message { get; set; }
    }

    internal class Message
    {
        public string? Content { get; set; }
    }
}

