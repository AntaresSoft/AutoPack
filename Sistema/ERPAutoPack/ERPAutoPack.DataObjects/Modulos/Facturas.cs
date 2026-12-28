using AntaresSoft.ASServiciosPAC;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using AntaresSoft.CatalogosSAT;
using AntaresSoft.CFDI;
using ERPAutoPack.DataObjects.ASEntities;
using MessagingToolkit.QRCode.Codec;
using MessagingToolkit.QRCode.Codec.Data;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace AntaresSoft.Modulos
{
    public class ASFacturas
    {
        #region Delegates
        public delegate bool Validar(out string msg);

        public static event Validar ValidarParaTimbrar;
        public static event Action AddTimbrado;
        public event Func<ComprobanteCFDI, MemoryStream> AbrirAcuseCancelacion;
        #endregion

        public const string _VersionComprobante = "4.0";
        public const string _VersionPago = "2.0";
        public const string _VersionNomina = "1.2";
        public static readonly List<string> ValidCfdiVersions = new List<string> { "3.3", "4.0" };

        public enum EstatusUUID { TestMode, NoEncontrado, VigenteSinAceptacion, VigenteConAceptacion, VigenteNoCancelable, EnProceso, Cancelado, Rechazado }
        private const string UUIDPattern = "[a-f0-9A-F]{8}-[a-f0-9A-F]{4}-[a-f0-9A-F]{4}-[a-f0-9A-F]{4}-[a-f0-9A-F]{12}";

        public abstract class Constants
        {
            public abstract class TiposComprobante
            {
                public const string Ingreso = "I";
                public const string Egreso = "E";
                public const string Pago = "P";
                public const string Nomina = "N";
                public const string Traslado = "T";
            }
            public static class TiposImpuesto
            {
                public const string Traslado = "T";
                public const string Retencion = "R";
            }
            public abstract class ClavesImpuesto
            {
                public const string ISR = "001";
                public const string IVA = "002";
                public const string IEPS = "003";
            }
            public abstract class TiposFactor
            {
                public const string Tasa = "Tasa";
                public const string Cuota = "Cuota";
                public const string Exento = "Exento";
            }

            public static class SysConfigKeys
            {
                public class TimbradoCfdi
                {
                    public const string TestMode = "TestMode";
                    public const string NoGenerarTimbre = "NoGenerarTimbre";
                    public const string TimbrarWSPrueba = "TimbrarWSPrueba";

                    public const string PermitirTimbrarCfdi = "PermitirTimbrarCfdi";
                    public const string ServicioTimbradoCfdiActivo = "ServicioTimbradoCfdiActivo";
                    public const string UsarSaldoTimbresCfdi = "UsarSaldoTimbresCfdi";
                    public const string SaldoTimbresCfdi = "SaldoTimbresCfdi";
                    public const string TimbradosTotal = "TimbradosTotal";
                    public const string TimbradosMes = "TimbradosMes";
                    public const string TimbradosMesAnt = "TimbradosMesAnt";
                    public const string TimbradosMesActual = "TimbradosMesActual";
                }
            }
        }

        public static class Utilities
        {
            public static string GetTipoImpuestoByClave(string clave)
            {
                switch (clave)
                {
                    case "T": return "Traslado";
                    case "R": return "Retención";
                    default: return null;
                }
            }

            public static string GetImpuestoByClave(string clave)
            {
                switch (clave)
                {
                    case Constants.ClavesImpuesto.ISR: return "ISR";
                    case Constants.ClavesImpuesto.IVA: return "IVA";
                    case Constants.ClavesImpuesto.IEPS: return "IEPS";
                    default: return null;
                }
            }
        }

        public struct CodigoBarrasComprobante
        {
            public string id;           // Folio Fiscal
            public string re;           // RFC Emisor
            public string rr;           // RFC Receptor
            public string tt;           // Total
            public string fe;           // Sello
            public string errorMessage; // Mensaje de error
        }

        public static CodigoBarrasComprobante LeerCodigoBarras(string codigo)
        {
            bool invalida = false;
            CodigoBarrasComprobante codigoBarras;

            codigoBarras = new CodigoBarrasComprobante();

            // Validar codigo leido
            if (codigo.Length == 0) invalida = true;
            if (codigo.IndexOf("id=") < 0 ||
                codigo.IndexOf("re=") < 0 || codigo.IndexOf("rr=") < 0 ||
                codigo.IndexOf("tt=") < 0 || codigo.IndexOf("fe=") < 0) invalida = true;

            if (invalida)
                throw new ASSafeMessageException("Factura inválida, no se puede leer el código");
            else
            {
                try
                {
                    // Leer linea de código de barras
                    codigo = codigo.Substring(codigo.IndexOf("id=") + 3);

                    // Leer número de factura, folio fiscal (id)
                    codigoBarras.id = codigo.Substring(0, codigo.IndexOf("&"));
                    codigo = codigo.Remove(0, codigoBarras.id.Length + 4);

                    // Leer RFC Emisor (re)
                    codigoBarras.re = codigo.Substring(0, codigo.IndexOf("&"));
                    codigo = codigo.Remove(0, codigoBarras.re.Length + 4);

                    // Leer RFC Receptor (rr)
                    codigoBarras.rr = codigo.Substring(0, codigo.IndexOf("&"));
                    codigo = codigo.Remove(0, codigoBarras.rr.Length + 4);

                    // Leer total de factura (tt)
                    codigoBarras.tt = codigo.Substring(0, codigo.IndexOf("&"));
                    codigo = codigo.Remove(0, codigoBarras.tt.Length + 4);

                    // Leer sello (fe)
                    codigoBarras.fe = codigo;
                }
                catch
                {
                    throw new ASSafeMessageException("Estructura del código de barras mal formada");
                }
            }

            return codigoBarras;
        }
        public static CodigoBarrasComprobante LeerCodigoBarras(Stream qrImagen)
        {
            string codigo;
            CodigoBarrasComprobante codigoBarras;
            Image imgCodigoBarras;
            QRCodeDecoder qrDec;

            try
            {
                imgCodigoBarras = Image.FromStream(qrImagen);

                qrDec = new QRCodeDecoder();
                codigo = qrDec.Decode(new QRCodeBitmapImage(imgCodigoBarras as Bitmap));

                codigoBarras = LeerCodigoBarras(codigo);
            }
            catch (Exception e)
            {
                throw new ASSafeMessageException(string.Format("No se pudo leer imagen ({0})", e.Message));
            }

            return codigoBarras;
        }
        public static Image GenerarImgCodigoQR(string uuid, string rfcEmisor, string rfcReceptor, double total, string sello, string version = _VersionComprobante)
        {
            string codigoQR;
            Image imgQR;
            QRCodeEncoder qr;

            codigoQR = GenerarCodigoQR(uuid, rfcEmisor, rfcReceptor, total, sello, version);
            qr = new QRCodeEncoder();
            qr.QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE;
            qr.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.Q;
            qr.QRCodeScale = 3;
            qr.QRCodeVersion = 0;
            imgQR = qr.Encode(codigoQR);

            return imgQR;
        }
        public static MemoryStream GenerarImgCodigoQRAsStream(string uuid, string rfcEmisor, string rfcReceptor, double total, string sello, string version = _VersionComprobante)
        {
            Image codigoBarras;
            MemoryStream ms;

            codigoBarras = GenerarImgCodigoQR(uuid, rfcEmisor, rfcReceptor, total, sello, version);
            using (ms = new MemoryStream())
            {
                codigoBarras.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms;
            }
        }
        public static string GenerarCodigoQR(string uuid, string rfcEmisor, string rfcReceptor, double total, string sello, string version = _VersionComprobante, bool fixSello = true)
        {
            string codigoQR;

            if (!ValidCfdiVersions.Contains(version))
                codigoQR = "?re=" + rfcEmisor +
                    "&rr=" + rfcReceptor +
                    "&tt=" + Math.Round(total, 2).ToString("0000000000.000000") +
                    "&id=" + uuid;
            else
                codigoQR = "https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx?" +
                    "&id=" + uuid +
                    "&re=" + rfcEmisor +
                    "&rr=" + rfcReceptor +
                    "&tt=" + Math.Round(total, 2, MidpointRounding.AwayFromZero).ToString("#################0.000000") +
                    "&fe=" + (string.IsNullOrEmpty(sello) ? "" : !fixSello ? sello : sello.Substring(sello.Length - 8));

            return codigoQR;
        }
        public static string FixSelloDigital(string selloDigital, int tamano, string fix = " ")
        {
            if (string.IsNullOrEmpty(selloDigital))
                return "";
            for (int pos = tamano; pos <= selloDigital.Length; pos += tamano)
                selloDigital = selloDigital.Insert(pos, fix);
            return selloDigital;
        }
        public static void VerificarComprobantesCancelados(int empresaId)
        {
            string pac, estatus;
            string xmlAcuseCancelacion;
            CFD cfd;
            List<ComprobanteCFDI> comprobantes;
            ServiciosPAC serviciosPAC;

            pac = ASUtilities.GetAppSetting("PAC");
            xmlAcuseCancelacion = null;

            comprobantes = new List<ComprobanteCFDI>();
            try
            {
                // Buscar facturas pendientes de cancelacion
                foreach (Factura factura in Factura.GetFacturasEmitidas(empresaId, incluir_cancelados: true).Where(f => f.Cancelado && f.CancelacionPendiente))
                    comprobantes.Add(factura);
                // Buscar notas de crédito pendientes de cancelacion
                foreach (NotaCredito notaCredito in NotaCredito.GetNotasCreditoEmitidas(empresaId, incluir_cancelados: true).Where(p => p.Cancelado && p.CancelacionPendiente))
                    comprobantes.Add(notaCredito);
                // Buscar comprobantes de pago pendientes de cancelacion
                foreach (ComprobantePago pago in ComprobantePago.GetComprobantesPagoEmitidos(empresaId, incluir_cancelados: true).Where(p => p.Cancelado && p.CancelacionPendiente))
                    comprobantes.Add(pago);
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar obtener comprobantes pendientes de cancelación", e);
            }

            int total, cancelados, rechazados;
            try
            {
                total = cancelados = rechazados = 0;
                if (comprobantes.Count > 0)
                {
                    serviciosPAC = new ServiciosPAC(pac);
                    foreach (ComprobanteCFDI comprobante in comprobantes)
                    {
                        total++;
                        cfd = new CFD(comprobante.VersionComprobante);
                        comprobante.LlenarCFDI(cfd);
                        estatus = serviciosPAC.ConsultaEstatusCFDI(cfd);
                        switch (ProcesarEstatusUUID(estatus))
                        {
                            case EstatusUUID.Cancelado:
                                xmlAcuseCancelacion = GetAcuseCancelacion(comprobante.UUID);
                                comprobante.Cancelar(xmlAcuseCancelacion, setFecha: false, setUsuarioCancela: false);
                                cancelados++;
                                break;
                            case EstatusUUID.Rechazado:
                            case EstatusUUID.NoEncontrado:
                            case EstatusUUID.VigenteSinAceptacion:
                            case EstatusUUID.VigenteConAceptacion:
                                comprobante.RechazarCancelacion();
                                rechazados++;
                                break;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar cancelar comprobante pendiente de ser cancelado", e);
            }

            AppLog.LogMessage(string.Format("VerificarComprobantesCancelados - Empresa ID: {0} - Encontrados: {1}, Cancelados: {2}, Rechazados: {3}, Pendientes: {4}",
                empresaId, total, cancelados, rechazados, total - cancelados - rechazados));
        }
        public static bool ValidarUUID(string testTuid, out string validUuid)
        {
            // Recibe un string con un UUID
            // Se valida que sea correcto y se regresa formateado correctamente
            string uuid;

            validUuid = testTuid;

            // Eliminar espacios vacios y guiones
            uuid = testTuid.Trim().ToUpper().Replace("-", "").Replace(" ", "");
            if (uuid.Length != 32)
                return false;

            // Agregar guiones
            uuid = string.Format("{0}-{1}-{2}-{3}-{4}", uuid.Substring(0, 8), uuid.Substring(8, 4), uuid.Substring(12, 4), uuid.Substring(16, 4), uuid.Substring(20));
            if (!Regex.Match(uuid, UUIDPattern).Success)
                return false;

            validUuid = uuid;

            return true;
        }
        public static string GetAcuseCancelacion(string uuid)
        {
            string pac, acuseCancelacion;
            ServiciosPAC serviciosPAC;

            try
            {
                pac = ASUtilities.GetAppSetting("PAC");
                serviciosPAC = new ServiciosPAC(pac);
                acuseCancelacion = serviciosPAC.ObtenerStatusUuid(uuid).AcuseCancelacion;
            }
            catch
            {
                acuseCancelacion = null;
            }

            return acuseCancelacion;
        }
        public static string GetSelloAcuseCancelacion(string xmlAcuseCancelacion)
        {
            string sello;
            XDocument xDoc = new XDocument();

            sello = null;

            if (!string.IsNullOrEmpty(xmlAcuseCancelacion))
            {
                try
                {
                    xDoc = XDocument.Parse(xmlAcuseCancelacion);
                    sello = xDoc.Descendants().Where(element => element.Name.LocalName == "SignatureValue").FirstOrDefault()?.Value;
                }
                catch
                {
                    sello = null;
                }
            }

            if (string.IsNullOrEmpty(sello))
                sello = "-";

            return sello;
        }

        public static void SellarCFDI(ComprobanteCFDI comprobante, string clavePrivada, string keyPath, bool guardar = false, string saveFilesPath = null)
        {
            string llavePrivadaPath, pac, msg;
            bool empresaTestMode, noGenerarTimbre, timbrarWSPrueba;
            CFD cfd;
            ServiciosPAC serviciosPAC;
            SysConfig sysConfig;

            cfd = new CFD(comprobante.VersionComprobante);

            // Llenar los datos del emisor y receptor
            comprobante.LeerDatosEmisorReceptor(true);

            // Validar para sellar y llenar cfdi
            comprobante.ValidarParaSellar();
            comprobante.LlenarCFDI(cfd);

            // Obtener el PAC con el que se va a timbrar
            pac = ASUtilities.GetAppSetting("PAC");
            sysConfig = new SysConfig();
            empresaTestMode = sysConfig.GetConfigValue<bool>(Constants.SysConfigKeys.TimbradoCfdi.TestMode);
            noGenerarTimbre = sysConfig.GetConfigValue<bool>(Constants.SysConfigKeys.TimbradoCfdi.NoGenerarTimbre);
            timbrarWSPrueba = sysConfig.GetConfigValue<bool>(Constants.SysConfigKeys.TimbradoCfdi.TimbrarWSPrueba);

            // Obtener path de archivo de llave privada
            llavePrivadaPath = keyPath;
            if (string.IsNullOrEmpty(llavePrivadaPath))
                throw new ASSafeMessageException("No se ha especificado la ruta del archivo de la llave privada");
            if (!File.Exists(llavePrivadaPath))
                throw new ASSafeMessageException("No existe el archivo de la llave privada");

            // Sellar comprobante con CSD
            cfd.Sellar(llavePrivadaPath, clavePrivada, true);
            if (!cfd.Error)
            {
                // Timbrar comprobante con PAC
                serviciosPAC = new ServiciosPAC(pac, cfd.Version, empresaTestMode, timbrarWSPrueba, !noGenerarTimbre);
                try
                {
                    msg = null;
                    if (!ValidarParaTimbrar?.Invoke(out msg) ?? false)
                        throw new ASSafeMessageException(msg);
                    if (serviciosPAC.ObtenerTimbreFiscal(cfd))
                    {
                        cfd.SetTimbreFiscal(serviciosPAC.TimbreFiscal);
                        comprobante.GuardarSelloDigital(comprobante.ID, cfd, UserInfo.UserID, !noGenerarTimbre);
                        comprobante.Read(comprobante.ID);
                        comprobante.AfterSellado();

                        AddTimbrado?.Invoke();
                    }
                    else
                        throw new ASSafeMessageException("El cfdi no pudo ser timbrado");
                }
                catch (ASSafeMessageException e)
                {
                    if (e.InnerException != null)
                    {
                        AppLog.LogException(e.InnerException);
                        LogPACException(e.InnerException);
                    }

                    throw e;
                }
                catch (Exception e)
                {
                    if (cfd.Error)
                        throw ASUtilities.ThrowASException(e, 
                            string.Format("ASFacturas.SellarCFDI: Ocurrió un error al intentar obtener timbre fiscal del PAC | {0}", cfd.ErrorMsg));
                    else
                        throw ASUtilities.ThrowASException(e, "ASFacturas.SellarCFDI: Ocurrió un error al intentar obtener timbre fiscal del PAC");
                }
            }

            if (cfd.Error)
                throw new ASSafeMessageException(cfd.ErrorMsg, null);

            if (guardar && !cfd.Error)
                if (string.IsNullOrEmpty(saveFilesPath))
                    throw new ASSafeMessageException("No se especificó el directorio donde guardar los archivos del cfdi. No pudo ser guardado.");
                else
                    comprobante.GuardarCFDIFiles(saveFilesPath, string.Format("{0}-{1}", comprobante.EmisorRFC, comprobante.SerieNumero));
        }
        public static bool CancelarCFDI(ComprobanteCFDI comprobante, string clave_motivo_cancelacion, string folio_sustitucion_cancelacion, string clavePrivada, string keyPath, string certPath, out string xmlAcuseCancelacion, out bool cancelacionPendiente)
        {
            string llavePath, certificadoPath, pac;
            bool cancelado;
            CFD cfd;
            ServiciosPAC serviciosPAC;

            if (comprobante.ID == -1) throw new ASSafeMessageException("Los datos deben ser guardados antes de realizar esta operación");

            pac = ASUtilities.GetAppSetting("PAC");
            xmlAcuseCancelacion = "";

            // Obtener path de archivo de llave privada
            llavePath = keyPath;
            if (string.IsNullOrEmpty(llavePath))
                throw new ASSafeMessageException("No se ha especificado la ruta del archivo de la llave privada");
            if (!File.Exists(llavePath))
                throw new ASSafeMessageException("No existe el archivo de la llave privada");
            certificadoPath = certPath;
            if (string.IsNullOrEmpty(certificadoPath))
                throw new ASSafeMessageException("No se ha especificado la ruta del archivo del certificado");
            if (!File.Exists(certificadoPath))
                throw new ASSafeMessageException("No existe el archivo del certificado");

            cancelado = comprobante.Cancelado;
            cancelacionPendiente = false;
            if (!cancelado && string.IsNullOrEmpty(comprobante.UUID)) cancelado = true;
            if (!cancelado)
            {
                serviciosPAC = new ServiciosPAC(pac, comprobante.VersionComprobante);
                try
                {
                    cfd = new CFD(comprobante.VersionComprobante);
                    comprobante.LlenarCFDI(cfd);

                    // Consultar estatus de factura
                    switch (ProcesarEstatusUUID(serviciosPAC.ConsultaEstatusCFDI(cfd)))
                    {
                        case EstatusUUID.TestMode: break;
                        case EstatusUUID.NoEncontrado: throw new ASSafeMessageException("Comprobante no encontrado en registros del SAT. Intente de nuevo mas tarde");
                        case EstatusUUID.VigenteSinAceptacion: break;
                        case EstatusUUID.VigenteConAceptacion: cancelacionPendiente = true; break;
                        case EstatusUUID.VigenteNoCancelable: throw new ASSafeMessageException("Comprobante no cancelable. Contiene comprobantes relacionados");
                        case EstatusUUID.EnProceso: cancelado = true; cancelacionPendiente = true; break;
                        case EstatusUUID.Cancelado: return true;
                        case EstatusUUID.Rechazado: throw new ASSafeMessageException("Cancelación rechazada");
                    }
                    // Cancelar con PAC
                    if (!cancelado)
                    {
                        if (serviciosPAC.CancelacionRequiereCertificado)
                            serviciosPAC.CsdConfig.SetCsdConfig(certificadoPath, llavePath, clavePrivada);
                        cancelado = serviciosPAC.CancelarCFDI(cfd, clave_motivo_cancelacion, folio_sustitucion_cancelacion);
                        if (cancelado && serviciosPAC.XmlAcuseCancelacion != null)
                            xmlAcuseCancelacion = AppUtilities.GetXmlString(serviciosPAC.XmlAcuseCancelacion);
                    }
                    if (cancelacionPendiente)
                        cancelacionPendiente = true;
                }
                catch (ASCsdClavePrivadaIncorrectaException e)
                {
                    throw e;
                }
                catch (ASPACException e)
                {
                    // Log UUID Estatus
                    LogPACMessage(
                        "--------------------",
                        string.Format("PAC Error al intentar cancelar UUID {0}", comprobante.UUID),
                        string.Format("Clave CSD: {0}", clavePrivada));

                    LogPACException(e);

                    throw e;
                }
                catch (ASException e)
                {
                    throw e;
                }
                catch (Exception e)
                {
                    throw new ASException("Ocurrió un error al intentar cancelar CFDI. (030)", e);
                }
                finally
                {
                    // Log UUID Estatus
                    LogPACMessage(
                        "--------------------",
                        string.Format("Cancelar UUID {0}", comprobante.UUID));

                    if (serviciosPAC != null)
                        LogPACMessage(serviciosPAC.Log.ToArray());
                }
            }

            return cancelado;
        }

        private static ASReportes GenerarPDF(ComprobanteCFDI comprobante, out Reporte reporte)
        {
            ASReportes comprobantePdf;
            //Reporte.Renglon subRenglon;

            reporte = new Reporte();

            // Encabezado del comprobante
            reporte.Encabezado.Add(Reporte.CrearEtiqueta("RFC emisor:", 0, 0, tamaño: 8, bold: true));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta("Nombre emisor:", 0, 10, tamaño: 8, bold: true));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta("Folio:", 0, 30, tamaño: 8, bold: true));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta("Serie:", 0, 40, tamaño: 8, bold: true));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta("Fecha de emisión:", 0, 50, tamaño: 8, bold: true));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta("Lugar expedición:", 0, 60, tamaño: 8, bold: true));

            reporte.Encabezado.Add(Reporte.CrearEtiqueta("RFC receptor:", 280, 0, tamaño: 8, bold: true));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta("Nombre receptor:", 280, 10, tamaño: 8, bold: true));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta("Uso CFDI:", 280, 30, tamaño: 8, bold: true));

            reporte.Encabezado.Add(Reporte.CrearEtiqueta("Tipo comprobante:", 0, 80, tamaño: 8, bold: true));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta("Folio fiscal (UUID):", 0, 90, tamaño: 8, bold: true));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta("Certificado emisor:", 0, 100, tamaño: 8, bold: true));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta("Régimen fiscal:", 0, 110, tamaño: 8, bold: true));

            reporte.Encabezado.Add(Reporte.CrearEtiqueta(comprobante.EmisorRFC ?? "", 80, 0, tamaño: 8));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta(comprobante.EmisorNombre ?? "", 80, 10, tamaño: 8));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta(comprobante.Numero ?? "", 80, 30, tamaño: 8));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta(comprobante.Serie ?? "", 80, 40, tamaño: 8));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta(comprobante.Fecha.ToString("yyyy-MM-dd HH:mm:ss").ToUpper(), 80, 50, tamaño: 8));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta(comprobante.LugarExpedicion ?? "", 80, 60, tamaño: 8));

            reporte.Encabezado.Add(Reporte.CrearEtiqueta(comprobante.ReceptorRFC ?? "", 360, 0, tamaño: 8));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta(comprobante.ReceptorNombre ?? "", 360, 10, tamaño: 8));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta(string.Format("({0}) {1}", comprobante.UsoCFDI, CatUsoCFDI.GetCatalogo().GetDescripcionByClave(comprobante.UsoCFDI)), 360, 30, tamaño: 8));

            reporte.Encabezado.Add(Reporte.CrearEtiqueta(comprobante.TipoComprobanteNombreCatalogo ?? "", 80, 80, tamaño: 8));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta(comprobante.UUID ?? "", 80, 90, tamaño: 8));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta(comprobante.CertificadoSerie ?? "", 80, 100, tamaño: 8));
            reporte.Encabezado.Add(Reporte.CrearEtiqueta(string.Format("({0}) {1}", comprobante.EmisorRegimenFiscal, CatRegimenFiscal.GetCatalogo().GetDescripcionByClave(comprobante.EmisorRegimenFiscal)), 80, 110, tamaño: 8));

            reporte.AddColumna("ClaveProdServ", 55);
            reporte.AddColumna("No. Identificación", 65);
            reporte.AddColumna("Cantidad", 60);
            reporte.AddColumna("Clave unidad", 50);
            reporte.AddColumna("Unidad", 30);
            reporte.AddColumna("Concepto", 150);
            reporte.AddColumna("Valor Unitario", 50);
            reporte.AddColumna("Importe", 50);
            reporte.AddColumna("Descuento", 50);

            // Detalle del comprobante
            if (comprobante is Factura)
            {
                foreach (FacturaDetalle detalle in ((Factura)comprobante).FacturaDetalle)
                {
                    reporte.AddRenglon();
                    reporte.AddRenglonColumna(detalle.ClaveProdServ ?? "");
                    reporte.AddRenglonColumna(detalle.Codigo ?? "");
                    reporte.AddRenglonColumna(detalle.Cantidad.ToString("#,###0.####"));
                    reporte.AddRenglonColumna(detalle.ClaveUnidad ?? "");
                    reporte.AddRenglonColumna(detalle.UnidadMedida ?? "");
                    reporte.AddRenglonColumna(detalle.Concepto ?? "");
                    reporte.AddRenglonColumna(detalle.PrecioUnitario.ToString("#,##0.00##"));
                    reporte.AddRenglonColumna(detalle.Importe.ToString("#,##0.00##"));
                    reporte.AddRenglonColumna(detalle.Descuento.ToString("#,##0.00##"));

                    //subRenglon = Reporte.NewRenglon();
                    //subRenglon.Celdas.Add(detalle.Concepto);
                }
            }

            // Preparar documento PDF
            comprobantePdf = new ASReportes(ASReportes.TiposDocumento.PDF);
            comprobantePdf.ReportePDFConfig.EncabezadoTop = comprobantePdf.ReportePDFConfig.ReporteMargen + 20;
            comprobantePdf.ReportePDFConfig.EncabezadoLeft = comprobantePdf.ReportePDFConfig.ReporteMargen;
            comprobantePdf.ReportePDFConfig.DetalleTitulosTop = comprobantePdf.ReportePDFConfig.EncabezadoTop + 130;
            comprobantePdf.ReportePDFConfig.DetalleTop = comprobantePdf.ReportePDFConfig.DetalleTitulosTop + 20;
            comprobantePdf.Titulo = comprobante.TipoComprobanteNombre;
            comprobantePdf.TipoEncabezado = ASReportes.TiposEncabezado.Etiquetas;

            return comprobantePdf;
        }
        private static ASReportes GenerarAcuseCancelacion(ComprobanteCFDI comprobante, out Reporte reporte)
        {
            ASReportes comprobantePdf;

            reporte = new Reporte();

            // Preparar documento PDF
            comprobantePdf = new ASReportes(ASReportes.TiposDocumento.PDF);
            comprobantePdf.ReportePDFConfig.EncabezadoTop = comprobantePdf.ReportePDFConfig.ReporteMargen + 20;
            comprobantePdf.ReportePDFConfig.EncabezadoLeft = comprobantePdf.ReportePDFConfig.ReporteMargen;
            comprobantePdf.ReportePDFConfig.DetalleTitulosTop = comprobantePdf.ReportePDFConfig.EncabezadoTop + 130;
            comprobantePdf.ReportePDFConfig.DetalleTop = comprobantePdf.ReportePDFConfig.DetalleTitulosTop + 20;
            comprobantePdf.Titulo = "ACUSE DE CANCELACION DE CFDI";
            comprobantePdf.TipoEncabezado = ASReportes.TiposEncabezado.Etiquetas;

            return comprobantePdf;
        }
        public static void CrearPDFDefault(ComprobanteCFDI comprobante, string filePath)
        {
            Reporte reporte;
            GenerarPDF(comprobante, out reporte).GenerarReporte(reporte, filePath, guardar: true);
        }
        public static MemoryStream AbrirPDFDefault(ComprobanteCFDI comprobante)
        {
            Reporte reporte;
            return GenerarPDF(comprobante, out reporte).GenerarReporteStream(reporte);
        }
        public static MemoryStream AbrirAcuseCancelacionDefault(ComprobanteCFDI comprobante)
        {
            Reporte reporte;
            return GenerarAcuseCancelacion(comprobante, out reporte).GenerarReporteStream(reporte);
        }

        public static EstatusUUID ProcesarEstatusUUID(string estatus)
        {
            if (estatus.Length == 0)
                throw new ASSafeMessageException("Estatus de UUID no obtenido");
            if (estatus == "TestMode")
                return EstatusUUID.TestMode;
            else if (estatus.Contains("No Encontrado"))
                return EstatusUUID.NoEncontrado;
            else if (estatus.Contains("No Cancelable"))
                return EstatusUUID.VigenteNoCancelable;
            else if (estatus.Contains("En proceso"))
                return EstatusUUID.EnProceso;
            else if (estatus.Contains("Vigente"))
                if (estatus.Contains("Solicitud rechazada"))
                    return EstatusUUID.Rechazado;
                else if (estatus.Contains("Cancelable sin aceptación"))
                    return EstatusUUID.VigenteSinAceptacion;
                else
                    return EstatusUUID.VigenteConAceptacion;
            else
                return EstatusUUID.Cancelado;
        }

        public static List<CatalogoSAT> GetListaTipoRelacionByTipoComprobante(ComprobanteCFDI comprobante, bool agregarVacio = false)
        {
            return GetListaTipoRelacionByTipoComprobante(comprobante.TipoComprobante, agregarVacio);
        }
        public static List<CatalogoSAT> GetListaTipoRelacionByTipoComprobante(string tipoComprobante, bool agregarVacio = false)
        {
            List<CatalogoSAT> tiposRelacion;

            tiposRelacion = CatTipoRelacion.GetCatalogo(agregarVacio);
            switch (tipoComprobante)
            {
                case Constants.TiposComprobante.Ingreso:
                    tiposRelacion = tiposRelacion.FindAll(tr => string.IsNullOrEmpty(tr.Clave) || tr.Clave == "01" || tr.Clave == "02" || tr.Clave == "03" || tr.Clave == "04" || tr.Clave == "06" || tr.Clave == "07");
                    break;
                case Constants.TiposComprobante.Egreso:
                    tiposRelacion = tiposRelacion.FindAll(tr => string.IsNullOrEmpty(tr.Clave) || tr.Clave == "01" || tr.Clave == "03" || tr.Clave == "04" || tr.Clave == "06" || tr.Clave == "07");
                    break;
                case Constants.TiposComprobante.Pago:
                    tiposRelacion = tiposRelacion.FindAll(tr => string.IsNullOrEmpty(tr.Clave) || tr.Clave == "01" || tr.Clave == "02" || tr.Clave == "03" || tr.Clave == "04");
                    break;
                case Constants.TiposComprobante.Nomina:
                    tiposRelacion = tiposRelacion.FindAll(tr => string.IsNullOrEmpty(tr.Clave) || tr.Clave == "01" || tr.Clave == "02" || tr.Clave == "03" || tr.Clave == "04");
                    break;
                case Constants.TiposComprobante.Traslado:
                    tiposRelacion = tiposRelacion.FindAll(tr => string.IsNullOrEmpty(tr.Clave) || tr.Clave == "01" || tr.Clave == "02" || tr.Clave == "03" || tr.Clave == "04" || tr.Clave == "05");
                    break;
            }

            return tiposRelacion;
        }

        public static Cliente GetClientePublicoGeneral(Empresa empresa)
        {
            Cliente clientePublicoGeneral;
            List<Cliente> listaClientes;

            if (empresa == null || empresa.ID == -1)
                return null;

            clientePublicoGeneral = new Cliente();

            listaClientes = Cliente.GetList(empresa.ID);
            clientePublicoGeneral = listaClientes.Where(c => c.RFC == "XAXX010101000" && c.NombreFiscal == "PUBLICO EN GENERAL").FirstOrDefault();

            return clientePublicoGeneral;
        }
        public static Cliente CrearClientePublicoGeneral(Empresa empresa)
        {
            Cliente clientePublicoGeneral;
            ClienteConfigCFDI clienteConfigCFDI;

            if (empresa == null || empresa.ID == -1)
                return null;

            clientePublicoGeneral = GetClientePublicoGeneral(empresa);
            if (clientePublicoGeneral == null || clientePublicoGeneral.ID == -1)
            {
                clientePublicoGeneral = new Cliente();
                clientePublicoGeneral.EmpresaID = empresa.ID;
                clientePublicoGeneral.RFC = "XAXX010101000";
                clientePublicoGeneral.Nombre = "PUBLICO EN GENERAL";
                clientePublicoGeneral.NombreFiscal = "PUBLICO EN GENERAL";
                clientePublicoGeneral.TipoPersona = "F";
                clientePublicoGeneral.Save();

                clienteConfigCFDI = clientePublicoGeneral.ConfigCFDI();
                clienteConfigCFDI.RegimenFiscal = "616";
                clienteConfigCFDI.UsoCFDI = "S01";
                clienteConfigCFDI.Save();
            }

            return clientePublicoGeneral;
        }

        private static void LogPACMessage(params string[] messages)
        {
            if (messages != null && messages.Count() > 0 && ASUtilities.GetAppSetting("LogPACEnabled")?.ToLower() == "true")
            {
                foreach (string msg in messages)
                    AppLog.LogMessage(msg);
            }
        }
        private static void LogPACException(Exception exception)
        {
            Exception innerException;

            if (exception != null && ASUtilities.GetAppSetting("LogPACEnabled")?.ToLower() == "true")
            {
                AppLog.LogErrorMessage(exception.Message);

                innerException = exception.InnerException;
                while (innerException != null)
                {
                    AppLog.LogErrorMessage(exception.InnerException.Message);
                    innerException = innerException.InnerException;
                }
            }
        }
    }
}
