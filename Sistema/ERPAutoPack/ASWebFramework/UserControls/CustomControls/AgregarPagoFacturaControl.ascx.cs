using AntaresSoft;
using AntaresSoft.CatalogosSAT;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class AgregarPagoFacturaControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Abierto;
        public event EventHandler Actualizado;
        public event EventHandler Cerrado;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int FacturaID
        {
            get => (int)(ViewState["FacturaID"] ?? -1);
            set => ViewState.Add("FacturaID", value);
        }
        private bool CerrarAlAgregarPago
        {
            get => (bool)(ViewState["CerrarAlAgregarPago"] ?? false);
            set => ViewState.Add("CerrarAlAgregarPago", value);
        }
        #endregion

        #region Public Properties
        public int ComprobantePagoID
        {
            get => (int)(ViewState["ComprobantePagoID"] ?? -1);
            private set => ViewState.Add("ComprobantePagoID", value);
        }
        public int ComprobantePagoDetalleID
        {
            get => (int)(ViewState["ComprobantePagoDetalleID"] ?? -1);
            private set => ViewState.Add("ComprobantePagoDetalleID", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            HidePanels();
            if (!IsPostBack)
                ReadDataSources();

            // Fix default button
            pnlData.DefaultButton = btnAgregarPago.Visible ? "btnAgregarPago" : "btnGuardar";
        }

        protected void ddlFormaPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarDatosOrdBen(ddlFormaPago.SelectedValue.ToString());
        }

        protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMoneda.SelectedValue == "-1" || ddlMoneda.SelectedItem.Text == "MXN")
            {
                txbTipoCambio.Text = "1";
                txbTipoCambio.Enabled = false;
            }
            else
            {
                txbTipoCambio.Text = TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00####");
                txbTipoCambio.Enabled = true;
            }
            if (lblMonedaFactura.Text == "")
                divTipoCambioFactura.Visible = false;
            else
            {
                if (ddlMoneda.SelectedItem.Text != lblMonedaFactura.Text && lblMonedaFactura.Text != "MXN")
                {
                    txbTipoCambioFactura.Text = TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00####");
                    divTipoCambioFactura.Visible = true;
                }
                else
                    divTipoCambioFactura.Visible = false;
            }
        }

        protected void btnEditar_Click(object sender, EventArgs e)
        {
            ActivarCamposPago(true, true);
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ComprobantePagoDetalleID != -1 && GuardarComprobantePagoDetalle())
                LeerComprobantePagoDetalle(ComprobantePagoDetalleID);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            if (ComprobantePagoDetalleID != -1)
                LeerComprobantePagoDetalle(ComprobantePagoDetalleID);
        }

        protected void txbFactura_TextChanged(object sender, EventArgs e)
        {
            Buscar(txbFactura.Text);
        }

        protected void btnBuscarFactura_Click(object sender, EventArgs e)
        {
            ComprobantePago comprobantePago;

            comprobantePago = new ComprobantePago(ComprobantePagoID);
            BuscarFactura.Abrir(EmpresaID, comprobantePago.ClienteID, "PPD", true, true, true);
        }

        protected void BuscarFactura_Seleccionado(object sender, EventArgs e)
        {
            Factura factura;

            factura = new Factura(BuscarFactura.FacturaID);
            SeleccionarFactura(factura);
        }

        protected void btnAgregarPago_Click(object sender, EventArgs e)
        {
            AgregarPagoFactura();
        }

        protected void dlstPagosFacturas_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Borrar":
                    MessageBox.Value = id.ToString();
                    MessageBox.ShowDialog("BorrarPago", "¿Deseas borrar el pago seleccionado?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
                    break;
            }
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        protected void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "BorrarPago":
                        BorrarComprobantePagoFactura(Convert.ToInt32(MessageBox.Value));
                        LeerComprobantePagoDetalle(ComprobantePagoDetalleID);
                        ClearFields(false);
                        txbFactura.Focus();
                        break;
                }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessage.Text = "";
            lblErrorMessageFactura.Text = "";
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
                ddlFormaPago.DataSource = AntaresSoft.CatalogosSAT.CatFormaPago.GetCatalogo(true);
                ddlFormaPago.DataBind();

                ddlMoneda.DataSource = Moneda.GetList(true).OrderBy(x => x.Clave);
                ddlMoneda.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los catálogos");
            }
        }

        private void Show()
        {
            // Mostrar ventana
            pnlData.Visible = true;
        }

        private void Hide()
        {
            // Mostrar ventana
            pnlData.Visible = false;
        }

        private void Inicializar(int comprobantePagoId, string formaPago = null, int facturaId = -1, double importe = 0, int monedaId = -1, double? tipoCambio = null,
            bool bloquearImporte = true)
        {
            Factura factura;

            LeerComprobantePago(comprobantePagoId);
            if (!string.IsNullOrEmpty(formaPago))
            {
                ddlFormaPago.SelectedValue = formaPago;
                ddlFormaPago.Enabled = false;
            }
            if (monedaId != -1)
            {
                ddlMoneda.SelectedValue = monedaId.ToString();
                ddlMoneda.Enabled = !bloquearImporte;
                if (ddlMoneda.SelectedItem.Text != Moneda.MonedaLocalClave)
                {
                    txbTipoCambio.Text = TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00####");
                    txbTipoCambio.Enabled = true;
                }
                if (tipoCambio != null)
                {
                    txbTipoCambio.Text = tipoCambio?.ToString();
                    if (bloquearImporte)
                        txbTipoCambio.Enabled = false;
                }
            }
            if (facturaId != -1)
            {
                factura = new Factura(facturaId);
                if (Buscar(factura))
                {
                    txbFactura.Text = factura.SerieNumero;
                    txbFactura.Enabled = false;
                    btnBuscarFactura.Enabled = false;
                }
            }
            if (importe > 0)
            {
                txbImportePago.Text = importe.ToString();
                txbImportePago.Enabled = false;
            }
        }

        private void ClearFields(bool resetAll = true)
        {
            CerrarAlAgregarPago = false;

            if (resetAll)
            {
                ActivarCamposPago(true);

                ComprobantePagoDetalleID = -1;
                txbFechaPago.Text = DateTime.Today.ToString(AppConstants.StringFormats.GenericDateFormat);
                ddlFormaPago.SelectedIndex = 0;
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText("MXN").Value;
                txbTipoCambio.Text = "1";
                txbTipoCambio.Enabled = false;
                txbReferencia.Text = "";
                lblTotal.Text = "";
                txbCuentaOrdenante.Text = "";
                txbBancoOrdenante.Text = "";
                txbRFCCuentaOrdenante.Text = "";
                txbCuentaBeneficiario.Text = "";
                txbRFCCuentaBeneficiario.Text = "";

                ddlFormaPago.Enabled = true;
                divControles.Visible = false;
                divDatosOrdBen.Visible = false;
                divPagosFacturas.Visible = false;
            }

            txbFactura.Text = "";
            txbImportePago.Text = "";
            txbFactura.Enabled = true;
            txbImportePago.Enabled = true;
            btnBuscarFactura.Enabled = true;

            ClearFieldsFactura();
        }
        private void ClearFieldsFactura()
        {
            FacturaID = -1;
            lblUUIDFactura.Text = "";
            lblTotalFactura.Text = "0.00";
            lblSaldoFactura.Text = "0.00";
            lblMonedaFactura.Text = "";
            lblTipoCambioFactura.Text = "";
            lblParcialidadFactura.Text = "";
            txbTipoCambioFactura.Text = "";

            divTipoCambioFactura.Visible = false;
            divInfoFactura.Visible = false;
        }

        private void Open()
        {
            // Procedimientos para abrir y mostrar el control
            Show();

            Abierto?.Invoke(this, EventArgs.Empty);
        }

        private void LeerComprobantePago(int comprobantePagoId)
        {
            ComprobantePago comprobantePago;
            EmpresaConfigCFDI empresaConfigCfdi;
            ClienteConfigCFDI clienteConfigCfdi;

            comprobantePago = new ComprobantePago(comprobantePagoId);
            ComprobantePagoID = comprobantePago.ID;
            EmpresaID = comprobantePago.EmpresaID;

            empresaConfigCfdi = comprobantePago.Empresa.ConfigCFDI();
            clienteConfigCfdi = comprobantePago.Cliente.ConfigCFDI();

            hfldCuentaOrdenante.Value = clienteConfigCfdi.CuentaOrdenante;
            hfldBancoOrdenante.Value = clienteConfigCfdi.BancoOrdenante;
            hfldRFCCuentaOrdenante.Value = clienteConfigCfdi.RFCCuentaOrdenante;
            hfldCuentaBeneficiario.Value = empresaConfigCfdi.CuentaBeneficiario;
            hfldRFCCuentaBeneficiario.Value = empresaConfigCfdi.RFCCuentaBeneficiario;
        }

        private void LeerComprobantePagoDetalle(int id)
        {
            ComprobantePagoDetalle comprobantePagoDetalle;

            try
            {
                comprobantePagoDetalle = new ComprobantePagoDetalle(id);
                if (comprobantePagoDetalle == null || comprobantePagoDetalle.ID == -1)
                    Close();
                else
                {
                    ComprobantePagoDetalleID = comprobantePagoDetalle.ID;
                    txbFechaPago.Text = comprobantePagoDetalle.Fecha.ToString(AppConstants.StringFormats.GenericDateFormat);
                    ddlFormaPago.SelectedValue = comprobantePagoDetalle.FormaPago;
                    ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(comprobantePagoDetalle.MonedaClave).Value;
                    txbTipoCambio.Text = comprobantePagoDetalle.TipoCambio.ToString();
                    txbReferencia.Text = comprobantePagoDetalle.Referencia;
                    lblTotal.Text = comprobantePagoDetalle.Total.ToString("#,##0.00##");
                    divControles.Visible = true;
                    txbCuentaOrdenante.Text = comprobantePagoDetalle.CuentaOrdenante;
                    txbBancoOrdenante.Text = comprobantePagoDetalle.BancoOrdenante;
                    txbRFCCuentaOrdenante.Text = comprobantePagoDetalle.RFCCuentaOrdenante;
                    txbCuentaBeneficiario.Text = comprobantePagoDetalle.CuentaBeneficiario;
                    txbRFCCuentaBeneficiario.Text = comprobantePagoDetalle.RFCCuentaBeneficiario;
                    MostrarDatosOrdBen(comprobantePagoDetalle.FormaPago);

                    dlstPagosFacturas.DataSource = comprobantePagoDetalle.Facturas;
                    dlstPagosFacturas.DataBind();
                    divPagosFacturas.Visible = true;

                    ActivarCamposPago(false);
                }
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer detalle del pago");
            }
        }

        private bool GuardarComprobantePagoDetalle()
        {
            // Guardar datos del objeto
            double tipoCambio;
            ComprobantePagoDetalle comprobantePagoDetalle;

            try
            {
                tipoCambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);

                comprobantePagoDetalle = new ComprobantePagoDetalle(ComprobantePagoDetalleID);
                comprobantePagoDetalle.Fecha = Convert.ToDateTime(txbFechaPago.Text);
                comprobantePagoDetalle.FormaPago = ddlFormaPago.SelectedValue;
                comprobantePagoDetalle.MonedaID = Convert.ToInt32(ddlMoneda.SelectedValue);
                comprobantePagoDetalle.TipoCambio = tipoCambio;
                comprobantePagoDetalle.Referencia = txbReferencia.Text;
                comprobantePagoDetalle.CuentaOrdenante = txbCuentaOrdenante.Text;
                comprobantePagoDetalle.BancoOrdenante = txbBancoOrdenante.Text;
                comprobantePagoDetalle.RFCCuentaOrdenante = txbRFCCuentaOrdenante.Text;
                comprobantePagoDetalle.CuentaBeneficiario = txbCuentaBeneficiario.Text;
                comprobantePagoDetalle.RFCCuentaBeneficiario = txbRFCCuentaBeneficiario.Text;

                comprobantePagoDetalle.Save();

                if (Actualizado != null)
                    Actualizado(this, EventArgs.Empty);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                lblErrorMessageFactura.Text = e.Message;
            }
            catch (Exception e)
            {
                lblErrorMessageFactura.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar pago de factura");
            }

            return false;
        }

        private void AgregarPagoFactura()
        {
            // Agregar pago de factura
            int facturaId, parcialidad, comprobantePagoDetalleId;
            double importe, tipoCambio, tipoCambioFactura;
            double saldoFactura;
            DateTime fechaPago;
            ComprobantePago comprobantePago;
            Factura factura;

            try
            {
                facturaId = FacturaID;
                parcialidad = lblParcialidadFactura.Text == "" ? 1 : Convert.ToInt32(lblParcialidadFactura.Text);
                importe = txbImportePago.Text == "" ? 0 : Convert.ToDouble(txbImportePago.Text);
                tipoCambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);
                tipoCambioFactura = txbTipoCambioFactura.Text == "" ? 1 : Convert.ToDouble(txbTipoCambioFactura.Text);
                saldoFactura = lblSaldoFactura.Text == "" ? 0 : Convert.ToDouble(lblSaldoFactura.Text);

                // Validaciones
                comprobantePago = new ComprobantePago(ComprobantePagoID);
                if (facturaId == -1)
                    throw new ASSafeMessageException("Seleccione la factura");
                else if (string.IsNullOrWhiteSpace(txbFechaPago.Text) || !DateTime.TryParse(txbFechaPago.Text, out fechaPago))
                    throw new ASSafeMessageException("Seleccione la fecha de pago");
                else if (importe <= 0)
                    throw new ASSafeMessageException("El importe de pago debe ser mayor que 0");
                else if (txbRFCCuentaOrdenante.Text == "XEXX010101000" && txbBancoOrdenante.Text.Trim() == "")
                    throw new ASSafeMessageException("El campo 'Nombre del banco' del ordenante es obligatorio cuando este es extranjero");
                else
                {
                    factura = new Factura(facturaId);
                    comprobantePagoDetalleId = comprobantePago.AgregarPago(fechaPago, ddlFormaPago.SelectedValue, Convert.ToInt32(ddlMoneda.SelectedValue), tipoCambio, txbReferencia.Text,
                        txbCuentaOrdenante.Text, txbBancoOrdenante.Text, txbRFCCuentaOrdenante.Text, txbCuentaBeneficiario.Text, txbRFCCuentaBeneficiario.Text,
                        factura, parcialidad, importe, tipoCambioFactura, ComprobantePagoDetalleID);

                    LeerComprobantePagoDetalle(comprobantePagoDetalleId);
                    ClearFields(false);
                    txbFactura.Focus();
                }

                Actualizado?.Invoke(this, EventArgs.Empty);

                if (CerrarAlAgregarPago)
                    Close();
            }
            catch (ASSafeMessageException e)
            {
                lblErrorMessageFactura.Text = e.Message;
            }
            catch (Exception e)
            {
                lblErrorMessageFactura.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar pago de factura");
            }
        }

        private void BorrarComprobantePagoFactura(int id)
        {
            // Borrar detalle
            try
            {
                ComprobantePagoFactura.Delete(id);

                Actualizado?.Invoke(this, EventArgs.Empty);
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el pago seleccionado");
            }
        }

        private bool Buscar(string buscar)
        {
            Factura factura;

            ClearFieldsFactura();
            if (string.IsNullOrEmpty(buscar))
                return false;

            try
            {
                factura = ComprobanteCFDI.GetComprobanteByFolioUUIDQR<Factura>(EmpresaID, buscar, ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.Emitido);
                return Buscar(factura);
            }
            catch (Exception e)
            {
                lblErrorMessageFactura.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar buscar factura");
                return false;
            }
        }
        private bool Buscar(Factura factura)
        {
            ComprobantePago comprobantePago;

            ClearFieldsFactura();

            try
            {
                comprobantePago = new ComprobantePago(ComprobantePagoID);
                txbFactura.Text = "";
                if (factura == null || factura.ID == -1 || !factura.Guardado || factura.Cancelado)
                    lblErrorMessageFactura.Text = "Factura no encotrada";
                else if (factura.ClienteID != comprobantePago.ClienteID)
                    lblErrorMessageFactura.Text = "Factura seleccionada no pertenece al mismo cliente";
                else if (factura.MetodoPago != "PPD")
                    lblErrorMessageFactura.Text = "Factura seleccionada no tiene el método de pago PPD";
                else if (!factura.Timbrado)
                    lblErrorMessageFactura.Text = "Factura seleccionada no ha sido timbrada";
                else if (factura.Saldo - ((Factura)factura).PagoPendiente <= 0)
                    lblErrorMessageFactura.Text = "Factura seleccionada no tiene un saldo pendiente de pago";
                else
                {
                    SeleccionarFactura(factura);
                    return true;
                }
            }
            catch (Exception e)
            {
                lblErrorMessageFactura.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar buscar factura");
            }

            return false;
        }

        private void SeleccionarFactura(Factura factura)
        {
            double importePago;

            importePago = factura.Saldo - factura.PagoPendiente;
            if (ddlMoneda.SelectedItem.Text != factura.MonedaClave)
            {
                if (ddlMoneda.SelectedItem.Text == "MXN")
                    importePago = importePago * factura.TipoCambio;
                else if (factura.MonedaClave == "MXN")
                    importePago = importePago / Convert.ToDouble(txbTipoCambio.Text);
                else
                    importePago = importePago * factura.TipoCambio / Convert.ToDouble(txbTipoCambio.Text);
            }

            FacturaID = factura.ID;
            txbFactura.Text = factura.SerieNumero;
            lblUUIDFactura.Text = factura.UUID;
            lblTotalFactura.Text = factura.Total.ToString("#,##0.00####");
            lblSaldoFactura.Text = (factura.Saldo - factura.PagoPendiente).ToString("#,##0.00####");
            lblMonedaFactura.Text = factura.Moneda.Clave;
            lblTipoCambioFactura.Text = factura.TipoCambio.ToString("#,##0.00####");
            lblParcialidadFactura.Text = factura.Parcialidad.ToString();
            if (txbImportePago.Enabled)
                txbImportePago.Text = importePago.ToString("#,##0.00####");
            divInfoFactura.Visible = true;
            txbImportePago.Focus();

            if (lblMonedaFactura.Text == "")
                divTipoCambioFactura.Visible = false;
            else
            {
                if (ddlMoneda.SelectedItem.Text != lblMonedaFactura.Text && lblMonedaFactura.Text != "MXN")
                {
                    txbTipoCambioFactura.Text = TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00####");
                    divTipoCambioFactura.Visible = true;
                }
                else
                    divTipoCambioFactura.Visible = false;
            }
        }

        private void ActivarCamposPago(bool activar, bool desactivarAgregarPago = false)
        {
            txbFechaPago.Enabled = activar;
            ddlFormaPago.Enabled = activar;
            ddlMoneda.Enabled = activar;
            txbTipoCambio.Enabled = activar;
            txbReferencia.Enabled = activar;
            txbCuentaOrdenante.Enabled = activar;
            txbBancoOrdenante.Enabled = activar;
            txbRFCCuentaOrdenante.Enabled = activar;
            txbCuentaBeneficiario.Enabled = activar;
            txbRFCCuentaBeneficiario.Enabled = activar;

            btnEditar.Visible = !activar;
            btnGuardar.Visible = activar;
            btnCancelar.Visible = activar;
            btnNuevo.Enabled = !activar;

            divAgregarPago.Visible = !desactivarAgregarPago;
            pnlData.DefaultButton = !desactivarAgregarPago ? "btnAgregarPago" : "btnGuardar";
        }

        private void MostrarDatosOrdBen(string forma_pago)
        {
            divDatosOrdBen.Visible = false;
            if (((CatFormaPago)CatFormaPago.GetCatalogo().GetByClave(forma_pago)).Bancarizado)
            {
                if (ComprobantePagoDetalleID == -1)
                {
                    txbCuentaOrdenante.Text = hfldCuentaOrdenante.Value;
                    txbBancoOrdenante.Text = hfldBancoOrdenante.Value;
                    txbRFCCuentaOrdenante.Text = hfldRFCCuentaOrdenante.Value;
                    txbCuentaBeneficiario.Text = hfldCuentaBeneficiario.Value;
                    txbRFCCuentaBeneficiario.Text = hfldRFCCuentaBeneficiario.Value;
                }
                divDatosOrdBen.Visible = true;
                divBancoOrdenante.Visible = true;
                divBeneficiario.Visible = true;
                if (ddlFormaPago.SelectedValue == "05")
                {
                    divBancoOrdenante.Visible = false;
                    txbBancoOrdenante.Text = "";
                }
                if (ddlFormaPago.SelectedValue == "06")
                {
                    divBancoOrdenante.Visible = false;
                    divBeneficiario.Visible = false;
                    txbBancoOrdenante.Text = "";
                    txbCuentaBeneficiario.Text = "";
                    txbRFCCuentaBeneficiario.Text = "";
                }
            }
        }
        #endregion

        #region Public Methods
        public void Agregar(int comprobante_pago_id, bool cerrarAlAgregarPago = false, string formaPago = null, int factura_id = -1, double importe = 0,
            int moneda_id = -1, double? tipoCambio = null, bool bloquearImporte = true)
        {
            ClearFields();
            CerrarAlAgregarPago = cerrarAlAgregarPago;
            Inicializar(comprobante_pago_id, formaPago, factura_id, importe, moneda_id, tipoCambio, bloquearImporte);
            Open();
        }

        public void Editar(int comprobante_pago_id, int id)
        {
            ClearFields();
            Inicializar(comprobante_pago_id);
            LeerComprobantePagoDetalle(id);
            Open();
        }

        public void Close()
        {
            // Cerrar el control

            Hide();

            Cerrado?.Invoke(this, EventArgs.Empty);
        }
        #endregion
    }
}