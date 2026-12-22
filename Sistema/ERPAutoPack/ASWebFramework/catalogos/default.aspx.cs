using AntaresSoft.ASWebFrameworkLib;
using System;
using System.Web.UI;

namespace ASWebFramework.catalogos
{
    public partial class _default : System.Web.UI.Page
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            Security.GetPermission();
        }

        protected void ibtnHome_Click(object sender, ImageClickEventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.Home);
        }
        #endregion
    }
}