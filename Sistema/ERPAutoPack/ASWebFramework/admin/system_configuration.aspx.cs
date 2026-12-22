using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using AntaresSoft.Modulos;
using System;

namespace ASWebFramework.admin
{
    public partial class system_configuration : System.Web.UI.Page
    {
        #region Private Fields
        private SysConfig _sysConfig;
        private SysSetting _sysSetting;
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
                ReadSysConfiguration();
                SelectPanel("Configuration Options");
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveSysConfiguration();
        }

        protected void btnReload_Click(object sender, EventArgs e)
        {
            string errMsg;

            try
            {
                if (!ReloadValues(out errMsg))
                    throw new ASException(errMsg);
                ReadSysConfiguration();
            }
            catch (Exception ex)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(ex, "An error has occurred when trying to reload configuration values"));
            }
        }

        protected void Tabs_Selected(object sender, EventArgs e)
        {
            SelectPanel(Tabs.SelectedLabel);
        }

        protected void chbShowSystemMessage_CheckedChanged(object sender, EventArgs e)
        {
            txbSystemMsgTitle.Enabled = chbShowSystemMessage.Checked;
            txbSystemMsg.Enabled = chbShowSystemMessage.Checked;
        }

        protected void btnSaveEncryptConfig_Click(object sender, EventArgs e)
        {
            if (SaveEncryptionConfig())
                MessageBox.ShowDialog("Encryption configuration has been saved");
        }

        protected void btnGenerateEncryptKeys_Click(object sender, EventArgs e)
        {
            GenerateEncryptionKeys();
        }

        protected void chbTestMode_CheckedChanged(object sender, EventArgs e)
        {
            chbNoGenerarTimbre.Checked = false;
            chbTimbrarWSPrueba.Checked = false;
            chbNoGenerarTimbre.Enabled = chbTestMode.Checked;
            chbTimbrarWSPrueba.Enabled = chbTestMode.Checked;
        }

        protected void chbPermitirTimbrarCfdi_CheckedChanged(object sender, EventArgs e)
        {
            SeleccionarModoTimbrado();
        }

        protected void rbtnlUsarSaldoTimbresCfdi_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeleccionarModoTimbrado();
        }

        protected void btnAgregarSaldoTimbresCfdi_Click(object sender, EventArgs e)
        {
            txbSaldoTimbresCfdi.Text = "";
            lblSaldoTimbresCfdi.Visible = false;
            txbSaldoTimbresCfdi.Visible = true;
            btnAgregarSaldoTimbresCfdi.Visible = false;
            btnGuardarSaldoTimbresCfdi.Visible = true;
            btnCancelarSaldoTimbresCfdi.Visible = true;
            txbSaldoTimbresCfdi.Focus();
        }

        protected void btnGuardarSaldoTimbresCfdi_Click(object sender, EventArgs e)
        {
            if (AgregarSaldoTimbres())
            {
                lblSaldoTimbresCfdi.Visible = true;
                txbSaldoTimbresCfdi.Visible = false;
                btnAgregarSaldoTimbresCfdi.Visible = true;
                btnGuardarSaldoTimbresCfdi.Visible = false;
                btnCancelarSaldoTimbresCfdi.Visible = false;
            }
        }

        protected void btnCancelarSaldoTimbresCfdi_Click(object sender, EventArgs e)
        {
            lblSaldoTimbresCfdi.Visible = true;
            txbSaldoTimbresCfdi.Visible = false;
            btnAgregarSaldoTimbresCfdi.Visible = true;
            btnGuardarSaldoTimbresCfdi.Visible = false;
            btnCancelarSaldoTimbresCfdi.Visible = false;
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

        private void ReadDataSources()
        {
            try
            {
                Tabs.Clear();
                Tabs.AddTabs("Configuration Options", "System Message", "Encryption", "CFDI Config");
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void SelectPanel(string tabLabel)
        {
            divConfigOptions.Visible = false;
            SysMessage.Visible = false;
            divEncryption.Visible = false;
            divTimbrados.Visible = false;

            switch (tabLabel)
            {
                case "Configuration Options":
                    divConfigOptions.Visible = true;
                    break;
                case "System Message":
                    SysMessage.Visible = true;
                    break;
                case "Encryption":
                    divEncryption.Visible = true;
                    break;
                case "CFDI Config":
                    divTimbrados.Visible = true;
                    break;
            }
        }

        private void ReadSysConfiguration()
        {
            SysConfig sysConfig;

            try
            {
                sysConfig = new SysConfig();

                // Read application configurations
                txbDateTimeFormat.Text = sysConfig.GetConfigValue<string>(Constants.SysConfigKeys.DateTimeFormat);
                chbAllowMultiAppAdmin.Checked = sysConfig.GetConfigValue<bool>(Constants.SysConfigKeys.AllowMultipleAppAdminUsers);
                chbEnableKillUsersSession.Checked = sysConfig.GetConfigValue<bool>(Constants.SysConfigKeys.EnableKillUsersSession);

                chbShowSystemMessage.Checked = sysConfig.GetConfigValue<bool>(Constants.SysConfigKeys.SystemMsgShow);
                txbSystemMsgTitle.Text = sysConfig.GetConfigValue<string>(Constants.SysConfigKeys.SystemMsgTitle);
                txbSystemMsg.Text = sysConfig.GetConfigValue<string>(Constants.SysConfigKeys.SystemMsg)?.Replace("<br />", "\n");
                txbSystemMsgTitle.Enabled = chbShowSystemMessage.Checked;
                txbSystemMsg.Enabled = chbShowSystemMessage.Checked;

                // Read system settings
                txbFilesPath.Text = AppSettings.FilesPath;
                txbLogPath.Text = AppSettings.LogsPath;
                chbLogEnabled.Checked = AppSettings.LogEnabled;
                if (ddlLogMode.Items.FindByValue(AppSettings.LogMode.ToString()) == null)
                    ddlLogMode.SelectedValue = "Both";
                else
                    ddlLogMode.SelectedValue = AppSettings.LogMode.ToString();
                chbShowFullErrorMessage.Checked = AppSettings.ShowFullErrorMessage;
                chbShowInnerExceptions.Checked = AppSettings.ShowInnerExceptions;
                chbLogQueryTraceEnabled.Checked = AntaresSoft.ASApplications.AppSettings.LogQueryTraceEnabled;
                // Encryption configuration
                ddlEncryptionAlgorithm.SelectedValue = AntaresSoft.ASApplications.AppSettings.EncryptAlgorithm;
                txbEncryptionKey.Text = AntaresSoft.ASApplications.AppSettings.EncryptKey;
                txbEncryptionIV.Text = AntaresSoft.ASApplications.AppSettings.EncryptIV;

                // CFDI Config
                if (ASUtilities.GetAppSetting(LocalConstants.AppSettings.testMode) == "true")
                {
                    chbTestMode.Enabled = false;
                    chbTestMode.Checked = true;
                }
                else
                {
                    chbTestMode.Enabled = true;
                    chbTestMode.Checked = sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TestMode);
                }
                if (chbTestMode.Checked)
                {
                    if (ASUtilities.GetAppSetting(LocalConstants.AppSettings.generarTimbre) == "false")
                    {
                        chbNoGenerarTimbre.Enabled = false;
                        chbNoGenerarTimbre.Checked = true;
                    }
                    else
                    {
                        chbNoGenerarTimbre.Enabled = true;
                        chbNoGenerarTimbre.Checked = sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.NoGenerarTimbre);
                    }
                    if (ASUtilities.GetAppSetting(LocalConstants.AppSettings.timbreWSPrueba) == "true")
                    {
                        chbTimbrarWSPrueba.Enabled = false;
                        chbTimbrarWSPrueba.Checked = true;
                    }
                    else
                    {
                        chbTimbrarWSPrueba.Enabled = true;
                        chbTimbrarWSPrueba.Checked = sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbrarWSPrueba);
                    }
                }
                else
                {
                    chbNoGenerarTimbre.Enabled = false;
                    chbTimbrarWSPrueba.Enabled = false;
                    chbNoGenerarTimbre.Checked = false;
                    chbTimbrarWSPrueba.Checked = false;
                }

                chbPermitirTimbrarCfdi.Checked = sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.PermitirTimbrarCfdi);
                chbServicioTimbradoCfdiActivo.Checked = sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.ServicioTimbradoCfdiActivo);
                rbtnlUsarSaldoTimbresCfdi.SelectedValue = !sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.UsarSaldoTimbresCfdi) ? "0" : "1";
                lblSaldoTimbresCfdi.Text = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.SaldoTimbresCfdi, 0).ToString();
                lblTimbradosMes.Text = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosMes, 0).ToString();
                lblTimbradosMesAnt.Text = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosMesAnt, 0).ToString();
                lblTimbradosTotal.Text = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosTotal, 0).ToString();
                SeleccionarModoTimbrado();

                // Disable options configured on web.config
                if (IsKeyInLocalAppSettings(Constants.AppSettingsKeys.FilesPath)) txbFilesPath.Enabled = false;
                if (IsKeyInLocalAppSettings(Constants.AppSettingsKeys.LogsPath)) txbLogPath.Enabled = false;
                if (IsKeyInLocalAppSettings(Constants.AppSettingsKeys.LogEnabled)) chbLogEnabled.Enabled = false;
                if (IsKeyInLocalAppSettings(Constants.AppSettingsKeys.LogMode)) ddlLogMode.Enabled = false;
                if (IsKeyInLocalAppSettings(Constants.AppSettingsKeys.ShowFullErrorMessage)) chbShowFullErrorMessage.Enabled = false;
                if (IsKeyInLocalAppSettings(Constants.AppSettingsKeys.ShowInnerExceptions)) chbShowInnerExceptions.Enabled = false;
                if (IsKeyInLocalAppSettings(AppConstants.AppSettingsKeys.LogQueryTraceEnabled)) chbLogQueryTraceEnabled.Enabled = false;
                if (IsKeyInLocalAppSettings(AppConstants.AppSettingsKeys.EncryptAlgorithm)) ddlEncryptionAlgorithm.Enabled = false;
                if (IsKeyInLocalAppSettings(AppConstants.AppSettingsKeys.EncryptKey)) txbEncryptionKey.Enabled = false;
                if (IsKeyInLocalAppSettings(AppConstants.AppSettingsKeys.EncryptIV)) txbEncryptionIV.Enabled = false;
                btnSaveEncryptConfig.Enabled = btnGenerateEncryptKeys.Enabled = ddlEncryptionAlgorithm.Enabled && txbEncryptionKey.Enabled && txbEncryptionIV.Enabled;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to retrieve system configuration values"));
            }
        }

        private void SaveSysConfiguration()
        {
            string errMsg;

            try
            {
                _sysConfig = new SysConfig();
                _sysSetting = new SysSetting();

                // Save application configurations
                _sysConfig.SetConfigValueByKey(Constants.SysConfigKeys.DateTimeFormat, txbDateTimeFormat.Text);
                _sysConfig.SetConfigValueByKey(Constants.SysConfigKeys.AllowMultipleAppAdminUsers, chbAllowMultiAppAdmin.Checked.ToString());
                _sysConfig.SetConfigValueByKey(Constants.SysConfigKeys.EnableKillUsersSession, chbEnableKillUsersSession.Checked.ToString());

                _sysConfig.SetConfigValueByKey(Constants.SysConfigKeys.SystemMsgShow, chbShowSystemMessage.Checked.ToString());
                _sysConfig.SetConfigValueByKey(Constants.SysConfigKeys.SystemMsgTitle, txbSystemMsgTitle.Text);
                _sysConfig.SetConfigValueByKey(Constants.SysConfigKeys.SystemMsg, txbSystemMsg.Text.Replace("\n", "<br />"));

                // Save system settings
                SaveAppSetting(Constants.AppSettingsKeys.FilesPath, txbFilesPath.Text);
                SaveAppSetting(Constants.AppSettingsKeys.LogsPath, txbLogPath.Text);
                SaveAppSetting(Constants.AppSettingsKeys.LogEnabled, chbLogEnabled.Checked.ToString());
                SaveAppSetting(Constants.AppSettingsKeys.LogMode, ddlLogMode.SelectedValue);
                SaveAppSetting(Constants.AppSettingsKeys.ShowFullErrorMessage, chbShowFullErrorMessage.Checked.ToString());
                SaveAppSetting(Constants.AppSettingsKeys.ShowInnerExceptions, chbShowInnerExceptions.Checked.ToString());
                SaveAppSetting(AppConstants.AppSettingsKeys.LogQueryTraceEnabled, chbLogQueryTraceEnabled.Checked.ToString());

                // CFDI Config
                if (ASUtilities.GetAppSetting(LocalConstants.AppSettings.testMode) != "true")
                    _sysConfig.SetConfigValueByKey(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TestMode, chbTestMode.Checked.ToString());
                if (ASUtilities.GetAppSetting(LocalConstants.AppSettings.generarTimbre) != "false")
                    _sysConfig.SetConfigValueByKey(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.NoGenerarTimbre, (chbTestMode.Checked && chbNoGenerarTimbre.Checked).ToString());
                if (ASUtilities.GetAppSetting(LocalConstants.AppSettings.timbreWSPrueba) != "true")
                    _sysConfig.SetConfigValueByKey(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbrarWSPrueba, (chbTestMode.Checked && chbTimbrarWSPrueba.Checked).ToString());

                _sysConfig.SetConfigValueByKey(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.PermitirTimbrarCfdi, chbPermitirTimbrarCfdi.Checked.ToString());
                if (chbPermitirTimbrarCfdi.Checked)
                {
                    _sysConfig.SetConfigValueByKey(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.ServicioTimbradoCfdiActivo, chbServicioTimbradoCfdiActivo.Checked.ToString());
                    _sysConfig.SetConfigValueByKey(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.UsarSaldoTimbresCfdi, (rbtnlUsarSaldoTimbresCfdi.SelectedValue == "1").ToString());
                }

                _sysConfig.Save();
                _sysSetting.Save();

                if (!ReloadValues(out errMsg))
                    throw new ASException(errMsg);

                MessageBox.ShowDialog("Changes have been saved successfully");
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to save system configuration values"));
            }
        }

        private bool ReloadValues(out string errMsg)
        {
            if (!FrameworkUtilities.LoadFrameworkEnvironmentValues(out errMsg))
                return false;
            return true;
        }

        private bool IsKeyInLocalAppSettings(string key) => AppSettings.AllAppSettingsInConfigFile.ContainsKey(key);

        private void SaveAppSetting(string key, string value)
        {
            if (IsKeyInLocalAppSettings(key))
                return;
            else if (_sysConfig.ConfigList.ContainsKey(key))
                _sysConfig.SetConfigValueByKey(key, value);
            else
                _sysSetting.SetSettingValueByKey(key, value);
        }

        #region Encryption configuration
        private void GenerateEncryptionKeys()
        {
            string key, iv;

            try
            {
                if (ddlEncryptionAlgorithm.SelectedValue == "DES3")
                    ASEncryption.GenerateDes3Keys(out key, out iv);
                else if (ddlEncryptionAlgorithm.SelectedValue == "AES")
                    ASEncryption.GenerateAesKeys(out key, out iv);
                else
                    return;


                txbEncryptionKey.Text = key;
                txbEncryptionIV.Text = iv;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to read encryption keys"));
            }
        }

        private bool SaveEncryptionConfig()
        {
            try
            {
                AntaresSoft.ASApplications.AppSettings.EncryptAlgorithm = ddlEncryptionAlgorithm.SelectedValue;
                AntaresSoft.ASApplications.AppSettings.EncryptKey = txbEncryptionKey.Text;
                AntaresSoft.ASApplications.AppSettings.EncryptIV = txbEncryptionIV.Text;
                return true;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to save encryption configuration"));
            }
            return false;
        }
        #endregion

        private void SeleccionarModoTimbrado()
        {
            txbSaldoTimbresCfdi.Text = "";
            lblSaldoTimbresCfdi.Visible = true;
            txbSaldoTimbresCfdi.Visible = false;
            btnAgregarSaldoTimbresCfdi.Visible = true;
            btnGuardarSaldoTimbresCfdi.Visible = false;
            btnCancelarSaldoTimbresCfdi.Visible = false;

            if (!chbPermitirTimbrarCfdi.Checked)
            {
                chbServicioTimbradoCfdiActivo.Checked = false;
                chbServicioTimbradoCfdiActivo.Enabled = false;
                rbtnlUsarSaldoTimbresCfdi.SelectedValue = "0";
                rbtnlUsarSaldoTimbresCfdi.Enabled = false;
                pnlModoSaldoTimbres.Visible = false;
                divModoTimbradoMensual.Visible = false;
                divTotalTimbrados.Visible = false;
            }
            else
            {
                chbServicioTimbradoCfdiActivo.Enabled = true;
                rbtnlUsarSaldoTimbresCfdi.Enabled = true;
                pnlModoSaldoTimbres.Visible = rbtnlUsarSaldoTimbresCfdi.SelectedValue == "1";
                divModoTimbradoMensual.Visible = rbtnlUsarSaldoTimbresCfdi.SelectedValue == "0";
                divTotalTimbrados.Visible = true;
            }
        }

        private bool AgregarSaldoTimbres()
        {
            int saldo, agregar;
            SysConfig sysConfig;

            try
            {
                if (!int.TryParse(txbSaldoTimbresCfdi.Text, out agregar))
                    return true;
                sysConfig = new SysConfig();
                saldo = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.SaldoTimbresCfdi, 0);

                sysConfig.SetConfigValueByKey(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.SaldoTimbresCfdi, (saldo + agregar).ToString());
                sysConfig.Save();

                lblSaldoTimbresCfdi.Text = (saldo + agregar).ToString();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
                return false;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar agregar saldo de timbres cfdi"));
                return false;
            }
        }
        #endregion
    }
}