using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using System;

namespace ASWebFramework
{
    public partial class user_setup : System.Web.UI.Page
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();

            if (!IsPostBack)
            {
                lblUsername.Text = UserInfo.Username;
                txbPassword.Focus();
            }
        }

        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            ResetPassword();
        }

        protected void ASMessageBox_ButtonClick(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.Home);
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessagePassword.Text = "";
        }

        private void ResetPassword()
        {
            try
            {
                SysUser.ChangePassword(UserInfo.UserID, txbPassword.Text);
                ASMessageBox.ShowDialog("Tu password ha sido guardado");
            }
            catch (Exception e)
            {
                lblErrorMessagePassword.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to save new password");
            }
        }
        #endregion
    }
}