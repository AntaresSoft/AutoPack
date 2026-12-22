using ERPAutoPack.DataObjects.ASEntities;
using System.Collections.Generic;

namespace ASWebFramework
{
    public static class LocalConstants
    {
        public abstract class EmpresaSession
        {
            public const string EmpresaID = "EmpresaID";
            public const string EmpresaNombre = "EmpresaNombre";
            public const string EmpresaLogo = "EmpresaLogo";
        }

        public static class LocationsAndPaths
        {
            public const string CompanyLogoPath = "/resources/images/yourLogoHere.png";
            public const string ImportTemplatesDirectory = "/ImportTemplates/";

            public const string PageConfiguracionInicial = "/configuracion_inicial.aspx";
            public const string PageSeleccionarEmpresa = "/seleccionar_empresa.aspx";
            public const string PageConfiguracionEmpresa = "/configuration/empresa.aspx";

            public const string PDFTemplatesDirectory = "/resources/templates/";
        }

        public static class AppSettings
        {
            public const string testMode = "testMode";
            public const string generarTimbre = "generarTimbre";
            public const string timbreWSPrueba = "timbreWSPrueba";
        }

        public static class SysConfigKeys
        {
            public const string FechaProcesosDiarios = "FechaProcesosDiarios";
        }

        public static class SettingsKeys
        {
            public const string EmpresaPrincipalID = "EmpresaPrincipalID";

            public static class ConfigEmpresa
            {
            }

            public static class Notificaciones
            {
                public const string DiasVencimientoPago = "NotDiasVencimientoPago";
            }

            public static class Almacenes
            {
                public const string Principal = "AlmacenPrincipalID";
            }

            public class TimbradoCfdi
            {
                public const string SaldoTimbresAviso = "SaldoTimbresAviso";
            }
        }

        public static class SecuritySpecialOptions
        {
            public const string InventarioAjustes = "InventarioAjustes";
        }

        public static class FolderNames
        {
            public const string ArchivosAdjuntos = "archivos_adjuntos";
            public const string ArchivosCotizaciones = ArchivosAdjuntos + "/cotizaciones";
            public const string ArchivosOrdenesCompra = ArchivosAdjuntos + "/ordenesCompra";
            public const string ArchivosRemisiones = ArchivosAdjuntos + "/remisiones";
            public const string ArchivosCuentasPagar = ArchivosAdjuntos + "/cuentasPagar";
            public const string ArchivosGastos = ArchivosAdjuntos + "/gastos";
            public const string ArchivosOportunidades = ArchivosAdjuntos + "/oportunidades";
        }

        public static class PaisesClaves
        {
            public const string Mexico = "MEX";
            public const string EstadosUnidos = "USA";
        }

        public static class MonedasClaves
        {
            public const string PesosMexicanos = "MXN";
            public const string DolaresAmericanos = "USD";
        }

        public static class ReportNames
        {
        }
        public static class ReportTitles
        {
        }

        public static class CorreosDefinidos
        {
        }

        public static class TerminosCondiciones
        {
            public static Dictionary<string, string> Areas => new Dictionary<string, string>() {
                { "", "" },
                //{ new Cotizacion().TermCondAreaCode, "Cotizaciones" },
                //{ new OrdenCompra().TermCondAreaCode, "Ordenes Compra" },
                { new Factura(ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.None).TermCondAreaCode, "Invoices" }
            };
        }

        public static class MIMETypes
        {
            public const string Txt = "text/plan";
            public const string Csv = "text/csv";
            public const string Pdf = "application/pdf";
            public const string Word = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            public const string Excel = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        }

        public static class Templates
        {
            public const string CotizacionAdicional = "cotizacion_adicional.pdf";
            public const string CotizacionAdicionalUSA = "cotizacion_adicional_usa.pdf";
        }
    }
}