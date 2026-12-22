using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.CatalogosSAT;
using AntaresSoft.Modulos;
using ASWebFramework;
using ERPAutoPack.DataObjects.ASEntities;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;

namespace AntaresSoft
{
    public partial class DocumentoPDF
    {
        private double CentralX => marginLeft + (marginRight - marginLeft) / 2;

        /****** Definición de documentos ******/
        //---- Documento de imágenes ----//
        public void DocumentoImagenes(List<Archivo> imagenes, bool showFileName = false, object obj = null, params string[] paramentros)
        {
            double posY, altoImagen;
            XFont font;
            XRect rect;

            XImage archivoImagen;

            Configuracion(TipoDocumento.DocumentoImagenes);
            if (obj != null && obj is Cotizacion)
                logo = ((Cotizacion)obj).Empresa.LogoPath;
            posY = topHeader2 + 10;

            PrintPlantilla(obj, parametros: paramentros);
            gfx.DrawLine(penAutoPackDefault, marginLeft, topHeader2, marginRight, topHeader2);

            // Titulo
            font = new XFont(fontNameDefault, 14, XFontStyle.Bold);
            rect = new XRect(marginLeft, posY, marginRight - marginLeft, 0);
            tf.Alignment = XParagraphAlignment.Center;
            tf.DrawString(!langEng ? "IMAGENES" : "IMAGES", font, brushDefault, rect);
            posY += 20;

            font = new XFont(fontNameDefault, 10);
            foreach (Archivo imagen in imagenes)
            {
                if (imagen.Imagen && !String.IsNullOrEmpty(imagen.Path) && File.Exists(FrameworkUtilities.MapPath(imagen.Path)))
                {
                    archivoImagen = XImage.FromFile(HttpContext.Current.Server.MapPath(imagen.Path));
                    altoImagen = (int)Math.Ceiling((GetRectImagen(archivoImagen, marginLeft, posY, marginRight - marginLeft, 200).Height));

                    if (posY + 15 + altoImagen > marginBottom)
                    {
                        NuevaPagina(obj: obj, parametros: paramentros);
                        posY = topHeader2 + 10;
                        gfx.DrawLine(penAutoPackDefault, marginLeft, topHeader2, marginRight, topHeader2);
                        tf.Alignment = XParagraphAlignment.Center;
                    }

                    if (showFileName)
                    {
                        rect = new XRect(marginLeft, posY, marginRight - marginLeft, 0);
                        tf.DrawString(imagen.Nombre, font, brushDefault, rect);
                        posY += 10;
                    }

                    gfx.DrawImage(archivoImagen, GetRectImagen(archivoImagen, marginLeft, posY + 5, marginRight - marginLeft, 200, AlinearImagen.CenterH, AlinearImagen.Top));
                    archivoImagen.Dispose();

                    posY += altoImagen + 20;
                }
            }

            PrintPlantillaFin(obj);
        }

        // Plantilla general para reportes
        private void GeneralPlantilla(bool primeraPagina, string tipoDocumento, string folio, bool printColumnasEncabezado = true, bool printInfoAdicional = true)
        {
            double centralX, rectWidth;
            XFont font;
            XRect rect;
            XPen penWhite;

            penWhite = new XPen(XColor.FromArgb(255, 255, 255), 2);

            centralX = marginLeft + (marginRight - marginLeft) / 2;
            rectWidth = centralX - marginLeft - 5;

            // Diseño
            rect = new XRect(centralX + 5, topHeader + 20, rectWidth, 80);
            gfx.DrawRectangle(brushGrisClaro, rect);
            gfx.DrawLine(penAutoPackDefault, centralX + 5, topHeader + 20, marginRight, topHeader + 20);

            // Etiquetas
            tf.Alignment = XParagraphAlignment.Left;
            font = new XFont(fontNameDefault, 14, XFontStyle.Bold);
            rect = new XRect(centralX + 10, topHeader, rectWidth - 10, 0);
            tf.DrawString(string.Format("{0}", tipoDocumento), font, brushGris, rect);

            tf.Alignment = XParagraphAlignment.Right;
            font = new XFont(fontNameDefault, 16, XFontStyle.Bold);
            rect = new XRect(centralX + 10, topHeader, rectWidth - 10, 0);
            tf.DrawString(string.Format("{0}", folio), font, brushGris, rect);

            if (!primeraPagina)
                topDetailHeader = topHeader2;

            if (printColumnasEncabezado)
            {
                font = fontDetailHeader;
                posYInicial = 5 + PrintColumnasEncabezado(reporteColumnas, font, brushAutoPackDefault, topDetailHeader, detailHeaderHeight, true, penAutoPackDefault);
            }
        }
        private void GeneralPlantillaFooter()
        {
            XFont font;

            font = new XFont(fontNameDefault, 8);
            tf.Alignment = PdfSharp.Drawing.Layout.XParagraphAlignment.Center;
            //tf.DrawString("Supplier of discovery-to-delivery solutions", font, brushDefault, new XRect(marginLeft, topFooter + 10, marginRight - marginLeft, 0));
        }
        private double PrintTerminosCondiciones(List<TerminoCondicion> terminosCondiciones, double posY, XFont font = null)
        {
            double altoTexto, altoRenglon;
            XFont fontBold;

            if (font == null)
                font = new XFont(fontNameDefault, 8);
            fontBold = new XFont(fontNameDefault, 8, XFontStyle.Bold);
            altoTexto = gfx.MeasureString("Test", font).Height;

            tf.Alignment = XParagraphAlignment.Left;
            tf.DrawString("PAYMENT TERMS", fontBold, brushDefault, new XRect(marginRight - 210, posY - altoTexto, 210, altoTexto));
            foreach (TerminoCondicion terminoCondicion in terminosCondiciones.OrderBy(tc => tc.Sort))
            {
                altoRenglon = altoTexto * GetTextRows(terminoCondicion.Descripcion, font, 210);
                tf.DrawString(string.Format("- {0}", terminoCondicion.Descripcion), font, brushDefault, new XRect(marginRight - 210, posY, 210, altoRenglon + 1));
                posY += altoRenglon;
            }

            return posY;
        }

        //---- Plantillas generales ----//
        private void PrintDatosBox(string boxTitle, string companyName, string companyId, bool empresaMexicana, Direccion direccion,
            double leftPosition, double rightPosition, double? topPosY = null, string contacto = null, bool contactoAtencionA = false)
        {
            double rectWidth, posX, posY, topHeaderPos;
            double altoTexto;
            string label;
            XFont font;
            XRect rect;

            rectWidth = CentralX - marginLeft - 5;
            topHeaderPos = topPosY ?? topHeader2;

            // Diseño
            rect = new XRect(leftPosition, topHeaderPos, rectWidth, 100);
            gfx.DrawRectangle(brushGrisClaro, rect);
            gfx.DrawLine(penAutoPackDefault, leftPosition, topHeaderPos, rightPosition, topHeaderPos);
            gfx.DrawLine(penWhite, leftPosition, topHeaderPos + 20, rightPosition, topHeaderPos + 20);

            // Etiquestas
            tf.Alignment = XParagraphAlignment.Left;
            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            altoTexto = gfx.MeasureString("Test", font).Height;

            rect = new XRect(leftPosition + 10, topHeaderPos + 5, rectWidth, altoTexto);
            tf.DrawString(boxTitle, font, brushDefault, rect);

            // Valores
            font = new XFont(fontNameDefault, 10, XFontStyle.Regular);

            posX = leftPosition + 10;
            posY = topHeaderPos + 25;

            // Nombre
            if (!string.IsNullOrEmpty(companyName))
            {
                label = companyName;
                rect = new XRect(posX, posY, rectWidth, GetTextRows(label, font, rectWidth) * altoTexto + 1);
                tf.DrawString(label ?? "", font, brushDefault, rect);
                posY += GetTextRows(label, font, rect) * altoTexto;
            }
            // RFC
            if (!string.IsNullOrEmpty(companyId))
            {
                rect = new XRect(posX, posY, rectWidth, altoTexto);
                tf.DrawString(string.Format("{0}: {1}", empresaMexicana ? "RFC" : "Fiscal ID", companyId), font, brushDefault, rect);
                posY += altoTexto;
            }
            // Atención a
            if (!string.IsNullOrEmpty(contacto) && contactoAtencionA)
            {
                rect = new XRect(posX, posY, rectWidth, altoTexto);
                tf.DrawString(string.Format("{0}: {1}", empresaMexicana ? "Atención a" : "Contact Name", contacto), font, brushDefault, rect);
                posY += altoTexto;
            }
            // Teléfono
            if (!string.IsNullOrEmpty(direccion.Telefono))
            {
                rect = new XRect(posX, posY, rectWidth, altoTexto);
                tf.DrawString(string.Format("Tel.: {0}", direccion.Telefono), font, brushDefault, rect);
                posY += altoTexto;
            }
            // Dirección
            if (!string.IsNullOrEmpty(direccion.Direcciones))
            {
                rect = new XRect(posX, posY, rectWidth, GetTextRows(direccion.Direcciones, font, rectWidth) * (altoTexto + 1));
                tf.DrawString(direccion.Direcciones, font, brushDefault, rect);
                posY += GetTextRows(direccion.Direcciones, font, rectWidth) * altoTexto;
            }
            if (!string.IsNullOrEmpty(direccion.Direcciones2))
            {
                rect = new XRect(posX, posY, rectWidth, GetTextRows(direccion.Direcciones2, font, rectWidth) * (altoTexto + 1));
                tf.DrawString(direccion.Direcciones2, font, brushDefault, rect);
                posY += GetTextRows(direccion.Direcciones2, font, rectWidth) * altoTexto;
            }
            if (!string.IsNullOrEmpty(direccion.CP))
            {
                rect = new XRect(posX, posY, rectWidth, altoTexto);
                tf.DrawString(string.Format("{0}: {1}", empresaMexicana ? "CP" : "ZIP", direccion.CP), font, brushDefault, rect);
                posY += altoTexto;
            }
            label = direccion.ClavePais;
            label = direccion.Estado + (string.IsNullOrWhiteSpace(direccion.Estado) || string.IsNullOrWhiteSpace(label) ? "" : ", ") + label;
            label = direccion.Ciudad + (string.IsNullOrWhiteSpace(direccion.Ciudad) || string.IsNullOrWhiteSpace(label) ? "" : ", ") + label;
            if (!string.IsNullOrEmpty(label))
            {
                rect = new XRect(posX, posY, rectWidth, altoTexto);
                tf.DrawString(label, font, brushDefault, rect);
                posY += altoTexto;
            }
            // Contacto
            if (!string.IsNullOrEmpty(contacto) && !contactoAtencionA)
            {
                rect = new XRect(posX, posY, rectWidth, altoTexto);
                tf.DrawString(string.Format("{0}: {1}", empresaMexicana ? "Contacto" : "Contact Name", contacto), font, brushDefault, rect);
                posY += altoTexto;
            }
        }
        private void PrintDatosEmpresa(Empresa empresa, string boxTitle = null) =>
            PrintDatosBox(
                boxTitle ?? (empresa.EsEmpresaMexicana() ? "Emisor:" : "Company"),
                string.IsNullOrEmpty(empresa.NombreFiscal) ? empresa.Nombre : empresa.NombreFiscal,
                empresa.RFC,
                empresa.EsEmpresaMexicana(),
                empresa.Direccion,
                marginLeft, CentralX - 5);
        private void PrintDatosCliente(Cliente cliente, string boxTitle = null, bool boxIzq = false) =>
            PrintDatosBox(
                boxTitle ?? (cliente.Empresa.EsEmpresaMexicana() ? "Receptor:" : "Customer"),
                string.IsNullOrEmpty(cliente.NombreFiscal) ? cliente.Nombre : cliente.NombreFiscal,
                cliente.RFC,
                cliente.Empresa.EsEmpresaMexicana(),
                cliente.Direccion,
                boxIzq ? marginLeft : CentralX + 5, boxIzq ? CentralX - 5 : marginRight);
        private void PrintDatosProveedor(Proveedor proveedor, string boxTitle = null, string contacto = null) =>
            PrintDatosBox(
                boxTitle ?? (proveedor.Empresa.EsEmpresaMexicana() ? "Receptor:" : "Provider"),
                string.IsNullOrEmpty(proveedor.NombreFiscal) ? proveedor.Nombre : proveedor.NombreFiscal,
                proveedor.RFC,
                proveedor.Empresa.EsEmpresaMexicana(),
                proveedor.Direccion,
                CentralX + 5,
                marginRight,
                contacto: contacto);
        private void PrintDatosDireccion(string titulo, Direccion direccion, bool empresaMexicana, bool boxIzq, double? topPosY = null, bool printContacto = false) =>
            PrintDatosBox(
                titulo,
                direccion.NombreEmpresa,
                null,
                empresaMexicana,
                direccion,
                boxIzq ? marginLeft : CentralX + 5, boxIzq ? CentralX - 5 : marginRight,
                topPosY,
                printContacto ? direccion.Contacto : null,
                printContacto ? true : false);

        //---- Documento Cotización ----//
        public void Cotizacion(Cotizacion cotizacion)
        {
            double centralX, rectWidth;
            double posYTotales, altoTexto;
            int tamañoImporte, tamañoDesc;
            bool empresaMexicana, descuento;
            XFont font, fontSmall;
            XRect rect;

            reporteColumnas = new Reporte();

            preview = !cotizacion.Cancelado && !cotizacion.Guardado;
            empresaMexicana = cotizacion.Empresa.EsEmpresaMexicana();
            langEng = !empresaMexicana;
            Configuracion(TipoDocumento.Cotizacion);
            logo = cotizacion.Empresa.LogoPath;
            
            // Obtener alto de la nota
            font = new XFont(fontNameDefault, 8, XFontStyle.Bold);

            // Definir columnas del reporte
            descuento = cotizacion.Descuento > 0;
            tamañoImporte = descuento ? 60 : 80;
            tamañoDesc = 80 + 50 + 50 + tamañoImporte * (descuento ? 4 : 2);
            reporteColumnas.AddColumna(empresaMexicana ? "Código" : "Part #", 80, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna(empresaMexicana ? "Cantidad" : "Quantity", 50, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna("UM", 50, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna(empresaMexicana ? "Descripción" : "Description", (int)(marginRight - marginRightDetail - marginLeft - marginLeftDetail - tamañoDesc));
            reporteColumnas.AddColumna(empresaMexicana ? "Precio Unitario" : "Unit Price", tamañoImporte, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha);
            if (descuento)
            {
                reporteColumnas.AddColumna(empresaMexicana ? "Subtotal" : "Subtotal", tamañoImporte, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha);
                reporteColumnas.AddColumna(empresaMexicana ? "Descuento" : "Unit Price", tamañoImporte, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha);
            }
            reporteColumnas.AddColumna(empresaMexicana ? "Precio Neto" : "Amount", tamañoImporte, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha);

            // Imprimir plantilla
            PrintPlantilla(cotizacion);

            // Encabezados
            PrintDatosEmpresa(cotizacion.Empresa);
            PrintDatosCliente(cotizacion.Cliente);

            centralX = marginLeft + (marginRight - marginLeft) / 2;
            rectWidth = centralX - marginLeft - 5;
            rect = new XRect(marginLeft, topHeader2 + 110, rectWidth, 40);
            gfx.DrawRectangle(brushGrisClaro, rect);
            rect = new XRect(centralX + 5, topHeader2 + 110, rectWidth, 40);
            gfx.DrawRectangle(brushGrisClaro, rect);

            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            altoTexto = gfx.MeasureString("Test", font).Height;
            rect = new XRect(marginLeft + 10, topHeader2 + 115, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? "Nombre del Cliente:" : "Customer Name", font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader2 + 115, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? "Tiempo Estimado de Entrega:" : "Lead Time", font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader2 + altoTexto + 115, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? "Términos de Pago:" : "Terms of Payment", font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader2 + altoTexto * 2 + 115, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? "Condiciones de Entrega:" : "Delivery Conditions", font, brushDefault, rect);

            font = new XFont(fontNameDefault, 10, XFontStyle.Regular);
            rect = new XRect(marginLeft + 10, topHeader2 + altoTexto + 115, rectWidth - 10, altoTexto);
            tf.DrawString(cotizacion.ClienteContacto?.Contacto ?? "", font, brushDefault, rect);
            rect = new XRect(centralX + 160, topHeader2 + 115, rectWidth - 10, altoTexto);
            tf.DrawString(cotizacion.TiempoEntrega ?? "", font, brushDefault, rect);
            rect = new XRect(centralX + 160, topHeader2 + altoTexto + 115, rectWidth - 10, altoTexto);
            tf.DrawString(cotizacion.TerminosPago ?? "", font, brushDefault, rect);
            rect = new XRect(centralX + 160, topHeader2 + altoTexto * 2 + 115, rectWidth - 10, altoTexto);
            tf.DrawString(cotizacion.CondicionesEntrega ?? "", font, brushDefault, rect);

            // Imprimir detalle
            foreach (CotizacionDetalle detalle in cotizacion.Detalle.OrderBy(dtl => dtl.Sort))
            {
                reporteColumnas.AddRenglon();
                if (!detalle.EsNota)
                {
                    reporteColumnas.AddRenglonColumna(detalle.Producto.Codigo);
                    reporteColumnas.AddRenglonColumna(detalle.Cantidad.ToString("#,###.##"));
                    reporteColumnas.AddRenglonColumna(detalle.UnidadMedida);
                }
                else
                {
                    reporteColumnas.AddRenglonColumna();
                    reporteColumnas.AddRenglonColumna();
                    reporteColumnas.AddRenglonColumna();
                }
                reporteColumnas.AddRenglonColumna(detalle.Concepto);
                if (!detalle.EsNota)
                {
                    reporteColumnas.AddRenglonColumna(detalle.PrecioUnitario.ToString("#,##0.00"));
                    if (descuento)
                    {
                        reporteColumnas.AddRenglonColumna(detalle.Importe.ToString("#,##0.00"));
                        reporteColumnas.AddRenglonColumna(detalle.Descuento.ToString("#,##0.00"));
                    }
                    reporteColumnas.AddRenglonColumna(detalle.Total.ToString("#,##0.00"));
                }
            }
            font = new XFont(fontNameDefault, 10);
            PrintColumnasDetalle(reporteColumnas, font, brushDefault, topDetail, obj: cotizacion, printLogoAll: true, validarContinuarNuevaPagina: true, posYLimite: topSummary - 10);

            // Linea totales
            gfx.DrawLine(penAutoPackDefault, marginLeft, topSummary, marginRight - 220, topSummary);

            // Etiquetas nota y totales

            tf.Alignment = XParagraphAlignment.Left;

            // Importe con letra
            if (empresaMexicana)
            {
                font = new XFont(fontNameDefault, 8, XFontStyle.Regular);
                tf.DrawString(string.Format("Importe con letra: {0}", AppUtilities.GetCantidadLetra(cotizacion.Total.ToString(), cotizacion.Moneda.Clave)),
                    font, brushDefault, new XRect(marginLeft + 2, topSummary + 5, marginRight - marginLeft - 224, 25));
            }

            // Nota
            rect = new XRect(marginLeft, topSummary + 30, marginRight - marginLeft - 220, 85);
            gfx.DrawRectangle(penAutoPackDefaultThin, rect);
            rect = new XRect(marginLeft, topSummary + 30, marginRight - marginLeft - 220, 20);
            gfx.DrawRectangle(brushAutoPackDefault, rect);

            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            tf.DrawString(empresaMexicana ? "NOTA:" : "NOTE:", font, brushWhite, new XRect(marginLeft + 2, topSummary + 35, marginRight - marginLeft - 224, 20));
            font = new XFont(fontNameDefault, 8, XFontStyle.Regular);
            tf.DrawString(cotizacion.Nota ?? "", font, brushDefault, new XRect(marginLeft + 2, topSummary + 52, marginRight - marginLeft - 224, 61));
            posYTotales = topSummary;

            // Totales
            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            fontSmall = new XFont(fontNameDefault, 8, XFontStyle.Bold);
            altoTexto = gfx.MeasureString("Test", font).Height;

            rect = new XRect(marginRight - 210, topSummary + 5, 210,
                (altoTexto + 7) * 2 + (cotizacion.Descuento > 0 ? altoTexto + 7 : 0) + (cotizacion.Impuesto > 0 ? altoTexto + 7: 0));
            gfx.DrawRectangle(brushGrisClaro, rect);
            rect = new XRect(marginRight - 210, topSummary + 5 + altoTexto + 7 + (cotizacion.Descuento > 0 ? altoTexto + 7 : 0) + (cotizacion.Impuesto > 0 ? altoTexto + 7 : 0),
                210, altoTexto + 7);
            gfx.DrawRectangle(brushAutoPackDefault, rect);

            posYTotales = topSummary + 8;

            if (cotizacion.TipoCambio != 1)
                tf.DrawString(string.Format("{0}: {1:0.00##}", empresaMexicana ? "Tipo cambio" : "Exchange rate", cotizacion.TipoCambio), fontSmall, brushDefault, new XRect(marginRight - 200, topSummary - 3, 200, 0));
            tf.DrawString("Subtotal:", font, brushDefault, new XRect(marginRight - 200, posYTotales, 200, altoTexto));
            gfx.DrawLine(penWhite, marginRight - 210, posYTotales + altoTexto + 3, marginRight, posYTotales + altoTexto + 3);
            posYTotales += altoTexto + 7;
            if (cotizacion.Descuento > 0)
            {
                tf.DrawString(cotizacion.DescuentoPorc == 0 ? (empresaMexicana ? "Descuento:" : "Discount") : string.Format("{0}: ({1}%)", empresaMexicana ? "Descuento:" : "Discount", cotizacion.DescuentoPorc * 100), font, brushDefault, new XRect(marginRight - 200, posYTotales, 200, altoTexto));
                gfx.DrawLine(penWhite, marginRight - 210, posYTotales + altoTexto + 3, marginRight, posYTotales + altoTexto + 3);
                posYTotales += altoTexto + 7;
            }
            if (cotizacion.Impuesto > 0)
            {
                tf.DrawString(string.Format("{0} {1}%:", empresaMexicana ? "IVA" : "TAX", cotizacion.ImpuestoPorc * 100), font, brushDefault, new XRect(marginRight - 200, posYTotales, 200, altoTexto));
                gfx.DrawLine(penWhite, marginRight - 210, posYTotales + altoTexto + 3, marginRight, posYTotales + altoTexto + 3);
                posYTotales += altoTexto + 7;
            }
            tf.DrawString("Total:", font, brushWhite, new XRect(marginRight - 200, posYTotales, 200, altoTexto));

            posYTotales = topSummary + 8;

            tf.Alignment = XParagraphAlignment.Right;
            tf.DrawString(string.Format("{0:#,##0.00} {1}", cotizacion.Subtotal, cotizacion.Moneda.Clave), font, brushDefault, new XRect(marginRight - 200, posYTotales, 190, altoTexto));
            posYTotales += altoTexto + 7;
            if (cotizacion.Descuento > 0)
            {
                tf.DrawString(string.Format("{0:#,##0.00} {1}", cotizacion.Descuento, cotizacion.Moneda.Clave), font, brushDefault, new XRect(marginRight - 200, posYTotales, 190, altoTexto));
                posYTotales += altoTexto + 7;
            }
            if (cotizacion.Impuesto > 0)
            {
                tf.DrawString(string.Format("{0:#,##0.00} {1}", cotizacion.Impuesto, cotizacion.Moneda.Clave), font, brushDefault, new XRect(marginRight - 200, posYTotales, 190, altoTexto));
                posYTotales += altoTexto + 7;
            }
            tf.DrawString(string.Format("{0:#,##0.00} {1}", cotizacion.Total, cotizacion.Moneda.Clave), font, brushWhite, new XRect(marginRight - 200, posYTotales, 190, altoTexto));

            // Términos y condiciones
            //posYTotales = topSummary + 80;
            //posYTotales = PrintTerminosCondiciones(cotizacion.TerminosCondiciones, posYTotales);

            PrintPlantillaFin(cotizacion);

            if (cotizacion.Folder.Archivos.Any(a => a.Imagen && cotizacion.IncluirImagenesIDs.Contains(a.ID)))
            {
                DocumentoPDF imagenesDoc;

                imagenesDoc = new DocumentoPDF();
                imagenesDoc.langEng = langEng;
                imagenesDoc.DocumentoImagenes(cotizacion.Folder.Archivos.Where(a => a.Imagen).ToList(), false, cotizacion, TipoDocumento.Cotizacion.ToString());
                AppendPDF(imagenesDoc);
            }

            if (empresaMexicana)
                AppendPDF(FrameworkUtilities.MapPath(string.Format("{0}{1}",
                    LocalConstants.LocationsAndPaths.PDFTemplatesDirectory,
                    LocalConstants.Templates.CotizacionAdicional)));
            else
                AppendPDF(FrameworkUtilities.MapPath(string.Format("{0}{1}",
                    LocalConstants.LocationsAndPaths.PDFTemplatesDirectory,
                    LocalConstants.Templates.CotizacionAdicionalUSA)));

            PrintPaginas();
        }
        private void CotizacionPlantilla(Cotizacion cotizacion, bool primeraPagina)
        {
            double centralX, rectWidth;
            double altoTexto;
            bool empresaMexicana;
            XFont font;
            XRect rect;

            empresaMexicana = cotizacion.Empresa.EsEmpresaMexicana();

            GeneralPlantilla(primeraPagina, empresaMexicana ? "Cotización" : "Quote", cotizacion.Folio);

            centralX = marginLeft + (marginRight - marginLeft) / 2;
            rectWidth = centralX - marginLeft - 5;

            // Etiquetas
            tf.Alignment = XParagraphAlignment.Left;
            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            altoTexto = gfx.MeasureString("Test", font).Height;

            rect = new XRect(centralX + 10, topHeader + 25, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? "Fecha de creación:" : "Creation date:", font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader + 49, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? "Esta cotización es válida:" : "Valid during:", font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader + 73, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? "Representante de ventas:" : "Sales rep:", font, brushDefault, rect);

            // Valores
            font = new XFont(fontNameDefault, 10, XFontStyle.Regular);

            rect = new XRect(centralX + 10, topHeader + 37, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? AppUtilities.GetFechaEspanol(cotizacion.Fecha) : cotizacion.Fecha.ToString("MM/dd/yyyy"), font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader + 61, rectWidth - 10, altoTexto);
            tf.DrawString(cotizacion.Vigencia ?? "", font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader + 85, rectWidth - 10, altoTexto);
            tf.DrawString(cotizacion.RepresentanteVentas ?? "", font, brushDefault, rect);
        }

        //---- Documento Orden de Compra ----//
        public void OrdenCompra(OrdenCompra ordenCompra)
        {
            double centralX, rectWidth;
            double posYTotales, altoTexto;
            bool empresaMexicana;
            XFont font, fontSmall;
            XRect rect;

            reporteColumnas = new Reporte();

            preview = !ordenCompra.Cancelado && !ordenCompra.Guardado;
            empresaMexicana = ordenCompra.Empresa.EsEmpresaMexicana();
            langEng = !empresaMexicana;
            Configuracion(TipoDocumento.OrdenCompra);
            logo = ordenCompra.Empresa.LogoPath;

            // Obtener alto de la nota
            font = new XFont(fontNameDefault, 8, XFontStyle.Bold);

            // Definir columnas del reporte
            reporteColumnas.AddColumna(empresaMexicana ? "Código Proveedor" : "Part #", 80, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna(empresaMexicana ? "Cantidad" : "Quantity", 50, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna("UM", 50, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna(empresaMexicana ? "Descripción" : "Description", (int)(marginRight - marginRightDetail - marginLeft - marginLeftDetail - 340));
            reporteColumnas.AddColumna(empresaMexicana ? "Precio Unitario" : "Unit Price", 80, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha);
            reporteColumnas.AddColumna(empresaMexicana ? "Importe" : "Subtotal", 80, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha);

            // Imprimir plantilla
            PrintPlantilla(ordenCompra);

            // Encabezados
            PrintDatosEmpresa(ordenCompra.Empresa, empresaMexicana ? "Facturar a:" : "Bill To:");
            PrintDatosProveedor(ordenCompra.Proveedor, empresaMexicana ? "Fabricante:" : "Provider:", ordenCompra.ProveedorContacto?.Contacto);
            PrintDatosDireccion(empresaMexicana ? "Dirección de Envío:" : "Ship To:",
                ordenCompra.DireccionEnvio.NotSet ? ordenCompra.Empresa.Direccion : ordenCompra.DireccionEnvio, empresaMexicana, true, topHeader2 + 110, true);

            centralX = marginLeft + (marginRight - marginLeft) / 2;
            rectWidth = centralX - marginLeft - 5;
            //rect = new XRect(marginLeft, topHeader2 + 110, rectWidth, 100);
            //gfx.DrawRectangle(brushGrisClaro, rect);
            rect = new XRect(centralX + 5, topHeader2 + 110, rectWidth, 40);
            gfx.DrawRectangle(brushGrisClaro, rect);

            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            altoTexto = gfx.MeasureString("Test", font).Height;
            //rect = new XRect(marginLeft + 10, topHeader2 + 115, rectWidth - 10, altoTexto);
            //tf.DrawString(empresaMexicana ? "Nombre del Proveedor:" : "Contact Name", font, brushDefault, rect); rect = new XRect(centralX + 10, topHeader2 + altoTexto + 115, rectWidth - 10, altoTexto);
            rect = new XRect(centralX + 10, topHeader2 + 115, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? "Términos de Pago:" : "Terms of Payment", font, brushDefault, rect);

            font = new XFont(fontNameDefault, 10, XFontStyle.Regular);
            //rect = new XRect(marginLeft + 10, topHeader2 + altoTexto + 115, rectWidth - 10, altoTexto);
            //tf.DrawString(ordenCompra.ProveedorContacto?.Contacto ?? "", font, brushDefault, rect);
            rect = new XRect(centralX + 160, topHeader2 + 115, rectWidth - 10, altoTexto);
            tf.DrawString(ordenCompra.TerminosPago ?? "", font, brushDefault, rect);

            // Imprimir detalle
            font = new XFont(fontNameDefault, 8);
            foreach (OrdenCompraDetalle detalle in ordenCompra.Detalle)
            {
                reporteColumnas.AddRenglon();
                if (!detalle.EsNota)
                {
                    reporteColumnas.AddRenglonColumna(detalle.CodigoProveedor ?? "");
                    reporteColumnas.AddRenglonColumna(detalle.Cantidad.ToString("#,###.##"));
                    reporteColumnas.AddRenglonColumna(detalle.UnidadMedida);
                }
                else
                {
                    reporteColumnas.AddRenglonColumna();
                    reporteColumnas.AddRenglonColumna();
                    reporteColumnas.AddRenglonColumna();
                }
                reporteColumnas.AddRenglonColumna(detalle.Concepto);
                if (!detalle.EsNota)
                {
                    reporteColumnas.AddRenglonColumna(detalle.PrecioUnitario.ToString("#,##0.00"));
                    reporteColumnas.AddRenglonColumna(detalle.Total.ToString("#,##0.00"));
                }
            }
            font = new XFont(fontNameDefault, 10);
            PrintColumnasDetalle(reporteColumnas, font, brushDefault, topDetail, obj: ordenCompra, printLogoAll: true, validarContinuarNuevaPagina: true, posYLimite: topSummary - 10);

            
            // Linea totales
            gfx.DrawLine(penAutoPackDefault, marginLeft, topSummary, marginRight - 220, topSummary);

            // Etiquetas nota y totales

            tf.Alignment = XParagraphAlignment.Left;

            // Importe con letra
            if (empresaMexicana)
            {
                font = new XFont(fontNameDefault, 8, XFontStyle.Regular);
                tf.DrawString(string.Format("Importe con letra: {0}", AppUtilities.GetCantidadLetra(ordenCompra.Total.ToString(), ordenCompra.Moneda.Clave)),
                    font, brushDefault, new XRect(marginLeft + 2, topSummary + 5, marginRight - marginLeft - 224, 25));
            }

            // Nota
            rect = new XRect(marginLeft, topSummary + 30, marginRight - marginLeft - 220, 85);
            gfx.DrawRectangle(penAutoPackDefaultThin, rect);
            rect = new XRect(marginLeft, topSummary + 30, marginRight - marginLeft - 220, 20);
            gfx.DrawRectangle(brushAutoPackDefault, rect);

            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            tf.DrawString(empresaMexicana ? "NOTA:" : "NOTE:", font, brushWhite, new XRect(marginLeft + 2, topSummary + 35, marginRight - marginLeft - 224, 20));
            font = new XFont(fontNameDefault, 8, XFontStyle.Regular);
            tf.DrawString(ordenCompra.Nota ?? "", font, brushDefault, new XRect(marginLeft + 2, topSummary + 52, marginRight - marginLeft - 224, 61));
            posYTotales = topSummary;

            // Totales
            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            fontSmall = new XFont(fontNameDefault, 8, XFontStyle.Bold);
            altoTexto = gfx.MeasureString("Test", font).Height;

            rect = new XRect(marginRight - 210, topSummary + 5, 210,
                (altoTexto + 7) * 2 + (ordenCompra.Descuento > 0 ? altoTexto + 7 : 0) + (ordenCompra.Impuesto > 0 ? altoTexto + 7 : 0));
            gfx.DrawRectangle(brushGrisClaro, rect);
            rect = new XRect(marginRight - 210, topSummary + 5 + altoTexto + 7 + (ordenCompra.Descuento > 0 ? altoTexto + 7 : 0) + (ordenCompra.Impuesto > 0 ? altoTexto + 7 : 0),
                210, altoTexto + 7);
            gfx.DrawRectangle(brushAutoPackDefault, rect);

            posYTotales = topSummary + 8;

            if (ordenCompra.TipoCambio != 1)
                tf.DrawString(string.Format("{0}: {1:0.00##}", empresaMexicana ? "Tipo cambio" : "Exchange rate", ordenCompra.TipoCambio), fontSmall, brushDefault, new XRect(marginRight - 200, topSummary - 3, 200, 0));
            tf.DrawString("Subtotal:", font, brushDefault, new XRect(marginRight - 200, posYTotales, 200, altoTexto));
            gfx.DrawLine(penWhite, marginRight - 210, posYTotales + altoTexto + 3, marginRight, posYTotales + altoTexto + 3);
            posYTotales += altoTexto + 7;
            if (ordenCompra.Descuento > 0)
            {
                tf.DrawString(empresaMexicana ? "Descuento:" : "Discount", font, brushDefault, new XRect(marginRight - 200, posYTotales, 200, altoTexto));
                gfx.DrawLine(penWhite, marginRight - 210, posYTotales + altoTexto + 3, marginRight, posYTotales + altoTexto + 3);
                posYTotales += altoTexto + 7;
            }
            if (ordenCompra.Impuesto > 0)
            {
                tf.DrawString(string.Format("{0} {1}%:", empresaMexicana ? "IVA" : "TAX", ordenCompra.ImpuestoPorc * 100), font, brushDefault, new XRect(marginRight - 200, posYTotales, 200, altoTexto));
                gfx.DrawLine(penWhite, marginRight - 210, posYTotales + altoTexto + 3, marginRight, posYTotales + altoTexto + 3);
                posYTotales += altoTexto + 7;
            }
            tf.DrawString("Total:", font, brushWhite, new XRect(marginRight - 200, posYTotales, 200, altoTexto));

            posYTotales = topSummary + 8;

            tf.Alignment = XParagraphAlignment.Right;
            tf.DrawString(string.Format("{0:#,##0.00} {1}", ordenCompra.Subtotal, ordenCompra.Moneda.Clave), font, brushDefault, new XRect(marginRight - 200, posYTotales, 190, altoTexto));
            posYTotales += altoTexto + 7;
            if (ordenCompra.Descuento > 0)
            {
                tf.DrawString(string.Format("{0:#,##0.00} {1}", ordenCompra.Descuento, ordenCompra.Moneda.Clave), font, brushDefault, new XRect(marginRight - 200, posYTotales, 190, altoTexto));
                posYTotales += altoTexto + 7;
            }
            if (ordenCompra.Impuesto > 0)
            {
                tf.DrawString(string.Format("{0:#,##0.00} {1}", ordenCompra.Impuesto, ordenCompra.Moneda.Clave), font, brushDefault, new XRect(marginRight - 200, posYTotales, 190, altoTexto));
                posYTotales += altoTexto + 7;
            }
            tf.DrawString(string.Format("{0:#,##0.00} {1}", ordenCompra.Total, ordenCompra.Moneda.Clave), font, brushWhite, new XRect(marginRight - 200, posYTotales, 190, altoTexto));

            // Términos y condiciones
            posYTotales = topSummary + 80;
            posYTotales = PrintTerminosCondiciones(ordenCompra.TerminosCondiciones, posYTotales);

            PrintPlantillaFin(ordenCompra);
            PrintPaginas();
        }
        private void OrdenCompraPlantilla(OrdenCompra ordenCompra, bool primeraPagina)
        {
            double centralX, rectWidth;
            double altoTexto;
            bool empresaMexicana;
            XFont font;
            XRect rect;

            empresaMexicana = ordenCompra.Empresa.EsEmpresaMexicana();

            GeneralPlantilla(primeraPagina, empresaMexicana ? "Orden de Compra" : "Purchase Order", ordenCompra.Folio);

            centralX = marginLeft + (marginRight - marginLeft) / 2;
            rectWidth = centralX - marginLeft - 5;

            // Etiquetas
            tf.Alignment = XParagraphAlignment.Left;
            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            altoTexto = gfx.MeasureString("Test", font).Height;

            rect = new XRect(centralX + 10, topHeader + 25, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? "Fecha de creación:" : "Creation date:", font, brushDefault, rect);

            // Valores
            font = new XFont(fontNameDefault, 10, XFontStyle.Regular);

            rect = new XRect(centralX + 10, topHeader + 37, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? AppUtilities.GetFechaEspanol(ordenCompra.Fecha) : ordenCompra.Fecha.ToString("MM/dd/yyyy"), font, brushDefault, rect);
        }

        //---- Documento Remisión ----//
        public void Remision(Remision remision)
        {
            double centralX, rectWidth;
            double posYTotales, altoTexto;
            bool empresaMexicana;
            XFont font, fontSmall;
            XRect rect;

            reporteColumnas = new Reporte();

            preview = !remision.Cancelado && !remision.Guardado;
            empresaMexicana = remision.Empresa.EsEmpresaMexicana();
            langEng = !empresaMexicana;
            Configuracion(TipoDocumento.Remision);
            logo = remision.Empresa.LogoPath;

            // Obtener alto de la nota
            font = new XFont(fontNameDefault, 8, XFontStyle.Bold);

            // Definir columnas del reporte
            reporteColumnas.AddColumna(empresaMexicana ? "Código" : "Part #", 80, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna(empresaMexicana ? "Cantidad" : "Quantity", 50, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna("UM", 50, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna(empresaMexicana ? "Concepto" : "Description", (int)(marginRight - marginRightDetail - marginLeft - marginLeftDetail - 340));
            reporteColumnas.AddColumna(empresaMexicana ? "Precio Unitario" : "Unit Price", 80, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha);
            reporteColumnas.AddColumna(empresaMexicana ? "Importe" : "Subtotal", 80, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha);

            // Imprimir plantilla
            PrintPlantilla(remision);

            // Encabezados
            PrintDatosEmpresa(remision.Empresa);
            PrintDatosCliente(remision.Cliente);

            centralX = marginLeft + (marginRight - marginLeft) / 2;
            rectWidth = centralX - marginLeft - 5;
            rect = new XRect(marginLeft, topHeader2 + 110, rectWidth, 40);
            gfx.DrawRectangle(brushGrisClaro, rect);
            rect = new XRect(centralX + 5, topHeader2 + 110, rectWidth, 40);
            gfx.DrawRectangle(brushGrisClaro, rect);

            // Imprimir detalle
            foreach (RemisionDetalle detalle in remision.Detalle)
            {
                reporteColumnas.AddRenglon();
                if (!detalle.EsNota)
                {
                    reporteColumnas.AddRenglonColumna(detalle.Producto.Codigo);
                    reporteColumnas.AddRenglonColumna(detalle.Cantidad.ToString("#,###.##"));
                    reporteColumnas.AddRenglonColumna(detalle.UnidadMedida);
                }
                else
                {
                    reporteColumnas.AddRenglonColumna();
                    reporteColumnas.AddRenglonColumna();
                    reporteColumnas.AddRenglonColumna();
                }
                reporteColumnas.AddRenglonColumna(detalle.Concepto);
                if (!detalle.EsNota)
                {
                    reporteColumnas.AddRenglonColumna(detalle.PrecioUnitario.ToString("#,##0.00"));
                    reporteColumnas.AddRenglonColumna(detalle.Importe.ToString("#,##0.00"));
                }
            }
            font = new XFont(fontNameDefault, 10);
            PrintColumnasDetalle(reporteColumnas, font, brushDefault, topDetail, obj: remision, printLogoAll: true, validarContinuarNuevaPagina: true, posYLimite: topSummary - 10);

            // Linea totales
            gfx.DrawLine(penAutoPackDefault, marginLeft, topSummary, marginRight - 220, topSummary);

            // Etiquetas nota y totales

            tf.Alignment = XParagraphAlignment.Left;

            // Importe con letra
            if (empresaMexicana)
            {
                font = new XFont(fontNameDefault, 8, XFontStyle.Regular);
                tf.DrawString(string.Format("Importe con letra: {0}", AppUtilities.GetCantidadLetra(remision.Total.ToString(), remision.Moneda.Clave)),
                    font, brushDefault, new XRect(marginLeft + 2, topSummary + 5, marginRight - marginLeft - 224, 25));
            }

            // Nota
            rect = new XRect(marginLeft, topSummary + 30, marginRight - marginLeft - 220, 85);
            gfx.DrawRectangle(penAutoPackDefaultThin, rect);
            rect = new XRect(marginLeft, topSummary + 30, marginRight - marginLeft - 220, 20);
            gfx.DrawRectangle(brushAutoPackDefault, rect);

            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            tf.DrawString(empresaMexicana ? "NOTA:" : "NOTE:", font, brushWhite, new XRect(marginLeft + 2, topSummary + 35, marginRight - marginLeft - 224, 20));
            font = new XFont(fontNameDefault, 8, XFontStyle.Regular);
            tf.DrawString(remision.Nota ?? "", font, brushDefault, new XRect(marginLeft + 2, topSummary + 52, marginRight - marginLeft - 224, 61));
            posYTotales = topSummary;

            // Totales
            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            fontSmall = new XFont(fontNameDefault, 8, XFontStyle.Bold);
            altoTexto = gfx.MeasureString("Test", font).Height;

            rect = new XRect(marginRight - 210, topSummary + 5, 210,
                (altoTexto + 7) * 2 + (remision.Descuento > 0 ? altoTexto + 7 : 0) + (remision.Impuesto > 0 ? altoTexto + 7 : 0));
            gfx.DrawRectangle(brushGrisClaro, rect);
            rect = new XRect(marginRight - 210, topSummary + 5 + altoTexto + 7 + (remision.Descuento > 0 ? altoTexto + 7 : 0) + (remision.Impuesto > 0 ? altoTexto + 7 : 0),
                210, altoTexto + 7);
            gfx.DrawRectangle(brushAutoPackDefault, rect);

            posYTotales = topSummary + 8;

            if (remision.TipoCambio != 1)
                tf.DrawString(string.Format("{0}: {1:0.00##}", empresaMexicana ? "Tipo cambio" : "Exchange rate", remision.TipoCambio), fontSmall, brushDefault, new XRect(marginRight - 200, topSummary - 3, 200, 0));
            tf.DrawString("Subtotal:", font, brushDefault, new XRect(marginRight - 200, posYTotales, 200, altoTexto));
            gfx.DrawLine(penWhite, marginRight - 210, posYTotales + altoTexto + 3, marginRight, posYTotales + altoTexto + 3);
            posYTotales += altoTexto + 7;
            if (remision.Descuento > 0)
            {
                tf.DrawString(empresaMexicana ? "Descuento:" : "Discount", font, brushDefault, new XRect(marginRight - 200, posYTotales, 200, altoTexto));
                gfx.DrawLine(penWhite, marginRight - 210, posYTotales + altoTexto + 3, marginRight, posYTotales + altoTexto + 3);
                posYTotales += altoTexto + 7;
            }
            foreach (var impuesto in remision.Detalle.FindAll(rd => rd.ImpuestoPorc > 0).Select(rd => rd.ImpuestoPorc * 100).Distinct().OrderBy(rd => rd))
            {
                tf.DrawString(string.Format("{0} {1}%:", empresaMexicana ? "IVA" : "TAX", impuesto), font, brushDefault, new XRect(marginRight - 200, posYTotales, 200, altoTexto));
                gfx.DrawLine(penWhite, marginRight - 210, posYTotales + altoTexto + 3, marginRight, posYTotales + altoTexto + 3);
                posYTotales += altoTexto + 7;
            }
            tf.DrawString("Total:", font, brushWhite, new XRect(marginRight - 200, posYTotales, 200, altoTexto));

            posYTotales = topSummary + 8;

            tf.Alignment = XParagraphAlignment.Right;
            tf.DrawString(string.Format("{0:#,##0.00} {1}", remision.Subtotal, remision.Moneda.Clave), font, brushDefault, new XRect(marginRight - 200, posYTotales, 190, altoTexto));
            posYTotales += altoTexto + 7;
            if (remision.Descuento > 0)
            {
                tf.DrawString(string.Format("{0:#,##0.00} {1}", remision.Descuento, remision.Moneda.Clave), font, brushDefault, new XRect(marginRight - 200, posYTotales, 190, altoTexto));
                posYTotales += altoTexto + 7;
            }
            foreach (var impuesto in remision.Detalle.FindAll(rd => rd.ImpuestoPorc > 0).Select(rd => rd.ImpuestoPorc).Distinct().OrderBy(rd => rd))
            {
                tf.DrawString(string.Format("{0:#,##0.00} {1}", remision.Detalle.FindAll(rd => rd.ImpuestoPorc == impuesto).Sum(rd => rd.Impuesto).ToString("#,##0.00"), remision.Moneda.Clave), font, brushDefault, new XRect(marginRight - 200, posYTotales, 190, altoTexto));
                posYTotales += altoTexto + 7;
            }
            tf.DrawString(string.Format("{0:#,##0.00} {1}", remision.Total, remision.Moneda.Clave), font, brushWhite, new XRect(marginRight - 200, posYTotales, 190, altoTexto));

            PrintPlantillaFin(remision);
            PrintPaginas();
        }
        private void RemisionPlantilla(Remision remision, bool primeraPagina)
        {
            string serie;
            double centralX, rectWidth;
            double altoTexto;
            bool empresaMexicana;
            XFont font;
            XRect rect;

            empresaMexicana = remision.Empresa.EsEmpresaMexicana();

            serie = ControlFolio.GetSerieSingleSerie(remision.EmpresaID, ControlFolio.TipoFolio.Remisiones);
            GeneralPlantilla(primeraPagina, "Remisión", string.Format("{0}{1}", serie, remision.Numero));

            centralX = marginLeft + (marginRight - marginLeft) / 2;
            rectWidth = centralX - marginLeft - 5;

            // Etiquetas
            tf.Alignment = XParagraphAlignment.Left;
            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            altoTexto = gfx.MeasureString("Test", font).Height;

            rect = new XRect(centralX + 10, topHeader + 25, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? "Fecha de creación:" : "Creation date:", font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader + 49, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? "Orden de compra:" : "PO:", font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader + 73, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? "Vendedor:" : "Sales rep:", font, brushDefault, rect);

            // Valores
            font = new XFont(fontNameDefault, 10, XFontStyle.Regular);

            rect = new XRect(centralX + 10, topHeader + 37, rectWidth - 10, altoTexto);
            tf.DrawString(empresaMexicana ? AppUtilities.GetFechaEspanol(remision.Fecha) : remision.Fecha.ToString("MM/dd/yyyy"), font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader + 61, rectWidth - 10, altoTexto);
            tf.DrawString(remision.OrdenCompra ?? "", font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader + 85, rectWidth - 10, altoTexto);
            tf.DrawString(remision.VendedorNombre ?? "", font, brushDefault, rect);
        }

        //---- Documento Invoice ----//
        public void Invoice(Factura factura, bool proforma)
        {
            bool tieneOrdenCompraDtl;
            double posYTotales, altoTexto;
            XFont font, fontSmall;
            XRect rect;

            reporteColumnas = new Reporte();

            preview = !factura.Cancelado && !factura.Guardado;
            langEng = true;
            Configuracion(proforma ? TipoDocumento.ProformaInvoice : TipoDocumento.Invoice);
            logo = factura.Empresa.LogoPath;

            // Obtener alto de la nota
            font = new XFont(fontNameDefault, 8, XFontStyle.Bold);

            // Definir columnas del reporte
            tieneOrdenCompraDtl = factura.FacturaDetalle.Any(dtl => !string.IsNullOrEmpty(dtl.OrdenCompra));
            reporteColumnas.AddColumna("Part #", 80, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna("Quantity", 80, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna("Description", (int)(marginRight - marginRightDetail - marginLeft - marginLeftDetail - 320 - (tieneOrdenCompraDtl ? 80 : 0)));
            if (tieneOrdenCompraDtl)
                reporteColumnas.AddColumna("PO#", 80, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna("Unit Price", 80, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha);
            reporteColumnas.AddColumna("Amount", 80, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha);

            // Imprimir plantilla
            PrintPlantilla(factura);

            // Encabezados
            PrintDatosCliente(factura.Cliente, "Bill To", true);
            PrintDatosDireccion("Ship To", factura.DireccionEnvio.NotSet ? factura.Cliente.Direccion : factura.DireccionEnvio, false, false);

            // Imprimir detalle
            foreach (FacturaDetalle detalle in factura.FacturaDetalle)
            {
                reporteColumnas.AddRenglon();
                if (!detalle.EsNota)
                {
                    reporteColumnas.AddRenglonColumna(detalle.Producto.Codigo);
                    reporteColumnas.AddRenglonColumna(string.Format("{0:#,##0.##} {1}", detalle.Cantidad, detalle.UnidadMedida));
                }
                else
                {
                    reporteColumnas.AddRenglonColumna();
                    reporteColumnas.AddRenglonColumna();
                }
                reporteColumnas.AddRenglonColumna(detalle.Concepto);
                if (!detalle.EsNota)
                {
                    if (tieneOrdenCompraDtl)
                        reporteColumnas.AddRenglonColumna(detalle.OrdenCompra);
                    reporteColumnas.AddRenglonColumna(detalle.PrecioUnitario.ToString("#,##0.00"));
                    reporteColumnas.AddRenglonColumna(detalle.Importe.ToString("#,##0.00"));
                }
            }
            font = new XFont(fontNameDefault, 10);
            PrintColumnasDetalle(reporteColumnas, font, brushDefault, topDetail, obj: factura, printLogoAll: true, validarContinuarNuevaPagina: true, posYLimite: topSummary - 10);

            // Linea totales
            gfx.DrawLine(penAutoPackDefault, marginLeft, topSummary, marginRight - 220, topSummary);

            // Etiquetas nota y totales

            tf.Alignment = XParagraphAlignment.Left;

            // Nota
            rect = new XRect(marginLeft, topSummary + 30, marginRight - marginLeft - 220, 85);
            gfx.DrawRectangle(penAutoPackDefaultThin, rect);
            rect = new XRect(marginLeft, topSummary + 30, marginRight - marginLeft - 220, 20);
            gfx.DrawRectangle(brushAutoPackDefault, rect);

            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            tf.DrawString("NOTE:", font, brushWhite, new XRect(marginLeft + 2, topSummary + 35, marginRight - marginLeft - 224, 20));
            font = new XFont(fontNameDefault, 8, XFontStyle.Regular);
            tf.DrawString(factura.Nota ?? "", font, brushDefault, new XRect(marginLeft + 2, topSummary + 52, marginRight - marginLeft - 224, 61));
            posYTotales = topSummary;

            // Totales
            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            fontSmall = new XFont(fontNameDefault, 8, XFontStyle.Bold);
            altoTexto = gfx.MeasureString("Test", font).Height;

            double taxRow = factura.FacturaDetalle.Any() ? (altoTexto + 7) : 0;
            rect = new XRect(marginRight - 210, topSummary + 5, 210,
                (altoTexto + 7) * 2 + (factura.Descuento > 0 ? altoTexto + 7 : 0) + taxRow);
            gfx.DrawRectangle(brushGrisClaro, rect);
            rect = new XRect(marginRight - 210,topSummary + 5 + altoTexto + 7 + (factura.Descuento > 0 ? altoTexto + 7 : 0) + taxRow,
                210, altoTexto + 7);
            gfx.DrawRectangle(brushAutoPackDefault, rect);

            posYTotales = topSummary + 8;

            if (factura.TipoCambio != 1)
                tf.DrawString(string.Format("Exchange rate: {0:0.00##}", factura.TipoCambio), fontSmall, brushDefault, new XRect(marginRight - 200, topSummary - 3, 200, 0));
            tf.DrawString("Subtotal:", font, brushDefault, new XRect(marginRight - 200, posYTotales, 200, altoTexto));
            gfx.DrawLine(penWhite, marginRight - 210, posYTotales + altoTexto + 3, marginRight, posYTotales + altoTexto + 3);
            posYTotales += altoTexto + 7;
            if (factura.Descuento > 0)
            {
                tf.DrawString("Discount:", font, brushDefault, new XRect(marginRight - 200, posYTotales, 200, altoTexto));
                gfx.DrawLine(penWhite, marginRight - 210, posYTotales + altoTexto + 3, marginRight, posYTotales + altoTexto + 3);
                posYTotales += altoTexto + 7;
            }
            foreach (var iva in factura.FacturaDetalle.Select(fm => fm.IVAPorc * 100).Distinct().OrderBy(fm => fm))
            {
                tf.DrawString(string.Format("TAX {0:0.##}%:", iva), font, brushDefault, new XRect(marginRight - 200, posYTotales, 200, altoTexto));
                gfx.DrawLine(penWhite, marginRight - 210, posYTotales + altoTexto + 3, marginRight, posYTotales + altoTexto + 3);
                posYTotales += altoTexto + 7;
            }

            tf.DrawString("Total:", font, brushWhite, new XRect(marginRight - 200, posYTotales, 200, altoTexto));

            posYTotales = topSummary + 8;

            tf.Alignment = XParagraphAlignment.Right;
            tf.DrawString(string.Format("{0:#,##0.00} {1}", factura.Subtotal, factura.Moneda.Clave), font, brushDefault, new XRect(marginRight - 200, posYTotales, 190, altoTexto));
            posYTotales += altoTexto + 7;
            if (factura.Descuento > 0)
            {
                tf.DrawString(string.Format("{0:#,##0.00} {1}", factura.Descuento, factura.Moneda.Clave), font, brushDefault, new XRect(marginRight - 200, posYTotales, 190, altoTexto));
                posYTotales += altoTexto + 7;
            }
            foreach (var iva in factura.FacturaDetalle.Select(fm => fm.IVAPorc).Distinct().OrderBy(fm => fm))
            {
                tf.DrawString(string.Format("{0:#,##0.00} {1}", factura.FacturaDetalle.FindAll(fm => fm.IVAPorc == iva).Sum(fm => fm.IVA), factura.Moneda.Clave), font, brushDefault, new XRect(marginRight - 200, posYTotales, 190, altoTexto));
                posYTotales += altoTexto + 7;
            }
            tf.DrawString(string.Format("{0:#,##0.00} {1}", factura.Total, factura.Moneda.Clave), font, brushWhite, new XRect(marginRight - 200, posYTotales, 190, altoTexto));

            // Términos y condiciones
            posYTotales += altoTexto + 20;
            posYTotales = PrintTerminosCondiciones(factura.TerminosCondiciones, posYTotales);

            PrintPlantillaFin(factura);
            PrintPaginas();
        }
        private void InvoicePlantilla(Factura factura, bool primeraPagina, bool proforma)
        {
            string serie;
            double centralX, rectWidth;
            double altoTexto;
            XFont font;
            XRect rect;

            serie = ControlFolio.GetSerieSingleSerie(factura.EmpresaID, ControlFolio.TipoFolio.Factura);
            GeneralPlantilla(primeraPagina, proforma ? "PROFORMA INVOICE" : "INVOICE", factura.SerieNumero);

            centralX = marginLeft + (marginRight - marginLeft) / 2;
            rectWidth = centralX - marginLeft - 5;

            // Etiquetas
            tf.Alignment = XParagraphAlignment.Left;
            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            altoTexto = gfx.MeasureString("Test", font).Height;

            rect = new XRect(centralX + 10, topHeader + 25, rectWidth - 10, altoTexto);
            tf.DrawString("Date:", font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader + 49, rectWidth - 10, altoTexto);
            tf.DrawString("Customer PO:", font, brushDefault, rect);

            // Valores
            font = new XFont(fontNameDefault, 10, XFontStyle.Regular);

            rect = new XRect(centralX + 10, topHeader + 37, rectWidth - 10, altoTexto);
            tf.DrawString(factura.Fecha.ToString("MM/dd/yyyy") , font, brushDefault, rect);
            rect = new XRect(centralX + 10, topHeader + 61, rectWidth - 10, altoTexto);
            tf.DrawString(factura.OrdenCompraFolio ?? "", font, brushDefault, rect);
        }

        //---- DOCUMENTOS CFDI ----//
        private double PrintEmisor(ComprobanteCFDI comprobante, out double leftEncabezado, double leftInfo = 0, bool printLinea = true)
        {
            Empresa empresa;
            double widthEncabezado, textH, pos;
            string nombreComercial, nombreFiscal, temp;
            XFont font;
            XRect rect;

            empresa = new Empresa(comprobante.EmpresaID);

            pos = topHeader;
            leftEncabezado = marginLeft + (logoWidth == 0 ? 0 : (printLogo ? logoWidth + 20 : 0));

            // Diseño
            if (printLinea)
                gfx.DrawLine(penAutoPackDefault, marginLeft, topHeader2, marginRight, topHeader2);

            widthEncabezado = marginRight - leftInfo - leftEncabezado;

            // Datos del emisor
            tf.Alignment = XParagraphAlignment.Left;
            font = new XFont(fontNameDefault, 14);
            textH = gfx.MeasureString("Test", font).Height;

            // RFC
            rect = new XRect(leftEncabezado, topHeader, widthEncabezado, textH);
            tf.DrawString(empresa.RFC ?? "", font, brushDefault, rect);

            // Nombre
            nombreComercial = string.IsNullOrEmpty(empresa.NombreFiscal) ? empresa.Nombre : empresa.NombreFiscal;
            nombreFiscal = !string.IsNullOrEmpty(comprobante.EmisorNombre) ? comprobante.EmisorNombre : empresa.NombreFiscal;
            if (nombreFiscal != null && nombreComercial.ToLower() == nombreFiscal.ToLower())
                nombreFiscal = null;
            rect = new XRect(leftEncabezado, topHeader + textH, widthEncabezado, textH);
            tf.DrawString(nombreComercial, font, brushDefault, rect);
            pos = topHeader + textH + GetTextRows(nombreComercial, font, rect) * textH;
            font = new XFont(fontNameDefault, 10);
            textH = gfx.MeasureString("Test", font).Height;

            // Nombre fiscal cuando se usa el nombre comercial
            if (!string.IsNullOrEmpty(nombreFiscal))
            {
                rect = new XRect(leftEncabezado, pos, widthEncabezado, textH);
                tf.DrawString(nombreFiscal, font, brushDefault, rect);
                pos += GetTextRows(nombreFiscal, font, 480 - leftEncabezado) * textH;
            }

            // Dirección
            if (!string.IsNullOrEmpty(empresa.Direccion.Direcciones))
            {
                rect = new XRect(leftEncabezado, pos, widthEncabezado, GetTextRows(empresa.Direccion.Direcciones, font, widthEncabezado) * (textH + 1));
                tf.DrawString(empresa.Direccion.Direcciones, font, brushDefault, rect);
                pos += GetTextRows(empresa.Direccion.Direcciones, font, widthEncabezado) * textH;
            }
            if (!string.IsNullOrEmpty(empresa.Direccion.Direcciones2))
            {
                rect = new XRect(leftEncabezado, pos, widthEncabezado, GetTextRows(empresa.Direccion.Direcciones2, font, widthEncabezado) * (textH + 1));
                tf.DrawString(empresa.Direccion.Direcciones2, font, brushDefault, rect);
                pos += GetTextRows(empresa.Direccion.Direcciones2, font, widthEncabezado) * textH;
            }

            // CP
            if (!string.IsNullOrEmpty(empresa.Direccion.CP))
            {
                rect = new XRect(leftEncabezado, pos, widthEncabezado, textH);
                tf.DrawString(string.Format("CP: {0}", empresa.Direccion.CP), font, brushDefault, rect);
                pos += textH;
            }

            // Ciudad, estado, pais
            temp = empresa.Direccion.Pais;
            temp = empresa.Direccion.Estado + (string.IsNullOrWhiteSpace(empresa.Direccion.Estado) || string.IsNullOrWhiteSpace(temp) ? "" : ", ") + temp;
            temp = empresa.Direccion.Ciudad + (string.IsNullOrWhiteSpace(empresa.Direccion.Ciudad) || string.IsNullOrWhiteSpace(temp) ? "" : ", ") + temp;
            if (!string.IsNullOrEmpty(temp))
            {
                rect = new XRect(leftEncabezado, pos, widthEncabezado, textH);
                tf.DrawString(temp, font, brushDefault, rect);
                pos += textH;
            }
            font = new XFont(fontNameDefault, 8);
            textH = gfx.MeasureString("Test", font).Height;

            // Telefono
            if (!string.IsNullOrEmpty(empresa.Direccion.Telefono))
            {
                rect = new XRect(leftEncabezado, pos, widthEncabezado, textH);
                tf.DrawString(string.Format("Tel.: {0}", empresa.Direccion.Telefono), font, brushDefault, rect);
                pos += textH;
            }
            // --------------------------------------------------- //

            return pos;
        }
        private void PrintReceptor(ComprobanteCFDI comprobante)
        {
            int pos;
            string label;
            XFont font, font2;
            Cliente receptor;

            gfx.DrawLine(penAutoPackDefaultThin, marginLeft, topDetailHeader, marginRight, topDetailHeader);

            receptor = comprobante.Cliente;
            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            font2 = new XFont(fontNameDefault, 8, XFontStyle.Bold);

            pos = 15;
            font = new XFont(fontNameDefault, 10);
            font2 = new XFont(fontNameDefault, 8);
            gfx.DrawString(receptor.RFC ?? "", font, brushDefault, 20, topHeader2 + pos);
            pos += 10;
            gfx.DrawString((string.IsNullOrEmpty(receptor.NombreFiscal) ? receptor.Nombre : receptor.NombreFiscal) ?? "", font, brushDefault, 20, topHeader2 + pos);
            pos += 10;
            label = receptor.Direccion.Direcciones;
            if (!string.IsNullOrWhiteSpace(receptor.Direccion.Direcciones) && !string.IsNullOrWhiteSpace(receptor.Direccion.Direcciones2))
                label += ", " + receptor.Direccion.Direcciones2;
            else if (!string.IsNullOrWhiteSpace(receptor.Direccion.Direcciones2))
                label = receptor.Direccion.Direcciones2;
            label = label?.Trim();
            if (!string.IsNullOrWhiteSpace(label))
            {
                gfx.DrawString(label, font2, brushDefault, 20, topHeader2 + pos);
                pos += 10;
            }
            label = (!String.IsNullOrEmpty(receptor.Direccion.CP) ? ("C.P. " + receptor.Direccion.CP + " ") : "") +
                receptor.Direccion.Ciudad + (!String.IsNullOrEmpty(receptor.Direccion.Ciudad) ? ", " : "") +
                receptor.Direccion.Estado + (!String.IsNullOrEmpty(receptor.Direccion.Estado) ? ", " : "") +
                receptor.Direccion.Pais;
            if (!string.IsNullOrWhiteSpace(label))
            {
                gfx.DrawString(label, font2, brushDefault, 20, topHeader2 + pos);
                pos += 10;
            }
            if (!string.IsNullOrEmpty(receptor.Direccion.Telefono))
            { 
                gfx.DrawString("Tel. " + receptor.Direccion.Telefono, font2, brushDefault, 20, topHeader2 + pos);
                pos += 10;
            }
            gfx.DrawString(string.Format("Régimen fiscal: ({0}) {1}", receptor.ConfigCFDI().RegimenFiscal,
                CatRegimenFiscal.GetCatalogo().GetDescripcionByClave(receptor.ConfigCFDI().RegimenFiscal)), font2, brushDefault, 20, topHeader2 + pos);
        }
        private double PrintEncabezadoComprobante(ComprobanteCFDI comprobante, out double leftEncabezado, bool primeraPagina)
        {
            double leftInfo, posXLeftInfo, textH, pos;
            XFont font;
            XRect rect;

            leftInfo = 110;
            posXLeftInfo = marginRight - leftInfo;

            pos = PrintEmisor(comprobante, out leftEncabezado, leftInfo);
            PrintReceptor(comprobante);

            pos = topHeader + 25;
            textH = 10;

            // ------------ Información del documento ------------ //
            // Etiquetas
            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            if (gfx.MeasureString(comprobante.TipoComprobanteNombre.ToUpper(), font).Width <= leftInfo)
                rect = new XRect(posXLeftInfo, pos, leftInfo, textH);
            else
            {
                rect = new XRect(marginRight - gfx.MeasureString(comprobante.TipoComprobanteNombre.ToUpper(), font).Width,
                    pos,
                    gfx.MeasureString(comprobante.TipoComprobanteNombre.ToUpper(), font).Width, textH);
                tf.Alignment = XParagraphAlignment.Right;
            }
            tf.DrawString(comprobante.TipoComprobanteNombre.ToUpper(), font, brushDefault, rect);
            tf.Alignment = XParagraphAlignment.Left;
            pos += textH * 2;
            rect = new XRect(posXLeftInfo, pos, leftInfo, textH);
            tf.DrawString("Certificado Emisor:", font, brushDefault, rect);
            pos += textH * 3;
            rect = new XRect(posXLeftInfo, pos, leftInfo, textH);
            tf.DrawString("Fecha:", font, brushDefault, rect);
            pos += textH * 2;
            font = new XFont(fontNameDefault, 8, XFontStyle.Bold);
            rect = new XRect(posXLeftInfo, pos, leftInfo, textH);
            tf.DrawString("Lugar Expedición:", font, brushDefault, rect);
            pos += textH;
            rect = new XRect(marginLeft, pos, marginRight - marginLeft, textH);
            tf.DrawString("Régimen fiscal:", font, brushDefault, rect);
            tf.Alignment = XParagraphAlignment.Right;
            tf.DrawString("Uso CFDI:", font, brushDefault, rect);

            // Datos
            pos = topHeader + 25 + textH;
            tf.Alignment = XParagraphAlignment.Left;
            font = new XFont(fontNameDefault, 10);
            // Folio
            rect = new XRect(posXLeftInfo, pos, leftInfo, textH);
            tf.DrawString(string.Format("Folio: {0}", comprobante.SerieNumero), font, brushDefault, rect);
            pos += textH * 2;
            // Serie certificado
            rect = new XRect(posXLeftInfo, pos, leftInfo, textH);
            tf.DrawString(comprobante.CertificadoSerie ?? "", font, brushDefault, rect);
            pos += textH * 3;
            // Fecha
            rect = new XRect(posXLeftInfo, pos, leftInfo, textH);
            tf.DrawString(AppUtilities.GetFechaEspanol(comprobante.Fecha.ToString("dd/MMM/yyyy HH:mm:ss")), font, brushDefault, rect);
            pos += textH;
            // Lugar expedición
            tf.Alignment = XParagraphAlignment.Right;
            font = new XFont(fontNameDefault, 8);
            rect = new XRect(posXLeftInfo, pos, leftInfo, textH);
            tf.DrawString(comprobante.LugarExpedicion?.ToUpper(), font, brushDefault, rect);
            pos += textH * 2;
            // Uso CFDI
            font = new XFont(fontNameDefault, 6);
            rect = new XRect(marginLeft, pos, marginRight - marginLeft, textH);
            tf.DrawString("(" + comprobante.UsoCFDI + ") " + CatUsoCFDI.GetCatalogo().GetDescripcionByClave(comprobante.UsoCFDI), font, brushDefault, rect);
            // Régimen Fiscal
            tf.Alignment = XParagraphAlignment.Left;
            tf.DrawString("(" + comprobante.EmisorRegimenFiscal + ") " + CatRegimenFiscal.GetCatalogo().GetDescripcionByClave(comprobante.EmisorRegimenFiscal), font, brushDefault, rect);

            // Comprobantes relacionados
            if (primeraPagina && comprobante.ComprobantesRelacionados.Count > 0)
            {
                pos = topHeader2 + 5;
                textH = 7;
                tf.Alignment = XParagraphAlignment.Right;
                font = new XFont(fontNameDefault, 6, XFontStyle.Bold);
                rect = new XRect(marginLeft, pos, marginRight - marginLeft, textH);
                tf.DrawString("Comprobantes Relacionados:", font, brushDefault, rect);
                pos += textH;

                font = new XFont(fontNameDefault, 6);
                rect = new XRect(marginRight - 150, pos, 150, textH);
                tf.DrawString(string.Format("Tipo de relación: {0}", CatTipoRelacion.GetCatalogo().GetDescripcionByClave(comprobante.TipoRelacion)), font, brushDefault, rect);
                pos += textH;

                string uuidsRelacionados = "";
                foreach (ComprobanteRelacionado compRelacionado in comprobante.ComprobantesRelacionados)
                    uuidsRelacionados += (uuidsRelacionados.Length == 0 ? "" : ", ") + compRelacionado.UUID;
                rect = new XRect(marginRight - 150, pos, 150, 50);
                tf.DrawString(string.Format("UUIDs: {0}", uuidsRelacionados), font, brushDefault, rect);
            }
            // --------------------------------------------------- //

            return pos;
        }
        private void PrintSellos(ComprobanteCFDI comprobante)
        {
            XFont font;
            XRect rect;

            if (posYDetalle > topSummary)
                NuevaPagina(true, comprobante);

            gfx.DrawLine(penAutoPackDefaultThin, marginLeft, topSummary, marginRight, topSummary);

            gfx.DrawRoundedRectangle(penBlack, XBrushes.LightGray, marginLeft + 115, topSummary + 25, 310, 50, 10, 10);
            gfx.DrawRoundedRectangle(penBlack, XBrushes.LightGray, marginLeft + 430, topSummary + 25, marginRight - 450, 50, 10, 10);
            gfx.DrawRoundedRectangle(penBlack, XBrushes.LightGray, marginLeft + 430, topSummary + 90, marginRight - 450, 50, 10, 10);

            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            tf.Alignment = XParagraphAlignment.Center;
            rect = new XRect(marginLeft, topSummary + 140, marginRight - marginLeft, 10);
            tf.DrawString("Este documento es una representación impresa de un CFDI", font, brushDefault, rect);

            font = new XFont(fontNameDefault, 8, XFontStyle.Bold);
            gfx.DrawString("Cadena original del complemento de certificación digital del SAT:", font, brushDefault, marginLeft + 115, topSummary + 20);
            gfx.DrawString("Sello digital emisor:", font, brushDefault, 450, topSummary + 20);
            gfx.DrawString("Sello digital SAT:", font, brushDefault, 450, topSummary + 85);
            gfx.DrawString("Certificado SAT:", font, brushDefault, marginLeft + 115, topSummary + 95);
            gfx.DrawString("Folio Fiscal (UUID):", font, brushDefault, marginLeft + 115, topSummary + 105);
            gfx.DrawString("Fecha Certificación:", font, brushDefault, marginLeft + 115, topSummary + 115);
            gfx.DrawString("RFC Proveedor de Certificación:", font, brushDefault, marginLeft + 115, topSummary + 125);

            // Imprimir datos del sello
            if (!preview && comprobante.Timbrado)
            {
                tf.Alignment = XParagraphAlignment.Left;
                font = new XFont(fontNameDefault, 5);
                rect = new XRect(marginLeft + 117, topSummary + 27, 306, 50);
                tf.DrawString(ASFacturas.FixSelloDigital(comprobante.CadenaOriginalTimbre, 100), font, brushDefault, rect);
                rect = new XRect(marginLeft + 432, topSummary + 27, marginRight - 454, 50);
                tf.DrawString(ASFacturas.FixSelloDigital(comprobante.Sello, 45), font, brushDefault, rect);
                rect = new XRect(marginLeft + 432, topSummary + 92, marginRight - 454, 50);
                tf.DrawString(ASFacturas.FixSelloDigital(comprobante.SelloSAT, 45), font, brushDefault, rect);
                font = new XFont(fontNameDefault, 8);
                gfx.DrawString(comprobante.CertificadoSerieSAT, font, brushDefault, 220, topSummary + 95);
                gfx.DrawString(comprobante.UUID, font, brushDefault, 220, topSummary + 105);
                gfx.DrawString(AppUtilities.GetFechaEspanol(comprobante.FechaTimbrado?.ToString("dd/MMM/yyyy HH:mm:ss").ToUpper()), font, brushDefault, 220, topSummary + 115);
                gfx.DrawString(comprobante.RFCProvCertif, font, brushDefault, 220, topSummary + 135);

                // Código de barras bidimensional
                Image codigoBarras = ASFacturas.GenerarImgCodigoQR(comprobante.UUID, comprobante.EmisorRFC, comprobante.ReceptorRFC, comprobante.Total, comprobante.Sello, comprobante.VersionComprobante);
                XImage xImage;
                xImage = ConvertImageToXImage(codigoBarras);
                gfx.DrawImage(xImage, new XRect((int)marginLeft, (int)topSummary + 25, 110, 110));
            }
        }
        private double ComprobantePlantilla(ComprobanteCFDI comprobante, bool primeraPagina, out double topDetailHeaderOverride)
        {
            double leftEncabezado;

            PrintEncabezadoComprobante(comprobante, out leftEncabezado, primeraPagina);

            topDetailHeaderOverride = 0;
            if (!primeraPagina)
            {
                topDetailHeaderOverride = topHeader2;
                return topHeader2 + (!printColumnasEncabezado ? 0 : detailHeaderHeight);
            }
            else if (printColumnasEncabezado)
                return topDetail;
            else
                return topDetailHeader;
        }
        //---- Documento Factura CFDI ----//
        public void FacturaCFDI(Factura factura, bool preview = false)
        {
            int descuentoOffset;
            double posY, posYTotales, altoTexto;
            bool columnaDescuento;
            XFont font, fontDetalle, fontSmall, fontBold, fontSmallBold, fontItalic;
            XRect rect;
            EmpresaDatosFiscales empresaDatosFiscales;

            reporteColumnas = new Reporte();

            this.preview = preview;
            Configuracion(TipoDocumento.Factura);
            logo = factura.Empresa.LogoPath;

            font = new XFont(fontNameDefault, 8);
            fontDetalle = new XFont(fontNameDefault, 7);
            fontSmall = new XFont(fontNameDefault, 6);
            fontBold = new XFont(fontNameDefault, 8, XFontStyle.Bold);
            fontSmallBold = new XFont(fontNameDefault, 6, XFontStyle.Bold);
            fontItalic = new XFont(fontNameDefault, 8, XFontStyle.Italic);

            // Definir columnas del reporte
            columnaDescuento = factura.Descuento > 0;
            descuentoOffset = columnaDescuento ? 120 : 0;
            reporteColumnas.AddColumna("Cantidad", 50, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporteColumnas.AddColumna("ClaveProdServ", 70, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna("Concepto", (int)(marginRight - marginRightDetail - marginLeft - marginLeftDetail - 240 - descuentoOffset), Reporte.AlineacionCelda.Izquierda);
            reporteColumnas.AddColumna("Precio Unitario", 60, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            if (columnaDescuento)
            {
                reporteColumnas.AddColumna("Importe", 60, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
                reporteColumnas.AddColumna("Descuento", 60, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            }
            reporteColumnas.AddColumna("Total", 60, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);

            // Imprimir plantilla
            PrintPlantilla(factura);

            // Imprimir detalle
            foreach (FacturaDetalle detalle in factura.FacturaDetalle)
            {
                reporteColumnas.AddRenglon();
                if (detalle.EsNota)
                {
                    reporteColumnas.AddRenglonColumna("");
                    reporteColumnas.AddRenglonColumna("");
                    reporteColumnas.AddRenglonColumna(detalle.Concepto, new Reporte.CeldaPropiedades { font = fontItalic });
                }
                else
                {
                    reporteColumnas.AddRenglonColumna(detalle.Cantidad.ToString("0.####"));
                    reporteColumnas.AddRenglonColumna(detalle.ClaveProdServ);
                    if (string.IsNullOrEmpty(detalle.Codigo)) reporteColumnas.AddRenglonColumna(detalle.Concepto);
                    else reporteColumnas.AddRenglonColumna(detalle.Codigo);
                    reporteColumnas.AddRenglonColumna(detalle.PrecioUnitario.ToString("#,##0.00"));
                    if (columnaDescuento)
                    {
                        reporteColumnas.AddRenglonColumna(detalle.Importe.ToString("#,##0.00"));
                        reporteColumnas.AddRenglonColumna(detalle.Descuento.ToString("#,##0.00"));
                    }
                    reporteColumnas.AddRenglonColumna(detalle.Total.ToString("#,##0.00"));

                    reporteColumnas.AddRenglonSubRenglon();
                    reporteColumnas.AddRenglonColumna(string.Format("({0}) {1}", detalle.ClaveUnidad, CatClaveUnidad.GetCatalogo().GetDescripcionByClave(detalle.ClaveUnidad)),
                        new Reporte.CeldaPropiedades { font = fontSmall });
                    reporteColumnas.AddRenglonColumna("");
                    if (!string.IsNullOrEmpty(detalle.Codigo)) reporteColumnas.AddRenglonColumna(detalle.Concepto);
                    else reporteColumnas.AddRenglonColumna("");

                    // Orden de Compra
                    if (detalle.TieneOrdenCompra)
                    {
                        reporteColumnas.AddRenglonSubRenglon();
                        reporteColumnas.AddRenglonColumna("Orden de Compra:", new Reporte.CeldaPropiedades { font = fontSmallBold });
                        reporteColumnas.AddRenglonColumna(detalle.OrdenCompra, new Reporte.CeldaPropiedades { font = fontSmall });
                    }
                }
            }
            
            posY = PrintColumnasDetalle(reporteColumnas, fontDetalle, brushDefault, topDetail, obj: factura, paintRow: true, printLogoAll: true, validarContinuarNuevaPagina: true, posYLimite: topSummary - 10);

            // Imprimir totales
            empresaDatosFiscales = factura.Empresa.DatosFiscales();
            posY += 5;
            gfx.DrawLine(penAutoPackDefaultThin, marginLeft, posY, marginRight, posY);

            altoTexto = gfx.MeasureString("Test", fontBold).Height;
            posY = IncrementarPosYValidarPaginaNueva(posY, 5, altoTexto * 8, topSummary, obj: factura, printLogoAll: true);
            posYTotales = 0;

            tf.Alignment = XParagraphAlignment.Left;
            rect = new XRect(marginLeft + 440, posY + posYTotales, 80, altoTexto);
            tf.DrawString("Subtotal:", fontBold, brushDefault, rect);
            posYTotales += altoTexto;
            if (columnaDescuento)
            {
                rect = new XRect(marginLeft + 440, posY + altoTexto, 80, altoTexto);
                tf.DrawString("Descuento:", fontBold, brushDefault, rect);
                posYTotales += altoTexto;
            }
            if (factura.IEPS > 0)
            {
                rect = new XRect(marginLeft + 440, posY + posYTotales, 80, altoTexto);
                tf.DrawString("IEPS:", fontBold, brushDefault, rect);
                posYTotales += altoTexto;
            }
            foreach (var iva in factura.FacturaDetalle.FindAll(fm => fm.IVAPorc > 0).Select(fm => fm.IVAPorc * 100).Distinct().OrderBy(fm => fm))
            {
                rect = new XRect(marginLeft + 440, posY + posYTotales, 80, altoTexto);
                tf.DrawString(string.Format("IVA ({0:0.##}%):", iva), fontBold, brushDefault, rect);
                posYTotales += altoTexto;
            }
            if (empresaDatosFiscales.RetISR)
            {
                rect = new XRect(marginLeft + 440, posY + posYTotales, 80, altoTexto);
                tf.DrawString("Ret. ISR:", fontBold, brushDefault, rect);
                posYTotales += altoTexto;
            }
            if (empresaDatosFiscales.RetIVA || factura.RetIVA > 0)
            {
                rect = new XRect(marginLeft + 440, posY + posYTotales, 80, altoTexto);
                tf.DrawString("Ret. IVA:", fontBold, brushDefault, rect);
                posYTotales += altoTexto;
            }
            rect = new XRect(marginLeft + 440, posY + posYTotales, 80, altoTexto);
            tf.DrawString("Total:", fontBold, brushDefault, rect);

            posYTotales = 0;
            tf.Alignment = XParagraphAlignment.Right;
            rect = new XRect(marginLeft + 520, posY, marginRight - (marginLeft + 520), altoTexto);
            tf.DrawString(factura.Subtotal.ToString("#,##0.00"), font, brushDefault, rect);
            posYTotales += altoTexto;
            if (columnaDescuento)
            {
                rect = new XRect(marginLeft + 520, posY + altoTexto, marginRight - (marginLeft + 520), altoTexto);
                tf.DrawString(factura.Descuento.ToString("#,##0.00"), font, brushDefault, rect);
                posYTotales += altoTexto;
            }
            if (factura.IEPS > 0)
            {
                rect = new XRect(marginLeft + 520, posY + posYTotales, marginRight - (marginLeft + 520), altoTexto);
                tf.DrawString(factura.IEPS.ToString("#,##0.00"), font, brushDefault, rect);
                posYTotales += altoTexto;
            }
            foreach (var iva in factura.FacturaDetalle.FindAll(fm => fm.IVAPorc > 0).Select(fm => fm.IVAPorc).Distinct().OrderBy(fm => fm))
            {
                rect = new XRect(marginLeft + 520, posY + posYTotales, marginRight - (marginLeft + 520), altoTexto);
                tf.DrawString(factura.FacturaDetalle.FindAll(fm => fm.IVAPorc == iva).Sum(fm => fm.IVA).ToString("#,##0.00"), font, brushDefault, rect);
                posYTotales += altoTexto;
            }
            if (empresaDatosFiscales.RetISR)
            {
                rect = new XRect(marginLeft + 520, posY + posYTotales, marginRight - (marginLeft + 520), altoTexto);
                tf.DrawString(factura.RetISR.ToString("#,##0.00"), font, brushDefault, rect);
                posYTotales += altoTexto;
            }
            if (empresaDatosFiscales.RetIVA || factura.RetIVA > 0)
            {
                rect = new XRect(marginLeft + 520, posY + posYTotales, marginRight - (marginLeft + 520), altoTexto);
                tf.DrawString(factura.RetIVA.ToString("#,##0.00"), font, brushDefault, rect);
                posYTotales += altoTexto;
            }
            rect = new XRect(marginLeft + 520, posY + posYTotales, marginRight - (marginLeft + 520), altoTexto);
            tf.DrawString(factura.Total.ToString("#,##0.00"), font, brushDefault, rect);

            // Datos factura
            tf.Alignment = XParagraphAlignment.Left;

            rect = new XRect(marginLeft, posY, 80, 8);
            tf.DrawString("Orden de compra:", fontSmallBold, brushDefault, rect);
            rect = new XRect(marginLeft, posY + 8, 80, 8);
            tf.DrawString("Forma de pago:", fontSmallBold, brushDefault, rect);
            rect = new XRect(marginLeft, posY + 16, 80, 8);
            tf.DrawString("Método de pago:", fontSmallBold, brushDefault, rect);
            rect = new XRect(marginLeft, posY + 24, 80, 8);
            if (!factura.InformacionGlobal)
                tf.DrawString("Condiciones de pago:", fontSmallBold, brushDefault, rect);
            if (Convert.ToDouble(factura.VersionComprobante) >= 4)
            {
                rect = new XRect(marginLeft, posY + 32, 80, 8);
                tf.DrawString("Exportación:", fontSmallBold, brushDefault, rect);
                if (factura.InformacionGlobal)
                {
                    rect = new XRect(marginLeft + 250, posY, 80, 8);
                    tf.DrawString("FACTURA GLOBAL", fontSmallBold, brushDefault, rect);
                    rect = new XRect(marginLeft + 250, posY + 8, 80, 8);
                    tf.DrawString("Periodicidad:", fontSmallBold, brushDefault, rect);
                    rect = new XRect(marginLeft + 250, posY + 16, 80, 8);
                    tf.DrawString("Meses:", fontSmallBold, brushDefault, rect);
                    rect = new XRect(marginLeft + 250, posY + 24, 80, 8);
                    tf.DrawString("Año:", fontSmallBold, brushDefault, rect);
                }
            }
            rect = new XRect(marginLeft, posY + 40, 80, 8);
            tf.DrawString("Importe con letra:", fontSmallBold, brushDefault, rect);
            rect = new XRect(marginLeft, posY + 56, 80, 8);
            tf.DrawString("NOTA:", fontSmallBold, brushDefault, rect);

            rect = new XRect(marginLeft + 80, posY, 80, 8);
            tf.DrawString(factura.OrdenCompraFolio ?? "", fontSmall, brushDefault, rect);
            rect = new XRect(marginLeft + 80, posY + 8, 400, 8);
            tf.DrawString(string.Format("({0}) {1}", factura.FormaPago, CatFormaPago.GetCatalogo().GetDescripcionByClave(factura.FormaPago)), fontSmall, brushDefault, rect);
            rect = new XRect(marginLeft + 80, posY + 16, 400, 8);
            tf.DrawString(string.Format("({0}) {1}", factura.MetodoPago, CatMetodoPago.GetCatalogo().GetDescripcionByClave(factura.MetodoPago)), fontSmall, brushDefault, rect);
            rect = new XRect(marginLeft + 80, posY + 24, 400, 8);
            if (!factura.InformacionGlobal)
                tf.DrawString(factura.CondicionesPago ?? "", fontSmall, brushDefault, rect);
            if (Convert.ToDouble(factura.VersionComprobante) >= 4)
            {
                rect = new XRect(marginLeft + 80, posY + 32, 400, 8);
                tf.DrawString(string.Format("({0}) {1}", factura.Exportacion, CatExportacion.GetCatalogo().GetDescripcionByClave(factura.Exportacion)), fontSmall, brushDefault, rect);
                if (factura.InformacionGlobal)
                {
                    rect = new XRect(marginLeft + 290, posY + 8, 80, 8);
                    tf.DrawString(CatPeriodicidad.GetCatalogo().GetDescripcionByClave(factura.GlobalPeriodicidad), fontSmall, brushDefault, rect);
                    rect = new XRect(marginLeft + 290, posY + 16, 80, 8);
                    tf.DrawString(CatMeses.GetCatalogo().GetDescripcionByClave(factura.GlobalMeses), fontSmall, brushDefault, rect);
                    rect = new XRect(marginLeft + 290, posY + 24, 80, 8);
                    tf.DrawString(factura.GlobalAño?.ToString(), fontSmall, brushDefault, rect);
                }
            }
            rect = new XRect(marginLeft, posY + 48, 420, 8);
            tf.DrawString(AppUtilities.GetCantidadLetra(factura.Total.ToString("#0.00"), factura.Moneda.Clave), fontSmall, brushDefault, rect);
            rect = new XRect(marginLeft, posY + 64, 420, 36);
            tf.DrawString(factura.Nota ?? "", fontSmall, brushDefault, rect);

            posYDetalle = posY;
            PrintPlantillaFin(factura);
            PrintPaginas();
        }
        public static void CrearFacturaPDF(ComprobanteCFDI factura, string filePath)
        {
            DocumentoPDF pdf;

            try
            {
                pdf = new DocumentoPDF();
                pdf.FacturaCFDI((Factura)factura, !factura.Cancelado && !factura.Timbrado);
                pdf.SavePDF(filePath);
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar crear PDF", e);
            }
        }
        public static MemoryStream DescargarFacturaPDF(ComprobanteCFDI factura)
        {
            DocumentoPDF pdf;

            try
            {
                pdf = new DocumentoPDF();
                pdf.FacturaCFDI((Factura)factura, !factura.Cancelado && !factura.Timbrado);
                return pdf.GetPDFStream();
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar crear PDF", e);
            }
        }
        //---- Documento NotaCredito CFDI ----//
        public void NotaCreditoCFDI(NotaCredito notaCredito, bool preview = false)
        {
            int descuentoOffset;
            double posY, posYTotales, altoTexto;
            bool columnaDescuento;
            XFont font, fontDetalle, fontSmall, fontBold, fontSmallBold, fontItalic;
            XRect rect;
            EmpresaDatosFiscales empresaDatosFiscales;

            reporteColumnas = new Reporte();

            this.preview = preview;
            Configuracion(TipoDocumento.NotaCredito);
            logo = notaCredito.Empresa.LogoPath;

            font = new XFont(fontNameDefault, 8);
            fontDetalle = new XFont(fontNameDefault, 7);
            fontSmall = new XFont(fontNameDefault, 6);
            fontBold = new XFont(fontNameDefault, 8, XFontStyle.Bold);
            fontSmallBold = new XFont(fontNameDefault, 6, XFontStyle.Bold);
            fontItalic = new XFont(fontNameDefault, 8, XFontStyle.Italic);

            // Definir columnas del reporte
            columnaDescuento = notaCredito.Descuento > 0;
            descuentoOffset = columnaDescuento ? 120 : 0;
            reporteColumnas.AddColumna("Cantidad", 50, Reporte.AlineacionCelda.Centro, esNumerico: true);
            reporteColumnas.AddColumna("ClaveProdServ", 70, Reporte.AlineacionCelda.Centro);
            reporteColumnas.AddColumna("Concepto", (int)(marginRight - marginRightDetail - marginLeft - marginLeftDetail - 240 - descuentoOffset), Reporte.AlineacionCelda.Izquierda);
            reporteColumnas.AddColumna("Precio Unitario", 60, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            if (columnaDescuento)
            {
                reporteColumnas.AddColumna("Importe", 60, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
                reporteColumnas.AddColumna("Descuento", 60, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);
            }
            reporteColumnas.AddColumna("Total", 60, Reporte.AlineacionCelda.Centro, Reporte.AlineacionCelda.Derecha, esNumerico: true);

            // Imprimir plantilla
            PrintPlantilla(notaCredito);

            // Imprimir detalle
            foreach (NotaCreditoDetalle detalle in notaCredito.NotaCreditoDetalle)
            {
                reporteColumnas.AddRenglon();
                if (detalle.EsNota)
                {
                    reporteColumnas.AddRenglonColumna("");
                    reporteColumnas.AddRenglonColumna("");
                    reporteColumnas.AddRenglonColumna(detalle.Concepto, new Reporte.CeldaPropiedades { font = fontItalic });
                }
                else
                {
                    reporteColumnas.AddRenglonColumna(detalle.Cantidad.ToString("0.####"));
                    reporteColumnas.AddRenglonColumna(detalle.ClaveProdServ);
                    if (String.IsNullOrEmpty(detalle.Codigo)) reporteColumnas.AddRenglonColumna(detalle.Concepto);
                    else reporteColumnas.AddRenglonColumna(detalle.Codigo);
                    reporteColumnas.AddRenglonColumna(detalle.PrecioUnitario.ToString("#,##0.00"));
                    if (columnaDescuento)
                    {
                        reporteColumnas.AddRenglonColumna(detalle.Importe.ToString("#,##0.00"));
                        reporteColumnas.AddRenglonColumna(detalle.Descuento.ToString("#,##0.00"));
                    }
                    reporteColumnas.AddRenglonColumna(detalle.Total.ToString("#,##0.00"));

                    reporteColumnas.AddRenglonSubRenglon();
                    reporteColumnas.AddRenglonColumna(string.Format("({0}) {1}", detalle.ClaveUnidad, CatClaveUnidad.GetCatalogo().GetDescripcionByClave(detalle.ClaveUnidad)),
                        new Reporte.CeldaPropiedades { font = fontSmall });
                    reporteColumnas.AddRenglonColumna("");
                    if (!String.IsNullOrEmpty(detalle.Codigo)) reporteColumnas.AddRenglonColumna(detalle.Concepto);
                    else reporteColumnas.AddRenglonColumna("");

                    // Orden de Compra
                    if (detalle.TieneOrdenCompra)
                    {
                        reporteColumnas.AddRenglonSubRenglon();
                        reporteColumnas.AddRenglonColumna("Orden de Compra:", new Reporte.CeldaPropiedades { font = fontSmallBold });
                        reporteColumnas.AddRenglonColumna(detalle.OrdenCompra, new Reporte.CeldaPropiedades { font = fontSmall });
                    }
                }
            }

            posY = PrintColumnasDetalle(reporteColumnas, fontDetalle, brushDefault, topDetail, obj: notaCredito, paintRow: true, printLogoAll: true, validarContinuarNuevaPagina: true, posYLimite: topSummary - 10);

            // Imprimir totales
            empresaDatosFiscales = notaCredito.Empresa.DatosFiscales();
            posY += 5;
            gfx.DrawLine(penAutoPackDefaultThin, marginLeft, posY, marginRight, posY);

            altoTexto = gfx.MeasureString("Test", fontBold).Height;
            posY = IncrementarPosYValidarPaginaNueva(posY, 5, altoTexto * 8, topSummary, obj: notaCredito, printLogoAll: true);
            posYTotales = 0;

            tf.Alignment = XParagraphAlignment.Left;
            rect = new XRect(marginLeft + 440, posY + posYTotales, 80, altoTexto);
            tf.DrawString("Subtotal:", fontBold, brushDefault, rect);
            posYTotales += altoTexto;
            if (columnaDescuento)
            {
                rect = new XRect(marginLeft + 440, posY + altoTexto, 80, altoTexto);
                tf.DrawString("Descuento:", fontBold, brushDefault, rect);
                posYTotales += altoTexto;
            }
            if (notaCredito.IEPS > 0)
            {
                rect = new XRect(marginLeft + 440, posY + posYTotales, 80, altoTexto);
                tf.DrawString("IEPS:", fontBold, brushDefault, rect);
                posYTotales += altoTexto;
            }
            foreach (var iva in notaCredito.NotaCreditoDetalle.FindAll(fm => fm.IVAPorc > 0).Select(fm => fm.IVAPorc * 100).Distinct().OrderBy(fm => fm))
            {
                rect = new XRect(marginLeft + 440, posY + posYTotales, 80, altoTexto);
                tf.DrawString(string.Format("IVA ({0:0.##}%):", iva), fontBold, brushDefault, rect);
                posYTotales += altoTexto;
            }
            if (empresaDatosFiscales.RetISR)
            {
                rect = new XRect(marginLeft + 440, posY + posYTotales, 80, altoTexto);
                tf.DrawString("Ret. ISR:", fontBold, brushDefault, rect);
                posYTotales += altoTexto;
            }
            if (empresaDatosFiscales.RetIVA || notaCredito.RetIVA > 0)
            {
                rect = new XRect(marginLeft + 440, posY + posYTotales, 80, altoTexto);
                tf.DrawString("Ret. IVA:", fontBold, brushDefault, rect);
                posYTotales += altoTexto;
            }
            rect = new XRect(marginLeft + 440, posY + posYTotales, 80, altoTexto);
            tf.DrawString("Total:", fontBold, brushDefault, rect);

            posYTotales = 0;
            tf.Alignment = XParagraphAlignment.Right;
            rect = new XRect(marginLeft + 520, posY, marginRight - (marginLeft + 520), altoTexto);
            tf.DrawString(notaCredito.Subtotal.ToString("#,##0.00"), font, brushDefault, rect);
            posYTotales += altoTexto;
            if (columnaDescuento)
            {
                rect = new XRect(marginLeft + 520, posY + altoTexto, marginRight - (marginLeft + 520), altoTexto);
                tf.DrawString(notaCredito.Descuento.ToString("#,##0.00"), font, brushDefault, rect);
                posYTotales += altoTexto;
            }
            if (notaCredito.IEPS > 0)
            {
                rect = new XRect(marginLeft + 520, posY + posYTotales, marginRight - (marginLeft + 520), altoTexto);
                tf.DrawString(notaCredito.IEPS.ToString("#,##0.00"), font, brushDefault, rect);
                posYTotales += altoTexto;
            }
            foreach (var iva in notaCredito.NotaCreditoDetalle.FindAll(fm => fm.IVAPorc > 0).Select(fm => fm.IVAPorc).Distinct().OrderBy(fm => fm))
            {
                rect = new XRect(marginLeft + 520, posY + posYTotales, marginRight - (marginLeft + 520), altoTexto);
                tf.DrawString(notaCredito.NotaCreditoDetalle.FindAll(fm => fm.IVAPorc == iva).Sum(fm => fm.IVA).ToString("#,##0.00"), font, brushDefault, rect);
                posYTotales += altoTexto;
            }
            if (empresaDatosFiscales.RetISR)
            {
                rect = new XRect(marginLeft + 520, posY + posYTotales, marginRight - (marginLeft + 520), altoTexto);
                tf.DrawString(notaCredito.RetISR.ToString("#,##0.00"), font, brushDefault, rect);
                posYTotales += altoTexto;
            }
            if (empresaDatosFiscales.RetIVA || notaCredito.RetIVA > 0)
            {
                rect = new XRect(marginLeft + 520, posY + posYTotales, marginRight - (marginLeft + 520), altoTexto);
                tf.DrawString(notaCredito.RetIVA.ToString("#,##0.00"), font, brushDefault, rect);
                posYTotales += altoTexto;
            }
            rect = new XRect(marginLeft + 520, posY + posYTotales, marginRight - (marginLeft + 520), altoTexto);
            tf.DrawString(notaCredito.Total.ToString("#,##0.00"), font, brushDefault, rect);

            // Datos nota de crédito
            tf.Alignment = XParagraphAlignment.Left;

            rect = new XRect(marginLeft, posY, 80, 8);
            tf.DrawString("Forma de pago:", fontSmallBold, brushDefault, rect);
            rect = new XRect(marginLeft, posY + 8, 80, 8);
            tf.DrawString("Método de pago:", fontSmallBold, brushDefault, rect);
            rect = new XRect(marginLeft, posY + 16, 80, 8);
            if (!notaCredito.InformacionGlobal)
                tf.DrawString("Condiciones de pago:", fontSmallBold, brushDefault, rect);
            if (Convert.ToDouble(notaCredito.VersionComprobante) >= 4)
            {
                rect = new XRect(marginLeft, posY + 24, 80, 8);
                tf.DrawString("Exportación:", fontSmallBold, brushDefault, rect);
                if (notaCredito.InformacionGlobal)
                {
                    rect = new XRect(marginLeft + 250, posY, 80, 8);
                    tf.DrawString("FACTURA GLOBAL", fontSmallBold, brushDefault, rect);
                    rect = new XRect(marginLeft + 250, posY + 8, 80, 8);
                    tf.DrawString("Periodicidad:", fontSmallBold, brushDefault, rect);
                    rect = new XRect(marginLeft + 250, posY + 16, 80, 8);
                    tf.DrawString("Meses:", fontSmallBold, brushDefault, rect);
                    rect = new XRect(marginLeft + 250, posY + 24, 80, 8);
                    tf.DrawString("Año:", fontSmallBold, brushDefault, rect);
                }
            }
            rect = new XRect(marginLeft, posY + 32, 80, 8);
            tf.DrawString("Importe con letra:", fontSmallBold, brushDefault, rect);
            rect = new XRect(marginLeft, posY + 48, 80, 8);
            tf.DrawString("NOTA:", fontSmallBold, brushDefault, rect);

            rect = new XRect(marginLeft + 80, posY, 400, 8);
            tf.DrawString(string.Format("({0}) {1}", notaCredito.FormaPago, CatFormaPago.GetCatalogo().GetDescripcionByClave(notaCredito.FormaPago)), fontSmall, brushDefault, rect);
            rect = new XRect(marginLeft + 80, posY + 8, 400, 8);
            tf.DrawString(string.Format("({0}) {1}", notaCredito.MetodoPago, CatMetodoPago.GetCatalogo().GetDescripcionByClave(notaCredito.MetodoPago)), fontSmall, brushDefault, rect);
            rect = new XRect(marginLeft + 80, posY + 16, 400, 8);
            if (!notaCredito.InformacionGlobal)
                tf.DrawString(notaCredito.CondicionesPago ?? "", fontSmall, brushDefault, rect);
            if (Convert.ToDouble(notaCredito.VersionComprobante) >= 4)
            {
                rect = new XRect(marginLeft + 80, posY + 24, 400, 8);
                tf.DrawString(string.Format("({0}) {1}", notaCredito.Exportacion, CatExportacion.GetCatalogo().GetDescripcionByClave(notaCredito.Exportacion)), fontSmall, brushDefault, rect);
                if (notaCredito.InformacionGlobal)
                {
                    rect = new XRect(marginLeft + 290, posY + 8, 80, 8);
                    tf.DrawString(CatPeriodicidad.GetCatalogo().GetDescripcionByClave(notaCredito.GlobalPeriodicidad), fontSmall, brushDefault, rect);
                    rect = new XRect(marginLeft + 290, posY + 16, 80, 8);
                    tf.DrawString(CatMeses.GetCatalogo().GetDescripcionByClave(notaCredito.GlobalMeses), fontSmall, brushDefault, rect);
                    rect = new XRect(marginLeft + 290, posY + 24, 80, 8);
                    tf.DrawString(notaCredito.GlobalAño?.ToString(), fontSmall, brushDefault, rect);
                }
            }
            rect = new XRect(marginLeft, posY + 40, 420, 8);
            tf.DrawString(AppUtilities.GetCantidadLetra(notaCredito.Total.ToString("#0.00"), notaCredito.Moneda.Clave), fontSmall, brushDefault, rect);
            rect = new XRect(marginLeft, posY + 56, 420, 36);
            tf.DrawString(notaCredito.Nota ?? "", fontSmall, brushDefault, rect);

            posYDetalle = posY;
            PrintPlantillaFin(notaCredito);
            PrintPaginas();
        }
        public static void CrearNotaCreditoPDF(ComprobanteCFDI notaCredito, string filePath)
        {
            DocumentoPDF pdf;

            try
            {
                pdf = new DocumentoPDF();
                pdf.NotaCreditoCFDI((NotaCredito)notaCredito, !notaCredito.Cancelado && !notaCredito.Timbrado);
                pdf.SavePDF(filePath);
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar crear PDF", e);
            }
        }
        public static MemoryStream DescargarNotaCreditoPDF(ComprobanteCFDI notaCredito)
        {
            DocumentoPDF pdf;

            try
            {
                pdf = new DocumentoPDF();
                pdf.NotaCreditoCFDI((NotaCredito)notaCredito, !notaCredito.Cancelado && !notaCredito.Timbrado);
                return pdf.GetPDFStream();
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar crear PDF", e);
            }
        }
        //---- Documento ComprobantePago CFDI ----//
        public void ComprobantePagoCFDI(ComprobantePago comprobantePago, bool preview = false)
        {
            double posY, posYTotales, altoTexto;
            XFont font, fontDetalle, fontSmall, fontBold, fontSmallBold, fontHeader;
            XRect rect;
            Reporte pagosColumnas;

            reporteColumnas = new Reporte();
            pagosColumnas = new Reporte();

            this.preview = preview;
            Configuracion(TipoDocumento.ComprobantePago);
            logo = comprobantePago.Empresa.LogoPath;

            font = new XFont(fontNameDefault, 8);
            fontDetalle = new XFont(fontNameDefault, 8);
            fontSmall = new XFont(fontNameDefault, 6);
            fontBold = new XFont(fontNameDefault, 8, XFontStyle.Bold);
            fontSmallBold = new XFont(fontNameDefault, 6, XFontStyle.Bold);
            fontHeader = new XFont(fontNameDefault, 10, XFontStyle.Bold);

            // Definir columnas del reporte
            pagosColumnas.AddColumna("", 30);
            pagosColumnas.AddColumna("Fecha de Pago", 70, Reporte.AlineacionCelda.Izquierda, esFecha: true);
            pagosColumnas.AddColumna("Forma de Pago", 150, Reporte.AlineacionCelda.Izquierda);
            pagosColumnas.AddColumna("Moneda", 50, Reporte.AlineacionCelda.Izquierda);
            pagosColumnas.AddColumna("Tipo Cambio", 90, Reporte.AlineacionCelda.Izquierda, esNumerico: true);
            pagosColumnas.AddColumna("Num Operación", 105, Reporte.AlineacionCelda.Izquierda);
            pagosColumnas.AddColumna("Monto", 90, Reporte.AlineacionCelda.Izquierda, esNumerico: true);

            // Definir columnas de los pagos de las facturas
            reporteColumnas.AddColumna("", 30);
            reporteColumnas.AddColumna("ID Documento", 130, Reporte.AlineacionCelda.Izquierda);
            reporteColumnas.AddColumna("Serie-Folio", 50, Reporte.AlineacionCelda.Izquierda);
            reporteColumnas.AddColumna("Moneda", 30, Reporte.AlineacionCelda.Izquierda);
            if (Convert.ToDouble(comprobantePago.VersionPago) < 2)
            {
                reporteColumnas.AddColumna("Tipo Cambio", 50, Reporte.AlineacionCelda.Izquierda, esNumerico: true);
                reporteColumnas.AddColumna("Método Pago", 50, Reporte.AlineacionCelda.Izquierda, esNumerico: true);
            }
            else
                reporteColumnas.AddColumna("Equivalencia", 50, Reporte.AlineacionCelda.Izquierda, esNumerico: true);
            reporteColumnas.AddColumna("Parcialidad", 50, Reporte.AlineacionCelda.Izquierda, esNumerico: true);
            reporteColumnas.AddColumna("Saldo Anterior", 70, Reporte.AlineacionCelda.Izquierda, esNumerico: true);
            reporteColumnas.AddColumna("Pago", 40, Reporte.AlineacionCelda.Izquierda, esNumerico: true);
            reporteColumnas.AddColumna("Saldo Insoluto", 70, Reporte.AlineacionCelda.Izquierda, esNumerico: true);

            // Imprimir plantilla
            PrintPlantilla(comprobantePago);

            // Imprimir detalle
            posY = topDetail;

            tf.Alignment = XParagraphAlignment.Center;
            rect = new XRect(marginLeft, topDetailHeader + 8, marginRight - marginLeft, 10);
            tf.DrawString("Información de recepción de pagos:", fontHeader, brushDefault, rect);

            foreach (ComprobantePagoDetalle detalle in new List<ComprobantePagoDetalle>(comprobantePago.ComprobantePagoDetalle))
            {
                if (!((CatFormaPago)CatFormaPago.GetCatalogo().GetByClave(detalle.FormaPago)).Bancarizado)
                    posY = IncrementarPosYValidarPaginaNueva(posY, 0, 40, obj: comprobantePago) + 6;
                else
                    posY = IncrementarPosYValidarPaginaNueva(posY, 0, 80, obj: comprobantePago) + 6;

                // Imprimir encabezado del detalle del pago
                gfx.DrawRectangle(brushGrisClaro, marginLeft, posY - 1, marginRight - marginLeft, 11);
                gfx.DrawLine(penAutoPackDefaultThin, marginLeft, posY - 1, marginRight, posY - 1);
                gfx.DrawLine(penAutoPackDefaultThin, marginLeft, posY + 10, marginRight, posY + 10);
                posY = PrintColumnasEncabezado(pagosColumnas, fontBold, brushDefault, posY, 10, false, obj: comprobantePago, printLogoAll: true);
                posY++;

                // Imprimir datos del detalle del pago
                pagosColumnas.Renglones.Clear();
                pagosColumnas.AddRenglon();
                pagosColumnas.AddRenglonColumna();
                pagosColumnas.AddRenglonColumna(AppUtilities.GetFechaEspanol(detalle.Fecha));
                pagosColumnas.AddRenglonColumna(detalle.FormaPagoDesc);
                pagosColumnas.AddRenglonColumna(detalle.MonedaClave);
                if (detalle.TipoCambio > 1)
                    pagosColumnas.AddRenglonColumna(detalle.TipoCambio.ToString("#.00####"));
                else
                    pagosColumnas.AddRenglonColumna();
                pagosColumnas.AddRenglonColumna(detalle.Referencia);
                pagosColumnas.AddRenglonColumna(detalle.Total.ToString("#,##0.00"));
                posY = PrintColumnasDetalle(pagosColumnas, font, brushDefault, posY, obj: comprobantePago, printLogoAll: true);

                // Imprimir datos de cuenta ordenante/beneficiario
                if (!((CatFormaPago)CatFormaPago.GetCatalogo().GetByClave(detalle.FormaPago)).Bancarizado)
                    posY += 10;
                else
                {
                    // Imprimir Datos del Ordenante
                    gfx.DrawString("Datos del Ordenante:", fontBold, brushDefault, marginLeft + 30, posY + 10);
                    gfx.DrawLine(penBlack, marginLeft + 30, posY + 12, marginLeft + 260, posY + 12);
                    gfx.DrawString("RFC entidad emisora:", fontSmallBold, brushDefault, marginLeft + 30, posY + 20);
                    gfx.DrawString(detalle.RFCCuentaOrdenante ?? "", fontSmall, brushDefault, marginLeft + 100, posY + 20);
                    if (detalle.FormaPago == "05" || detalle.FormaPago == "06")
                    {
                        gfx.DrawString("Número de la cuenta con la que se realizó el pago:", fontSmallBold, brushDefault, marginLeft + 30, posY + 30);
                        gfx.DrawString(detalle.CuentaOrdenante ?? "", fontSmall, brushDefault, marginLeft + 40, posY + 38);
                    }
                    else
                    {
                        gfx.DrawString("Nombre del banco:", fontSmallBold, brushDefault, marginLeft + 30, posY + 30);
                        gfx.DrawString((detalle.BancoOrdenante?.Length > 0 ? (detalle.BancoOrdenante?.Length <= 70 ? detalle.BancoOrdenante ?? "" : detalle.BancoOrdenante?.Substring(0, 70)) : ""), fontSmall, brushDefault, marginLeft + 100, posY + 30);
                        gfx.DrawString("Número de la cuenta con la que se realizó el pago:", fontSmallBold, brushDefault, marginLeft + 30, posY + 40);
                        gfx.DrawString(detalle.CuentaOrdenante ?? "", fontSmall, brushDefault, marginLeft + 40, posY + 48);
                    }

                    // Imprimir Datos del Beneficiario
                    if (detalle.FormaPago != "06")
                    {
                        gfx.DrawString("Datos del Beneficiario:", fontBold, brushDefault, marginLeft + 280, posY + 10);
                        gfx.DrawLine(penBlack, marginLeft + 280, posY + 12, marginRight - 30, posY + 12);
                        gfx.DrawString("RFC de la entidad destino:", fontSmallBold, brushDefault, marginLeft + 280, posY + 20);
                        gfx.DrawString(detalle.RFCCuentaBeneficiario ?? "", fontSmall, brushDefault, marginLeft + 360, posY + 20);
                        gfx.DrawString("Número de cuenta:", fontSmallBold, brushDefault, marginLeft + 280, posY + 30);
                        gfx.DrawString(detalle.CuentaBeneficiario ?? "", fontSmall, brushDefault, marginLeft + 290, posY + 38);
                    }

                    posY += 60;
                }
                posY = IncrementarPosYValidarPaginaNueva(posY, 0, 30, obj: comprobantePago);

                // Imprimir encabezado de documentos relacionados
                rect = new XRect(marginLeft + 30, posY - 2, 300, 10);
                tf.DrawString("Documentos Relacionados:", fontBold, brushDefault, rect);
                gfx.DrawRectangle(brushGrisClaro, 50, posY + 9, pdfPage.Width - 100, 10);
                gfx.DrawLine(penAutoPackDefaultThin, 50, posY + 9, pdfPage.Width - 50, posY + 9);
                gfx.DrawLine(penAutoPackDefaultThin, 50, posY + 19, pdfPage.Width - 50, posY + 19);
                posY += 10;
                posY = PrintColumnasEncabezado(reporteColumnas, fontSmallBold, brushDefault, posY - 1, 10, false, obj: comprobantePago, printLogoAll: true);
                posY++;

                // Imprimir datos de documentos relacionados
                reporteColumnas.Renglones.Clear();
                foreach (ComprobantePagoFactura pagoFactura in detalle.Facturas)
                {
                    reporteColumnas.AddRenglon();
                    reporteColumnas.AddRenglonColumna();
                    reporteColumnas.AddRenglonColumna(pagoFactura.Factura.UUID);
                    reporteColumnas.AddRenglonColumna(pagoFactura.Factura.SerieNumero);
                    reporteColumnas.AddRenglonColumna(pagoFactura.Factura.MonedaClave);
                    if (detalle.MonedaClave != pagoFactura.Factura.MonedaClave)
                        if (pagoFactura.Factura.MonedaClave == "MXN")
                            reporteColumnas.AddRenglonColumna("1.00");
                        else
                            reporteColumnas.AddRenglonColumna(pagoFactura.Factura.TipoCambio.ToString("#.00####"));
                    else if (Convert.ToDouble(comprobantePago.VersionPago) < 2)
                        reporteColumnas.AddRenglonColumna();
                    else
                        reporteColumnas.AddRenglonColumna("1.00");
                    if (Convert.ToDouble(comprobantePago.VersionPago) < 2)
                        reporteColumnas.AddRenglonColumna(pagoFactura.Factura.MetodoPago);
                    reporteColumnas.AddRenglonColumna(pagoFactura.Parcialidad.ToString());
                    reporteColumnas.AddRenglonColumna(pagoFactura.SaldoAnterior.ToString("#,##0.00"));
                    reporteColumnas.AddRenglonColumna((pagoFactura.Importe * pagoFactura.TipoCambio).ToString("#,##0.00"));
                    reporteColumnas.AddRenglonColumna(pagoFactura.SaldoInsoluto.ToString("#,##0.00"));
                }

                posY = PrintColumnasDetalle(reporteColumnas, fontSmall, brushDefault, posY, obj: comprobantePago, printLogoAll: true);
                posY += 20;
            }

            // Imprimir total
            gfx.DrawLine(penAutoPackDefaultThin, marginLeft, posY, marginRight, posY);

            altoTexto = gfx.MeasureString("Test", fontBold).Height;
            posY = IncrementarPosYValidarPaginaNueva(posY, 8, 60, obj: comprobantePago);
            posYTotales = 0;

            tf.Alignment = XParagraphAlignment.Left;
            rect = new XRect(marginLeft + 440, posY + posYTotales, 100, 0);
            tf.DrawString("Total pago MXN:", fontBold, brushDefault, rect);
            tf.Alignment = XParagraphAlignment.Right;
            rect = new XRect(marginLeft + 520, posY + posYTotales, marginRight - (marginLeft + 520), 0);
            tf.DrawString(comprobantePago.TotalPago.ToString("#,##0.00") + " MXN", font, brushDefault, rect);

            // Totales impuestos
            if (Convert.ToDouble(comprobantePago.VersionPago) >= 2)
                posY = ComprobantePagoCFDIImpuestos(comprobantePago, posY, fontSmall, fontSmallBold);

            // Imprimir nota
            tf.Alignment = XParagraphAlignment.Left;
            rect = new XRect(marginLeft, posY, 100, 0);
            tf.DrawString("NOTA:", fontSmallBold, brushDefault, rect);
            rect = new XRect(marginLeft, posY + 8, 420, 36);
            tf.DrawString(comprobantePago.Nota ?? "", fontSmall, brushDefault, rect);

            posYDetalle = posY;
            PrintPlantillaFin(comprobantePago);
            PrintPaginas();
        }
        private double ComprobantePagoCFDIImpuestos(ComprobantePago comprobantePago, double posY, XFont fontSmall, XFont fontSmallBold)
        {
            double posYTotales, altoTexto;
            XRect rect;

            posYTotales = 0;
            altoTexto = gfx.MeasureString("Test", fontSmallBold).Height;
            tf.Alignment = XParagraphAlignment.Left;

            rect = new XRect(marginLeft, posY + posYTotales, 100, 0);
            tf.DrawString("TOTALES IMPUESTOS:", fontSmallBold, brushDefault, rect);
            rect = new XRect(marginLeft + 100, posY + posYTotales, 100, 0);
            tf.DrawString("BASE:", fontSmallBold, brushDefault, rect);
            rect = new XRect(marginLeft + 170, posY + posYTotales, 100, 0);
            tf.DrawString("IMPUESTO:", fontSmallBold, brushDefault, rect);

            if (comprobantePago.TotalIVA16Base > 0)
            {
                posYTotales += altoTexto;
                rect = new XRect(marginLeft, posY + posYTotales, 100, 0);
                tf.DrawString("Traslado IVA 16:", fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 100, posY + posYTotales, 100, 0);
                tf.DrawString(string.Format("{0:0.00}", comprobantePago.TotalIVA16Base), fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 170, posY + posYTotales, 100, 0);
                tf.DrawString(string.Format("{0:0.00}", comprobantePago.TotalIVA16), fontSmall, brushDefault, rect);
            }

            if (comprobantePago.TotalIVA8Base > 0)
            {
                posYTotales += altoTexto;
                rect = new XRect(marginLeft, posY + posYTotales, 100, 0);
                tf.DrawString("Traslado IVA 8:", fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 100, posY + posYTotales, 100, 0);
                tf.DrawString(string.Format("{0:0.00}", comprobantePago.TotalIVA8Base), fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 170, posY + posYTotales, 100, 0);
                tf.DrawString(string.Format("{0:0.00}", comprobantePago.TotalIVA8), fontSmall, brushDefault, rect);
            }

            if (comprobantePago.TotalIVA0Base > 0)
            {
                posYTotales += altoTexto;
                rect = new XRect(marginLeft, posY + posYTotales, 100, 0);
                tf.DrawString("Traslado IVA 0:", fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 100, posY + posYTotales, 100, 0);
                tf.DrawString(string.Format("{0:0.00}", comprobantePago.TotalIVA0Base), fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 170, posY + posYTotales, 100, 0);
                tf.DrawString(string.Format("{0:0.00}", comprobantePago.TotalIVA0), fontSmall, brushDefault, rect);
            }

            if (comprobantePago.TotalIVAExentoBase > 0)
            {
                posYTotales += altoTexto;
                rect = new XRect(marginLeft, posY + posYTotales, 100, 0);
                tf.DrawString("Traslado IVA Exento:", fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 100, posY + posYTotales, 100, 0);
                tf.DrawString(string.Format("{0:0.00}", comprobantePago.TotalIVAExentoBase), fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 170, posY + posYTotales, 100, 0);
                tf.DrawString("-", fontSmall, brushDefault, rect);
            }

            if (comprobantePago.TotalRetIVA > 0)
            {
                posYTotales += altoTexto;
                rect = new XRect(marginLeft, posY + posYTotales, 100, 0);
                tf.DrawString("Retención IVA:", fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 100, posY + posYTotales, 100, 0);
                tf.DrawString("-", fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 170, posY + posYTotales, 100, 0);
                tf.DrawString(string.Format("{0:0.00}", comprobantePago.TotalRetIVA), fontSmall, brushDefault, rect);
            }

            if (comprobantePago.TotalRetISR > 0)
            {
                posYTotales += altoTexto;
                rect = new XRect(marginLeft, posY + posYTotales, 100, 0);
                tf.DrawString("Retención ISR:", fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 100, posY + posYTotales, 100, 0);
                tf.DrawString("-", fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 170, posY + posYTotales, 100, 0);
                tf.DrawString(string.Format("{0:0.00}", comprobantePago.TotalRetISR), fontSmall, brushDefault, rect);
            }

            if (comprobantePago.TotalRetIEPS > 0)
            {
                posYTotales += altoTexto;
                rect = new XRect(marginLeft, posY + posYTotales, 100, 0);
                tf.DrawString("Retención IEPS:", fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 100, posY + posYTotales, 100, 0);
                tf.DrawString("-", fontSmall, brushDefault, rect);
                rect = new XRect(marginLeft + 170, posY + posYTotales, 100, 0);
                tf.DrawString(string.Format("{0:0.00}", comprobantePago.TotalRetIEPS), fontSmall, brushDefault, rect);
            }

            return posY + posYTotales + altoTexto + 8;
        }
        public static void CrearComprobantePagoPDF(ComprobanteCFDI comprobantePago, string filePath)
        {
            DocumentoPDF pdf;

            try
            {
                pdf = new DocumentoPDF();
                pdf.ComprobantePagoCFDI((ComprobantePago)comprobantePago, !comprobantePago.Cancelado && !comprobantePago.Timbrado);
                pdf.SavePDF(filePath);
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar crear PDF", e);
            }
        }
        public static MemoryStream DescargarComprobantePagoPDF(ComprobanteCFDI comprobantePago)
        {
            DocumentoPDF pdf;

            try
            {
                pdf = new DocumentoPDF();
                pdf.ComprobantePagoCFDI((ComprobantePago)comprobantePago, !comprobantePago.Cancelado && !comprobantePago.Timbrado);
                return pdf.GetPDFStream();
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar crear PDF", e);
            }
        }

        //---- AcuseCancelacion ----//
        public void AcuseCancelacion(ComprobanteCFDI comprobante)
        {
            double posY;
            XFont font;
            XRect rect;

            Configuracion(TipoDocumento.AcuseCancelacion);
            logo = comprobante.Empresa.LogoPath;

            PrintPlantilla(comprobante);

            font = new XFont(fontNameDefault, 10, XFontStyle.Bold);
            posY = topHeader2 + 13;
            tf.Alignment = XParagraphAlignment.Center;
            rect = new XRect(marginLeft, posY, marginRight - marginLeft, 20);
            tf.DrawString("ACUSE DE CANCELACION DE CFDI", font, brushDefault, rect);

            font = new XFont(fontNameDefault, 8, XFontStyle.Bold);
            posY = topDetail;
            tf.Alignment = XParagraphAlignment.Left;
            gfx.DrawString("Folio Fiscal:", font, brushDefault, marginLeft, posY);
            posY += 20;
            gfx.DrawString("RFC Emisor:", font, brushDefault, marginLeft, posY);
            posY += 20;
            gfx.DrawString("RFC Receptor:", font, brushDefault, marginLeft, posY);
            posY += 20;
            gfx.DrawString("Fecha:", font, brushDefault, marginLeft, posY);
            posY += 20;
            gfx.DrawString("Estado CFDI:", font, brushDefault, marginLeft, posY);
            posY += 20;
            gfx.DrawString("Motivo de Cancelación:", font, brushDefault, marginLeft, posY);
            posY += 20;
            gfx.DrawString("CFDI Reemplaza:", font, brushDefault, marginLeft, posY);
            posY += 20;
            gfx.DrawString("Sello Digital SAT:", font, brushDefault, marginLeft, posY);

            font = new XFont(fontNameDefault, 8);
            posY = topDetail;
            tf.Alignment = XParagraphAlignment.Left;
            gfx.DrawString(comprobante.UUID, font, brushDefault, marginLeft + 120, posY);
            posY += 20;
            gfx.DrawString(comprobante.Empresa.RFC, font, brushDefault, marginLeft + 120, posY);
            posY += 20;
            gfx.DrawString(comprobante.Cliente.RFC, font, brushDefault, marginLeft + 120, posY);
            posY += 20;
            gfx.DrawString(AppUtilities.GetFechaEspanol(comprobante.FechaCancelacion?.ToString("dd/MMM/yyyy HH:mm:ss")), font, brushDefault, marginLeft + 120, posY);
            posY += 20;
            gfx.DrawString("Cancelado", font, brushDefault, marginLeft + 120, posY);
            posY += 20;
            if (string.IsNullOrEmpty(comprobante.ClaveMotivoCancelacion))
                gfx.DrawString("-", font, brushDefault, marginLeft + 120, posY);
            else
                gfx.DrawString(string.Format("({0}) {1}", comprobante.ClaveMotivoCancelacion, CatMotivoCancelacion.GetCatalogo().GetDescripcionByClave(comprobante.ClaveMotivoCancelacion)), font, brushDefault, marginLeft + 120, posY);
            posY += 20;
            if (string.IsNullOrEmpty(comprobante.FolioSustitucionCancelacion))
                gfx.DrawString("-", font, brushDefault, marginLeft + 120, posY);
            else
                gfx.DrawString(comprobante.FolioSustitucionCancelacion, font, brushDefault, marginLeft + 120, posY);
            posY += 30;
            gfx.DrawString(comprobante.AcuseCancelacionSello, font, brushDefault, marginLeft, posY);

            PrintPlantillaFin(comprobante);
        }
        public static MemoryStream DescargarAcuseCancelacionPDF(ComprobanteCFDI comprobante)
        {
            DocumentoPDF pdf;

            try
            {
                pdf = new DocumentoPDF();
                pdf.AcuseCancelacion(comprobante);
                return pdf.GetPDFStream();
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar crear PDF", e);
            }
        }
    }
}