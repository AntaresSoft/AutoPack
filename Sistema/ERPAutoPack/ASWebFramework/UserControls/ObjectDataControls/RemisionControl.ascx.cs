using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class RemisionControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Opened;
        public event EventHandler Created;
        public event EventHandler Canceled;
        public event EventHandler Closed;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int ClienteID
        {
            get => (int)(ViewState["ClienteID"] ?? -1);
            set => ViewState.Add("ClienteID", value);
        }
        private string MonedaLocal
        {
            get => ViewState["MonedaLocal"] as string;
            set => ViewState.Add("MonedaLocal", value);
        }
        #endregion

        #region Public Properties
        public int RemisionID
        {
            get => Convert.ToInt32(ViewState["ObjetoID"] ?? -1);
            set => ViewState.Add("ObjetoID", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            HidePanels();
            if (!IsPostBack)
                ReadDataSources();
        }

        protected void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            BuscarCliente.Buscar(EmpresaID, txbBuscarCliente.Text);
        }

        protected void BuscarCliente_Seleccionado(object sender, EventArgs e)
        {
            SeleccionarCliente(BuscarCliente.ClienteID);
        }

        protected void BuscarCliente_NuevoCliente(object sender, EventArgs e)
        {
            NuevoCliente();
        }

        protected void BuscarCliente_NoEncontrado(object sender, EventArgs e)
        {
            BuscarCliente.MostrarNoEncontrado = false;
            MessageBox.ShowDialog("ClienteNoEncontrado", "Cliente no encontrado.<br /><br />Ingresa sus datos para darlo de alta.");
        }

        protected void ClienteControl_Canceled(object sender, EventArgs e)
        {
            Show();
            txbBuscarCliente.Focus();
        }

        protected void ClienteControl_Saved(object sender, EventArgs e)
        {
            Show();
            SeleccionarCliente(ClienteControl.ClienteID);
        }

        protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMoneda.SelectedValue == "-1" || ddlMoneda.SelectedItem.Text == MonedaLocal)
            {
                txbTipoCambio.Text = "1";
                txbTipoCambio.Enabled = false;
            }
            else
            {
                if (MonedaLocal == LocalConstants.MonedasClaves.PesosMexicanos || MonedaLocal == LocalConstants.MonedasClaves.DolaresAmericanos)
                    txbTipoCambio.Text = TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00####");
                txbTipoCambio.Enabled = true;
                txbTipoCambio.Focus();
            }
        }

        protected void btnCrearRemision_Click(object sender, EventArgs e)
        {
            if (CrearRemision())
                Close();
        }

        protected void btnCambiarCliente_Click(object sender, EventArgs e)
        {
            ClearFields();
            pnlBuscarCliente.Visible = true;
            pnlCrear.Visible = false;
            txbBuscarCliente.Focus();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "ClienteNoEncontrado":
                        NuevoCliente();
                        break;
                }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageBuscar.Text = "";
            lblErrorMessageCrear.Text = "";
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
            string msg;

            try
            {
                ddlMoneda.DataSource = Moneda.GetList(true).OrderBy(m => m.Clave);
                ddlMoneda.DataBind();

                ddlVendedor.DataSource = Vendedor.GetList(EmpresaInfo.EmpresaID, true).OrderBy(v => v.Nombre);
                ddlVendedor.DataBind();
            }
            catch (Exception e)
            {
                msg = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
                lblErrorMessageBuscar.Text = msg;
                lblErrorMessageCrear.Text = msg;
            }
        }

        private void Open()
        {
            Show();
            Opened?.Invoke(this, EventArgs.Empty);
        }

        private void Show()
        {
            pnlData.Visible = true;
            pnlBuscarCliente.Visible = true;
            pnlCrear.Visible = false;
        }

        private void Hide()
        {
            pnlData.Visible = false;
        }

        private void Cancel()
        {
            Canceled?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void ClearFields()
        {
            RemisionID = -1;
            ClienteID = -1;
            lblNombre.Text = "";
            lblRFC.Text = "";
            lblNombreFiscal.Text = "";
            lblTelefono.Text = "";
            lblCorreo.Text = "";

            lblCreadoPor.Text = new AppUser(UserInfo.UserID).Name;
            txbDescripcion.Text = "";
            if (ddlMoneda.Items.FindByText(MonedaLocal) != null)
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(MonedaLocal).Value;
            else
                ddlMoneda.SelectedIndex = 0;
            txbTipoCambio.Text = "1";
            txbTipoCambio.Enabled = false;
            txbOrdenCompra.Text = "";

            ddlVendedor.SelectedIndex = 0;
        }

        private void SetEmpresa(int empresaId)
        {
            Empresa empresa;

            if (EmpresaID != empresaId)
            {
                empresa = new Empresa(empresaId);
                EmpresaID = empresa.ID;
                lblRFCLabel.Text = empresa.EsEmpresaMexicana() ? "RFC" : "ID Fiscal";

                MonedaLocal = !string.IsNullOrEmpty(empresa.MonedaLocal) ? empresa.MonedaLocal : Moneda.MonedaLocalClave;
            }
        }

        private void NuevoCliente()
        {
            ClienteControl.Add(EmpresaID);
            ClienteControl.SetNombre = txbBuscarCliente.Text;
            Hide();
        }

        private void LeerCliente()
        {
            Cliente cliente;

            try
            {
                cliente = new Cliente();
                cliente.Read(ClienteID);

                lblNombre.Text = cliente.Nombre;
                lblRFC.Text = cliente.RFC;
                lblNombreFiscal.Text = cliente.NombreFiscal;
                lblTelefono.Text = cliente.Direccion.Telefono;
                lblCorreo.Text = cliente.Direccion.Correo;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                string msg = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos del cliente");
                lblErrorMessageBuscar.Text = msg;
                lblErrorMessageCrear.Text = msg;
            }
        }

        private bool CrearRemision()
        {
            // Guardar datos del objeto
            int moneda_id;
            double tipo_cambio;
            Remision remision;

            try
            {
                moneda_id = Convert.ToInt32(ddlMoneda.SelectedValue);
                tipo_cambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);

                remision = new Remision();
                remision.EmpresaID = EmpresaID;
                remision.ClienteID = ClienteID;
                remision.Descripcion = txbDescripcion.Text;
                remision.MonedaID = moneda_id;
                remision.TipoCambio = tipo_cambio;
                remision.VendedorID = Convert.ToInt32(ddlVendedor.SelectedValue);
                remision.VendedorNombre = remision.Vendedor.Nombre;
                remision.OrdenCompra = txbOrdenCompra.Text;
                remision.Save();

                RemisionID = remision.ID;

                // Actualizar tipo de cambio
                if (ddlMoneda.SelectedValue != "-1" && ddlMoneda.SelectedItem.Text != MonedaLocal &&
                    (MonedaLocal == LocalConstants.MonedasClaves.PesosMexicanos || MonedaLocal == LocalConstants.MonedasClaves.DolaresAmericanos) &&
                    tipo_cambio != TipoCambio.GetTipoCambio().Tipocambio)
                    TipoCambio.SetTipoCambio(tipo_cambio);

                Created?.Invoke(this, EventArgs.Empty);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageCrear.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar crear la nueva remisión");
            }

            return false;
        }
        #endregion

        #region Public Methods

        public void Close()
        {
            Hide();
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Add(int empresaId)
        {
            SetEmpresa(empresaId);
            ClearFields();
            Open();
            txbBuscarCliente.Focus();
        }

        public void SeleccionarCliente(int id)
        {
            ClienteID = id;

            txbBuscarCliente.Text = "";
            pnlBuscarCliente.Visible = false;
            pnlCrear.Visible = true;

            LeerCliente();
            txbDescripcion.Focus();
        }
        #endregion
    }
}