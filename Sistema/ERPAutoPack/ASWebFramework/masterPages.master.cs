using AntaresSoft.ASWebFrameworkLib.Interfaces;
using System;

namespace ASWebFramework
{
    public partial class masterPages : System.Web.UI.MasterPage, IPageErrorMessage
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                ClearMessages();
            else
                Helper.SetMenuNotificaciones(AppMenuControl);
        }
        #endregion

        #region Methods
        private void ClearMessages()
        {
            lblErrorMessagePage.Text = "";
        }
        public void SetPageErrorMessage(string message)
        {
            lblErrorMessagePage.Text = message;
            
        }
        #endregion
    }
}