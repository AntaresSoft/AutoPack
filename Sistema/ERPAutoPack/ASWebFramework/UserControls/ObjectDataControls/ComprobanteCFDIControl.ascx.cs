using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.CatalogosSAT;
using AntaresSoft.Modulos;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class ComprobanteCFDIControl : System.Web.UI.UserControl
    {
        #region Enumerators
        public enum TiposComprobante { None, Factura, NotaCrédito, ComprobantePago };
        #endregion

        #region Event Handlers
        public event EventHandler Opened;
        public event EventHandler Saved;
        public event EventHandler Canceled;
        public event EventHandler Closed;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private bool FacturaGlobal
        {
            get => (bool)(ViewState["FacturaGlobal"] ?? false);
            set => ViewState.Add("FacturaGlobal", value);
        }
        private bool EmpresaMexicana
        {
            get => (bool)(ViewState["EmpresaMexicana"] ?? false);
            set => ViewState.Add("EmpresaMexicana", value);
        }
        private string MonedaLocal
        {
            get => ViewState["MonedaLocal"] as string;
            set => ViewState.Add("MonedaLocal", value);
        }
        #endregion

        #region Public Properties
        public TiposComprobante TipoComprobante
        {
            get => (TiposComprobante)(ViewState["TipoComprobante"] ?? TiposComprobante.None);
            private set
            {
                ViewState.Add("TipoComprobante", value);
                SetTipoComprobante();
            }
        }
        public int ComprobanteCfdiID
        {
            get => Convert.ToInt32(ViewState["ObjetoID"] ?? -1);
            set => ViewState.Add("ObjetoID", value);
        }
        public int ClienteID
        {
            get => Convert.ToInt32(ViewState["ClienteID"] ?? -1);
            set => ViewState.Add("ClienteID", value);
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

        #region Buscar Cliente
        protected void ClienteControl_Saved(object sender, EventArgs e)
        {
            Show();
            SeleccionarCliente(ClienteControl.ClienteID);
        }

        protected void ClienteControl_Canceled(object sender, EventArgs e)
        {
            Show(ClienteControl.Modo == ClienteControl.Modos.Agregar);
            if (ClienteControl.Modo == ClienteControl.Modos.Agregar)
                txbBuscarCliente.Focus();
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

        protected void btnFacturaGlobal_Click(object sender, EventArgs e)
        {
            if (!SeleccionarPublicoGeneral())
                MessageBox.ShowDialog("CrearPublicoGeneral",
                    "No se encontró el cliente de PUBLICO EN GENERAL para crear la Factura Global.<br /><br />¿Deseas crear el cliente PUBLICO EN GENERAL?",
                    AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNoCancel);
        }

        protected void BuscarCliente_NoEncontrado(object sender, EventArgs e)
        {
            BuscarCliente.MostrarNoEncontrado = false;
            MessageBox.ShowDialog("ClienteNoEncontrado", "Cliente no encontrado.<br /><br />Ingresa sus datos para darlo de alta.");
        }
        #endregion

        #region Crear Comprobante
        protected void btnEditarCliente_Click(object sender, EventArgs e)
        {
            ClienteControl.Edit(ClienteID);
            Hide();
        }

        protected void btnCambiarCliente_Click(object sender, EventArgs e)
        {
            ClearFields();
            pnlBuscarCliente.Visible = true;
            pnlCrear.Visible = false;
            txbBuscarCliente.Focus();
        }

        protected void ddlPeriodicidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPeriodicidad.SelectedIndex == 0)
                ddlMeses.Items.Clear();
            else if (ddlPeriodicidad.SelectedValue == "05")
                ddlMeses.DataSource = CatMeses.GetCatalogo(true).Where(m => String.IsNullOrEmpty(m.Clave) || Convert.ToInt32(m.Clave) >= 13 && Convert.ToInt32(m.Clave) <= 18).OrderBy(m => m.Clave);
            else
                ddlMeses.DataSource = CatMeses.GetCatalogo(true).Where(m => String.IsNullOrEmpty(m.Clave) || Convert.ToInt32(m.Clave) >= 1 && Convert.ToInt32(m.Clave) <= 12).OrderBy(m => m.Clave);
            ddlMeses.DataBind();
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

        protected void ddlMetodoPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlFormaPago.Enabled = true;
            if (ddlFormaPago.Enabled && ddlMetodoPago.SelectedValue == "PPD")
            {
                ddlFormaPago.SelectedValue = "99";
                ddlFormaPago.Enabled = false;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveObject())
                Close();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
        }
        #endregion

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "CrearPublicoGeneral":
                        SeleccionarCliente(CrearPublicoGeneral());
                        break;
                    case "ClienteNoEncontrado":
                        NuevoCliente();
                        break;
                    case "NoAbrir":
                        Hide();
                        break;
                }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageInicio.Text = "";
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
            try
            {
                ddlPeriodicidad.DataSource = CatPeriodicidad.GetCatalogo(true).OrderBy(p => p.Clave);
                ddlPeriodicidad.DataBind();

                ddlMoneda.DataSource = Moneda.GetList(true, true).OrderBy(x => x.Clave);
                ddlMoneda.DataBind();

                ddlMetodoPago.DataSource = CatMetodoPago.GetCatalogo(true);
                ddlMetodoPago.DataBind();

                ddlFormaPago.DataSource = CatFormaPago.GetCatalogo(true);
                ddlFormaPago.DataBind();

                ddlExportacion.DataSource = CatExportacion.GetCatalogo().OrderBy(e => e.Clave);
                ddlExportacion.DataBind();

                ddlTipoRelacion.DataSource = ASFacturas.GetListaTipoRelacionByTipoComprobante(ASFacturas.Constants.TiposComprobante.Egreso, true);
                ddlTipoRelacion.DataBind();

                ddlVendedor.DataSource = Vendedor.GetList(EmpresaInfo.EmpresaID, true).OrderBy(v => v.Nombre);
                ddlVendedor.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessageCrear.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
            }
        }

        private void Open()
        {
            Show();
            txbBuscarCliente.Focus();

            Opened?.Invoke(this, EventArgs.Empty);
        }

        private void Show(bool iniciar = true)
        {
            pnlData.Visible = true;
            if (iniciar)
            {
                pnlBuscarCliente.Visible = true;
                pnlCrear.Visible = false;
            }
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

        private void SetTipoComprobante(bool errorOnNotDefined = true)
        {
            switch (TipoComprobante)
            {
                case TiposComprobante.Factura:
                    lblVentanaTitulo.Text = "Factura";

                    if (EmpresaMexicana)
                    {
                        divMoneda.Visible = true;
                        divTipoCambio.Visible = true;
                        divMetodoPago.Visible = true;
                        divFormaPago.Visible = true;
                        divCondicionesPago.Visible = true;
                        divUsoCfdi.Visible = true;
                        divExportacion.Visible = true;
                        divTipoRelacion.Visible = false;

                        ddlMoneda.Enabled = true;
                        ddlMetodoPago.Enabled = true;
                        ddlFormaPago.Enabled = true;
                        txbCondicionesPago.Enabled = true;
                        ddlUsoCfdi.Enabled = true;
                        ddlExportacion.Enabled = true;
                        ddlTipoRelacion.Enabled = false;

                        rfvMoneda.Enabled = true;
                        revTipoCambio.Enabled = true;
                        rfvMetodoPago.Enabled = true;
                        rfvFormaPago.Enabled = true;
                        rfvUsoCfdi.Enabled = true;
                        rfvTipoRelacion.Enabled = false;

                        btnFacturaGlobal.Visible = true;
                    }
                    divVendedor.Visible = true;
                    divOrdenCompra.Visible = true;
                    break;
                case TiposComprobante.NotaCrédito:
                    lblVentanaTitulo.Text = "Nota de Crédito";

                    divMoneda.Visible = true;
                    divTipoCambio.Visible = true;
                    divMetodoPago.Visible = true;
                    divFormaPago.Visible = true;
                    divCondicionesPago.Visible = true;
                    divUsoCfdi.Visible = true;
                    divExportacion.Visible = true;
                    divTipoRelacion.Visible = true;
                    divVendedor.Visible = false;
                    divOrdenCompra.Visible = false;

                    ddlMoneda.Enabled = true;
                    ddlMetodoPago.Enabled = true;
                    ddlFormaPago.Enabled = true;
                    txbCondicionesPago.Enabled = true;
                    ddlUsoCfdi.Enabled = false;
                    ddlExportacion.Enabled = true;
                    ddlTipoRelacion.Enabled = true;

                    rfvMoneda.Enabled = true;
                    revTipoCambio.Enabled = true;
                    rfvMetodoPago.Enabled = true;
                    rfvFormaPago.Enabled = true;
                    rfvUsoCfdi.Enabled = true;
                    rfvTipoRelacion.Enabled = true;

                    btnFacturaGlobal.Visible = false;
                    break;
                case TiposComprobante.ComprobantePago:
                    lblVentanaTitulo.Text = "Comprobante de Pago";

                    divMoneda.Visible = true;
                    divTipoCambio.Visible = false;
                    divMetodoPago.Visible = false;
                    divFormaPago.Visible = false;
                    divCondicionesPago.Visible = false;
                    divUsoCfdi.Visible = true;
                    divExportacion.Visible = false;
                    divTipoRelacion.Visible = false;
                    divVendedor.Visible = false;
                    divOrdenCompra.Visible = false;

                    ddlMoneda.Enabled = false;
                    ddlMetodoPago.Enabled = false;
                    ddlFormaPago.Enabled = false;
                    txbCondicionesPago.Enabled = false;
                    ddlUsoCfdi.Enabled = false;
                    ddlExportacion.Enabled = false;
                    ddlTipoRelacion.Enabled = false;

                    rfvMoneda.Enabled = true;
                    revTipoCambio.Enabled = false;
                    rfvMetodoPago.Enabled = false;
                    rfvFormaPago.Enabled = false;
                    rfvUsoCfdi.Enabled = true;
                    rfvTipoRelacion.Enabled = false;

                    if (ddlMoneda.Items.FindByText("XXX") != null)
                        ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText("XXX").Value;
                    else
                        ddlMoneda.SelectedIndex = 0;

                    btnFacturaGlobal.Visible = false;
                    break;
                case TiposComprobante.None:
                default:
                    if (errorOnNotDefined)
                    {
                        lblVentanaTitulo.Text = "Comprobante CFDI";

                        ShowErrorMessageBox("No se ha indicado el tipo de comprobante.", "NoAbrir");
                    }
                    break;
            }
        }

        private void ClearFields()
        {
            ComprobanteCfdiID = -1;
            ClienteID = -1;
            lblNombre.Text = "";
            lblRFC.Text = "";

            FacturaGlobal = false;
            if (ddlMoneda.Items.FindByText(MonedaLocal) != null)
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(MonedaLocal).Value;
            else
                ddlMoneda.SelectedIndex = 0;
            txbTipoCambio.Text = "1";
            ddlMetodoPago.SelectedIndex = 0;
            ddlFormaPago.SelectedIndex = 0;
            txbCondicionesPago.Text = "";
            if (ddlExportacion.Items.FindByValue("01") != null)
                ddlExportacion.SelectedValue = "01";
            else if (ddlExportacion.Items.Count > 0)
                ddlExportacion.SelectedIndex = 0;
            if (ddlUsoCfdi.Items.Count > 0)
                ddlUsoCfdi.SelectedIndex = 0;
            ddlTipoRelacion.SelectedIndex = 0;
            ddlVendedor.SelectedIndex = 0;
            txbOrdenCompra.Text = "";

            txbTipoCambio.Enabled = false;
            ddlMetodoPago.Enabled = true;
            ddlFormaPago.Enabled = true;
            txbCondicionesPago.Enabled = true;
            ddlExportacion.Enabled = true;
            ddlUsoCfdi.Enabled = true;
            divInformacionGlobalDatos.Visible = false;
            btnEditarCliente.Visible = true;
            btnCambiarCliente.Visible = true;

            SetTipoComprobante(false);
        }

        private void SetEmpresa(int empresaId)
        {
            Empresa empresa;

            if (EmpresaID != empresaId)
            {
                empresa = new Empresa(empresaId);
                EmpresaID = empresa.ID;
                EmpresaMexicana = empresa.EsEmpresaMexicana();
                lblRFCLabel.Text = EmpresaMexicana ? "RFC" : "ID Fiscal";
                if (!EmpresaMexicana)
                {
                    if (ddlMoneda.Items.FindByText("XXX") != null)
                        ddlMoneda.Items.Remove(ddlMoneda.Items.FindByText("XXX"));
                    divMetodoPago.Visible = false;
                    divFormaPago.Visible = false;
                    divCondicionesPago.Visible = false;
                    divExportacion.Visible = false;
                    divUsoCfdi.Visible = false;
                    divTipoRelacion.Visible = false;
                }

                MonedaLocal = !string.IsNullOrEmpty(empresa.MonedaLocal) ? empresa.MonedaLocal : Moneda.MonedaLocalClave;
            }
        }

        private void NuevoCliente()
        {
            ClienteControl.Add(EmpresaID);
            ClienteControl.SetNombre = txbBuscarCliente.Text;
            Hide();
        }

        private bool LeerCliente()
        {
            Cliente cliente;
            ClienteConfigCFDI configCfdi;

            cliente = new Cliente();
            cliente.Read(ClienteID);

            if (cliente != null && cliente.ID != -1)
            {
                configCfdi = cliente.ConfigCFDI();

                if (cliente.EsGenericoPublicoEnGeneral)
                    SetCfdiGlobal();

                lblNombre.Text = cliente.Nombre;
                lblRFC.Text = cliente.RFC;

                // Leer usos de cfdi por el tipo de persona del cliente
                ddlUsoCfdi.DataSource = CatUsoCFDI.GetCatalogo(true).FindAll(c => cliente.TipoPersona == "F" && ((CatUsoCFDI)c).Fisica || cliente.TipoPersona == "M" && ((CatUsoCFDI)c).Moral);
                ddlUsoCfdi.DataBind();

                if (TipoComprobante == TiposComprobante.Factura && !String.IsNullOrEmpty(configCfdi.UsoCFDI) && ddlUsoCfdi.Items.FindByValue(configCfdi.UsoCFDI) != null)
                    ddlUsoCfdi.SelectedValue = configCfdi.UsoCFDI;
                else if (TipoComprobante == TiposComprobante.ComprobantePago && ddlUsoCfdi.Items.FindByValue("CP01") != null)
                    ddlUsoCfdi.SelectedValue = "CP01";
                else if (TipoComprobante == TiposComprobante.NotaCrédito && ddlUsoCfdi.Items.FindByValue("G02") != null)
                    ddlUsoCfdi.SelectedValue = ddlUsoCfdi.Items.FindByValue("G02").Value;

                return true;
            }
            else
                return false;
        }

        private bool SaveObject()
        {
            Empresa empresa;
            ComprobanteCFDI comprobante;
            ClienteConfigCFDI configCfdi;
            OrdenCompra ordenCompra;

            try
            {
                empresa = new Empresa(EmpresaID);

                switch (TipoComprobante)
                {
                    case TiposComprobante.Factura: comprobante = new Factura(ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.Emitido); break;
                    case TiposComprobante.NotaCrédito: comprobante = new NotaCredito(ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.Emitido); break;
                    case TiposComprobante.ComprobantePago: comprobante = new ComprobantePago(ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.Emitido); break;
                    default: throw new ASSafeMessageException("Tipo de comprobante no configurado.");
                }

                comprobante.EmpresaID = EmpresaID;
                comprobante.ClienteID = ClienteID;
                comprobante.MonedaID = Convert.ToInt32(ddlMoneda.SelectedValue);
                comprobante.LugarExpedicion = EmpresaMexicana ? empresa.ConfigCFDI().LugarExpedicion : "NA";
                if (TipoComprobante == TiposComprobante.Factura)
                    comprobante.MetodoPago = ddlMetodoPago.SelectedValue;
                if (TipoComprobante == TiposComprobante.Factura || TipoComprobante == TiposComprobante.NotaCrédito)
                {
                    comprobante.TipoCambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);
                    comprobante.FormaPago = ddlFormaPago.SelectedValue;
                    comprobante.CondicionesPago = txbCondicionesPago.Text;
                    comprobante.Exportacion = ddlExportacion.SelectedValue;
                }
                if (TipoComprobante == TiposComprobante.Factura)
                    comprobante.UsoCFDI = EmpresaMexicana ? ddlUsoCfdi.SelectedValue : "NA";
                if (TipoComprobante == TiposComprobante.NotaCrédito)
                    comprobante.TipoRelacion = ddlTipoRelacion.SelectedValue;

                if (TipoComprobante == TiposComprobante.Factura && FacturaGlobal)
                {
                    comprobante.InformacionGlobal = true;
                    comprobante.GlobalPeriodicidad = ddlPeriodicidad.SelectedValue;
                    comprobante.GlobalMeses = ddlMeses.SelectedValue;
                    comprobante.GlobalAño = Convert.ToInt16(txbAño.Text);
                }

                if (TipoComprobante == TiposComprobante.Factura)
                {
                    ((Factura)comprobante).VendedorID = Convert.ToInt32(ddlVendedor.SelectedValue);
                    ((Factura)comprobante).VendedorNombre = ddlVendedor.SelectedItem.Text;

                    if (!string.IsNullOrEmpty(txbOrdenCompra.Text))
                    {
                        ordenCompra = OrdenCompra.GetRecibidoByNumero(EmpresaID, txbOrdenCompra.Text, ClienteID);
                        if (ordenCompra == null || ordenCompra.NotSet || ordenCompra.Borrado)
                            throw new ASSafeMessageException("Orden de compra no encontrada");
                        else
                        {
                            ((Factura)comprobante).OrdenCompraID = ordenCompra.ID;
                            ((Factura)comprobante).OrdenCompraFolio = ordenCompra.Numero;
                        }
                    }

                    if (!EmpresaMexicana)
                        ((Factura)comprobante).NoEsCFDI = true;
                }
                comprobante.Save();

                ComprobanteCfdiID = comprobante.ID;

                // Guardar datos del cliente
                configCfdi = comprobante.Cliente.ConfigCFDI();
                if (TipoComprobante == TiposComprobante.Factura && configCfdi.UsoCFDI != comprobante.UsoCFDI)
                {
                    configCfdi.UsoCFDI = comprobante.UsoCFDI;
                    configCfdi.Save();
                }

                Saved?.Invoke(this, EventArgs.Empty);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageCrear.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar crear el nuevo comprobante");
            }

            return false;
        }

        private int CrearPublicoGeneral()
        {
            Cliente clientePublicoGeneral;

            try
            {
                clientePublicoGeneral = ASFacturas.CrearClientePublicoGeneral(new Empresa(EmpresaID));
                return clientePublicoGeneral.ID;
            }
            catch (Exception e)
            {
                lblErrorMessageInicio.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar crear el cliente PUBLICO EN GENERAL");
                return -1;
            }
        }

        private bool SeleccionarPublicoGeneral()
        {
            Cliente clientePublicoGeneral;

            try
            {
                clientePublicoGeneral = ASFacturas.GetClientePublicoGeneral(new Empresa(EmpresaID));

                if (clientePublicoGeneral == null || clientePublicoGeneral.ID == -1)
                    return false;

                SeleccionarCliente(clientePublicoGeneral.ID);

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageInicio.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar seleccionar cliente PUBLICO EN GENERAL");
                return false;
            }
        }

        private void SetCfdiGlobal()
        {
            FacturaGlobal = true;
            divInformacionGlobalDatos.Visible = true;
            txbCondicionesPago.Text = "";
            txbCondicionesPago.Enabled = false;
            ddlMetodoPago.SelectedValue = "PUE";
            ddlMetodoPago.Enabled = false;
            ddlExportacion.SelectedValue = "01";
            ddlExportacion.Enabled = false;
            ddlUsoCfdi.SelectedValue = "S01";
            ddlUsoCfdi.Enabled = false;
            ddlPeriodicidad.SelectedIndex = 0;
            ddlMeses.Items.Clear();
            txbAño.Text = DateTime.Now.Year.ToString();

            btnEditarCliente.Visible = false;
        }
        #endregion

        #region Public Methods

        public void Close()
        {
            Hide();
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Add(int empresaId, TiposComprobante tipoComprobante,
            int clienteId = -1, int monedaId = -1, double? tipoCambio = null, string metodoPago = null, string formaPago = null)
        {
            SetEmpresa(empresaId);
            ClearFields();
            TipoComprobante = tipoComprobante;

            Open();

            if (clienteId != -1)
            {
                SeleccionarCliente(clienteId);
                btnCambiarCliente.Visible = false;
            }
            if (monedaId != -1)
            {
                ddlMoneda.SelectedValue = monedaId.ToString();
                ddlMoneda.Enabled = false;
                if (ddlMoneda.SelectedItem.Text != MonedaLocal)
                {
                    txbTipoCambio.Text = TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00####");
                    txbTipoCambio.Enabled = true;
                }
                if (tipoCambio != null)
                {
                    txbTipoCambio.Text = tipoCambio?.ToString();
                    txbTipoCambio.Enabled = false;
                }
            }
            if (!string.IsNullOrWhiteSpace(metodoPago))
            {
                ddlMetodoPago.SelectedValue = metodoPago;
                ddlMetodoPago.Enabled = false;
            }
            if (!string.IsNullOrWhiteSpace(formaPago))
            {
                ddlFormaPago.SelectedValue = formaPago;
                ddlFormaPago.Enabled = false;
            }
        }

        public void SeleccionarCliente(int id)
        {
            ClienteID = id;

            txbBuscarCliente.Text = "";

            if (LeerCliente())
            {
                pnlBuscarCliente.Visible = false;
                pnlCrear.Visible = true;

                ddlMoneda.Focus();
            }
            else
                ShowErrorMessageBox("El cliente que se intenta seleccionar no existe");
        }
        #endregion
    }
}