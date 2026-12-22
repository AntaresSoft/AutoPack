using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.security
{
    public partial class permissions : System.Web.UI.Page
    {
        #region Private Properties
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
                ReadAllPermissionOptions();
                GetPermissions();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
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
                MessageBox.ShowDialog("Los accesos fueron guardados");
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
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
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
                ddlPermissionsUsers.DataSource = SysUser.GetList(true).OrderBy(u => u.Name);
                ddlPermissionsUsers.DataBind();

                ddlPermissionsRoles.DataSource = SysRole.GetList(true).OrderBy(r => r.Name);
                ddlPermissionsRoles.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void ReadAllPermissionOptions()
        {
            try
            {
                // Get options list (no permissions)
                OptionsList = Permissions.GetAllOptions();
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