using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using ERPAutoPack.DataObjects.ASEntities;
using System;

namespace ASWebFramework.configuration
{
    public partial class folios : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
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
                EmpresaID = EmpresaInfo.GetEmpresaSeleccionadaID();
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
            ControlFolio controlFolio;

            try
            {
                // Leer configuracion
                setting = new SysSetting();

                txbClientes.Text = ControlFolio.GetSigFolio(EmpresaID, ControlFolio.TipoFolio.Clientes, false).ToString();
                txbProveedores.Text = ControlFolio.GetSigFolio(EmpresaID, ControlFolio.TipoFolio.Proveedores, false).ToString();
                controlFolio = ControlFolio.GetFolioByTipo(EmpresaID, ControlFolio.TipoFolio.Cotizaciones, true);
                txbCotizacionesSerie.Text = controlFolio.Serie;
                txbCotizaciones.Text = controlFolio.SigFolio.ToString();
                controlFolio = ControlFolio.GetFolioByTipo(EmpresaID, ControlFolio.TipoFolio.OrdenesCompra, true);
                txbOrdenesCompraSerie.Text = controlFolio.Serie;
                txbOrdenesCompra.Text = controlFolio.SigFolio.ToString();

                controlFolio = ControlFolio.GetFolioByTipo(EmpresaID, ControlFolio.TipoFolio.Factura, true);
                txbFacturasSerie.Text = controlFolio.Serie;
                txbFacturas.Text = controlFolio.SigFolio.ToString();
                controlFolio = ControlFolio.GetFolioByTipo(EmpresaID, ControlFolio.TipoFolio.NotaCredito, true);
                txbNotasCreditoSerie.Text = controlFolio.Serie;
                txbNotasCredito.Text = controlFolio.SigFolio.ToString();
                controlFolio = ControlFolio.GetFolioByTipo(EmpresaID, ControlFolio.TipoFolio.ComprobantePago, true);
                txbComprobantesPagoSerie.Text = controlFolio.Serie;
                txbComprobantesPago.Text = controlFolio.SigFolio.ToString();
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
                ControlFolio.SetSigFolio(EmpresaID, ControlFolio.TipoFolio.Clientes, string.IsNullOrWhiteSpace(txbClientes.Text) ? 1 : Convert.ToInt32(txbClientes.Text));
                ControlFolio.SetSigFolio(EmpresaID, ControlFolio.TipoFolio.Proveedores, string.IsNullOrWhiteSpace(txbProveedores.Text) ? 1 : Convert.ToInt32(txbProveedores.Text));
                ControlFolio.SetSigFolio(EmpresaID, ControlFolio.TipoFolio.Cotizaciones,
                    string.IsNullOrWhiteSpace(txbCotizaciones.Text) ? 1 : Convert.ToInt32(txbCotizaciones.Text),
                    txbCotizacionesSerie.Text, true);
                ControlFolio.SetSigFolio(EmpresaID, ControlFolio.TipoFolio.OrdenesCompra,
                    string.IsNullOrWhiteSpace(txbOrdenesCompra.Text) ? 1 : Convert.ToInt32(txbOrdenesCompra.Text),
                    txbOrdenesCompraSerie.Text, true);

                ControlFolio.SetSigFolio(EmpresaID, ControlFolio.TipoFolio.Factura,
                    string.IsNullOrWhiteSpace(txbFacturas.Text) ? 1 : Convert.ToInt32(txbFacturas.Text),
                    txbFacturasSerie.Text, true);
                ControlFolio.SetSigFolio(EmpresaID, ControlFolio.TipoFolio.NotaCredito,
                    string.IsNullOrWhiteSpace(txbNotasCredito.Text) ? 1 : Convert.ToInt32(txbNotasCredito.Text),
                    txbNotasCreditoSerie.Text, true);
                ControlFolio.SetSigFolio(EmpresaID, ControlFolio.TipoFolio.ComprobantePago,
                    string.IsNullOrWhiteSpace(txbComprobantesPago.Text) ? 1 : Convert.ToInt32(txbComprobantesPago.Text),
                    txbComprobantesPagoSerie.Text, true);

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