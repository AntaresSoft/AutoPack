using AntaresSoft;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ASWebFramework
{
    public abstract class Reports
    {
        #region Utilities
        public static void AbrirReporte(Reporte reporte, ASReportes.TiposDocumento tipoDocumento, string tituloReporte, string fileName, bool setDateInFilename = true)
        {
            ASReportes ASReportes;

            // Preparar reporte
            ASReportes = new ASReportes(tipoDocumento);
            ASReportes.Titulo = tituloReporte;
            ASReportes.AddPieDePagina = false;
            ASReportes.AddPieDeReporte = true;
            if (tipoDocumento == ASReportes.TiposDocumento.PDF)
                ASReportes.ReportePDFConfig.DetalleTop = ASReportes.ReportePDFConfig.DetalleTitulosTop + 20;
            // Generar el reporte
            ASReportes.GenerarReporte(reporte, fileName: setDateInFilename ? GetFileNameWithDate(fileName) : fileName);
        }
        public static MemoryStream GetReporteStream(Reporte reporte, ASReportes.TiposDocumento tipoDocumento, string tituloReporte)
        {
            ASReportes ASReportes;

            // Preparar reporte
            ASReportes = new ASReportes(tipoDocumento);
            ASReportes.Titulo = tituloReporte;
            // Generar el reporte
            return ASReportes.GenerarReporteStream(reporte);
        }
        private static string GetFileNameWithDate(string fileName)=> string.Format("{0}-{1}", fileName, DateTime.Now.ToString("yyMMddHHmmss"));
        #endregion

        /// <summary>
        /// Ejemplo de generación de un reporte
        /// </summary>
        /// <param name="tipoDocumento">Indica el tipo de documento que se va a generar (Excel, PDF, CVS)</param>
        public static Reporte GetReporteTemplate()
        {
            Reporte reporte;

            // Crear nuevo reporte
            reporte = new Reporte();
            // Agregar columnas
            reporte.AddColumna("Columna1");
            reporte.AddColumna("Columna2");

            // Llenar los renglones del reporte
            for (int i = 0; i <= 10; i++)
            {
                reporte.AddRenglon();
                reporte.AddRenglonColumna("Valor 1");
                reporte.AddRenglonColumna("Valor 2");
            }

            // Agregar renglon de totales
            reporte.AddTotales();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor("Total");

            // Agregar pie de página del página
            reporte.PieDePagina.Add(Reporte.CrearEtiqueta("Pie de página", 1, 2));

            return reporte;
        }

        public static Reporte GetReporteProductos(List<Producto> productos)
        {
            Reporte reporte;

            // Crear nuevo reporte
            reporte = new Reporte();
            // Agregar columnas
            reporte.AddColumna("Código", 80, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);
            reporte.AddColumna("Nombre", 150, 50, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);
            reporte.AddColumna("UM", 20, 10, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Precio Unit", 60, 15, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Moneda", 20, 6, Reporte.AlineacionCelda.Centro, tituloVisible: false);

            // Llenar los renglones del reporte
            foreach (var producto in productos)
            {
                reporte.AddRenglon();
                reporte.AddRenglonColumna(producto.Codigo ?? "");
                reporte.AddRenglonColumna(producto.Nombre ?? "");
                reporte.AddRenglonColumna(producto.UMSalida ?? "");
                reporte.AddRenglonColumna(producto.PrecioUnitario.ToString("#,##0.00##"));
                reporte.AddRenglonColumna(producto.MonedaPrecioClave ?? "");
            }

            return reporte;
        }
        public static Reporte GetReporteClientes(List<Cliente> clientes)
        {
            Reporte reporte;

            // Crear nuevo reporte
            reporte = new Reporte();
            // Agregar columnas
            reporte.AddColumna("Número", 60, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Nombre", 140, 50, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);
            reporte.AddColumna("RFC", 80, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Teléfono", 80, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Correo", 100, 30, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);

            // Llenar los renglones del reporte
            foreach (var cliente in clientes)
            {
                reporte.AddRenglon();
                reporte.AddRenglonColumna(cliente.Numero.ToString());
                reporte.AddRenglonColumna(cliente.Nombre ?? "");
                reporte.AddRenglonColumna(cliente.RFC ?? "");
                reporte.AddRenglonColumna(cliente.Direccion.Telefono ?? "");
                reporte.AddRenglonColumna(cliente.Direccion.Correo ?? "");
            }

            return reporte;
        }
        public static Reporte GetReporteProveedores(List<Proveedor> proveedores)
        {
            Reporte reporte;

            // Crear nuevo reporte
            reporte = new Reporte();
            // Agregar columnas
            reporte.AddColumna("Número", 60, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Nombre", 140, 50, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);
            reporte.AddColumna("RFC", 80, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Teléfono", 80, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Correo", 100, 30, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);

            // Llenar los renglones del reporte
            foreach (var proveedor in proveedores)
            {
                reporte.AddRenglon();
                reporte.AddRenglonColumna(proveedor.Numero.ToString());
                reporte.AddRenglonColumna(proveedor.Nombre ?? "");
                reporte.AddRenglonColumna(proveedor.RFC ?? "");
                reporte.AddRenglonColumna(proveedor.Direccion.Telefono ?? "");
                reporte.AddRenglonColumna(proveedor.Direccion.Correo ?? "");
            }

            return reporte;
        }

        public static Reporte GetReporteCotizaciones(List<Cotizacion> cotizaciones)
        {
            int empresaId;
            Reporte reporte;

            empresaId = (cotizaciones.FirstOrDefault()?.EmpresaID).GetValueOrDefault(-1);

            // Crear nuevo reporte
            reporte = new Reporte();
            // Agregar columnas
            reporte.AddColumna("Número", 60, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Fecha", 60, 20, Reporte.AlineacionCelda.Centro, esFecha: true);
            reporte.AddColumna("Cliente", 120, 50, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);
            reporte.AddColumna("Descripción", 150, 70, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);
            reporte.AddColumna("Total", 60, 15, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Moneda", 20, 6, Reporte.AlineacionCelda.Centro, tituloVisible: false);
            reporte.AddColumna("Estatus", 30, 12, Reporte.AlineacionCelda.Centro);

            // Llenar los renglones del reporte
            foreach (var cotizacion in Views.CotizacionVistas.GetCotizacionesVista(empresaId, cotizaciones))
            {
                reporte.AddRenglon();
                reporte.AddRenglonColumna(cotizacion.Numero);
                reporte.AddRenglonColumna(cotizacion.Fecha.ToString(AppConstants.StringFormats.GenericDateFormat));
                reporte.AddRenglonColumna(cotizacion.ClienteNombre ?? "");
                reporte.AddRenglonColumna(cotizacion.Descripcion ?? "");
                reporte.AddRenglonColumna(cotizacion.Total.ToString("#,##0.00##"));
                reporte.AddRenglonColumna(cotizacion.MonedaClave ?? "");
                reporte.AddRenglonColumna(cotizacion.Estatus ?? "");
            }

            return reporte;
        }
        public static Reporte GetReporteOrdenesCompra(List<OrdenCompra> ordenesCompra)
        {
            int empresaId;
            Reporte reporte;

            empresaId = (ordenesCompra.FirstOrDefault()?.EmpresaID).GetValueOrDefault(-1);

            // Crear nuevo reporte
            reporte = new Reporte();
            // Agregar columnas
            reporte.AddColumna("Número", 60, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Fecha", 60, 20, Reporte.AlineacionCelda.Centro, esFecha: true);
            reporte.AddColumna("Proveedor", 120, 50, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);
            reporte.AddColumna("Total", 60, 15, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Moneda", 20, 6, Reporte.AlineacionCelda.Centro, tituloVisible: false);
            reporte.AddColumna("Estatus", 30, 12, Reporte.AlineacionCelda.Centro);

            // Llenar los renglones del reporte
            foreach (var ordenCompra in Views.OrdenCompraVistas.GetOrdenesCompraVista(empresaId, ordenesCompra))
            {
                reporte.AddRenglon();
                reporte.AddRenglonColumna(ordenCompra.Numero);
                reporte.AddRenglonColumna(ordenCompra.Fecha.ToString(AppConstants.StringFormats.GenericDateFormat));
                reporte.AddRenglonColumna(ordenCompra.ProveedorNombre ?? "");
                reporte.AddRenglonColumna(ordenCompra.Total.ToString("#,##0.00##"));
                reporte.AddRenglonColumna(ordenCompra.MonedaClave ?? "");
                reporte.AddRenglonColumna(ordenCompra.Estatus ?? "");
            }

            return reporte;
        }

        public static Reporte GetReporteFacturas(List<Factura> facturas, bool emitidas = true)
        {
            double totalMXN, totalUSD;
            int empresaId;
            Reporte reporte;

            empresaId = (facturas.FirstOrDefault()?.EmpresaID).GetValueOrDefault(-1);

            reporte = new Reporte();
            reporte.AddColumna("Número", 60, 15, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Fecha", 60, 18, Reporte.AlineacionCelda.Centro, esFecha: true);
            reporte.AddColumna("Folio Fiscal", 80, 45, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna(emitidas ? "Cliente" : "Proveedor", 60, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("", 100, 50, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);
            reporte.AddColumna("Subtotal", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Descuento", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("IVA", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Total", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Moneda", 20, 15, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Tipo cambio", 20, 20, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Forma Pago", 20, 20, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Método Pago", 20, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Timbrada", 20, 15, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Cancelada", 20, 15, Reporte.AlineacionCelda.Centro, tituloVisible: false);

            if (facturas == null)
                facturas = new List<Factura>();
            foreach (var factura in Views.FacturacionVistas.GetFacturasVista(empresaId, facturas))
            {
                reporte.AddRenglon();
                reporte.AddRenglonColumna(factura.SerieNumero ?? "");
                reporte.AddRenglonColumna(factura.Fecha.ToString(AppConstants.StringFormats.GenericDateFormat));
                reporte.AddRenglonColumna(factura.UUID ?? "");
                reporte.AddRenglonColumna((emitidas ? factura.ClienteRFC : factura.ProveedorRFC) ?? "");
                reporte.AddRenglonColumna((emitidas ? factura.ClienteNombre : factura.ProveedorNombre) ?? "");
                reporte.AddRenglonColumna(factura.Subtotal.ToString("#,##0.00"));
                reporte.AddRenglonColumna(factura.Descuento.ToString("#,##0.00"));
                reporte.AddRenglonColumna(factura.IVA.ToString("#,##0.00"));
                reporte.AddRenglonColumna(factura.Total.ToString("#,##0.00"));
                reporte.AddRenglonColumna(factura.MonedaClave ?? "");
                reporte.AddRenglonColumna(factura.TipoCambio.ToString("#,##0.00##"));
                reporte.AddRenglonColumna(factura.FormaPago ?? "");
                reporte.AddRenglonColumna(factura.MetodoPago ?? "");
                reporte.AddRenglonColumna(factura.Timbrado ? "SI" : "NO");
                if (factura.Cancelado) reporte.AddRenglonColumna("CANCELADA");
                else reporte.AddRenglonColumna();
            }

            // Agregar totales
            totalMXN = facturas.Where(f => f.Timbrado && !f.Cancelado && f.MonedaClave == "MXN").Sum(f => f.Total);
            totalUSD = facturas.Where(f => f.Timbrado && !f.Cancelado && f.MonedaClave == "USD").Sum(f => f.Total);

            reporte.AddTotales();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor("TOTAL:");
            reporte.AddTotalesValor(facturas.Where(f => f.Timbrado && !f.Cancelado).Sum(f => f.Subtotal * f.TipoCambio).ToString("#,##0.00"));
            reporte.AddTotalesValor(facturas.Where(f => f.Timbrado && !f.Cancelado).Sum(f => f.Descuento * f.TipoCambio).ToString("#,##0.00"));
            reporte.AddTotalesValor(facturas.Where(f => f.Timbrado && !f.Cancelado).Sum(f => f.IVA * f.TipoCambio).ToString("#,##0.00"));
            reporte.AddTotalesValor(facturas.Where(f => f.Timbrado && !f.Cancelado).Sum(f => f.Total * f.TipoCambio).ToString("#,##0.00"));
            reporte.AddTotalesValor("MXN");

            reporte.AddTotales();
            reporte.AddTotales();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor("");
            reporte.AddTotalesValor("FACTURAS MXN:");
            reporte.AddTotalesValor(totalMXN.ToString("#,##0.00"));
            reporte.AddTotales();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor("FACTURAS USD:");
            reporte.AddTotalesValor(totalUSD.ToString("#,##0.00"));

            reporte.PieDePagina.Add(Reporte.CrearEtiqueta("NOTA: Los totales no incluyen los comprobantes no timbrados o cancelados.", 1, 1));

            return reporte;
        }
        public static Reporte GetReporteNotasCredito(List<NotaCredito> notasCredito, bool emitidas = true)
        {
            double totalMXN, totalUSD;
            int empresaId;
            Reporte reporte;

            empresaId = (notasCredito.FirstOrDefault()?.EmpresaID).GetValueOrDefault(-1);

            reporte = new Reporte();
            reporte.AddColumna("Número", 40, 20, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Fecha", 50, 15, Reporte.AlineacionCelda.Centro, esFecha: true);
            reporte.AddColumna("Folio Fiscal", 160, 40, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna(emitidas ? "Cliente" : "Proveedor", 65, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("", 150, 60, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);
            reporte.AddColumna("Subtotal", 45, 15, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Descuento", 45, 15, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("IVA", 45, 15, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Total", 45, 15, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Moneda", 20, 6, Reporte.AlineacionCelda.Centro, tituloVisible: false);
            reporte.AddColumna("T.C.", 20, 9, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Timbrada", 20, 15, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Cancelada", 20, 15, Reporte.AlineacionCelda.Centro, tituloVisible: false);

            if (notasCredito == null)
                notasCredito = new List<NotaCredito>();
            foreach (var notaCredito in Views.FacturacionVistas.GetNotasCreditoVista(empresaId, notasCredito))
            {
                reporte.AddRenglon();
                reporte.AddRenglonColumna(notaCredito.SerieNumero ?? "");
                reporte.AddRenglonColumna(notaCredito.Fecha.ToString(AppConstants.StringFormats.GenericDateFormat));
                reporte.AddRenglonColumna(notaCredito.UUID ?? "");
                reporte.AddRenglonColumna((emitidas ? notaCredito.ClienteRFC : notaCredito.ProveedorRFC) ?? "");
                reporte.AddRenglonColumna((emitidas ? notaCredito.ClienteNombre : notaCredito.ProveedorNombre) ?? "");
                reporte.AddRenglonColumna(notaCredito.Subtotal.ToString("#,##0.00"));
                reporte.AddRenglonColumna(notaCredito.Descuento.ToString("#,##0.00"));
                reporte.AddRenglonColumna(notaCredito.IVA.ToString("#,##0.00"));
                reporte.AddRenglonColumna(notaCredito.Total.ToString("#,##0.00"));
                reporte.AddRenglonColumna(notaCredito.MonedaClave ?? "");
                reporte.AddRenglonColumna(notaCredito.TipoCambio.ToString("#,##0.00##"));
                reporte.AddRenglonColumna(notaCredito.Timbrado ? "SI" : "NO");
                if (notaCredito.Cancelado) reporte.AddRenglonColumna("CANCELADA");
                else reporte.AddRenglonColumna();
            }

            // Agregar totales
            totalMXN = notasCredito.Where(f => f.Timbrado && !f.Cancelado && f.MonedaClave == "MXN").Sum(f => f.Total);
            totalUSD = notasCredito.Where(f => f.Timbrado && !f.Cancelado && f.MonedaClave == "USD").Sum(f => f.Total);

            reporte.AddTotales();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor("TOTAL:");
            reporte.AddTotalesValor(notasCredito.Where(f => f.Timbrado && !f.Cancelado).Sum(f => f.Subtotal * f.TipoCambio).ToString("#,##0.00"));
            reporte.AddTotalesValor(notasCredito.Where(f => f.Timbrado && !f.Cancelado).Sum(f => f.Descuento * f.TipoCambio).ToString("#,##0.00"));
            reporte.AddTotalesValor(notasCredito.Where(f => f.Timbrado && !f.Cancelado).Sum(f => f.IVA * f.TipoCambio).ToString("#,##0.00"));
            reporte.AddTotalesValor(notasCredito.Where(f => f.Timbrado && !f.Cancelado).Sum(f => f.Total * f.TipoCambio).ToString("#,##0.00"));
            reporte.AddTotalesValor("MXN");

            reporte.AddTotales();
            reporte.AddTotales();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor("");
            reporte.AddTotalesValor("NOTAS CREDITO MXN:");
            reporte.AddTotalesValor(totalMXN.ToString("#,##0.00"));
            reporte.AddTotales();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor("NOTAS CREDITO USD:");
            reporte.AddTotalesValor(totalUSD.ToString("#,##0.00"));

            reporte.PieDePagina.Add(Reporte.CrearEtiqueta("NOTA: Los totales no incluyen los comprobantes no timbrados o cancelados.", 315, 10, 1, 0, pdfTamaño: 8));

            return reporte;
        }
        public static Reporte GetReporteComprobantesPago(List<ComprobantePago> comprobantesPago, bool emitidos = true)
        {
            double total;
            int empresaId;
            Reporte reporte;

            empresaId = (comprobantesPago.FirstOrDefault()?.EmpresaID).GetValueOrDefault(-1);

            reporte = new Reporte();
            reporte.AddColumna("Folio", 15, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Fecha", 18, Reporte.AlineacionCelda.Centro, esFecha: true);
            reporte.AddColumna("Folio Fiscal", 45, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna(emitidos ? "Cliente" : "Proveedor", 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("", 50, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);
            reporte.AddColumna("Total", 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Moneda", 15, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Timbrado", 15, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Cancelado", 15, Reporte.AlineacionCelda.Centro, tituloVisible: false);

            if (comprobantesPago == null)
                comprobantesPago = new List<ComprobantePago>();
            foreach (var comprobantePago in Views.FacturacionVistas.GetComprobantesPagoVista(empresaId, comprobantesPago))
            {
                reporte.AddRenglon();
                reporte.AddRenglonColumna(comprobantePago.SerieNumero ?? "");
                reporte.AddRenglonColumna(comprobantePago.Fecha.ToString(AppConstants.StringFormats.GenericDateFormat));
                reporte.AddRenglonColumna(comprobantePago.UUID ?? "");
                reporte.AddRenglonColumna((emitidos ? comprobantePago.ClienteRFC : comprobantePago.ProveedorRFC) ?? "");
                reporte.AddRenglonColumna((emitidos ? comprobantePago.ClienteNombre : comprobantePago.ProveedorNombre) ?? "");
                reporte.AddRenglonColumna(comprobantePago.Total.ToString("#,##0.00"));
                reporte.AddRenglonColumna("MXN");
                reporte.AddRenglonColumna(comprobantePago.Timbrado ? "SI" : "NO");
                if (comprobantePago.Cancelado) reporte.AddRenglonColumna("CANCELADO");
                else reporte.AddRenglonColumna();
            }

            // Agregar totales
            total = comprobantesPago.Where(p => p.Timbrado && !p.Cancelado).Sum(p => p.TotalPago);

            reporte.AddTotales();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor("TOTAL:");
            reporte.AddTotalesValor(comprobantesPago.Where(p => p.Timbrado && !p.Cancelado).Sum(f => f.TotalPago).ToString("#,##0.00"));
            reporte.AddTotalesValor("MXN");

            reporte.PieDePagina.Add(Reporte.CrearEtiqueta("NOTA: Los totales no incluyen los comprobantes no timbrados o cancelados.", 1, 1));

            return reporte;
        }
        public static Reporte GetReporteFacturasPagoPendiente(List<Factura> facturas)
        {
            int empresaId;
            Reporte reporte;

            empresaId = (facturas.FirstOrDefault()?.EmpresaID).GetValueOrDefault(-1);

            reporte = new Reporte();
            reporte.AddColumna("Número", 60, 15, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Fecha", 60, 18, Reporte.AlineacionCelda.Centro, esFecha: true);
            reporte.AddColumna("Cliente", 80, 30, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Izquierda);
            reporte.AddColumna("Subtotal", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Total", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Saldo", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Moneda", 20, 15, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Tipo cambio", 20, 20, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Fecha Timbrado", 60, 18, Reporte.AlineacionCelda.Centro, esFecha: true);
            reporte.AddColumna("Programación de Pago", 65, 18, Reporte.AlineacionCelda.Centro, esFecha: true);
            reporte.AddColumna("Estatus", 60, 18, Reporte.AlineacionCelda.Centro);

            if (facturas == null)
                facturas = new List<Factura>();
            foreach (var factura in Views.FacturacionVistas.GetFacturasVista(empresaId, facturas).OrderBy(c => c.FechaSort).ToList())
            {
                reporte.AddRenglon();
                reporte.AddRenglonColumna(factura.SerieNumero ?? "");
                reporte.AddRenglonColumna(factura.Fecha.ToString(AppConstants.StringFormats.GenericDateFormat));
                reporte.AddRenglonColumna(factura.ClienteNombre ?? "");
                reporte.AddRenglonColumna(factura.Subtotal.ToString("#,##0.00"));
                reporte.AddRenglonColumna(factura.Total.ToString("#,##0.00"));
                reporte.AddRenglonColumna(factura.Saldo.ToString("#,##0.00"));
                reporte.AddRenglonColumna(factura.MonedaClave ?? "");
                reporte.AddRenglonColumna(factura.TipoCambio.ToString("#,##0.00##"));
                reporte.AddRenglonColumna(factura.FechaTimbrado?.ToString(AppConstants.StringFormats.GenericDateFormat) ?? "");
                reporte.AddRenglonColumna(factura.FechaProgramadaPago?.ToString(AppConstants.StringFormats.GenericDateFormat) ?? "");
                reporte.AddRenglonColumna(factura.EstatusPago ?? "");
            }

            // Agregar totales
            reporte.AddTotales();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor();
            reporte.AddTotalesValor("TOTAL:");
            reporte.AddTotalesValor(facturas.Sum(f => f.Subtotal * f.TipoCambio).ToString("#,##0.00"));
            reporte.AddTotalesValor(facturas.Sum(f => f.Total * f.TipoCambio).ToString("#,##0.00"));
            reporte.AddTotalesValor(facturas.Sum(f => f.Saldo * f.TipoCambio).ToString("#,##0.00"));
            reporte.AddTotalesValor("MXN");

            return reporte;
        }

        public static Reporte GetReporteHistorialVentas(List<Views.ReportesVistas.HistorialVentaFacturaVista> histVentas, bool emitidas = true)
        {
            Reporte reporte;

            reporte = new Reporte();
            reporte.AddColumna("Fecha", 60, 18, Reporte.AlineacionCelda.Centro, esFecha: true);
            reporte.AddColumna("Factura", 60, 15, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Cliente", 60, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Num. Parte", 60, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Descripción", 100, 50, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Orden Compra", 60, 15, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Costo Unitario", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Cantidad", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Venta", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Inversión", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Ganancia", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Venta Total", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Inversión Total", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            reporte.AddColumna("Ganancia Total", 60, 20, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);

            if (histVentas == null)
                histVentas = new List<Views.ReportesVistas.HistorialVentaFacturaVista>();
            foreach (var historial in histVentas)
            {
                reporte.AddRenglon();
                foreach (var detalle in historial.Detalle)
                {
                    if (!detalle.First)
                        reporte.AddRenglon();

                    reporte.AddRenglonColumna(detalle.First ? detalle.Fecha.ToString(AppConstants.StringFormats.GenericDateFormat) : "");
                    reporte.AddRenglonColumna(detalle.First ? detalle.Factura ?? "" : "");
                    reporte.AddRenglonColumna(detalle.First ? detalle.Cliente ?? "" : "");

                    reporte.AddRenglonColumna(detalle.NumParte ?? "");
                    reporte.AddRenglonColumna(detalle.Descripcion ?? "");
                    reporte.AddRenglonColumna(detalle.OrdenCompra ?? "");
                    if (detalle.CostosUnitarios.Any())
                    {
                        reporte.AddRenglonColumna(detalle.CostosUnitarios.First().CostoUnitario.ToString("#,###.00"));
                        reporte.AddRenglonColumna(detalle.CostosUnitarios.First().Cantidad.ToString("#,###.####"));
                    }
                    else
                    {
                        reporte.AddRenglonColumna();
                        reporte.AddRenglonColumna();
                    }
                    reporte.AddRenglonColumna(detalle.Venta.ToString("#,##0.00"));
                    reporte.AddRenglonColumna(detalle.Inversion.ToString("#,##0.00"));
                    reporte.AddRenglonColumna(detalle.Ganancia.ToString("#,##0.00"));

                    if (detalle.First)
                    {
                        reporte.AddRenglonColumna(historial.VentaTotal.ToString("#,##0.00"));
                        reporte.AddRenglonColumna(historial.InversionTotal.ToString("#,##0.00"));
                        reporte.AddRenglonColumna(historial.GananciaTotal.ToString("#,##0.00"));
                    }

                    if (detalle.CostosUnitarios.Count > 1)
                        foreach (var costoUnitario in detalle.CostosUnitarios.Skip(1))
                        {
                            reporte.AddRenglon();

                            reporte.AddRenglonColumna();
                            reporte.AddRenglonColumna();
                            reporte.AddRenglonColumna();
                            reporte.AddRenglonColumna();
                            reporte.AddRenglonColumna();
                            reporte.AddRenglonColumna();
                            reporte.AddRenglonColumna(costoUnitario.CostoUnitario.ToString("#,###.00"));
                            reporte.AddRenglonColumna(costoUnitario.Cantidad.ToString("#,###.####"));
                        }
                }
            }

            return reporte;
        }
        public static Reporte GetReporteOrdenesCompra(List<Views.ReportesVistas.OrdenesCompraVista> repOrdenesCompra, bool emitidas = true)
        {
            Reporte reporte;

            reporte = new Reporte();
            reporte.AddColumna("PO Date", 60, 18, Reporte.AlineacionCelda.Centro, esFecha: true);
            reporte.AddColumna("Customer name", 60, 22, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("City", 40, 16, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("State", 40, 16, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Payment terms", 40, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Customer PO No.", 40, 22, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Provider PO No.", 40, 22, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Invoice No.", 40, 22, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Provider Invoice No.", 40, 22, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("Provider Invoice Subtotal", 30, 24, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Customer PO Subtotal", 30, 24, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Customer PO Total", 30, 24, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Currency type", 20, 20, Reporte.AlineacionCelda.Centro);
            reporte.AddColumna("IVA", 20, 24, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("Revenue BGF", 30, 24, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporte.AddColumna("GP %", 20, 18, Reporte.AlineacionCelda.Centro, esNumerico: true);

            if (repOrdenesCompra == null)
                repOrdenesCompra = new List<Views.ReportesVistas.OrdenesCompraVista>();
            foreach (var detalle in repOrdenesCompra)
            {
                reporte.AddRenglon();
                reporte.AddRenglonColumna(detalle.OrdenCompraFecha.ToString(AppConstants.StringFormats.GenericDateFormat));
                reporte.AddRenglonColumna(detalle.OrdenCompraCliente ?? "");
                reporte.AddRenglonColumna(detalle.OrdenCompraClienteCiudad ?? "");
                reporte.AddRenglonColumna(detalle.OrdenCompraClienteEstado ?? "");
                reporte.AddRenglonColumna(detalle.OrdenCompraTerminosPago ?? "");
                reporte.AddRenglonColumna(detalle.OrdenCompraNumero ?? "");
                reporte.AddRenglonColumna(detalle.OrdenCompraRelacionadaNumero ?? "");
                reporte.AddRenglonColumna(detalle.FacturasCliente ?? "");
                reporte.AddRenglonColumna(detalle.FacturasProveedor ?? "");
                reporte.AddRenglonColumna(detalle.FacturasProveedorSubtotal.ToString("#,##0.00"));
                reporte.AddRenglonColumna(detalle.OrdenCompraSubtotal.ToString("#,##0.00"));
                reporte.AddRenglonColumna(detalle.OrdenCompraTotal.ToString("#,##0.00"));
                reporte.AddRenglonColumna(detalle.OrdenCompraMoneda ?? "");
                reporte.AddRenglonColumna(detalle.OrdenCompraImpuesto.ToString("#,##0.00"));
                reporte.AddRenglonColumna(detalle.Utilidad.ToString("#,##0.00"));
                reporte.AddRenglonColumna((detalle.Porcentaje / 100).ToString("0%"));
            }

            return reporte;
        }
    }
}