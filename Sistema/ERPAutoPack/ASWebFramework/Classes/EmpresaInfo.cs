using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Web;
using System.Web.UI;

namespace ASWebFramework
{
    public class EmpresaInfo
    {
        #region Private Properties
        private static HttpContext CurrentContext => HttpContext.Current;
        private static Page CurrentPage => (Page)CurrentContext.Handler;
        #endregion

        public static int EmpresaID
        {
            get
            {
                try
                {
                    if (!String.IsNullOrEmpty(UserInfo.Username) && !String.IsNullOrEmpty(Convert.ToString(CurrentPage.Session[LocalConstants.EmpresaSession.EmpresaID])))
                        return Convert.ToInt32(CurrentPage.Session[LocalConstants.EmpresaSession.EmpresaID]);
                    else
                    {
                        EmpresaID = -1;
                        return -1;
                    }
                }
                catch
                {
                    return -1;
                }
            }
            private set
            {
                CurrentPage.Session.Add(LocalConstants.EmpresaSession.EmpresaID, value);
            }
        }
        public static string EmpresaNombre
        {
            get
            {
                try
                {
                    if (string.IsNullOrEmpty(UserInfo.Username) || EmpresaID == -1)
                        return null;
                    else if (!string.IsNullOrEmpty(Convert.ToString(CurrentPage.Session[LocalConstants.EmpresaSession.EmpresaNombre])))
                        return Convert.ToString(CurrentPage.Session[LocalConstants.EmpresaSession.EmpresaNombre]);
                    else
                    {
                        SetEmpresaSessionValues(new Empresa(EmpresaID));
                        return EmpresaNombre;
                    }
                }
                catch
                {
                    return null;
                }
            }
            private set
            {
                CurrentPage.Session.Add(LocalConstants.EmpresaSession.EmpresaNombre, value);
            }
        }
        public static string EmpresaLogo
        {
            get
            {
                string logo;

                try
                {
                    if (string.IsNullOrEmpty(UserInfo.Username) || EmpresaID == -1)
                        return null;
                    else if (!string.IsNullOrEmpty(Convert.ToString(CurrentPage.Session[LocalConstants.EmpresaSession.EmpresaLogo])))
                        logo = Convert.ToString(CurrentPage.Session[LocalConstants.EmpresaSession.EmpresaLogo]);
                    else
                    {
                        SetEmpresaSessionValues(new Empresa(EmpresaID));
                        logo = EmpresaLogo;
                    }

                    if (string.IsNullOrEmpty(logo) || logo == "NA")
                        logo = null;
                }
                catch
                {
                    return null;
                }

                return logo;
            }
            private set
            {
                CurrentPage.Session.Add(LocalConstants.EmpresaSession.EmpresaLogo, !string.IsNullOrEmpty(value?.Trim()) ? value.Trim() : "NA");
            }
        }
        public static int EmpresaPrincipalID => SysSetting.GetSettingValueByKey<int>(LocalConstants.SettingsKeys.EmpresaPrincipalID, -1);

        public static int GetEmpresaSeleccionadaID(bool redirect = true)
        {
            int empresa_id = EmpresaID;

            if (empresa_id == -1 && redirect)
                CurrentPage.Response.Redirect(FrameworkUtilities.SetReturnUrl(LocalConstants.LocationsAndPaths.PageSeleccionarEmpresa));

            return empresa_id;
        }
        public static void SetEmpresaSessionValues(Empresa empresa)
        {
            EmpresaID = empresa.ID;
            EmpresaNombre = empresa.Nombre;
            EmpresaLogo = empresa.LogoPath;
        }
    }
}