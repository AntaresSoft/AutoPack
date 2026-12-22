using AntaresSoft.ASWebFrameworkLib;
using System;
using System.Web.UI;

namespace ASWebFramework.cotizaciones
{
    public partial class _default : System.Web.UI.Page
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            Security.GetPermission();
            if (!IsPostBack)
                Helper.SetMenuNotificaciones(AppMenuControl);
        }

        protected void ibtnHome_Click(object sender, ImageClickEventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.Home);
        }
        #endregion
    }
}