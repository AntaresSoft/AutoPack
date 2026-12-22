using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using AntaresSoft.Modulos;
using ASWebFramework.UserControls.FrameworkControls;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.UI;

namespace ASWebFramework
{
    public static class Helper
    {
        private class WorkerState
        {
            public HttpContext HttpContextReference { get; set; }
        }

        #region Private Properties
        private static HttpContext CurrentContext => HttpContext.Current;
        private static Page CurrentPage => (Page)CurrentContext.Handler;
        #endregion

        public static void SetMenuNotificaciones(AppMenuControl appMenuControl)
        {
            int notificacionCount;

            if (Notificaciones.FacturasVencimientoPago(EmpresaInfo.EmpresaID, out notificacionCount))
                appMenuControl.SetNotificationCount(notificacionCount, "OperRepFacturasPago");

            if (Notificaciones.CuentasPorPagarVencimientoPago(EmpresaInfo.EmpresaID, out notificacionCount))
                appMenuControl.SetNotificationCount(notificacionCount, "OperCuentasPagar");

            if (Notificaciones.InventarioBajoMinimo(EmpresaInfo.EmpresaID, out notificacionCount))
                appMenuControl.SetNotificationCount(notificacionCount, "InvBajoMinimo");
        }

        public static void CorrerProcesosDiarios()
        {
            bool procesosEjecutados;
            DateTime fechaNotificacion;

            try
            {
                fechaNotificacion = SysConfig.GetConfigValueByKey(LocalConstants.SysConfigKeys.FechaProcesosDiarios, DateTime.MinValue);
                procesosEjecutados = fechaNotificacion.Date == DateTime.Now.Date;
                if (!procesosEjecutados)
                {
                    SysConfig.SetConfigValue(LocalConstants.SysConfigKeys.FechaProcesosDiarios, DateTime.Now.Date.ToString(AppConstants.StringFormats.GenericDateFormat));

                    var state = new WorkerState() { HttpContextReference = CurrentContext };
                    System.Threading.Thread procesosDiarios = new System.Threading.Thread(delegate ()
                    {
                        HttpContext.Current = state.HttpContextReference;
                        try
                        {
                            // Verificar comprobantes pendientes de cancelar
                            foreach (Empresa empresa in Empresa.GetList())
                                ASFacturas.VerificarComprobantesCancelados(empresa.ID);
                        }
                        catch (Exception e)
                        {
                            AppLog.LogException(new ASException("CorrerProcesosDiarios (Thread): Ocurrió un error al intentar correr los procesos diarios", e));
                        }
                    });
                    procesosDiarios.Start();
                }
            }
            catch (Exception e)
            {
                AppLog.LogException(new ASException("CorrerProcesosDiarios: Ocurrió un error al intentar correr los procesos diarios", e));
            }
        }

        public static void RunJavaScript(Page page, string key, string script, bool addScriptTags) => ScriptManager.RegisterStartupScript(page, typeof(Page), key, script, addScriptTags);

        public static void AbrirArchivoPopup(HttpContext context, string path) => context.Response.Write(string.Format("<script>window.open('{0}');</script>", path));
        public static void AbrirArchivoPopup(HttpContext context, int archivo_id)
        {
            Archivo archivo;

            archivo = new Archivo(archivo_id);
            AbrirArchivoPopup(context, archivo.Path);
        }
        public static void BorrarArchivo(string path)
        {
            if (File.Exists(FrameworkUtilities.MapPath(path)))
                File.Delete(FrameworkUtilities.MapPath(path));
        }
        public static void CopiarArchivo(string sourcePath, string destinationPath)
        {
            if (File.Exists(FrameworkUtilities.MapPath(sourcePath)))
                File.Copy(FrameworkUtilities.MapPath(sourcePath), FrameworkUtilities.MapPath(destinationPath));
        }

        public static string FixTextoSaltoLinea(string texto) => texto?.Replace("\n", "<br>");

        public static string GetObjectTypeName(object obj) => string.Format("{0},{1}", obj.GetType().ToString(), obj.GetType().Assembly.FullName);
        public static T GetInstanceOfObjectByTypeName<T>(string objTypeName)
        {
            T newInstanceObj;
            Type objType;

            try
            {
                objType = Type.GetType(objTypeName);
                if (objType == null)
                    throw new ASException(string.Format("Could not create instance of object type {0}", objTypeName));

                newInstanceObj = (T)Activator.CreateInstance(objType);
            }
            catch (ASException e)
            {
                throw e;
            }
            catch (Exception e)
            {
                throw new ASException(string.Format("An error ocurr when trying to create instance of object type: {0}", typeof(T).GetType().Name), e);
            }

            return newInstanceObj;
        }

        public static class AlmacenesIDs
        {
            public static int Principal
            {
                get => SysSetting.GetSettingValueByKey<int>(LocalConstants.SettingsKeys.Almacenes.Principal, -1);
                set
                {
                    SysSetting setting;
                    setting = new SysSetting();
                    setting.SetSettingValueByKey(LocalConstants.SettingsKeys.Almacenes.Principal, value.ToString());
                    setting.Save();
                }
            }
        }

        public static class Facturacion
        {
            public static void SetFacturacionMetodos()
            {
                ASFacturas.ValidarParaTimbrar -= Helper.Facturacion.ValidarParaTimbrar;
                ASFacturas.ValidarParaTimbrar += Helper.Facturacion.ValidarParaTimbrar;

                ASFacturas.AddTimbrado -= Helper.Facturacion.AddTimbrado;
                ASFacturas.AddTimbrado += Helper.Facturacion.AddTimbrado;
            }
            public static bool ValidarParaTimbrar(out string msg)
            {
                bool permitirTimbrarCfdi, servicioTimbradoCfdiActivo, usarSaldoTimbresCfdi;
                int saldoTimbresCfdi;
                SysConfig sysConfig;

                msg = null;

                // Leer configuracion
                sysConfig = new SysConfig();
                permitirTimbrarCfdi = sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.PermitirTimbrarCfdi);
                servicioTimbradoCfdiActivo = sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.ServicioTimbradoCfdiActivo);
                usarSaldoTimbresCfdi = sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.UsarSaldoTimbresCfdi);
                saldoTimbresCfdi = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.SaldoTimbresCfdi, 0);

                if (!permitirTimbrarCfdi)
                    msg = "Servicio de timbrado de CFDI no está configurado para esta cuenta. Contacte al administrador del sistema.";
                else if (!servicioTimbradoCfdiActivo)
                    msg = "El servicio de timbrado de CFDI se encuentra suspendido para esta cuenta. Contacte al administrador del sistema.";
                else if (usarSaldoTimbresCfdi && saldoTimbresCfdi <= 0)
                    msg = "No cuenta con suficiente saldo de timbrados, el CFDI no puede ser timbrado. Contacte al administrador del sistema.";
                else
                    return true;

                return false;
            }
            internal static void AddTimbrado()
            {
                bool usarSaldoTimbresCfdi;
                int mes, timbrados_total, timbrados_mes_actual, timbrados_mes, timbrados_mes_ant, saldoTimbresCfdi;
                SysConfig sysConfig;

                mes = DateTime.Now.Year * 100 + DateTime.Now.Month;

                // Leer configuracion
                sysConfig = new SysConfig();
                usarSaldoTimbresCfdi = sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.UsarSaldoTimbresCfdi);
                timbrados_total = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosTotal, 0);
                timbrados_mes = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosMes, 0);
                timbrados_mes_ant = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosMesAnt, 0);
                timbrados_mes_actual = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosMesActual, 0);
                saldoTimbresCfdi = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.SaldoTimbresCfdi, 0);

                timbrados_total++;
                if (usarSaldoTimbresCfdi)
                {
                    saldoTimbresCfdi--;

                    sysConfig.SetConfigValueByKey(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.SaldoTimbresCfdi, saldoTimbresCfdi.ToString());
                }
                else
                {
                    if (mes != timbrados_mes_actual)
                    {
                        timbrados_mes_actual = mes;
                        timbrados_mes_ant = timbrados_mes;
                        timbrados_mes = 1;
                    }
                    else
                        timbrados_mes++;

                    sysConfig.SetConfigValueByKey(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosMes, timbrados_mes.ToString());
                    sysConfig.SetConfigValueByKey(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosMesAnt, timbrados_mes_ant.ToString());
                    sysConfig.SetConfigValueByKey(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosMesActual, timbrados_mes_actual.ToString());
                }
                sysConfig.SetConfigValueByKey(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosTotal, timbrados_total.ToString());

                sysConfig.Save();
            }
            public static List<string> ValidarTimbrado()
            {
                int saldoTimbresCfdi, saldoTimbresAviso;
                List<string> mensajes;
                SysConfig sysConfig;
                SysSetting setting;
                EmpresaConfigCFDI configCFDI;

                mensajes = new List<string>();
                sysConfig = new SysConfig();
                setting = new SysSetting();

                if (sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.PermitirTimbrarCfdi))
                {
                    if (sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.UsarSaldoTimbresCfdi))
                    {
                        saldoTimbresAviso = setting.GetSettingValue(LocalConstants.SettingsKeys.TimbradoCfdi.SaldoTimbresAviso, 10);
                        saldoTimbresCfdi = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.SaldoTimbresCfdi, 0);
                        if (saldoTimbresCfdi > 0 && saldoTimbresCfdi <= saldoTimbresAviso)
                            mensajes.Add(string.Format("Tu saldo de timbres está por agotarse. Contacta al administrador del sistema.<br /><br /><span style='font-weight: bold;'>Timbres disponibles:</span> <span style='color: #f00'>{0}</span>", saldoTimbresCfdi));
                        else if (saldoTimbresCfdi <= 0)
                            mensajes.Add(string.Format("Tu saldo de timbres se ha agotado. Contacta al administrador del sistema..<br /><br /><span style='font-weight: bold;'>Timbres disponibles:</span> <span style='color: #f00'>{0}</span>", saldoTimbresCfdi));
                    }

                    foreach (Empresa empresa in Empresa.GetList())
                    {
                        configCFDI = empresa.ConfigCFDI();
                        if (!String.IsNullOrEmpty(configCFDI.CSDCertificado))
                            if (configCFDI.CSDFechaF <= DateTime.Now)
                                mensajes.Add(string.Format("Tu Certificado de Sello Digital (CSD) <span style='color: #f00'>ha expirado</span>.<br /><span style='font-weight: bold;'>Empresa:</span> {0}, <span style='font-weight: bold;'>Vencimiento CSD:</span> <span style='color: #f00'>{1}</span>",
                                    empresa.RFC, AppUtilities.GetFechaEspanol(configCFDI.CSDFechaF.Value)));
                            else if (configCFDI.CSDFechaF <= DateTime.Now.Date.AddMonths(1))
                                mensajes.Add(string.Format("Tu Certificado de Sello Digital (CSD) está a punto de expirar.<br /><span style='font-weight: bold;'>Empresa:</span> {0}, <span style='font-weight: bold;'>Vencimiento CSD:</span> <span style='color: #f00'>{1}</span>",
                                    empresa.RFC, AppUtilities.GetFechaEspanol(configCFDI.CSDFechaF.Value)));
                    }
                }

                return mensajes;
            }
        }
    }
}