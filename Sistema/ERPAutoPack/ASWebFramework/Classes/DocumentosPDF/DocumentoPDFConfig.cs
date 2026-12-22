using ASWebFramework;
using ERPAutoPack.DataObjects.ASEntities;
using PdfSharp;
using PdfSharp.Drawing;

namespace AntaresSoft
{
    public partial class DocumentoPDF
    {
        // Definición de tipos de documentos
        public enum TipoDocumento { Default, DocumentoImagenes, Cotizacion, OrdenCompra, Remision,
            Factura, NotaCredito, ComprobantePago, AcuseCancelacion,
            Invoice, ProformaInvoice }

        // Valores custom
        private XPen penAutoPackDefault, penAutoPackDefaultThin, penWhite, penRed;
        private XBrush brushGris, brushGrisClaro, brushAutoPackDefault, brushWhite;

        private TipoDocumento Documento;        // Tipo de documento

        // Inicialización de valores
        partial void CustomInit()
        {
            // Asignar tipo de documento default
            Documento = TipoDocumento.Default;
            // Font default
            fontNameDefault = "Arial";

            brushDefault = new XSolidBrush(XColor.FromArgb(0, 0, 0));
            brushGris = new XSolidBrush(XColor.FromArgb(100, 100, 100));
            brushGrisClaro = new XSolidBrush(XColor.FromArgb(247, 247, 247));
            brushAutoPackDefault = new XSolidBrush(XColor.FromArgb(23, 63, 112));
            brushWhite = new XSolidBrush(XColor.FromArgb(255, 255, 255));

            penAutoPackDefault = new XPen(XColor.FromArgb(23, 63, 112), 2);
            penAutoPackDefaultThin = new XPen(XColor.FromArgb(23, 63, 112), 1);
            penWhite = new XPen(XColor.FromArgb(255, 255, 255));
            penRed = new XPen(XColors.Red, 1);

        }
        private void Configuracion(TipoDocumento doc = TipoDocumento.Default)
        {
            // Configuracion por tipo de documento
            Documento = doc;

            Configuracion();
            logo = LocalConstants.LocationsAndPaths.CompanyLogoPath;
        }

        // Configuración del documeto
        partial void BeginConfiguracion()
        {
            // Configurar margenes iniciales, tamaño y orientacion de hoja
            
            if (printGridDoc)
                return;

            altoFooter = 37;
            switch (Documento)
            {
                case TipoDocumento.Default:
                    marginTop = 50;
                    marginLeft = 40;
                    break;
                case TipoDocumento.DocumentoImagenes:
                    marginTop = marginLeft = 20;
                    break;
                case TipoDocumento.Cotizacion:
                case TipoDocumento.OrdenCompra:
                case TipoDocumento.Remision:
                    marginTop = 20;
                    marginLeft = 20;
                    altoFooter = 20;
                    break;
                case TipoDocumento.Factura:
                case TipoDocumento.NotaCredito:
                case TipoDocumento.ComprobantePago:
                case TipoDocumento.AcuseCancelacion:
                    marginTop = 20;
                    marginLeft = 20;
                    espacioEntreRenglones = true;
                    penBlack = new XPen(XColors.Black, 0.5);
                    break;
                case TipoDocumento.Invoice:
                case TipoDocumento.ProformaInvoice:
                    marginTop = 20;
                    marginLeft = 20;
                    altoFooter = 20;
                    break;
            }
        }
        partial void EndConfiguracion()
        {
            // Configurar logo y posiciones de secciones y otras opciones

            if (printGridDoc)
                return;
            switch (Documento)
            {
                case TipoDocumento.Default:
                    printLogo = true;
                    logoX = marginRight - logoMaxWidth;
                    break;
                case TipoDocumento.DocumentoImagenes:
                    logoMaxHeight = 110;
                    logoMaxWidth = (marginRight - marginLeft) / 2;

                    topHeader = marginTop;
                    topHeader2 = topHeader + 110;
                    topDetailHeader = topHeader2 + 160;

                    printLogo = true;
                    printFooter = true;
                    printColumnasEncabezado = false;
                    break;
                case TipoDocumento.Cotizacion:
                case TipoDocumento.OrdenCompra:
                case TipoDocumento.Remision:
                    logoMaxHeight = 110;
                    logoMaxWidth = (marginRight - marginLeft) / 2;

                    topHeader = marginTop;
                    topHeader2 = topHeader + 110;
                    topDetailHeader = topHeader2 + 220;
                    detailHeaderHeight = 25;
                    topDetail = topDetailHeader + detailHeaderHeight + 5;
                    topSummary = topFooter - 115;
                    altoEspacioEntreRenglones = 5;

                    printLogo = true;
                    printFooter = true;
                    printColumnasEncabezado = false;
                    espacioEntreRenglones = true;

                    fontDetailHeader = new XFont(fontNameDefault, 10, XFontStyle.Bold);
                    break;
                case TipoDocumento.Factura:
                case TipoDocumento.NotaCredito:
                case TipoDocumento.ComprobantePago:
                case TipoDocumento.AcuseCancelacion:
                    logoMaxHeight = 100;

                    topHeader = marginTop;
                    topHeader2 = topHeader + 130;
                    topDetailHeader = topHeader2 + 70;
                    detailHeaderHeight = 20;
                    topDetail = topDetailHeader + detailHeaderHeight + 5;
                    topSummary = topFooter - 160;

                    printLogo = true;
                    printFooter = true;
                    printColumnaEncabezadoLinea = true;
                    printColumnasEncabezado = Documento != TipoDocumento.ComprobantePago ? true : false;
                    espacioEntreRenglones = true;
                    altoEspacioEntreRenglones = Documento != TipoDocumento.ComprobantePago ? 5 : 2;
                    fontDetailHeader = new XFont(fontNameDefault, 7, XFontStyle.Bold);
                    break;
                case TipoDocumento.Invoice:
                case TipoDocumento.ProformaInvoice:
                    logoMaxHeight = 110;
                    logoMaxWidth = (marginRight - marginLeft) / 2;

                    topHeader = marginTop;
                    topHeader2 = topHeader + 110;
                    topDetailHeader = topHeader2 + 110;
                    detailHeaderHeight = 25;
                    topDetail = topDetailHeader + detailHeaderHeight + 5;
                    topSummary = topFooter - 115;
                    altoEspacioEntreRenglones = 5;

                    printLogo = true;
                    printFooter = true;
                    printColumnasEncabezado = false;
                    espacioEntreRenglones = true;

                    fontDetailHeader = new XFont(fontNameDefault, 10, XFontStyle.Bold);
                    break;
            }
        }

        // Imprimir plantilla del documento
        partial void PrintPlantillaDocumento(double posYInicial, XPen penLineaColumnas, object obj, bool primerPagina, params string[] parametros)
        {
            double topDetailHeaderOverride;
            XRect rect;

            if (printGridDoc)
                return;

            // Imprimir plantilla de documento
            switch (Documento)
            {
                case TipoDocumento.DocumentoImagenes:
                    //if (parametros.Length > 0 && parametros[0] == TipoDocumento.Cotizacion.ToString())
                    //    CotizacionPlantilla((Cotizacion)obj, primerPagina);
                    break;
                case TipoDocumento.Cotizacion:
                    CotizacionPlantilla((Cotizacion)obj, primerPagina);
                    break;
                case TipoDocumento.OrdenCompra:
                    OrdenCompraPlantilla((OrdenCompra)obj, primerPagina);
                    break;
                case TipoDocumento.Remision:
                    RemisionPlantilla((Remision)obj, primerPagina);
                    break;
                case TipoDocumento.Factura:
                    penLineaColumnas = penRed;
                    posYInicial = ComprobantePlantilla((Factura)obj, primerPagina, out topDetailHeaderOverride);
                    break;
                case TipoDocumento.NotaCredito:
                    penLineaColumnas = penRed;
                    posYInicial = ComprobantePlantilla((NotaCredito)obj, primerPagina, out topDetailHeaderOverride);
                    break;
                case TipoDocumento.ComprobantePago:
                    penLineaColumnas = penRed;
                    posYInicial = ComprobantePlantilla((ComprobantePago)obj, primerPagina, out topDetailHeaderOverride);
                    break;
                case TipoDocumento.AcuseCancelacion:
                    break;
                case TipoDocumento.Invoice:
                case TipoDocumento.ProformaInvoice:
                    InvoicePlantilla((Factura)obj, primerPagina, Documento == TipoDocumento.ProformaInvoice);
                    break;
                case TipoDocumento.Default:
                default:
                    rect = new XRect(marginLeft, marginTop, marginRight - marginLeft, marginBottom - marginTop);
                    gfx.DrawRectangle(penBlack, rect);
                    break;
            }
        }
        partial void PrintPlantillaDocumentoFin(object obj)
        {
            bool cancelado, adjuntarAcuseCancelacion;

            if (printGridDoc)
                return;

            cancelado = adjuntarAcuseCancelacion = false;
            switch (Documento)
            {
                default:
                case TipoDocumento.Default:
                    break;
                case TipoDocumento.DocumentoImagenes:
                    break;
                case TipoDocumento.Cotizacion:
                    cancelado = ((Cotizacion)obj).Cancelado;
                    break;
                case TipoDocumento.OrdenCompra:
                    cancelado = ((OrdenCompra)obj).Cancelado;
                    break;
                case TipoDocumento.Remision:
                    cancelado = ((Remision)obj).Cancelado;
                    break;
                case TipoDocumento.Factura:
                case TipoDocumento.NotaCredito:
                case TipoDocumento.ComprobantePago:
                    PrintSellos((ComprobanteCFDI)obj);
                    if (((ComprobanteCFDI)obj).Cancelado)
                    {
                        cancelado = true;
                        adjuntarAcuseCancelacion = true;
                    }
                    break;
                case TipoDocumento.AcuseCancelacion:
                    break;
                case TipoDocumento.Invoice:
                case TipoDocumento.ProformaInvoice:
                    cancelado = ((Factura)obj).Cancelado;
                    break;
            }

            if (cancelado)
                PrintLabelDiagonal(!langEng ? "CANCELADO" : "CANCELED");
            else if (preview)
                PrintLabelDiagonal(!langEng ? "Vista Previa" : "Preview", brush: new XSolidBrush(XColor.FromArgb(128, 150, 150, 150)));

            // Adjuntar acuse de cancelación
            if (adjuntarAcuseCancelacion)
            {   
                if (((ComprobanteCFDI)obj).Timbrado && !((ComprobanteCFDI)obj).CancelacionPendiente)
                {
                    DocumentoPDF acuseCancelacion;
                    acuseCancelacion = new DocumentoPDF();
                    acuseCancelacion.AcuseCancelacion((ComprobanteCFDI)obj);
                    AppendPDF(acuseCancelacion);
                }
            }
        }
        partial void PrintPlantillaDocumentoFooter()
        {
            if (printGridDoc)
                return;

            // Footer
            switch (Documento)
            {
                case TipoDocumento.Factura:
                case TipoDocumento.NotaCredito:
                case TipoDocumento.ComprobantePago:
                    gfx.DrawLine(penAutoPackDefault, marginLeft, topFooter, marginRight, topFooter);
                    break;
                case TipoDocumento.AcuseCancelacion:
                    break;
                case TipoDocumento.Invoice:
                case TipoDocumento.ProformaInvoice:
                    break;
                default:
                    GeneralPlantillaFooter();
                    break;
            }
        }

        // Enviar correo por documento
        partial void ConfigEnviarCorreoDocumento(ASEmail.EmailAttachment pdfAttachment, string fileName, string[] to, string from, string fromName, string subject, string[] cc, string mensaje, object obj, ASEmail.EmailAttachment[] attachments)
        {
            switch (Documento)
            {
                case TipoDocumento.Default:
                default:
                    throw new ASSafeMessageException("Documento no configurado para envío de correo");
            }
        }
        partial void EnviarCorreoDefault(string from, string[] to, string fromName, string bodyText, string bodyHtml, ASEmail.EmailAttachment[] attachments, string subject, string[] cc, string[] bcc, string replyTo)
        {
            //Helper.SendEmail(ASWebFramework.CuentaRegistroID, from, to, subject, fromName, bodyText, bodyHtml, attachments, cc, bcc, replyTo);
        }
    }
}