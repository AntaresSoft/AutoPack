using AntaresSoft.ASWebFrameworkLib;
using System;

namespace ASWebFramework
{
    public partial class logout : System.Web.UI.Page
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            Navigation.Logout();
        }
        #endregion
    }
}