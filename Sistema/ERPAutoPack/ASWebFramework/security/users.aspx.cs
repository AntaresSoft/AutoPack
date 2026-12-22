using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using ASWebFramework.FrameworkConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.security
{
    public partial class users : System.Web.UI.Page
    {
        #region Private Properties
        private int UserID
        {
            get => Convert.ToInt32(ViewState["UserID"] ?? -1);
            set => ViewState.Add("UserID", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            Security.GetPermission();

            ClearMessages();
            HidePanels();
            if (!IsPostBack)
            {
                PageInitialization();
                ReadDataSources();
                ReadAllUsers();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            ClearUserFields();

            pnlUserData.Visible = true;
            ddlRoles.Focus();
        }

        protected void btnSaveUser_Click(object sender, EventArgs e)
        {
            if (SaveUser())
                ReadAllUsers();
            else
                pnlUserData.Visible = true;
        }

        protected void btnDeleteUser_Click(object sender, EventArgs e)
        {
            pnlUserData.Visible = true;
            MessageBox.ShowDialog("DeleteUser", "¿Deseas borrar este usuario?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
        }

        protected void lbtnUserPasswordReset_Click(object sender, EventArgs e)
        {
            MessageBox.Value = UserID.ToString();
            MessageBox.ShowDialog("PasswordReset", "¿Deseas resetear el password de este usuario?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            pnlUserData.Visible = true;
        }

        protected void lbtnUserLogout_Click(object sender, EventArgs e)
        {
            MessageBox.Value = UserID.ToString();
            MessageBox.ShowDialog("UserLogout", "¿Deseas forzar el log out de este usuario?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            pnlUserData.Visible = true;
        }

        protected void ASPageControlUsers_PageChanged(object sender, EventArgs e)
        {
            ReadAllUsers();
        }

        protected void dlstUsers_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int user_id;

            user_id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    if (ReadUser(user_id))
                        pnlUserData.Visible = true;
                    break;
                case "PasswordReset":
                    MessageBox.Value = user_id.ToString();
                    MessageBox.ShowDialog("PasswordReset", "¿Deseas resetear el password de este usuario?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
                    break;
            }
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
            {
                switch (MessageBox.Type)
                {
                    case "OpenUserPanel":
                        pnlUserData.Visible = true;
                        break;
                    case "UserLogout":
                        UserLogout(Convert.ToInt32(MessageBox.Value));
                        pnlUserData.Visible = true;
                        break;
                    case "DeleteUser":
                        if (DeleteUser(UserID))
                            ReadAllUsers();
                        else
                            pnlUserData.Visible = true;
                        break;
                    case "PasswordReset":
                        ResetUserPassword(Convert.ToInt32(MessageBox.Value));
                        break;
                }
            }
            else if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.No)
            {
                switch (MessageBox.Type)
                {
                    case "UserLogout":
                        pnlUserData.Visible = true;
                        break;
                }
            }
        }
        #endregion

        #region Private Methods
        private void PageInitialization()
        {
            SysConfig sysConfig;

            try
            {
                sysConfig = new SysConfig();

                lbtnUserLogout.Visible = SysConfigs.EnableKillUsersSession &&
                    new SysUser(UserInfo.UserID).Role.Admin;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred on page initialization process"));
            }
        }

        private void ClearMessages()
        {
            lblErrorMessageUserData.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlUserData.Visible = false;
                pnlPasswordReset.Visible = false;
            }
        }

        private void ShowErrorMessageBox(string message, string messageType = null)
        {
            MessageBox.ShowDialog(messageType, message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
        }

        private void ReadDataSources()
        {
            try
            {
                ddlRoles.DataSource = SysRole.GetList(true).OrderBy(r => r.Name);
                ddlRoles.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void ClearUserFields()
        {
            UserID = -1;
            ddlRoles.SelectedIndex = 0;
            divUserAppAdmin.Visible = false;
            txbUser.Text = "";
            txbUserName.Text = "";
            txbEmail.Text = "";
            lblUserDateLastLogin.Text = "-";
            chbUserActive.Checked = true;
            chbUserActive.Visible = false;
            lblNewPassword.Text = "";

            ddlRoles.Enabled = true;
            lblUserAddEditTitle.Text = "Agregar";
            btnSaveUser.Text = "Agregar";
            btnDeleteUser.Visible = false;
            btnDeleteUser.Enabled = true;
            lbtnUserPasswordReset.Visible = false;
        }

        private void ReadAllUsers()
        {
            List<SysUser> users;

            try
            {
                users = SysUser.GetList(onlyActive: false).OrderBy(u => u.Username).ToList();

                ASPageControlUsers.SetDataSource(users);
                dlstUsers.DataSource = ASPageControlUsers.DataSource;
                dlstUsers.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to retrieve users list"));
            }
        }

        private bool ReadUser(int userId)
        {
            SysUser user;

            try
            {
                user = new SysUser(userId);
                if (user.NotSet)
                    throw new ASSafeMessageException("Usuario no encontrado");
                else
                {
                    ClearUserFields();

                    UserID = user.ID;
                    if (ddlRoles.Items.FindByValue(Convert.ToString(user.RoleID)) != null)
                        ddlRoles.SelectedValue = Convert.ToString(user.RoleID);
                    divUserAppAdmin.Visible = user.AppAdmin;
                    txbUser.Text = user.Username;
                    txbUserName.Text = user.Name;
                    txbEmail.Text = user.Email;
                    lblUserDateLastLogin.Text = user.DateLastLogin == null ? "-" : FrameworkUtilities.DateTimeStringFormat(user.DateLastLogin.Value);
                    chbUserActive.Checked = user.Active;
                    chbUserActive.Visible = true;
                    chbUserActive.Enabled = !user.SysOwner && !user.AppAdmin;

                    ddlRoles.Enabled = !user.AppAdmin;
                    lblUserAddEditTitle.Text = "Editar";
                    btnSaveUser.Text = "Guardar";
                    btnDeleteUser.Visible = true;
                    btnDeleteUser.Enabled = !user.AppAdmin;
                    lbtnUserPasswordReset.Visible = true;
                    pnlUserData.Visible = true;

                    return true;
                }
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read user"));
            }

            return false;
        }

        private bool SaveUser()
        {
            bool newUser;
            SysUser user;

            try
            {
                newUser = UserID == -1;

                if (UserID == -1)
                {
                    user = new SysUser();
                    user.AppRoleID = Security.GetAppRoleIDUser();
                }
                else
                    user = new SysUser(UserID);

                user.RoleID = ddlRoles.SelectedValue == "-1" ? null : (Int32?)Convert.ToInt32(ddlRoles.SelectedValue);
                user.Username = txbUser.Text;
                user.Name = txbUserName.Text;
                user.Email = txbEmail.Text;
                user.Active = chbUserActive.Checked;
                user.Save();

                if (newUser)
                {
                    GlobalConfigs.NewUserConfiguration(user);
                    ResetUserPassword(user.ID);
                }

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message, "OpenUserPanel");
            }
            catch (Exception e)
            {
                lblErrorMessageUserData.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to save the user");
            }

            return false;
        }

        private bool DeleteUser(int userId)
        {
            try
            {
                SysUser.Delete(userId);
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message, "OpenUserPanel");
            }
            catch (Exception e)
            {
                lblErrorMessageUserData.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to delete user");
            }

            return false;
        }

        private void ResetUserPassword(int userId)
        {
            try
            {
                lblNewPassword.Text = SysUser.ResetPassword(userId);
                pnlPasswordReset.Visible = true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to reset user password"));
            }
        }

        private void UserLogout(int userId)
        {
            try
            {
                Security.LogoutUser(new SysUser(userId).Username);
                MessageBox.ShowDialog("OpenUserPanel", "User has been forced to log out");
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message, "OpenUserPanel");
            }
            catch (Exception e)
            {
                lblErrorMessageUserData.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to force user to log off");
            }
        }
        #endregion
    }
}