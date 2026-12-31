using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.IO;

namespace ASWebFramework.options
{
    public partial class user_profile : System.Web.UI.Page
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
                UserID = UserInfo.UserID;
                ReadDataSources();
                ReadUser();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveUser();
        }

        protected void btnPassword_Click(object sender, EventArgs e)
        {
            pnlPassword.Visible = true;
        }

        protected void btnPhoto_Click(object sender, EventArgs e)
        {
            divPhoto.Visible = true;
        }

        protected void btnSavePhoto_Click(object sender, EventArgs e)
        {
            if (SavePhoto())
                ReadUser();
            else
                divPhoto.Visible = true;
        }

        protected void btnDeletePhoto_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("DeletePhoto", "¿Deseas borrar la foto de perfil actual?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            divPhoto.Visible = true;
        }

        protected void btnSavePassword_Click(object sender, EventArgs e)
        {
            if (!ChangePassword())
                pnlPassword.Visible = true;
        }

        protected void ASTabs_Selected(object sender, EventArgs e)
        {
            SelectPanel(ASTabs.SelectedLabel);
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
            {
                switch (MessageBox.Type)
                {
                    case "Password":
                        pnlPassword.Visible = true;
                        break;
                    case "DeletePhoto":
                        if (DeletePhoto())
                            ReadUser();
                        divPhoto.Visible = true;
                        break;
                }
            }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessagePhoto.Text = "";
            lblErrorMessagePassword.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                divPhoto.Visible = false;
                pnlPassword.Visible = false;
            }
        }

        private void ReadDataSources()
        {
            try
            {
                ASTabs.Clear();
                ASTabs.AddTabs("User Info", "Preferencias");
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void SelectPanel(string tabLabel)
        {
            divUserData.Visible = false;
            divPreferences.Visible = false;

            switch (tabLabel)
            {
                case "User Info":
                    divUserData.Visible = true;
                    break;
                case "Preferencias":
                    divPreferences.Visible = true;
                    break;
            }
        }

        private void ReadUser()
        {
            SysUser user;
            AppUser appUser;
            //UsuarioPreferencia preferencias;

            try
            {
                user = new SysUser(UserID);
                appUser = new AppUser(UserID);
                if (user.NotSet)
                    Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.Home);
                else
                {
                    //preferencias = new UsuarioPreferencia(UsuarioID);

                    // User data
                    txbUsername.Text = user.Username;
                    lblRole.Text = user.Role.NotSet ? "-" : user.Role.Name;
                    txbName.Text = user.Name;
                    txbEmail.Text = user.Email;
                    txbTelefono.Text = appUser.Telefono;

                    imgPhoto.ImageUrl = user.PhotoPath;
                    if (!String.IsNullOrEmpty(user.PhotoPath))
                        imgUserPhoto.ImageUrl = user.PhotoPath;
                    btnDeletePhoto.Enabled = !String.IsNullOrEmpty(user.PhotoPath);

                    // User preferences

                }
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to read user data"));
            }
        }

        private void SaveUser()
        {
            SysUser user;
            AppUser appUser;
            //UsuarioPreferencia preferencias;

            try
            {
                user = new SysUser(UserID);
                appUser = new AppUser(UserID);
                //preferencias = new UsuarioPreferencia(UsuarioID);

                // User data
                user.Username = txbUsername.Text;
                user.Name = txbName.Text;
                user.Email = txbEmail.Text;
                user.Save();
                appUser.Telefono = txbTelefono.Text;
                appUser.Save();

                // User preferences

                //preferencias.Guardar();

                MessageBox.ShowDialog("Tu información ha sido guardada");
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to save user data"));
            }
        }

        private bool ChangePassword()
        {
            try
            {
                if (!Security.ValidUser(UserInfo.Username, txbPassword.Text))
                    throw new ASSafeMessageException("Por favor verifica tu password");
                SysUser.ChangePassword(UserID, txbNewPassword.Text);

                MessageBox.ShowDialog("Tu password ha sido cambiado");

                return true;
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog("Password", e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
                return false;
            }
            catch (Exception ex)
            {
                lblErrorMessagePassword.Text = FrameworkUtilities.HandleExceptionMessage(ex, "An error occurred when trying to change your password");
                return false;
            }
        }

        private bool SavePhoto()
        {
            string fileName, path;
            SysUser user;

            try
            {
                user = new SysUser(UserID);

                // Save photo
                if (fupPhoto.HasFile)
                {
                    if (!FrameworkUtilities.ValidateImageExtension(fupPhoto.FileName))
                        throw new ASSafeMessageException("Incorrect file type. Select an image file (*.jpg, *.jpeg, *.png, *.bmp)");

                    fileName = string.Format("user-{0}-{1}{2}", user.ID, DateTime.Now.ToString("yyyyMMddHHmmss"), Path.GetExtension(fupPhoto.FileName).ToLower());
                    fupPhoto.SaveAs(FrameworkUtilities.GetSaveFilePath("users", fileName, out path, true));

                    user.PhotoPath = path;
                    user.Save();

                    return true;
                }
                else
                    throw new ASSafeMessageException("Selecciona la nueva foto");
            }
            catch (Exception e)
            {
                lblErrorMessagePhoto.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to change profile photo");
                return false;
            }
        }

        private bool DeletePhoto()
        {
            SysUser user;

            try
            {
                user = new SysUser(UserID);

                // Borrar foto
                if (File.Exists(FrameworkUtilities.MapPath(user.PhotoPath)))
                    File.Delete(FrameworkUtilities.MapPath(user.PhotoPath));

                user.PhotoPath = null;
                user.Save();

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessagePhoto.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to delete profile photo");

                return false;
            }
        }
        #endregion
    }
}