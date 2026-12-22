using AntaresSoft.ASWebFrameworkLib;
using System;

namespace ASWebFramework
{
    public partial class login : System.Web.UI.Page
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();

            Navigation.LoginPageValidation();
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string loginErrorMsg;

            try
            {
                if (Navigation.Login(txbUsername.Text, txbPassword.Text, false, out loginErrorMsg))
                {
                    Helper.CorrerProcesosDiarios();
                }
                else
                {
                    lblErrorMessage.Text = loginErrorMsg;
                    txbPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(ex, "An error has occurred when trying to log in");
                txbUsername.Focus();
            }
        }
        #endregion

        #region Methods
        private void ClearMessages()
        {
            lblErrorMessage.Text = "";
        }
        #endregion
    }
}