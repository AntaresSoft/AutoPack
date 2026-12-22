using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using ASWebFramework.FrameworkConfiguration;
using System;

namespace ASWebFramework
{
    public partial class install : System.Web.UI.Page
    {
        #region Private Properties
        private bool validBD;
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                InitMenu();

            lblErrorMessage.Text = "";
        }

        protected void btnInitialConfiguration_Click(object sender, EventArgs e)
        {
            HidePanels();
            ReadConfiguration();
            pnlInitialConfiguration.Visible = true;
        }

        protected void btnChangeDBPassword_Click(object sender, EventArgs e)
        {
            HidePanels();
            pnlChangeDBPassword.Visible = true;
        }

        protected void btnCreateDatabase_Click(object sender, EventArgs e)
        {

        }

        protected void btnTestConnection_Click(object sender, EventArgs e)
        {
            if (TestConnection())
                MessageBox.ShowDialog("Connection to the database was successful.");
        }

        protected void btnAdminUser_Click(object sender, EventArgs e)
        {
            if (!AdminUserExists())
                if (validBD && String.IsNullOrEmpty(lblErrorMessage.Text))
                {
                    HidePanels();
                    divCreateUser.Visible = true;
                }
        }

        protected void btnStart_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("START", "Do you want to start the application?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void btnOkConfiguration_Click(object sender, EventArgs e)
        {
            HidePanels();
            divMenu.Visible = true;
        }

        protected void btnSaveChangeDBPassword_Click(object sender, EventArgs e)
        {
            if (ChangeDBPassword(txbChangeDBPasswordOld.Text))
            {
                MessageBox.ShowDialog("Database password has been changed");
                HidePanels();
                divMenu.Visible = true;
            }
        }

        protected void btnCancelChangeDBPassword_Click(object sender, EventArgs e)
        {
            HidePanels();
            divMenu.Visible = true;
        }

        protected void btnCreateUser_Click(object sender, EventArgs e)
        {
            if (CreateAdminUser())
            {
                HidePanels();
                divMenu.Visible = true;
            }
        }

        protected void btnCancelCreateUser_Click(object sender, EventArgs e)
        {
            HidePanels();
            divMenu.Visible = true;
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.Type == "START" && MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes)
                StartApplication();
        }
        #endregion

        #region Private Methods
        private void HidePanels()
        {
            divMenu.Visible = false;
            pnlInitialConfiguration.Visible = false;
            pnlChangeDBPassword.Visible = false;
            divCreateUser.Visible = false;
            divDeleteInstall.Visible = false;
        }

        private void InitMenu()
        {
            HidePanels();
            divMenu.Visible = true;
        }

        private void ReadConfiguration()
        {
            try
            {
                txbAppName.Text = AppSettings.AppName;
                txbConnStrName.Text = AppSettings.AppConnStrName;
                txbConnectionString.Text = FrameworkUtilities.GetSysConnectionString();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to read application configuration");
            }
        }

        private bool ChangeDBPassword(string oldPassword)
        {
            if (!string.IsNullOrWhiteSpace(oldPassword))
                try
                {
                    ChangePassword(oldPassword);
                    return true;
                }
                catch (Exception e)
                {
                    lblErrorMessage.Text = lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Failed to connect to the database");

                    return false;
                }

            return false;
        }

        public static void ChangePassword(string oldPassword)
        {
            string connStr, newPassword;
            System.Data.SqlClient.SqlConnectionStringBuilder connStrBuilder;

            connStr = ASUtilities.GetConnectionString(AppSettings.AppConnStrName);
            connStrBuilder = new System.Data.SqlClient.SqlConnectionStringBuilder(connStr);

            newPassword = connStrBuilder.Password;
            connStrBuilder.Password = oldPassword;

            System.Data.SqlClient.SqlConnection.ChangePassword(connStrBuilder.ConnectionString, newPassword);
        }

        private bool TestConnection()
        {
            try
            {
                if (!validBD && !FrameworkUtilities.TestConnection())
                {
                    MessageBox.ShowDialog("A connection to the database could not be established.",
                        icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);

                    return false;
                }
                else
                {
                    validBD = true;
                    return true;
                }
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to test databas connection");

                return false;
            }
        }

        private bool AdminUserExists()
        {
            try
            {
                if (TestConnection())
                    if (SysUser.ExistsSystemOwner())
                    {
                        MessageBox.ShowDialog("Administrator user already exists.",
                            icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);

                        return true;
                    }
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to verify if System Administrator user exists");

                return false;
            }

            return false;
        }

        private bool CreateAdminUser()
        {
            SysUser user;

            if (TestConnection() && !AdminUserExists())
            {
                try
                {
                    if (SysUser.GetByEmail(txbEmail.Text) != null)
                        throw new ASSafeMessageException("Email already exists");

                    user = SysUser.CreateSysOwnerUser(txbUsername.Text, txbUsername.Text, txbEmail.Text);
                    GlobalConfigs.NewUserConfiguration(user);
                    SysUser.ChangePassword(user.ID, txbPassword.Text.Trim());

                    return true;
                }
                catch (Exception e)
                {
                    lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to create System Administrator user");

                    return false;
                }
            }
            else
                return false;
        }

        private void StartApplication()
        {
            try
            {
                if (!FrameworkUtilities.StartApplication(RunInstallationProcess))
                    throw new ASSafeMessageException("Application could not be started. Verify connection to database and that the Administrator user has been created");
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to start the application");
            }
        }

        /// <summary>
        /// Run your application installacion processes
        /// </summary>
        private void RunInstallationProcess()
        {
            try
            {
                // Create the Administrator role
                SysRole.CreateAdminRole("Administrators");
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to create the 'Administrators' role");
            }
        }
        #endregion
    }
}