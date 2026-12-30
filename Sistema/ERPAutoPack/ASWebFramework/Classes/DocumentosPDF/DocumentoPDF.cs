using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace AntaresSoft
{
    public partial class DocumentoPDF
    {
        private enum AlinearImagen { None, Top, Bottom, Left, Right, CenterH, CenterV }

        private PdfDocument pdfDoc;
        private PdfPage pdfPage;
        private PageSize pageSize;
        private PageOrientation pageOrientation;

        private XFont fontDetailHeader;
        private XPen penBlack;
        private XBrush brushDefault, brushRenglonAltern, brushDetailHeader;
        private XGraphics gfx;
        private XTextFormatter tf;

        // Constantes, configuracion
        private bool printLogoLine = false;
        private bool printGridDoc = false;
        private bool defaultSendMail = true;

        // Path y configuración del logo
        private string logo;
        private double logoMaxWidth, logoMaxHeight, logoX, logoY, logoWidth, logoHeight;
        private bool printLogo;
        // Margenes del reporte
        private double marginTop, marginRight, marginBottom, marginLeft;
        // Posición de secciones del reporte
        private double topHeader, topHeader2, topDetailHeader, topDetail, topSummary, topFooter;
        private double detailHeaderHeight, marginRightDetail, marginLeftDetail, altoFooter;
        private double posYInicial, posYDetalle;
        private bool printFooter;
        // Opciones del documento
        private bool printColumnaEncabezadoLinea;
        private bool printColumnasEncabezado, espacioEntreRenglones, preview;
        private double altoEspacioEntreRenglones;
        private string fontNameDefault;
        private bool langEng;

        // Columnas principales del reporte
        private Reporte reporteColumnas = null;

        public DocumentoPDF()
        {
            // Configuracion default de la pagina
            pageSize = PageSize.Letter;
            pageOrientation = PageOrientation.Portrait;
            // Definir fonts
            fontNameDefault = "Arial";
            fontDetailHeader = new XFont(fontNameDefault, 8, XFontStyle.Bold);
            // Definir pens
            penBlack = new XPen(XColors.Black, .5);
            // Definir brushes
            brushDefault = XBrushes.Black;
            brushRenglonAltern = new XSolidBrush(XColor.FromArgb(247, 247, 247));
            brushDetailHeader = brushDefault;
            // Crear documento PDF
            pdfDoc = new PdfDocument();

            // Inicializar valores
            logo = "";
            logoMaxWidth = logoMaxHeight = logoX = logoY = logoWidth = logoHeight = 0;
            posYInicial = 0; // posYDetalle = 0;
            printLogo = false;
            marginTop = marginRight = marginBottom = marginLeft = 0;
            topHeader = topHeader2 = topDetailHeader = topDetail = topSummary = topFooter = 0;
            detailHeaderHeight = marginRightDetail = marginLeftDetail = 0;
            altoFooter = 0;
            printFooter = false;
            printColumnaEncabezadoLinea = true;
            printColumnasEncabezado = false;
            espacioEntreRenglones = false;
            preview = false;
            altoEspacioEntreRenglones = 0;
            langEng = false;

            CustomInit();
        }
        partial void CustomInit();

        private void Configuracion()
        {
            // Configurar margenes iniciales, tamaño y orientacion de hoja
            BeginConfiguracion();

            // Crear primera página
            NuevaPagina(false);

            // Configurar margenes derecha e inferior
            marginRight = pdfPage.Width - marginLeft;
            marginBottom = pdfPage.Height - marginTop;
            topFooter = marginBottom - altoFooter;

            // Configuración default del logo
            logoMaxWidth = 130;
            logoMaxHeight = 60;
            logoX = marginLeft;
            logoY = marginTop;
            logoWidth = logoHeight = 0;

            // Configurar logo y posiciones de secciones y otras opciones
            EndConfiguracion();
        }
        partial void BeginConfiguracion();
        partial void EndConfiguracion();

        private double NuevaPagina(bool printPlantilla = true, object obj = null, bool primeraPagina = true, bool printLogoAll = false, params string[] parametros)
        {
            // Crear nueva pagina
            //      printPlantilla:     Imprimir la plantilla del documento al crear nueva pagina
            //      obj:                Objeto enviado para imprimir la plantilla
            //      primeraPagina:      Le indica a la plantilla si es la primera página del documento
            //      printLogoAll:       Indica si el logo se va a imprimir en todas las paginas

            // Agregar página nueva y configurar el tamaño y orientación
            pdfPage = pdfDoc.AddPage();
            pdfPage.Size = pageSize;
            pdfPage.Orientation = pageOrientation;

            // Obtener el ambiente gráfico de la página
            if (gfx != null)
                gfx.Dispose();
            gfx = XGraphics.FromPdfPage(pdfPage);
            tf = new XTextFormatter(gfx);

            // Imprimir la plantilla en caso de que se haya requerido
            if (printPlantilla)
                return PrintPlantilla(obj, primerPagina: primeraPagina, printLogoAll: printLogoAll, parametros: parametros);
            else
                return 0;
        }

        private void PrintPaginas()
        {
            // Imprimir etiqueta de las páginas

            int numPagina;
            XFont font;
            XRect rect;

            font = new XFont(fontNameDefault, 8);
            numPagina = 1;
            foreach (PdfPage page in pdfDoc.Pages)
            {
                if (gfx != null)
                    gfx.Dispose();
                gfx = XGraphics.FromPdfPage(page);
                tf = new XTextFormatter(gfx);
                tf.Alignment = XParagraphAlignment.Right;
                rect = new XRect(marginRight - 50, 5, 50, 10);
                tf.DrawString(String.Format("{0}: {1}/{2} ", langEng ? "Page" : "Página", numPagina, pdfDoc.Pages.Count), font, brushDefault, rect);
                numPagina++;
            }
        }

        private void PrintLabelDiagonal(string label, XFont font = null, XBrush brush = null)
        {
            // Imprimir etiqueta diagonal por encima del documento

            XSize size;
            XStringFormat format;

            if (String.IsNullOrEmpty(label))
                return;

            foreach (PdfPage page in pdfDoc.Pages)
            {
                if (gfx != null)
                    gfx.Dispose();
                gfx = XGraphics.FromPdfPage(page);

                gfx.TranslateTransform(pdfPage.Width / 2, pdfPage.Height / 2);
                gfx.RotateTransform(-Math.Atan(pdfPage.Height / pdfPage.Width) * 180 / Math.PI);
                gfx.TranslateTransform(-pdfPage.Width / 2, -pdfPage.Height / 2);
                format = new XStringFormat();
                format.Alignment = XStringAlignment.Near;
                format.LineAlignment = XLineAlignment.Near;

                font = font == null ? new XFont(fontNameDefault, 80, XFontStyle.Bold) : font;
                brush = brush == null ? new XSolidBrush(XColor.FromArgb(128, 255, 0, 0)) : brush;
                size = gfx.MeasureString(label, font);
                gfx.DrawString(label, font, brush,
                    new XPoint((pdfPage.Width - size.Width) / 2, (pdfPage.Height - size.Height) / 2), format);
            }
        }

        public void LeerPDF(string filePath)
        {
            pdfDoc = PdfReader.Open(filePath, PdfDocumentOpenMode.Import);
        }

        public void SavePDF(string filePath)
        {
            // Guardar documento pdf en archivo

            pdfDoc.Save(filePath);
        }

        public PdfDocument GetPDFDocument()
        {
            return pdfDoc;
        }

        public MemoryStream GetPDFStream()
        {
            // Obtener el archivo pdf en stream

            MemoryStream stream = new MemoryStream();
            pdfDoc.Save(stream, false);
            return stream;
        }

        public void ShowPDF(string fileName)
        {
            // Abrir PDF en navegador de internet desde archivo

            if (String.IsNullOrEmpty(fileName))
                fileName = "Sin-Titulo";
            if (!fileName.ToLower().EndsWith(".pdf"))
                fileName += ".pdf";

            MemoryStream stream = new MemoryStream();
            stream = GetPDFStream();
            HttpContext.Current.Response.ClearContent();
            //HttpContext.Current.Response.AddHeader("content-length", stream.Length.ToString());
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            HttpContext.Current.Response.ContentType = "application/pdf";
            HttpContext.Current.Response.BinaryWrite(stream.ToArray());
            //HttpContext.Current.Response.Flush();
            stream.Close();
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }

        public void EnviarCorreo(string fileName, string to, string from = null, string fromName = null, string subject = null, string[] cc = null, string mensaje = null, object obj = null,
            ASEmail.EmailAttachment[] attachments = null)
        {
            EnviarCorreo(fileName, new string[] { to }, from, fromName, subject, cc, mensaje, obj, attachments);
        }
        public void EnviarCorreo(string fileName, string[] to, string from = null, string fromName = null, string subject = null, string[] cc = null, string mensaje = null, object obj = null,
            ASEmail.EmailAttachment[] attachments = null)
        {
            // Enviar por correo el documento PDF
            string body;

            MemoryStream stream;
            ASEmail.EmailAttachment pdfAttachment;
            ASEmail.EmailAttachment[] emailAttachments;

            if (String.IsNullOrEmpty(fileName))
                fileName = "Sin-Titulo";
            if (!fileName.ToLower().EndsWith(".pdf"))
                fileName += ".pdf";

            if (pdfDoc == null)
                throw new ASSafeMessageException("Documento PDF no se ha creado.");
            else
            {
                defaultSendMail = true;
                body = null;
                stream = null;

                try
                {
                    stream = GetPDFStream();
                    // Generar PDF y agregarlo como attachment
                    pdfAttachment = new ASEmail.EmailAttachment { fileName = fileName, fileStream = stream };
                    emailAttachments = new ASEmail.EmailAttachment[] { pdfAttachment };
                    // Adjuntar otros attachments
                    if (attachments != null && attachments.Length > 0)
                        emailAttachments = emailAttachments.Concat(attachments).ToArray();

                    // Configuración de envío de correo por documento
                    ConfigEnviarCorreoDocumento(pdfAttachment, fileName, to, from, fromName, subject, cc, mensaje, obj, attachments);

                    if (defaultSendMail)
                        EnviarCorreoDefault(from, to, fromName, body, null, emailAttachments, subject, cc, null, from);
                }
                catch (ASSafeMessageException e)
                {
                    throw e;
                }
                catch (Exception e)
                {
                    throw new ASException("Error al intentar enviar correo.", e);
                }
                finally
                {
                    if (stream != null)
                        stream.Close();
                }
            }
        }
        partial void ConfigEnviarCorreoDocumento(ASEmail.EmailAttachment pdfAttachment, string fileName, string[] to, string from, string fromName, string subject, string[] cc, string mensaje, object obj, ASEmail.EmailAttachment[] attachments = null);
        partial void EnviarCorreoDefault(string from, string[] to, string fromName, string bodyText, string bodyHtml, ASEmail.EmailAttachment[] attachments, string subject, string[] cc, string[] bcc, string replyTo);

        /****** Helper Functions ******/
        private XRect GetRectImagen(XImage imagen, double posX, double posY, double maxWidth, double maxHeight, params AlinearImagen[] alinear)
        {
            XRect rect;
            double width, height;

            if (maxWidth / maxHeight <= (double)imagen.PixelWidth / imagen.PixelHeight)
            {
                width = maxWidth;
                height = imagen.PixelHeight * maxWidth / imagen.PixelWidth;

                foreach (AlinearImagen a in alinear)
                    switch (a)
                    {
                        case AlinearImagen.Top:
                            break;
                        case AlinearImagen.CenterV:
                            posY += (maxHeight - height) / 2;
                            break;
                        case AlinearImagen.Bottom:
                            posY += maxHeight - height;
                            break;
                    }
            }
            else
            {
                height = maxHeight;
                width = imagen.PixelWidth * maxHeight / imagen.PixelHeight;

                foreach (AlinearImagen a in alinear)
                    switch (a)
                    {
                        case AlinearImagen.Left:
                            break;
                        case AlinearImagen.CenterH:
                            posX += (maxWidth - width) / 2;
                            break;
                        case AlinearImagen.Right:
                            posX += maxWidth - width;
                            break;
                    }
            }

            rect = new XRect(posX, posY, width, height);

            return rect;
        }
        private void DrawStringCentered(string text, XFont font, XBrush brush, XRect rect)
        {
            int rows;
            double textHeight, posY;
            XRect rectNew;

            textHeight = gfx.MeasureString(text, font).Height;
            rows = GetTextRows(text, font, rect);
            textHeight *= rows;

            if (rect.Height <= textHeight)
                posY = rect.Y;
            else
                posY = rect.Y + (rect.Height - textHeight) / 2;

            textHeight+=2;
            rectNew = new XRect(rect.X, posY, rect.Width, textHeight);

            tf.DrawString(text, font, brush, rectNew);
        }
        private int GetTextRows(string text, XFont font, XRect rect) => GetTextRows(text, font, rect.Width);
        private int GetTextRows(string text, XFont font, double width)
        {
            int rows;
            string renglon;
            string[] lineas, palabras;

            rows = 0;
            lineas = text.Split('\n');
            foreach (string linea in lineas)
            {
                linea.Replace("\n", "");
                rows++;
                if (!string.IsNullOrEmpty(linea.Trim()))
                {
                    renglon = "";
                    palabras = linea.Split(' ');
                    foreach (string palabra in palabras)
                    {
                        renglon = string.Format("{0} {1}", renglon, palabra).Trim();
                        if (gfx.MeasureString(renglon, font).Width > width)
                        {
                            rows++;
                            renglon = palabra;
                        }
                    }
                }
            }

            return rows;

        }
        private double GetTextHeight(string text, XFont font, Nullable<double> width = null, double minHeight = 0, double maxHeight = 0)
        {
            double height;

            height = Math.Ceiling(gfx.MeasureString("Test", font).Height);

            if (width != null)
                height = GetTextRows(text, font, width.Value) * height;

            if (minHeight > 0 && height < minHeight)
                height = minHeight;
            if (maxHeight > 0 && height > maxHeight)
                height = maxHeight;

            return height;
        }
        private double PosYValidarPaginaNueva(double posY, double altura = 0, double limite = 0, object obj = null, bool printLogoAll = false)
        {
            // Validar si requiere nueva pagina
            if (limite <= 0) limite = topFooter;

            if (posY + altura >= limite)
                posY = NuevaPagina(true, obj, false, printLogoAll);

            return posY;
        }
        private double IncrementarPosYValidarPaginaNueva(double posY, double incrementar, double altura, double limite = 0, object obj = null, bool printLogoAll = false)
        {
            // Incrementar la posicionY y validar si requiere nueva pagina
            posY += incrementar;
            return PosYValidarPaginaNueva(posY, altura, limite, obj, printLogoAll);
        }
        private string ConcatenarTextosConSeparador(string separador, params string[] textos)
        {
            string texto;

            if (textos.Count() <= 1)
                return textos.Count() == 0 ? "" : textos[0];
            if (String.IsNullOrEmpty(separador))
                separador = " ";

            texto = "";
            foreach (string txt in textos)
            {
                if (!String.IsNullOrEmpty(txt))
                    if (String.IsNullOrEmpty(texto))
                        texto = txt;
                    else
                        texto += separador + txt;
            }

            return texto.Trim();
        }
        public void AppendPDF(DocumentoPDF pdfAppend)
        {
            PdfDocument pdfDocAppend;

            pdfDocAppend = PdfReader.Open(pdfAppend.GetPDFStream(), PdfDocumentOpenMode.Import);
            foreach (PdfPage page in pdfDocAppend.Pages)
                pdfDoc.AddPage(page);
        }
        public void AppendPDF(string pdfPath, bool printDocName = false)
        {
            PdfDocument pdfDocAppend;

            if (File.Exists(pdfPath))
            {
                pdfDocAppend = PdfReader.Open(pdfPath, PdfDocumentOpenMode.Import);
                foreach (PdfPage page in pdfDocAppend.Pages)
                {
                    pdfPage = pdfDoc.AddPage(page);

                    if (printDocName)
                    {
                        if (gfx != null)
                            gfx.Dispose();
                        gfx = XGraphics.FromPdfPage(pdfPage);
                        tf = new XTextFormatter(gfx);
                        tf.Alignment = XParagraphAlignment.Center;
                        tf.DrawString(String.Format("Archivo adjunto: {0} ", Path.GetFileName(pdfPath)), new XFont(fontNameDefault, 8), brushDefault, new XRect(5, 5, page.Width - 10, 10));
                    }
                }
            }
        }
        public XImage ConvertImageToXImage(System.Drawing.Image image)
        {
            XImage xImage;

            //using (MemoryStream ms = new MemoryStream())
            //{
            //    image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            //    ms.Seek(0, 0);

            //    xImage = XImage.FromStream(ms);
            //}

            xImage = XImage.FromGdiPlusImage(image);

            return xImage;
        }

        /****** Plantillas ******/
        private double PrintPlantilla(object obj = null, bool primerPagina = true, bool paintEncabezadosRow = false, bool printLogoAll = false, params string[] parametros)
        {
            double topDetailHeaderOverride;
            XImage image;
            XRect rectLogo;
            XPen penLineaColumnas;

            // Imagen logo
            if (printLogo && primerPagina || printLogoAll)
            {
                if (File.Exists(HttpContext.Current.Server.MapPath(logo)))
                {
                    image = XImage.FromFile(HttpContext.Current.Server.MapPath(logo));
                    rectLogo = GetRectImagen(image, logoX, logoY, logoMaxWidth, logoMaxHeight, AlinearImagen.Left, AlinearImagen.Top);
                    gfx.DrawImage(image, rectLogo);
                    logoWidth = rectLogo.Width;
                    logoHeight = rectLogo.Height;
                    if (printLogoLine)
                        gfx.DrawRectangle(penBlack, logoX, logoY, logoMaxWidth, logoMaxHeight);

                    image.Dispose();
                }
            }

            penLineaColumnas = null;
            posYInicial = topDetail;
            topDetailHeaderOverride = 0;

            // Imprimir plantilla de documento
            PrintPlantillaDocumento(posYInicial, penLineaColumnas, obj, primerPagina, parametros);

            if (printColumnasEncabezado)
                PrintColumnasTitulos(penLineaColumnas, topDetailHeaderOverride, paintEncabezadosRow);

            // Imprimir Footer
            if (printFooter)
                PrintPlantillaDocumentoFooter();

            // Regresar posicion inicial para imprimir detalle
            return posYInicial;
        }
        private void PrintPlantillaFin(object obj = null)
        {
            PrintPlantillaDocumentoFin(obj);
        }
        partial void PrintPlantillaDocumento(double posYInicial, XPen penLineaColumnas, object obj, bool primerPagina, params string[] parametros);
        partial void PrintPlantillaDocumentoFin(object obj);
        partial void PrintPlantillaDocumentoFooter();

        private double PrintColumnasRenglon(Reporte columnas, Reporte.Renglon renglon, XFont font, XBrush brush, double posY, double altura = 0,
            object obj = null, bool esEncabezado = false, int fromIndex = -1, int toIndex = -1, bool paintRow = false, bool printLogoAll = false,
            bool paintLines = false, XPen linePen = null)
        {
            int columnaPos, renglonCount;
            double posX, posXPrint, posYPrint, margenIzquierda, margenDerecha;
            List<double> altoRenglon;
            string texto;
            bool printText;
            XRect rect;
            XFont celdaFont;
            Reporte.Renglon renglonPrint;

            if (fromIndex < -1 || toIndex < -1 || (toIndex >= 0 && toIndex < fromIndex)) fromIndex = toIndex = -1;

            altoRenglon = new List<double>();
            for (renglonCount = 0; renglonCount <= renglon.SubRenglones.Count; renglonCount++)
                altoRenglon.Add(altura);
            if (altura <= 0)
            {
                // Determinar el tamaño del renglon segun la cantidad de renglones por columna
                columnaPos = 0;
                foreach (Reporte.Columna columna in columnas.Columnas)
                {
                    for (renglonCount = 0; renglonCount <= renglon.SubRenglones.Count; renglonCount++)
                    {
                        renglonPrint = renglonCount == 0 ? renglon : renglon.SubRenglones[renglonCount - 1];
                        if (columnaPos < renglonPrint.Celdas.Count)
                        {
                            celdaFont = null;
                            if (columnaPos < renglonPrint.Propiedades.Count)
                                celdaFont = renglonPrint.Propiedades[columnaPos].font;
                            altura = gfx.MeasureString("Test", celdaFont == null ? font : celdaFont).Height;
                            texto = String.IsNullOrEmpty(renglonPrint.Celdas[columnaPos]) ? "" : renglonPrint.Celdas[columnaPos];
                            altoRenglon[renglonCount] = Math.Max(GetTextRows(texto, celdaFont == null ? font : celdaFont, columna.PdfTamano) * altura, altoRenglon[renglonCount]);
                        }
                    }
                    columnaPos++;
                }
            }

            posY = IncrementarPosYValidarPaginaNueva(posY, 0, altoRenglon.Sum(), obj: obj, printLogoAll: printLogoAll);

            // Pintar renglon
            if (paintRow)
                gfx.DrawRectangle(brushRenglonAltern, marginLeft, posY, marginRight - marginLeft, altoRenglon.Sum() + (esEncabezado || !espacioEntreRenglones ? 0 : altoEspacioEntreRenglones == 0 ? altura : altoEspacioEntreRenglones));

            // Encabezado detalle
            posX = marginLeft + marginLeftDetail;
            columnaPos = 0;
            foreach (Reporte.Columna columna in columnas.Columnas)
            {
                posYPrint = posY;
                for (renglonCount = 0; renglonCount <= renglon.SubRenglones.Count; renglonCount++)
                {
                    posXPrint = posX;
                    renglonPrint = renglonCount == 0 ? renglon : renglon.SubRenglones[renglonCount - 1];

                    celdaFont = null;
                    margenIzquierda = margenDerecha = 0;
                    if (columnaPos < renglonPrint.Propiedades.Count)
                    {
                        celdaFont = renglonPrint.Propiedades[columnaPos].font;
                        margenIzquierda = renglonPrint.Propiedades[columnaPos].margenIzquierda;
                        margenDerecha = renglonPrint.Propiedades[columnaPos].margenDerecha;

                        posXPrint += margenIzquierda;
                    }

                    if (columnaPos < renglonPrint.Celdas.Count)
                    {

                        texto = String.IsNullOrEmpty(renglonPrint.Celdas[columnaPos]) ? "" : renglonPrint.Celdas[columnaPos];
                        tf.Alignment = Reporte.GetPDFAligment(esEncabezado ? columna.AlineacionTitulo : columna.AlineacionRenglon);
                        rect = new XRect(posXPrint, posYPrint, columna.PdfTamano - margenIzquierda - margenDerecha, altoRenglon[renglonCount]);

                        if (fromIndex == -1 && toIndex == -1) printText = true;
                        else if (fromIndex == -1 && columnaPos <= toIndex) printText = true;
                        else if (toIndex == -1 && columnaPos >= fromIndex) printText = true;
                        else if (columnaPos >= fromIndex && columnaPos <= toIndex) printText = true;
                        else printText = false;

                        if (printText)
                            DrawStringCentered(texto, celdaFont == null ? font : celdaFont, brush, rect);
                            //tf.DrawString(texto, celdaFont == null ? font : celdaFont, brush, rect);
                        if (paintLines)
                            gfx.DrawLine(linePen ?? penBlack, posX, posY, posX, posY + altoRenglon.Sum() + +(esEncabezado || !espacioEntreRenglones ? 0 : altoEspacioEntreRenglones == 0 ? altura : altoEspacioEntreRenglones));
                    }
                    // Imprimir etiquetas del renglon
                    if (renglonPrint.Etiquetas.Count > 0 && columnaPos == 0)
                    {
                        foreach (Reporte.Etiqueta etiqueta in renglonPrint.Etiquetas)
                        {
                            tf.Alignment = XParagraphAlignment.Justify;

                            font = new XFont(etiqueta.Font, etiqueta.PdfTamaño,
                                !etiqueta.Bold && !etiqueta.Italic ? XFontStyle.Regular :
                                etiqueta.Bold && !etiqueta.Italic ? XFontStyle.Bold :
                                !etiqueta.Bold && etiqueta.Italic ? XFontStyle.Italic : XFontStyle.BoldItalic);

                            rect = new XRect(posXPrint + etiqueta.PdfPosX, posYPrint + etiqueta.PdfPosY, etiqueta.PdfAncho, GetTextRows(etiqueta.Texto, font, etiqueta.PdfAncho) * gfx.MeasureString("Test", font).Height + 1);
                            tf.DrawString(etiqueta.Texto, font, brushDefault, rect);
                        }
                    }

                    posYPrint += altoRenglon[renglonCount];
                }
                posX += columna.PdfTamano;
                columnaPos++;
            }
            if (paintLines)
                gfx.DrawLine(linePen ?? penBlack, posX, posY, posX, posY + altoRenglon.Sum() + +(esEncabezado || !espacioEntreRenglones ? 0 : altoEspacioEntreRenglones == 0 ? altura : altoEspacioEntreRenglones));

            if (!esEncabezado && espacioEntreRenglones)
                posY += altoEspacioEntreRenglones == 0 ? altura : altoEspacioEntreRenglones;

            return posY + altoRenglon.Sum();
        }
        private double PrintColumnasEncabezado(Reporte columnas, XFont font, XBrush brush, double posY, double altura = 0, bool drawLine = true, XPen penLinea = null, object obj = null, int fromIndex = -1, int toIndex = -1, bool paintRow = false, bool printLogoAll = false)
        {
            Reporte.Renglon renglon;

            if (fromIndex < -1 || toIndex < -1 || (toIndex >= 0 && toIndex < fromIndex)) fromIndex = toIndex = -1;
            if (penLinea == null)
                penLinea = penBlack;

            renglon = Reporte.NewRenglon();
            foreach (Reporte.Columna columna in columnas.Columnas)
                renglon.Celdas.Add(columna.Titulo);

            posY = PrintColumnasRenglon(columnas, renglon, font, brush, posY, altura, obj, true, fromIndex, toIndex, paintRow, printLogoAll);
            if (drawLine)
                if (fromIndex == -1 && toIndex == -1)
                    gfx.DrawLine(penLinea, marginLeft + marginLeftDetail, posY, marginRight - marginRightDetail, posY);
                else if (fromIndex == -1)
                    gfx.DrawLine(penLinea, marginLeft + marginLeftDetail, posY, marginLeft + marginLeftDetail + columnas.Columnas.Take(toIndex + 1).Sum(c => c.PdfTamano), posY);
                else if (toIndex == -1)
                    gfx.DrawLine(penLinea, marginLeft + marginLeftDetail + columnas.Columnas.Take(fromIndex).Sum(c => c.PdfTamano), posY, marginRight - marginRightDetail, posY);
                else
                    gfx.DrawLine(penLinea, marginLeft + marginLeftDetail + columnas.Columnas.Take(fromIndex).Sum(c => c.PdfTamano), posY, marginLeft + marginLeftDetail + columnas.Columnas.Take(toIndex + 1).Sum(c => c.PdfTamano), posY);

            return posY;
        }
        private double PrintColumnasDetalle(Reporte columnas, XFont font, XBrush brush, double posY, double altura = 0, 
            object obj = null, int fromIndex = -1, int toIndex = -1, bool paintRow = false, bool printLogoAll = false,
            bool validarContinuarNuevaPagina = false, double posYLimite = 0,
            bool paintLines = false, XPen linePen = null)
        {
            int rowCount = 0;
            foreach (Reporte.Renglon renglon in columnas.Renglones)
                posY = PrintColumnasRenglon(columnas, renglon, font, brush, posY, altura, 
                    obj, false, fromIndex, toIndex, !paintRow ? false : rowCount++ % 2 == 1, printLogoAll,
                    paintLines, linePen);

            if (validarContinuarNuevaPagina)
                posY = PosYValidarPaginaNueva(posY, 0, posYLimite, obj, printLogoAll);

            return posY;
        }
        private void PrintColumnasTitulos(XPen penLinea = null, double topDetailHeaderOverride = 0, bool paintRow = false)
        {
            if (reporteColumnas != null)
                PrintColumnasEncabezado(reporteColumnas, fontDetailHeader, brushDetailHeader, topDetailHeaderOverride == 0 ? topDetailHeader : topDetailHeaderOverride, detailHeaderHeight, printColumnaEncabezadoLinea, penLinea, paintRow: paintRow);
        }

        /****** Definición de documentos ******/
        //---- Documento Grid ----//
        public void Grid()
        {
            float x, y, gridSize;
            XFont font;
            XPen penRed;
            XBrush brushRed, brushAzul;

            penRed = new XPen(XColors.Red, 1);
            brushRed = XBrushes.Red;
            brushAzul = XBrushes.Blue;

            printGridDoc = true;
            Configuracion();
            PrintPlantilla();

            gridSize = 10;
            font = new XFont("Calibri", 10, XFontStyle.Regular);

            y = 0;
            for (x = 0; x <= pdfPage.Width; x += gridSize)
            {
                if (x % 100 == 0)
                {
                    gfx.DrawLine(penRed, x, y, x, pdfPage.Height);
                    gfx.DrawString(x.ToString(), font, brushRed, x, y + gridSize);
                }
                else
                    gfx.DrawLine(penBlack, x, y, x, pdfPage.Height);
            }

            x = 0;
            for (y = 0; y <= pdfPage.Height; y += gridSize)
            {
                if (y % 100 == 0)
                {
                    gfx.DrawLine(penRed, x, y, pdfPage.Width, y);
                    gfx.DrawString(y.ToString(), font, brushRed, x, y + gridSize);
                }
                else
                    gfx.DrawLine(penBlack, x, y, pdfPage.Width, y);
            }

            for (int i = 0; i <= 10; i++)
            {
                font = new XFont("Calibri", 10 + i, XFontStyle.Regular);
                gfx.DrawString("Font Size: " + (10 + i).ToString(), font, brushAzul, 100, 100 + gridSize + (gridSize * 2 * i));
            }
        }
    }
}