using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class OrdenCompraRecibidaControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Opened;
        public event EventHandler Created;
        public event EventHandler Canceled;
        public event EventHandler Closed;
        public event EventHandler OrdenCancelada;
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

        private bool Hidden
        {
            get => (bool)(ViewState["Hidden"] ?? true);
            set => ViewState.Add("Hidden", value);
        }
        #endregion

        #region Public Properties
        public int OrdenCompraID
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

        protected void BuscarClienteInline_Seleccionado(object sender, EventArgs e)
        {
            ClienteID = BuscarClienteInline.ClienteID;
            txbNumero.Focus();
            Show();
        }

        protected void BuscarClienteInline_Click(object sender, EventArgs e)
        {
            if (!Hidden)
                Show();
        }

        protected void BuscarClienteInline_NuevoCliente(object sender, EventArgs e)
        {
            NuevoCliente();
        }

        protected void ClienteControl_Canceled(object sender, EventArgs e)
        {
            Show();
            txbNumero.Focus();
        }

        protected void ClienteControl_Saved(object sender, EventArgs e)
        {
            Show();
            BuscarClienteInline.Seleccionar(ClienteControl.ClienteID);
            ClienteID = BuscarClienteInline.ClienteID;
            txbNumero.Focus();
        }

        protected void cvBuscarClienteInline_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (BuscarClienteInline.ClienteID == -1)
                args.IsValid = false;
            Show();
        }

        protected void CalcularTotal(object sender, EventArgs e)
        {
            CalcularTotal();
            Show();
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
            Show();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid && SaveOrdenCompra())
                Close();
            else
                Show();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
        }

        protected void btnCancelarOrdenCompra_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Cancelar", "¿Deseas cancelar esta orden de compra?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            Show();
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "Cancelar":
                        if (CancelarOrdenCompra(OrdenCompraID))
                            MessageBox.ShowDialog("La orden de compra ha sido cancelada");
                        else
                            Show();
                        break;
                    default:
                        Show();
                        break;
                }
            else
                Show();
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessage.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlData.Visible = false;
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
                ddlMoneda.DataSource = Moneda.GetList(true).OrderBy(m => m.Clave);
                ddlMoneda.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
            }
        }

        private void Open()
        {
            Show();
            Opened?.Invoke(this, EventArgs.Empty);
        }

        private void Show()
        {
            Hidden = false;
            pnlData.Visible = true;
        }

        private void Hide()
        {
            Hidden = true;
            pnlData.Visible = false;
        }   

        private void Cancel()
        {
            Canceled?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void ClearFields()
        {
            OrdenCompraID = -1;
            SetCliente(-1);

            txbNumero.Text = "";
            if (ddlMoneda.Items.FindByText(MonedaLocal) != null)
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(MonedaLocal).Value;
            else
                ddlMoneda.SelectedIndex = 0;
            txbTipoCambio.Text = "1";
            txbTipoCambio.Enabled = false;
            txbSubtotal.Text = "";
            txbImpuesto.Text = (EmpresaDatosFiscales.GetIVAPorcByEmpresaID(EmpresaID) * 100).ToString("0.##");
            txbTerminosPago.Text = "";
            lblCreadoPor.Text = new AppUser(UserInfo.UserID).Name;

            EnableControls(true);

            btnSave.Enabled = true;
            btnCancel.Text = "Cancelar";
            btnCancelarOrdenCompra.Visible = false;
        }

        private void EnableControls(bool enable)
        {
            BuscarClienteInline.Enabled = enable;
            txbNumero.ReadOnly = !enable;
            txbTerminosPago.ReadOnly = !enable;
            txbSubtotal.ReadOnly = !enable;
            txbImpuesto.ReadOnly = !enable;
            ddlMoneda.Enabled = enable;
            txbTipoCambio.ReadOnly = !enable;
        }

        private void SetEmpresa(int empresaId)
        {
            Empresa empresa;

            if (EmpresaID != empresaId)
            {
                empresa = new Empresa(empresaId);
                EmpresaID = empresa.ID;
                lblImpuestoLabel.Text = empresa.EsEmpresaMexicana() ? "IVA" : "Tax";
                MonedaLocal = !string.IsNullOrEmpty(empresa.MonedaLocal) ? empresa.MonedaLocal : Moneda.MonedaLocalClave;

                BuscarClienteInline.Inicializar(EmpresaID);
            }
        }

        private void NuevoCliente()
        {
            Hide();
            ClienteControl.Add(EmpresaID);
        }

        private void OpenOrdenCompra(int ordenCompraId)
        {
            OrdenCompra ordenCompra;

            try
            {
                ordenCompra = new OrdenCompra(ordenCompraId);
                if (ordenCompra == null || ordenCompra.NotSet || ordenCompra.Borrado || ordenCompra.TipoOrdenCompra != OrdenCompra.TiposOrdenCompra.Recibido)
                    ShowErrorMessageBox("Orden de compra no encontrada");
                else
                {
                    SetEmpresa(ordenCompra.EmpresaID);

                    OrdenCompraID = ordenCompra.ID;
                    SetCliente(ordenCompra.ClienteID);

                    txbNumero.Text = ordenCompra.Numero;
                    ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(ordenCompra.Moneda.Clave).Value;
                    if (ordenCompra.MonedaID != -1 && ordenCompra.Moneda.Clave != MonedaLocal)
                    {
                        txbTipoCambio.Text = ordenCompra.TipoCambio.ToString("0.00####");
                        txbTipoCambio.Enabled = true;
                    }
                    else
                    {
                        txbTipoCambio.Text = "1";
                        txbTipoCambio.Enabled = false;
                    }
                    txbSubtotal.Text = ordenCompra.Subtotal.ToString("#,##0.00");
                    txbImpuesto.Text = ordenCompra.ImpuestoPorc == 0 ? "" : (ordenCompra.ImpuestoPorc * 100).ToString("0.##");
                    txbTotal.Text = ordenCompra.Total.ToString("#,##0.00");
                    txbTerminosPago.Text = ordenCompra.TerminosPago;
                    lblCreadoPor.Text = ordenCompra.RegistryHeader.CreadoPor.Name; ;

                    EnableControls(!ordenCompra.Cancelado);

                    btnSave.Enabled = !ordenCompra.Cancelado;
                    btnCancel.Text = "Cerrar";
                    btnCancelarOrdenCompra.Visible = !ordenCompra.Cancelado;
                }
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer la orden de compra");
            }
        }

        private bool SaveOrdenCompra()
        {
            // Guardar datos del objeto
            int moneda_id;
            double tipo_cambio;
            double impuesto;
            OrdenCompra ordenCompra;

            try
            {
                moneda_id = Convert.ToInt32(ddlMoneda.SelectedValue);
                tipo_cambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);
                if (!double.TryParse(txbImpuesto.Text, out impuesto))
                    impuesto = 0;
                else
                    impuesto = impuesto / 100;

                if (OrdenCompraID == -1)
                    ordenCompra = new OrdenCompra() { EmpresaID = EmpresaID };
                else
                    ordenCompra = new OrdenCompra(OrdenCompraID);
                ordenCompra.ClienteID = ClienteID;
                ordenCompra.Numero = txbNumero.Text;
                ordenCompra.ImpuestoPorc = impuesto;
                ordenCompra.MonedaID = moneda_id;
                ordenCompra.TipoCambio = tipo_cambio;
                ordenCompra.SetSubtotal(string.IsNullOrEmpty(txbSubtotal.Text) ? 0 : Convert.ToDouble(txbSubtotal.Text));
                ordenCompra.TerminosPago = txbTerminosPago.Text;
                ordenCompra.Save();

                OrdenCompraID = ordenCompra.ID;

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
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar la orden de compra");
            }

            return false;
        }

        private bool CancelarOrdenCompra(int ordenCompraId)
        {
            OrdenCompra ordenCompra;
            
            try
            {
                ordenCompra = new OrdenCompra(OrdenCompraID);
                ordenCompra.Cancelar();

                OrdenCancelada?.Invoke(this, EventArgs.Empty);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cancelar la orden de compra");
            }

            return false;
        }

        private void CalcularTotal()
        {
            double subtotal, impuesto, total;

            if (!double.TryParse(txbSubtotal.Text, out subtotal))
                subtotal = 0;
            if (!double.TryParse(txbImpuesto.Text, out impuesto))
                impuesto = 0;

            total = subtotal + subtotal * (1 + impuesto / 100);
            txbTotal.Text = total.ToString("#,##0.00");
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
            txbNumero.Focus();
        }

        public void Edit(int ordenCompraId)
        {
            ClearFields();
            OpenOrdenCompra(ordenCompraId);
            txbNumero.Focus();
            Open();
        }

        public void SetCliente(int id)
        {
            ClienteID = id;
            BuscarClienteInline.Seleccionar(id);
        }
        #endregion
    }
}