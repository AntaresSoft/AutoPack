using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using System;

namespace ASWebFramework.configuration
{
    public partial class notificaciones : System.Web.UI.Page
    {
        #region Private Properties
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
                Read();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Save();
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
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void Read()
        {
            SysSetting setting;

            try
            {
                // Leer configuracion
                setting = new SysSetting();

                txbDiasVencimientoPago.Text = setting.GetSettingValue(LocalConstants.SettingsKeys.Notificaciones.DiasVencimientoPago);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos"));
            }
        }

        private void Save()
        {
            SysSetting setting;

            try
            {
                // Leer configuracion
                setting = new SysSetting();

                // Guardar cambios de Configuracion
                setting.SetSettingValueByKey(LocalConstants.SettingsKeys.Notificaciones.DiasVencimientoPago, string.IsNullOrWhiteSpace(txbDiasVencimientoPago.Text) ? "0" : txbDiasVencimientoPago.Text);
                setting.Save();

                MessageBox.ShowDialog("Los cambios han sido guardados");
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos"));
            }
        }
        #endregion
    }
}