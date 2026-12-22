using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using ASWebFramework.FrameworkConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.admin
{
    public partial class users : System.Web.UI.Page
    {
        #region Private Properties
        private int UserID
        {
            get => Convert.ToInt32(ViewState["UserID"] ?? -1);
            set => ViewState.Add("UserID", value);
        }
        private int RoleID
        {
            get => Convert.ToInt32(ViewState["RoleID"] ?? -1);
            set => ViewState.Add("RoleID", value);
        }
        private List<string> GridRetrived
        {
            get
            {
                if (ViewState["GridRetrived"] == null)
                    GridRetrived = new List<string>();

                return (List<string>)ViewState["GridRetrived"];
            }
            set => ViewState.Add("GridRetrived", value);
        }
        private List<Permissions.Option> OptionsList
        {
            get
            {
                if (ViewState["OptionsList"] == null)
                    OptionsList = new List<Permissions.Option>();

                return (List<Permissions.Option>)ViewState["OptionsList"];
            }
            set => ViewState.Add("OptionsList", value);
        }
        private List<Permissions.Option> PermissionsList
        {
            get
            {
                if (ViewState["PermissionsList"] == null)
                    PermissionsList = new List<Permissions.Option>();

                return (List<Permissions.Option>)ViewState["PermissionsList"];
            }
            set => ViewState.Add("PermissionsList", value);
        }
        protected bool ShowRoleAccess
        {
            get
            {
                if (ViewState["ShowRoleAccess"] == null)
                    ShowRoleAccess = false;

                return Convert.ToBoolean(ViewState["ShowRoleAccess"]);
            }
            set => ViewState.Add("ShowRoleAccess", value);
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
                ReadDataSources();
                SelectPanel("Users");
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            ClearUserFields();
            ClearRoleFields();

            switch (Tabs.SelectedLabel)
            {
                case "Users":
                    pnlUserData.Visible = true;
                    rbtnlAppRole.Focus();
                    break;
                case "Roles":
                    pnlRoleData.Visible = true;
                    txbRoleName.Focus();
                    break;
                case "Permissions":
                    break;
            }
        }

        protected void rbtnlAppRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            divUserRole.Visible = rbtnlAppRole.SelectedValue == Constants.AppRoles.RoleUser;
            if (ddlRoles.Items.Count > 0)
                ddlRoles.SelectedIndex = 0;

            pnlUserData.Visible = true;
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
            MessageBox.ShowDialog("DeleteUser", "Do you want to delete this user?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
        }

        protected void lbtnUserPasswordReset_Click(object sender, EventArgs e)
        {
            MessageBox.Value = UserID.ToString();
            MessageBox.ShowDialog("PasswordReset", "Do you want to reset this user's password?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            pnlUserData.Visible = true;
        }

        protected void lbtnUserLogout_Click(object sender, EventArgs e)
        {
            MessageBox.Value = UserID.ToString();
            MessageBox.ShowDialog("UserLogout", "Do you want to to force this user to log out?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            pnlUserData.Visible = true;
        }

        protected void lbtnSetAppAdmin_Click(object sender, EventArgs e)
        {
            SetUserAsAppAdmin();
            pnlUserData.Visible = true;
        }

        protected void btnSaveRole_Click(object sender, EventArgs e)
        {
            if (SaveRole())
            {
                ReadAllRoles();
                ReadAllUsers();
                ReadDataSourcesRoles();
            }
            else
                pnlRoleData.Visible = true;
        }

        protected void btnDeleteRole_Click(object sender, EventArgs e)
        {
            pnlRoleData.Visible = true;
            MessageBox.ShowDialog("DeleteRole", "Do you want to delete this role?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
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
                    MessageBox.ShowDialog("PasswordReset", "Do you want to reset this user's password?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
                    break;
            }
        }

        protected void ASPageControlRoles_PageChanged(object sender, EventArgs e)
        {
            ReadAllRoles();
        }

        protected void dlstRoles_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int role_id;

            role_id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    if (ReadRole(role_id))
                        pnlRoleData.Visible = true;
                    break;
            }
        }

        protected void rbtnlPermissionsBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            divPermissionsByRole.Visible = rbtnlPermissionsBy.SelectedValue == "Role";
            divPermissionsByUser.Visible = rbtnlPermissionsBy.SelectedValue == "User";

            ddlPermissionsRoles.SelectedIndex = 0;
            ddlPermissionsUsers.SelectedIndex = 0;

            GetPermissions();
        }

        protected void ddlPermissionsBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetPermissions();
        }

        protected void btnSavePermissions_Click(object sender, EventArgs e)
        {
            if (SavePermissions())
            {
                GetPermissions();
                MessageBox.ShowDialog("Permissions have been saved successfully");
            }
        }

        protected void btnResetPermissions_Click(object sender, EventArgs e)
        {
            GetPermissions();
        }

        protected void btnDefaultPermissions_Click(object sender, EventArgs e)
        {
            SetDefaultPermissions();
        }

        protected void btnDenyAllowAll_Click(object sender, EventArgs e)
        {
            DenyAllowAll(((Button)sender).CommandName == "Allow");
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
                    case "SetAppAdmin":
                        SetUserAsAppAdmin(false);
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
                    case "OpenRolePanel":
                        pnlRoleData.Visible = true;
                        break;
                    case "DeleteRole":
                        if (DeleteRole(RoleID))
                        {
                            ReadAllRoles();
                            ReadAllUsers();
                            ReadDataSourcesRoles();
                        }
                        else
                            pnlRoleData.Visible = true;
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
                    case "SetAppAdmin":
                        SetUserAsAppAdmin(false, false);
                        pnlUserData.Visible = true;
                        break;
                }
            }
            else if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Cancel)
            {
                switch (MessageBox.Type)
                {
                    case "SetAppAdmin":
                        pnlUserData.Visible = true;
                        break;
                }
            }
        }

        protected void Tabs_Selected(object sender, EventArgs e)
        {
            SelectPanel(Tabs.SelectedLabel);
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageUserData.Text = "";
            lblErrorMessageRoleData.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlUserData.Visible = false;
                pnlPasswordReset.Visible = false;
                pnlRoleData.Visible = false;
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
                Tabs.Clear();
                Tabs.AddTabs("Users", "Roles", "Permissions");

                rbtnlAppRole.Items.Clear();
                rbtnlAppRole.Items.Add(new ListItem("App User", Constants.AppRoles.RoleUser));
                rbtnlAppRole.Items.Add(new ListItem("System Administrator", Constants.AppRoles.RoleAdministrator));
                rbtnlAppRole.Items.Add(new ListItem("Services", Constants.AppRoles.RoleServices));

                ReadDataSourcesUsers();
                ReadDataSourcesRoles();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }
        private void ReadDataSourcesUsers()
        {
            ddlPermissionsUsers.DataSource = SysUser.GetListAdmin(UserInfo.UserID, true).OrderBy(u => u.Name);
            ddlPermissionsUsers.DataBind();
        }
        private void ReadDataSourcesRoles()
        {
            var roles = SysRole.GetList(true).OrderBy(r => r.Name);

            ddlRoles.DataSource = roles;
            ddlRoles.DataBind();

            ddlPermissionsRoles.DataSource = roles;
            ddlPermissionsRoles.DataBind();
        }

        private void SelectPanel(string tabLabel)
        {
            divPanelUsers.Visible = false;
            divPanelRoles.Visible = false;
            divPanelPermissions.Visible = false;

            switch (tabLabel)
            {
                case "Users":
                    divPanelUsers.Visible = true;
                    if (!GridRetrived.Any(gr => gr == "Users"))
                        ReadAllUsers();
                    break;
                case "Roles":
                    divPanelRoles.Visible = true;
                    if (!GridRetrived.Any(gr => gr == "Roles"))
                        ReadAllRoles();
                    break;
                case "Permissions":
                    divPanelPermissions.Visible = true;
                    if (!GridRetrived.Any(gr => gr == "Permissions"))
                        ReadAllPermissionOptions();
                    GetPermissions();
                    break;
            }
        }

        private void ClearUserFields()
        {
            UserID = -1;
            rbtnlAppRole.SelectedValue = Constants.AppRoles.RoleUser;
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
            rbtnlAppRole.Enabled = true;
            divUserRole.Visible = true;
            lblUserAddEditTitle.Text = "Add";
            btnSaveUser.Text = "Add";
            lbtnSetAppAdmin.Visible = false;
            btnDeleteUser.Visible = false;
            btnDeleteUser.Enabled = true;
            lbtnUserPasswordReset.Visible = false;
        }

        private void ReadAllUsers()
        {
            List<SysUser> users;

            try
            {
                users = SysUser.GetListAdmin(UserInfo.UserID, onlyActive: false, showSysOwner: true).OrderBy(u => u.AppRoleID).ThenBy(u => u.Username).ToList();

                ASPageControlUsers.SetDataSource(users);
                dlstUsers.DataSource = ASPageControlUsers.DataSource;
                dlstUsers.DataBind();

                if (!GridRetrived.Any(gr => gr == "Users"))
                    GridRetrived.Add("Users");

                ReadDataSourcesUsers();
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
                    throw new ASSafeMessageException("User not found");
                else if (user.SysOwner)
                    throw new ASSafeMessageException("Administrator user cannot be modified");
                else
                {
                    ClearUserFields();

                    UserID = user.ID;
                    rbtnlAppRole.SelectedValue = user.AppRole.Name;
                    divUserRole.Visible = rbtnlAppRole.SelectedValue == Constants.AppRoles.RoleUser;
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
                    rbtnlAppRole.Enabled = false;
                    lblUserAddEditTitle.Text = "Edit";
                    btnSaveUser.Text = "Save";
                    lbtnSetAppAdmin.Visible = rbtnlAppRole.SelectedValue == Constants.AppRoles.RoleUser && user.Role.Admin;
                    lbtnSetAppAdmin.Enabled = !user.AppAdmin;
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
                    user.AppRoleID = rbtnlAppRole.SelectedValue == "User" ? Security.GetAppRoleIDUser() :
                        rbtnlAppRole.SelectedValue == "Administrator" ? Security.GetAppRoleIDAdministrator() :
                        Security.GetAppRoleIDServices();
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

        private void SetUserAsAppAdmin(bool validateExists = true, bool replaceCurrentAppAdmin = true)
        {
            try
            {
                if (validateExists && SysUser.GetList().Any(u => u.AppAdmin))
                    MessageBox.ShowDialog("SetAppAdmin", "An Application Administrator User already exists. Do you want to replace it?",
                        AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNoCancel);
                else
                {
                    SysUser.SetAsAppAdmin(UserID, replaceCurrentAppAdmin);

                    ReadUser(UserID);
                    ReadAllUsers();
                    MessageBox.ShowDialog("OpenUserPanel", "User has been set as Application Administrator");
                }
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message, "OpenUserPanel");
            }
            catch (Exception e)
            {
                lblErrorMessageUserData.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to set user as Application Administrator");
            }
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

        private void ClearRoleFields()
        {
            RoleID = -1;
            divRoleAdmin.Visible = false;
            txbRoleName.Text = "";

            lblRoleAddEditTitle.Text = "Add";
            btnSaveRole.Text = "Add";
            btnDeleteRole.Visible = false;
            btnDeleteRole.Enabled = true;
        }

        private void ReadAllRoles()
        {
            List<SysRole> roles;

            try
            {
                roles = SysRole.GetList().OrderBy(r => r.Name).ToList();

                ASPageControlRoles.SetDataSource(roles);
                dlstRoles.DataSource = ASPageControlRoles.DataSource;
                dlstRoles.DataBind();

                if (!GridRetrived.Any(gr => gr == "Roles"))
                    GridRetrived.Add("Roles");
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to retrieve roles list"));
            }
        }

        private bool ReadRole(int roleId)
        {
            SysRole role;

            try
            {
                role = new SysRole(roleId);
                if (role.NotSet)
                    throw new ASSafeMessageException("Role not found");
                else
                {
                    ClearRoleFields();

                    RoleID = role.ID;
                    divRoleAdmin.Visible = role.Admin;
                    txbRoleName.Text = role.Name;

                    lblRoleAddEditTitle.Text = "Edit";
                    btnSaveRole.Text = "Save";
                    btnDeleteRole.Visible = true;
                    btnDeleteRole.Enabled = !role.Admin;
                    pnlRoleData.Visible = true;

                    return true;
                }
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read role"));
            }

            return false;
        }

        private bool SaveRole()
        {
            SysRole role;

            try
            {
                if (RoleID == -1)
                    role = new SysRole();
                else
                    role = new SysRole(RoleID);

                role.Name = txbRoleName.Text;
                role.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message, "OpenRolePanel");
            }
            catch (Exception e)
            {
                lblErrorMessageRoleData.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to save the role");
            }

            return false;
        }

        private bool DeleteRole(int roleId)
        {
            try
            {
                SysRole.Delete(roleId);
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message, "OpenRolePanel");
            }
            catch (Exception e)
            {
                lblErrorMessageRoleData.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to delete role");
            }

            return false;
        }

        private void ReadAllPermissionOptions()
        {
            try
            {
                // Get options list (no permissions)
                OptionsList = Permissions.GetAllOptionsAdmin(UserInfo.UserID);

                if (!GridRetrived.Any(gr => gr == "Permissions"))
                    GridRetrived.Add("Permissions");
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to retrieve permission options list"));
            }
        }

        private void GetPermissions()
        {
            bool readOnly;
            SysRole role;
            SysUser user;

            try
            {
                readOnly = true;
                ShowRoleAccess = rbtnlPermissionsBy.SelectedValue == "User";
                lblPermissionsUsersRole.Text = "-";

                // Get permissions by selected role or user
                if (rbtnlPermissionsBy.SelectedValue == "Role" && ddlPermissionsRoles.SelectedValue != "-1")
                {
                    role = new SysRole(ddlPermissionsRoles.SelectedValue);
                    PermissionsList = Permissions.GetPermissions(role, OptionsList);

                    readOnly = role.Admin;
                }
                else if (rbtnlPermissionsBy.SelectedValue == "User" && ddlPermissionsUsers.SelectedValue != "-1")
                {
                    user = new SysUser(ddlPermissionsUsers.SelectedValue);
                    PermissionsList = Permissions.GetPermissions(user, OptionsList);
                    lblPermissionsUsersRole.Text = user.RoleName;

                    readOnly = user.SysOwner || user.AppAdmin || !user.AppRole.AccessToPage;
                }
                else
                    PermissionsList = OptionsList;

                // Update permissions control
                repPermissions.DataSource = PermissionsList;
                repPermissions.DataBind();

                // Disable buttons when no changes to permissions are allowed
                btnSavePermissions.Enabled = !readOnly;
                btnResetPermissions.Enabled = !readOnly;
                btnDefaultPermissions.Enabled = !readOnly;
                btnDenyAll.Enabled = !readOnly;
                btnAllowAll.Enabled = !readOnly;
                // Show Role Access column when setting user permissions
                divRoleAccess.Visible = ShowRoleAccess;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to retrieve options list"));
            }
        }

        private bool SavePermissions()
        {
            int option_id;
            bool? access;
            SysRole role;
            SysUser user;
            List<Permissions.Option> savePermissions;
            Permissions.Option option;

            try
            {
                // Create list of permissions to save
                savePermissions = new List<Permissions.Option>();
                foreach (RepeaterItem item in repPermissions.Items)
                {
                    option_id = Convert.ToInt32(((HiddenField)item.FindControl("hfldOptionID")).Value);
                    access = option_id == -1 || ((RadioButtonList)item.FindControl("rbtnlAccess")).SelectedIndex == -1 ? (bool?)null :
                        ((RadioButtonList)item.FindControl("rbtnlAccess")).SelectedIndex == 0 ? false : true;

                    // Add only permission that has changed
                    if (option_id != -1 && PermissionsList.Any(p => p.OptionID == option_id && !p.ReadOnly && p.Access != access))
                    {
                        option = PermissionsList.First(p => p.OptionID == option_id);
                        option.Access = access;
                        savePermissions.Add(option);
                    }
                }

                // If permissions have been changed, save
                if (savePermissions.Count > 0)
                    if (rbtnlPermissionsBy.SelectedValue == "Role" && ddlPermissionsRoles.SelectedValue != "-1")
                    {
                        role = new SysRole(ddlPermissionsRoles.SelectedValue);
                        Permissions.SavePermissions(role, savePermissions);
                    }
                    else if (rbtnlPermissionsBy.SelectedValue == "User" && ddlPermissionsUsers.SelectedValue != "-1")
                    {
                        user = new SysUser(ddlPermissionsUsers.SelectedValue);
                        Permissions.SavePermissions(user, savePermissions);
                    }

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to save the permissions"));
            }

            return false;
        }

        private void DenyAllowAll(bool allow)
        {
            // Set access to all the permissions list
            // and update pemissions control
            repPermissions.DataSource = Permissions.DenyAllowAll(PermissionsList, allow);
            repPermissions.DataBind();
        }

        private void SetDefaultPermissions()
        {
            // Set all permissions with default value
            repPermissions.DataSource = Permissions.SetDefaultPermissions(PermissionsList);
            repPermissions.DataBind();
        }
        #endregion
    }
}