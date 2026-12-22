using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.security
{
    public partial class roles : System.Web.UI.Page
    {
        #region Private Properties
        private int RoleID
        {
            get => Convert.ToInt32(ViewState["RoleID"] ?? -1);
            set => ViewState.Add("RoleID", value);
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
                ReadAllRoles();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            ClearRoleFields();

            pnlRoleData.Visible = true;
            txbRoleName.Focus();
        }

        protected void btnSaveRole_Click(object sender, EventArgs e)
        {
            if (SaveRole())
                ReadAllRoles();
            else
                pnlRoleData.Visible = true;
        }

        protected void btnDeleteRole_Click(object sender, EventArgs e)
        {
            pnlRoleData.Visible = true;
            MessageBox.ShowDialog("DeleteRole", "¿Deseas borrar este perfil?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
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
                    ReadRole(role_id);
                    if (ReadRole(role_id))
                        pnlRoleData.Visible = true;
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
                    case "OpenRolePanel":
                        pnlRoleData.Visible = true;
                        break;
                    case "DeleteRole":
                        if (DeleteRole(RoleID))
                            ReadAllRoles();
                        else
                            pnlRoleData.Visible = true;
                        break;
                }
            }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageRoleData.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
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
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void ClearRoleFields()
        {
            RoleID = -1;
            divRoleAdmin.Visible = false;
            txbRoleName.Text = "";

            lblRoleAddEditTitle.Text = "Agregar";
            btnSaveRole.Text = "Agregar";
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
                    throw new ASSafeMessageException("Perfil no encontrado");
                else
                {
                    ClearRoleFields();

                    RoleID = role.ID;
                    divRoleAdmin.Visible = role.Admin;
                    txbRoleName.Text = role.Name;

                    lblRoleAddEditTitle.Text = "Editar";
                    btnSaveRole.Text = "Guardar";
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
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to delete role"));
            }

            return false;
        }
        #endregion
    }
}