## Solución Integral: Consulta de Pedidos y Análisis de Requerimientos con IA

Esta entrega reúne dos aplicaciones complementarias:

- `ejercicio1-vue`: interfaz de consulta de pedidos construida con Vue 3 que consume los Web APIs proporcionados por CAASIM para autenticación, catálogo y búsqueda.
- `ejercicio2-ia`: mini-plataforma que genera, persiste y visualiza análisis de requerimientos empleando servicios de IA (OpenRouter) y una API propia en .NET 8.

Ambas soluciones comparten lineamientos de despliegue con pnpm para los frontends y .NET 8 para el backend, y están pensadas para ejecutarse de manera independiente según la necesidad del usuario final.

## Arquitectura

### Consulta de pedidos (`ejercicio1-vue`)

- **Presentación**: aplicación Vue 3 + Vite que organiza la UI en componentes distribuidos (`OrderFilters`, `OrderTable`, `OrderStats`, `OrderDetailModal`, `ResultsSection`). Cada bloque se comunica con `App.vue` mediante eventos personalizados para mantener la lógica centralizada.
- **Servicios de datos**: capa `services/` agrupa `authService`, `pedidosService` y `catalogosService`. Utiliza Axios para negociar un token OAuth2 (`/oauth/token`) y luego consulta los recursos `ListaSelAll` y `Get` del Web API. Los filtros del usuario se traducen a cláusulas `Where` y parámetros de paginación.
- **Gestión de estado local**: `App.vue` maneja filtros y resultados en memoria, calcula estadísticas derivadas y ejecuta exportaciones (Excel/PDF) a través de utilidades en `utils/exporters.js`.
- **Configuración**: `src/config/index.js` centraliza el `baseURL` y las credenciales, privilegiando variables de entorno (`VITE_API_*`).

### Análisis de requerimientos con IA (`ejercicio2-ia`)

#### Backend (`backend/`)
- **API REST .NET 8**: expone `POST /api/analisis/analizar` mediante `AnalisisController`, que delega en `AnalisisService` la orquestación completa.
- **Integración con IA**: `OpenRouterService` construye prompts estructurados y consume `https://openrouter.ai/api/v1/chat/completions`. Se normaliza la respuesta, validando que cumpla con el JSON esperado para procesos, subprocesos y casos de uso.
- **Persistencia**: `ApplicationDbContext` (Entity Framework Core + SQL Server) define el modelo relacional `Proceso -> Subproceso -> CasoUso`. El servicio transforma la respuesta de la IA y la guarda en cascada. El script `Scripts/CreateTables.sql` permite inicializar la base `AnalisisRequerimientos` si se requiere una creación manual.
- **Configuración**: `Program.cs` carga variables desde `.env` con `DotNetEnv`. `OPENROUTER_API_KEY` y `DB_CONNECTION_STRING` pueden definirse en el entorno para sobrescribir `appsettings.json`.

#### Frontend (`src/`)
- **Interfaz**: Vue 3 + Bootstrap 5, con un único componente principal que gestiona el textarea de especificaciones y renderiza el árbol jerárquico de resultados (`procesos > subprocesos > casos de uso`).
- **Consumo de API**: Axios envía la especificación al backend (`/api/analisis/analizar`) y muestra mensajes de carga/éxito/error. `VITE_API_BASE_URL` apunta al host de la API; el proxy de Vite (puerto 3001) facilita el desarrollo local.

### Modelo de datos IA

El análisis generado por la IA respeta la estructura:

- **Proceso**: identificador, nombre y descripción general del macro flujo.
- **Subproceso**: enlazado a un proceso, describe actividades más específicas.
- **Caso de uso**: enlazado a un subproceso, captura actor, tipo, pre/postcondiciones y criterios de aceptación.

Esta jerarquía se persiste en SQL Server y se expone nuevamente al frontend en snake_case para simplificar su representación.

## Tecnologías utilizadas

- Frontend: Vue 3, Vite, Axios, Bootstrap 5, jsPDF + jsPDF-AutoTable, SheetJS (xlsx).
- Backend: .NET 8 Minimal Hosting, ASP.NET Core Web API, Entity Framework Core (SQL Server), DotNetEnv, Swashbuckle (Swagger).
- IA: OpenRouter (modelos compatibles, por defecto `openrouter/polaris-alpha`).
- Herramientas: pnpm, Node.js 18+, SQL Server 2019+, PowerShell/Bash, Docker opcional para SQL Server.

## Instalación y configuración

### Prerrequisitos

- Node.js 18 o superior y pnpm (`npm install -g pnpm`).
- .NET SDK 8.0.
- Instancia de SQL Server accesible (local o contenedor).
- Cuenta y API Key de OpenRouter.

### Variables de entorno

#### Backend (`ejercicio2-ia/backend/.env`)

```
OPENROUTER_API_KEY=tu_api_key_de_openrouter
DB_CONNECTION_STRING=Server=localhost;Database=AnalisisRequerimientos;Trusted_Connection=True;TrustServerCertificate=True;
```

> Nota: `OPENROUTER_API_KEY` en `.env` invalida la clave incluida en `appsettings.json`. Jamás subas la clave real al repositorio.

#### Frontend de análisis IA (`ejercicio2-ia/.env`)

```
VITE_API_BASE_URL=http://localhost:5000
```

#### Frontend consulta de pedidos (`ejercicio1-vue/.env`)

```
VITE_API_BASE_URL=https://tu-webapi-real
VITE_API_USERNAME=usuario_oauth
VITE_API_PASSWORD=contraseña_oauth
```

### Base de datos (análisis IA)

Ejecuta el script `Scripts/CreateTables.sql` sobre la base definida en `DB_CONNECTION_STRING`. Si usas SQL Server local puedes apoyarte en SQL Server Management Studio o `sqlcmd`.

### Backend .NET (análisis IA)

```powershell
cd "ejercicio2-ia/backend"
dotnet restore
dotnet build
dotnet run
```

El servicio queda disponible en `http://localhost:5000` (Swagger incluido en entorno Development).

### Frontend consulta de pedidos

```powershell
cd "ejercicio1-vue"
pnpm install
pnpm dev
```

Vite abrirá el proyecto en `http://localhost:5173` por defecto.

### Frontend análisis IA

```powershell
cd "ejercicio2-ia"
pnpm install
pnpm dev
```

El frontend se sirve en `http://localhost:3001` y proxifica `/api` hacia `http://localhost:5000`.

## Pruebas básicas

1. **Consulta de pedidos**
   - Autentícate automáticamente al cargar la vista (verifica que `authService` obtenga un token válido).
   - Ejecuta una búsqueda por año y proveedor; confirma que la tabla, el detalle modal y las exportaciones funcionen.

2. **Análisis IA**
   - Levanta el backend (`dotnet run`) y el frontend (`pnpm dev`).
   - Ingresa una especificación extensa, envíala y valida que se muestren al menos 2 procesos con subprocesos y casos de uso.
   - Comprueba en la base de datos que las tablas `proceso`, `subproceso` y `caso_uso` reciban registros coherentes.

3. **Swagger**
   - Navega a `http://localhost:5000/swagger` para probar el endpoint `POST /api/analisis/analizar` manualmente.

## Seguridad y buenas prácticas

- Usa `.env` locales para credenciales privadas; agrega el archivo a `.gitignore`.
- Cambia el modelo de OpenRouter y los parámetros de temperatura según tu necesidad de creatividad vs consistencia.
- Considera envolver SQL Server en Docker para entornos de prueba (`mcr.microsoft.com/mssql/server` con GPU opcional si aplicara cargas IA adicionales).
- Ajusta límites de tokens y validaciones en `AnalisisService` según crezcan los prompts.

---

# Guion del video (≈5 minutos)

- **00:00 - 00:30 · Introducción**
  - Presentación personal y objetivo del video.
  - Resumen rápido de las dos soluciones entregadas.

- **00:30 - 01:30 · Organización del código**
  - Recorrido por la raíz del repositorio y carpetas `ejercicio1-vue` y `ejercicio2-ia`.
  - Explicar la estructura de componentes en `src/components` y `src/services` del proyecto de pedidos.
  - Mostrar la separación backend/frontend en la mini app IA y el directorio `backend/Scripts` para la base de datos.

- **01:30 - 02:30 · Uso de herramientas de IA (vibe coding)**
  - Contar cómo se apoyó la IA para refinar prompts, generar estructuras iniciales de componentes Vue y normalizar las respuestas del API de OpenRouter.
  - Destacar validaciones agregadas manualmente tras revisar las propuestas de la IA (limpieza de JSON, manejo de errores en servicios).

- **02:30 - 03:15 · Prompts clave empleados**
  - Mencionar el prompt maestro en `OpenRouterService` que obliga a la IA a responder solo JSON con procesos, subprocesos y casos de uso.
  - Comentar prompts auxiliares utilizados durante el desarrollo (por ejemplo, generación de estadísticas y filtros en la UI de pedidos).

- **03:15 - 04:30 · Demostración funcional**
  - Levantar el backend con `dotnet run` y el frontend IA con `pnpm dev`; ejecutar un análisis desde la UI y mostrar el árbol de resultados.
  - Cambiar al proyecto de pedidos, lanzar `pnpm dev`, autenticar, aplicar filtros y abrir el modal de detalle, además de exportar a Excel/PDF.

- **04:30 - 05:00 · Cierre**
  - Recapitular los beneficios: integración con Web APIs existentes y generación automática de modelos de requerimientos con IA.
  - Invitar a revisar el README para pasos de despliegue y futuros trabajos.


# Prompts utilizados

Quiero que generes una aplicación en Vue 3 con Vite basada en una página existente de “Consulta de Pedidos” con Bootstrap 5, DataTables, botones de exportación y un modal de detalle.

Requisitos:
- Crear la estructura completa del proyecto con Vite y Vue 3 (`package.json`, `vite.config`, `main.js`, `App.vue`, componentes y servicios).
- Replicar el diseño y comportamiento del HTML original: 
  - Encabezado “Consulta de Pedidos”.
  - Filtros (rango de fechas, tipo, estado, proveedor, claves presupuestales, monto, responsable, departamento, prioridad, estado de entrega).
  - Tarjetas de métricas (total pedidos, monto total, completados, pendientes).
  - Tabla principal con columnas folio, partida, fecha pedido, tipo, iniciales, proveedor, RFC, clave presupuestal, nombre de partida, cantidad, cantidad surtida, precio, unidad, observaciones, descripción, estado y acciones.
  - Modal de detalle con toda la información del pedido seleccionado.
- Consumir las APIs REST:
  - `POST /oauth/token` para login.
  - `GET /api/pedido/ListaSelAll` para listar pedidos.
  - `GET /api/pedido/Get?id={id_pedido}` para detalle.
  - `POST /api/pedido/Post` para crear.
  - `PUT /api/pedido/Put?Id={id_pedido}` para actualizar.
- Usar token Bearer en todas las peticiones.
- Mapear campos conforme al diccionario de datos.
- Mantener soporte de i18n básico.
- Entregar el código listo para `npm install` y `npm run dev` sin explicaciones adicionales.

Genera un módulo de servicio en JavaScript/TypeScript para el frontend Vue 3 que encapsule las llamadas HTTP relacionadas con pedidos usando fetch o axios.

Debe incluir:
- `login()` → POST `/oauth/token` (retorna access_token).
- `getPedidos(params)` → GET `/api/pedido/ListaSelAll`.
- `getPedidoById(id_pedido)` → GET `/api/pedido/Get?id={id_pedido}`.
- `createPedido(data)` → POST `/api/pedido/Post`.
- `updatePedido(id_pedido, data)` → PUT `/api/pedido/Put?Id={id_pedido}`.

Requisitos:
- Manejo de errores estándar.
- Inyección del token Bearer.
- Nombres de campos fieles al modelo del backend.
- Exportar las funciones listas para ser usadas por los componentes Vue.

Adapta la tabla y el modal del frontend para usar los campos reales de la base de datos:

- Tabla `pedido`: id_pedido, folio, consecutivo_completo, id_proveedor, fecha_pedido, monto_total, id_estado_pedido, id_estado_surtido.
- Tabla `pedido_detalle`: id_pedido_detalle, id_pedido, clave_presupuestal, nombre_partida, descripcion, cantidad, precio_unitario.

Instrucciones:
- Mostrar columnas alineadas con los campos reales.
- Calcular montos y estados con los datos reales.
- Mostrar detalle completo en el modal (consumiendo el endpoint de detalle).
- Mantener el diseño Bootstrap original, pero modularizado en componentes Vue.

Eres un analista de requerimientos. Recibirás un texto con la descripción de un sistema y debes devolver un JSON estructurado para poblar las siguientes tablas:

Tabla proceso: id_proceso, nombre, descripcion  
Tabla subproceso: id_subproceso, id_proceso, nombre, descripcion  
Tabla caso_uso: id_caso_uso, id_subproceso, nombre, descripcion, actor_principal, tipo_caso_uso (1=Funcional, 2=No Funcional, 3=Sistema), precondiciones, postcondiciones, criterios_de_aceptacion.

Instrucciones:
- Analiza el texto y agrupa la información en procesos, subprocesos y casos de uso coherentes.
- Devuelve **solo un JSON** con formato:
  `{ procesos: [ { nombre, descripcion, subprocesos: [ { nombre, descripcion, casos_uso: [ { nombre, descripcion, actor_principal, tipo_caso_uso, precondiciones, postcondiciones, criterios_de_aceptacion } ] } ] } ] }`
- JSON válido sin comentarios ni texto adicional.
- Completar campos faltantes con "No especificado".
- Nombres ≤150 caracteres.
- Consistencia semántica entre entidades.

Genera un backend con Node.js (Express) que:
- Reciba texto de requerimientos en el body.
- Llame a la API de OpenRouter con el prompt anterior.
- Valide el JSON retornado.
- Inserte los datos en tablas proceso, subproceso y caso_uso.
- Devuelva el conteo total de elementos insertados y el JSON generado.

Requisitos:
- Conexión SQL configurada en archivo independiente.
- Endpoint único para procesamiento.
- Código completo, sin ejemplos adicionales.

Crea una función que reciba el JSON generado por el modelo y produzca un script SQL con:

BEGIN TRANSACTION;
INSERT proceso (...)
INSERT subproceso (...)  -- referenciando id_proceso
INSERT caso_uso (...)     -- referenciando id_subproceso
COMMIT;

Reglas:
- Usar nombres de columnas exactamente como definidos.
- Mantener el orden jerárquico.
- No incluir texto explicativo.

Genera un README.md que documente:
- Arquitectura de la aplicación Vue 3 de consulta de pedidos.
- Arquitectura de la mini-app IA (backend + base de datos).
- Pasos de instalación, variables de entorno, ejecución y pruebas.
- Tecnologías empleadas.

Después, genera un guion de video (máx. 5 minutos) con timestamps:
- Introducción y objetivo.
- Explicación técnica.
- Uso de herramientas de IA.
- Demostración práctica.
- Conclusión.

Crea una checklist de entrega que incluya:
- Archivos a subir (.zip o repositorio).
- Scripts de ejecución (`npm install`, `npm run dev`).
- Variables de entorno requeridas (tokens, rutas API, credenciales).
- Export de base de datos (script SQL con inserts de prueba).
- Capturas o video demostrativo.
- Validación de endpoints activos.
- Verificación de métricas (pedidos totales, montos, etc.).
- Revisión de conexión entre frontend y backend antes de entregar.
