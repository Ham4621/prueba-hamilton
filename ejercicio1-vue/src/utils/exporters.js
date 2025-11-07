import * as XLSX from 'xlsx'
import jsPDF from 'jspdf'
import 'jspdf-autotable'
import { formatters } from './formatters'
import { helpers } from './helpers'

/**
 * Exporta los pedidos a Excel
 */
export function exportToExcel(orders, suppliers = [], estados = [], tiposPedido = []) {
  if (!orders || orders.length === 0) {
    alert('No hay datos para exportar')
    return
  }

  try {
    // Preparar datos para Excel
    const data = orders.map(order => ({
      'Folio': order.folio || '',
      'Fecha Pedido': formatters.formatDate(order.fecha_pedido),
      'Tipo': helpers.getTipoPedido(tiposPedido, order.id_tipo_pedido),
      'Iniciales': order.iniciales || '-',
      'Proveedor': helpers.getProveedor(suppliers, order.id_proveedor),
      'R.F.C': helpers.getProveedorRFC(suppliers, order.id_proveedor),
      'Monto Total': order.monto_total || 0,
      'Subtotal': order.subtotal || 0,
      'Estado': helpers.getEstado(estados, order.id_estado_pedido),
      'Observaciones': order.observaciones || ''
    }))

    // Crear workbook
    const wb = XLSX.utils.book_new()
    const ws = XLSX.utils.json_to_sheet(data)

    // Establecer ancho de columnas
    const columnWidths = [
      { wch: 15 }, // Folio
      { wch: 12 }, // Fecha
      { wch: 12 }, // Tipo
      { wch: 10 }, // Iniciales
      { wch: 40 }, // Proveedor
      { wch: 15 }, // R.F.C
      { wch: 12 }, // Monto Total
      { wch: 12 }, // Subtotal
      { wch: 15 }, // Estado
      { wch: 50 }  // Observaciones
    ]
    ws['!cols'] = columnWidths

    // Agregar hoja al workbook
    XLSX.utils.book_append_sheet(wb, ws, 'Pedidos')

    // Generar nombre de archivo con fecha
    const fecha = new Date().toISOString().split('T')[0]
    const filename = `Pedidos_${fecha}.xlsx`

    // Descargar archivo
    XLSX.writeFile(wb, filename)
    
    return true
  } catch (error) {
    console.error('Error al exportar a Excel:', error)
    alert('Error al exportar a Excel. Por favor, intente nuevamente.')
    return false
  }
}

/**
 * Exporta los pedidos a PDF
 */
export function exportToPDF(orders, suppliers = [], estados = [], tiposPedido = [], stats = null) {
  if (!orders || orders.length === 0) {
    alert('No hay datos para exportar')
    return
  }

  try {
    // Crear documento PDF
    const doc = new jsPDF({
      orientation: 'landscape',
      unit: 'mm',
      format: 'a4'
    })

    // Configuración
    const pageWidth = doc.internal.pageSize.getWidth()
    const margin = 10
    let yPosition = margin

    // Título
    doc.setFontSize(18)
    doc.setFont('helvetica', 'bold')
    doc.text('Consulta de Pedidos', pageWidth / 2, yPosition, { align: 'center' })
    yPosition += 10

    // Fecha de generación
    doc.setFontSize(10)
    doc.setFont('helvetica', 'normal')
    const fechaGeneracion = new Date().toLocaleString('es-MX')
    doc.text(`Generado el: ${fechaGeneracion}`, pageWidth / 2, yPosition, { align: 'center' })
    yPosition += 10

    // Estadísticas (si están disponibles)
    if (stats) {
      doc.setFontSize(12)
      doc.setFont('helvetica', 'bold')
      doc.text('Resumen', margin, yPosition)
      yPosition += 7
      
      doc.setFontSize(10)
      doc.setFont('helvetica', 'normal')
      doc.text(`Total de Pedidos: ${stats.totalOrders}`, margin, yPosition)
      yPosition += 5
      doc.text(`Monto Total: $${formatters.formatCurrency(stats.totalAmount)}`, margin, yPosition)
      yPosition += 5
      doc.text(`Pedidos Completos: ${stats.completedOrders}`, margin, yPosition)
      yPosition += 5
      doc.text(`Pedidos Pendientes: ${stats.pendingOrders}`, margin, yPosition)
      yPosition += 10
    }

    // Preparar datos para la tabla
    const tableData = orders.map(order => [
      order.folio || '',
      formatters.formatDate(order.fecha_pedido),
      helpers.getTipoPedido(tiposPedido, order.id_tipo_pedido),
      order.iniciales || '-',
      helpers.getProveedor(suppliers, order.id_proveedor).substring(0, 30) + (helpers.getProveedor(suppliers, order.id_proveedor).length > 30 ? '...' : ''),
      helpers.getProveedorRFC(suppliers, order.id_proveedor),
      `$${formatters.formatCurrency(order.monto_total || 0)}`,
      helpers.getEstado(estados, order.id_estado_pedido)
    ])

    // Encabezados de la tabla
    const headers = [
      'Folio',
      'Fecha',
      'Tipo',
      'Iniciales',
      'Proveedor',
      'R.F.C',
      'Monto Total',
      'Estado'
    ]

    // Agregar tabla
    doc.autoTable({
      startY: yPosition,
      head: [headers],
      body: tableData,
      theme: 'striped',
      styles: {
        fontSize: 8,
        cellPadding: 2
      },
      headStyles: {
        fillColor: [13, 75, 118],
        textColor: 255,
        fontStyle: 'bold'
      },
      columnStyles: {
        0: { cellWidth: 25 }, // Folio
        1: { cellWidth: 25 }, // Fecha
        2: { cellWidth: 20 }, // Tipo
        3: { cellWidth: 20 }, // Iniciales
        4: { cellWidth: 50 }, // Proveedor
        5: { cellWidth: 25 }, // R.F.C
        6: { cellWidth: 25 }, // Monto Total
        7: { cellWidth: 25 }  // Estado
      },
      margin: { left: margin, right: margin },
      didDrawPage: function (data) {
        // Agregar número de página
        doc.setFontSize(8)
        doc.text(
          `Página ${data.pageNumber}`,
          pageWidth - margin,
          doc.internal.pageSize.getHeight() - 5,
          { align: 'right' }
        )
      }
    })

    // Generar nombre de archivo con fecha
    const fecha = new Date().toISOString().split('T')[0]
    const filename = `Pedidos_${fecha}.pdf`

    // Descargar archivo
    doc.save(filename)
    
    return true
  } catch (error) {
    console.error('Error al exportar a PDF:', error)
    alert('Error al exportar a PDF. Por favor, intente nuevamente.')
    return false
  }
}


