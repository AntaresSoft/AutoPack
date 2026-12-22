using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.Inventarios;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.facturacion
{
    public partial class invoice : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int FacturaID
        {
            get => (int)(ViewState["HeaderID"] ?? -1);
            set => ViewState.Add("HeaderID", value);
        }
        private int FacturaDetalleID
        {
            get => (int)(ViewState["DetailID"] ?? -1);
            set => ViewState.Add("DetailID", value);
        }
        private int ClienteID
        {
            get => (int)(ViewState["ClienteID"] ?? -1);
            set => ViewState.Add("ClienteID", value);
        }
        private int ProductoID
        {
            get => (int)(ViewState["ProductoID"] ?? -1);
            set => ViewState.Add("ProductoID", value);
        }
        private string MonedaLocal
        {
            get => ViewState["MonedaLocal"] as string;
            set => ViewState.Add("MonedaLocal", value);
        }

        protected bool ReadOnly
        {
            get => (bool)(ViewState["ReadOnly"] ?? false);
            set => ViewState.Add("ReadOnly", value);
        }
        private bool AgregarNota
        {
            get => (bool)(ViewState["AgregarNota"] ?? false);
            set => ViewState.Add("AgregarNota", value);
        }
        private bool InventarioParcial
        {
            get => (bool)(ViewState["InventarioParcial"] ?? false);
            set => ViewState.Add("InventarioParcial", value);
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
                SetEmpresa(EmpresaInfo.GetEmpresaSeleccionadaID());

                ReadDataSources();
                ReadHeader();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            ReturnPage();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("GuardarFactura",
                "Una vez guardadala factura ya no se podrán realizar cambios.<br /><br />¿Deseas guardar la factura?",
                AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void btnImprimir_Click(object sender, EventArgs e)
        {
            Imprimir(((Button)sender).CommandName == "Proforma");
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {

        }

        protected void btnProcesarInventario_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("ProcesarInventario", "¿Deseas procesar el inventario de esta factura?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Cancelar", "¿Deseas cancelar esta factura?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void btnTerminosCondiciones_Click(object sender, EventArgs e)
        {
            TerminosCondicionesControl.Open(FacturaID);
        }

        #region Header
        protected void lbtnCambiarCliente_Click(object sender, EventArgs e)
        {
            SeleccionarClienteControl.Abrir(EmpresaID);
        }

        protected void SeleccionarClienteControl_ClienteSeleccionado(object sender, EventArgs e)
        {
            CambiarCliente(SeleccionarClienteControl.ClienteID);
        }

        protected void SeleccionarClienteControl_NuevoCliente(object sender, EventArgs e)
        {
            ClienteControl.Add(EmpresaID);
        }

        protected void ClienteControl_Saved(object sender, EventArgs e)
        {
            CambiarCliente(ClienteControl.ClienteID);
        }

        protected void ClienteControl_Canceled(object sender, EventArgs e)
        {
            SeleccionarClienteControl.Abrir(EmpresaID);
        }

        protected void ibtnAgregarDireccion_Click(object sender, ImageClickEventArgs e)
        {
            DireccionControl.Add(LocalConstants.PaisesClaves.EstadosUnidos);
        }

        protected void DireccionControl_Saved(object sender, EventArgs e)
        {
            if (AddClienteDireccion(DireccionControl.DireccionID))
            {
                ReadClienteDirecciones();
                if (ddlDireccionEnvio.Items.FindByValue(DireccionControl.DireccionID.ToString()) != null)
                    ddlDireccionEnvio.SelectedValue = DireccionControl.DireccionID.ToString();
            }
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
                    txbTipoCambio.Text = hfldTipoCambio.Value == "1" ? TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00####") : hfldTipoCambio.Value;
                txbTipoCambio.Enabled = true;
            }
        }

        protected void ibtnAgregarUnidadMedida_Click(object sender, ImageClickEventArgs e)
        {
            UnidadMedidaControl.Add(EmpresaID);
        }

        protected void UnidadMedidaControl_Updated(object sender, EventArgs e)
        {
            ReadDataSources("UnidadMedida");
        }

        protected void btnEditHeader_Click(object sender, EventArgs e)
        {
            SetEditHeader(true);
        }

        protected void btnSaveHeader_Click(object sender, EventArgs e)
        {
            if (SaveHeader())
            {
                ReadHeader();
                SetEditHeader(false);
            }
        }

        protected void btnCancelHeader_Click(object sender, EventArgs e)
        {
            SetEditHeader(false);
        }
        #endregion

        #region Detail
        protected void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            BuscarProductos(txbProducto.Text);
            txbProducto.Text = "";
        }

        protected void ibtnAgregarProducto_Click(object sender, ImageClickEventArgs e)
        {
            ProductoControl.Add(EmpresaID);
        }

        protected void BuscarProducto_Seleccionado(object sender, EventArgs e)
        {
            SeleccionarProducto(BuscarProducto.Producto);
            txbProducto.Text = "";
        }

        protected void ddlConsultaAlmacen_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConsultarProductoExistencia();
        }

        protected void btnSaveDetail_Click(object sender, EventArgs e)
        {
            if (SaveDetail())
            {
                ReadHeader();
                ClearFieldsDetail();
            }
        }

        protected void btnCancelDetail_Click(object sender, EventArgs e)
        {
            ClearFieldsDetail();
        }

        protected void btnAddNota_Click(object sender, EventArgs e)
        {
            SetModoAgregarNota(true);
        }

        protected void dlstDetail_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    if (ReadOnly)
                        return;
                    OpenDetail(id);
                    break;
                case "Delete":
                    MessageBox.Value = id.ToString();
                    MessageBox.ShowDialog("DeleteDetail", "¿Deseas borrar este concepto?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
                    break;
            }
        }

        protected void ProductoControl_Saved(object sender, EventArgs e)
        {
            SeleccionarProducto(new Producto(ProductoControl.ProductoID));
        }
        #endregion

        protected void ProcesarInventarioControl_ProcesarInventario(object sender, EventArgs e)
        {
            if (ProcesarInventarioControl.AlmacenID == -1)
                ShowErrorMessageBox("Selecciona el almacén para procesar el inventario", "ProcesarInventario");
            else if (ProcesarInventario(ProcesarInventarioControl.AlmacenID))
            {
                ReadHeader();
                MessageBox.ShowDialog("El inventario ha sido procesado correctamente");
            }
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "GuardarFactura":
                        if (GuardarComprobante())
                            ReadHeader();
                        break;
                    case "Cancelar":
                        CancelarComprobante();
                        break;
                    case "DeleteDetail":
                        if (DeleteDetail(Convert.ToInt32(MessageBox.Value)))
                        {
                            ClearFieldsDetail();
                            ReadHeader();
                        }
                        break;
                    case "ProcesarInventario":
                        InventarioParcial = false;
                        ProcesarInventarioControl.Abrir(EmpresaID);
                        break;
                    case "InventarioParcial":
                        InventarioParcial = true;
                        if (ProcesarInventario(ProcesarInventarioControl.AlmacenID))
                        {
                            ReadHeader();
                            MessageBox.ShowDialog("El inventario ha sido procesado parcialmente");
                        }
                        break;
                }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageHeader.Text = "";
            lblErrorMessageDetail.Text = "";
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

        private void ReturnPage()
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        private void ReadDataSources(string dataSourceName = null)
        {
            try
            {
                if (string.IsNullOrEmpty(dataSourceName))
                {
                    ddlMoneda.DataSource = Moneda.GetList().OrderBy(x => x.Clave);
                    ddlMoneda.DataBind();

                    ddlConsultaAlmacen.DataSource = Almacen.GetList(EmpresaID, addEmpty: true);
                    ddlConsultaAlmacen.DataBind();
                    if (ddlConsultaAlmacen.Items.FindByValue(Helper.AlmacenesIDs.Principal.ToString()) == null)
                        ddlConsultaAlmacen.SelectedIndex = 0;
                    else
                        ddlConsultaAlmacen.SelectedValue = Helper.AlmacenesIDs.Principal.ToString();
                }

                if (string.IsNullOrEmpty(dataSourceName) || dataSourceName == "UnidadMedida")
                {
                    ddlUnidadMedida.DataSource = UnidadMedida.GetList(EmpresaID, true).OrderBy(um => um.Abreviacion);
                    ddlUnidadMedida.DataBind();
                }
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void SetEmpresa(int empresaId)
        {
            Empresa empresa;

            if (EmpresaID != empresaId)
            {
                empresa = new Empresa(empresaId);
                EmpresaID = empresa.ID;

                MonedaLocal = !string.IsNullOrEmpty(empresa.MonedaLocal) ? empresa.MonedaLocal : Moneda.MonedaLocalClave;
            }
        }

        #region Header
        private void SetEditHeader(bool edit)
        {
            if (ReadOnly)
                edit = false;

            lblFecha.Visible = !edit;
            lblDireccionEnvio.Visible = !edit;
            lblMoneda.Visible = !edit;
            lblTipoCambio.Visible = !edit;
            lblOrdenCompra.Visible = !edit;
            lblNota.Visible = !edit;

            txbFecha.Visible = edit;
            htxbFecha.Visible = edit;
            ddlDireccionEnvio.Visible = edit;
            ibtnAgregarDireccion.Visible = edit;
            ddlMoneda.Visible = edit;
            txbTipoCambio.Visible = edit;
            txbOrdenCompraFactura.Visible = edit;
            txbNota.Visible = edit;
            divTaxExempt.Visible = edit;

            divCambiarCliente.Visible = edit;

            btnEditHeader.Visible = !edit;
            btnSaveHeader.Visible = edit;
            btnCancelHeader.Visible = edit;
            btnTerminosCondiciones.Visible = !edit;

            btnGuardar.Enabled = !edit;

            if (!edit)
            {
                SeleccionarClienteControl.Close();
                ClienteControl.Close();
            }
        }

        private void ReadHeader()
        {
            Factura factura;

            try
            {
                if (!IsPostBack)
                {
                    FacturaID = string.IsNullOrWhiteSpace(Request.QueryString["id"]) ? -1 : Convert.ToInt32(Request.QueryString["id"]);
                    if (FacturaID == -1)
                        ReturnPage();
                    SetEditHeader(false);
                }

                factura = new Factura(FacturaID);
                if (factura == null || factura.NotSet)
                    ReturnPage();

                // Leer datos del objeto
                ReadOnly = factura.Guardado || !factura.EsEditable;

                EmpresaID = factura.EmpresaID;
                FacturaID = factura.ID;
                ClienteID = factura.ClienteID;

                lblEmpresa.Text = factura.Empresa.RFC + " - " + (!string.IsNullOrEmpty(factura.Empresa.NombreFiscal) ? factura.Empresa.NombreFiscal : factura.Empresa.Nombre);
                lblFacturaNumero.Text = factura.SerieNumero;

                lblFecha.Text = AppUtilities.GetFechaEspanol(factura.Fecha.ToString("dd/MMM/yyyy HH:mm:ss"));
                txbFecha.Text = factura.Fecha.ToString(AppConstants.StringFormats.GenericDateFormat);
                htxbFecha.Inicializar(factura.Fecha);
                lblCliente.Text = factura.Cliente.RFC + (string.IsNullOrEmpty(factura.Cliente.RFC) ? "" : " - ") + factura.Cliente.Nombre;
                hfldClienteCorreo.Value = factura.Cliente.Direccion.Correo;

                if (!IsPostBack)
                    ReadClienteDirecciones();
                lblDireccionEnvio.Text = factura.DireccionEnvio.NotSet ? factura.Cliente.Direccion.DireccionCompleta : factura.DireccionEnvio.DireccionCompleta;
                if (!factura.DireccionEnvio.NotSet && ddlDireccionEnvio.Items.FindByValue(factura.DireccionEnvioID.ToString()) != null)
                    ddlDireccionEnvio.SelectedValue = factura.DireccionEnvioID.ToString();
                else if (ddlDireccionEnvio.Items.FindByValue(factura.Cliente.DireccionID.ToString()) != null)
                    ddlDireccionEnvio.SelectedValue = factura.Cliente.DireccionID.ToString();
                else
                    ddlDireccionEnvio.SelectedIndex = 0;
                lblMoneda.Text = factura.Moneda.Clave;
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(factura.Moneda.Clave).Value;
                hfldTipoCambio.Value = factura.TipoCambio.ToString();
                if (factura.MonedaID != -1 && factura.Moneda.Clave != "MXN")
                {
                    lblTipoCambio.Text = factura.TipoCambio.ToString("0.00####");
                    txbTipoCambio.Text = factura.TipoCambio.ToString("0.00####");
                    txbTipoCambio.Enabled = true;
                }
                else
                {
                    lblTipoCambio.Text = "1";
                    txbTipoCambio.Text = "1";
                    txbTipoCambio.Enabled = false;
                }
                lblOrdenCompra.Text = factura.OrdenCompraFolio;
                txbOrdenCompraFactura.Text = factura.OrdenCompraFolio;

                lblNota.Text = factura.Nota;
                txbNota.Text = factura.Nota;
                lblEstatus.Text = factura.Estatus.ToUpper();
                lblEstatus.ForeColor = factura.Cancelado || factura.CancelacionPendiente ? Color.Red : Color.Green;
                imgAplicarInventario.Visible = factura.AplicarInventario && !factura.InventarioProcesado;
                imgInventarioProcesado.Visible = factura.AplicarInventario && factura.InventarioProcesado;
                divDatosCancelacion.Visible = factura.Cancelado;
                lblFechaCancelacion.Text = !factura.Cancelado ? "" : factura.FechaCancelacion.Value.ToString("dd/MMM/yyyy").ToUpper().Replace(".", "");
                lblUsuarioCancela.Text = factura.UsuarioCancelaID != -1 ? factura.UsuarioCancela.Name : "";
                divCanceladaPor.Visible = factura.Cancelado;
                SetEditHeader(false);

                lblSubtotal.Text = factura.Subtotal.ToString("#,##0.00");
                lblDescuento.Text = factura.Descuento.ToString("#,##0.00");
                chbTaxExempt.Checked = factura.TaxExempt;
                repIVA.DataSource = factura.FacturaDetalle.Where(fd => !fd.EsNota && fd.IVAPorc > 0).GroupBy(fm => fm.IVAPorc).Select(fm => new { IVAPorc = fm.Key * 100, IVA = fm.Sum(iva => iva.IVA) }).OrderBy(fm => fm.IVAPorc);
                repIVA.DataBind();
                lblTotal.Text = factura.Total.ToString("#,##0.00");
                
                // Habilitar botones y paneles según estatus
                btnGuardar.Visible = !factura.Guardado && factura.EsEditable;
                btnProcesarInventario.Visible = !factura.Cancelado && factura.Timbrado && factura.AplicarInventario && !factura.InventarioProcesado;
                btnCancelar.Visible = !factura.Cancelado;

                // Leer detalle
                GetDetail(factura);

                divHeaderControls.Visible = !ReadOnly;
                pnlDetail.Visible = !ReadOnly;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer la factura"));
            }
        }

        private bool SaveHeader()
        {
            Factura factura;

            if (ReadOnly)
                return false;

            try
            {
                factura = new Factura(FacturaID);
                if (factura == null || factura.NotSet)
                    return false;

                if (factura.ClienteID != ClienteID)
                {
                    factura.ClienteID = ClienteID;
                    factura.InformacionGlobal = factura.Cliente.EsPublicoEnGeneral;
                }

                factura.Fecha = htxbFecha.AsDateTime(Convert.ToDateTime(txbFecha.Text)).Value;
                factura.DireccionEnvioID = Convert.ToInt32(ddlDireccionEnvio.SelectedValue) == factura.Cliente.DireccionID ? -1 : Convert.ToInt32(ddlDireccionEnvio.SelectedValue);
                if (ddlMoneda.SelectedIndex >= 0)
                    factura.MonedaID = Convert.ToInt32(ddlMoneda.SelectedValue);
                factura.TipoCambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);
                factura.OrdenCompraFolio = txbOrdenCompraFactura.Text;

                factura.Nota = txbNota.Text;

                factura.TaxExempt = chbTaxExempt.Checked;

                factura.NoEsCFDI = true;
                factura.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageHeader.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos de la factura");
            }

            return false;
        }

        private bool GuardarComprobante()
        {
            Factura factura;

            try
            {
                factura = new Factura(FacturaID);
                factura.NoEsCFDI = true;
                factura.SetGuardado();
                ReadHeader();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar la factura"));
            }

            return false;
        }

        private void CancelarComprobante(string claveMotivoCancelacion = null, string folioSustitucion = null, string clavePrivada = null, string keyPath = null, string certPath = null, string motivoCancelacion = null)
        {
            Factura factura;

            try
            {
                factura = new Factura(FacturaID);

                factura.CancelarInvoice();
                ReadHeader();
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cancelar la factura"));
            }
        }

        private void ReadClienteDirecciones()
        {
            ddlDireccionEnvio.DataSource = ClienteDireccion.GetListByClienteID(ClienteID, true).OrderBy(dir => dir.DireccionCompleta);
            ddlDireccionEnvio.DataBind();
        }

        private bool AddClienteDireccion(int direccionId)
        {
            ClienteDireccion clienteDireccion;

            try
            {
                clienteDireccion = new ClienteDireccion(ClienteID, direccionId);
                clienteDireccion.Save();

                return true;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar agregar dirección"));
            }

            return false;
        }
        #endregion

        #region Detail
        private void SetModoAgregarNota(bool activar)
        {
            AgregarNota = activar;
            divAgregarProducto.Visible = !activar;
            divAgregarNota.Visible = activar;
            btnAddNota.Visible = !activar;
        }

        private void GetDetail(Factura factura = null)
        {
            try
            {
                if (factura == null)
                    factura = new Factura(FacturaID);

                dlstDetail.DataSource = factura.FacturaDetalle;
                dlstDetail.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer el detalle del objeto"));
            }
        }

        private void ClearFieldsDetail()
        {
            FacturaDetalleID = -1;
            ProductoID = -1;
            lblProductoCodigo.Text = "-";
            txbConcepto.Text = "";
            txbCantidad.Text = "";
            ddlUnidadMedida.SelectedIndex = 0;
            txbPrecioUnit.Text = "";
            txbDescuento.Text = "";
            txbOrdenCompra.Text = "";

            txbConceptoNota.Text = "";

            divInventarios.Visible = false;
            lblProductoExistencia.Text = "";
            lblProductoExistenciaUM.Text = "";

            SetModoAgregarNota(false);
            btnSaveDetail.Text = "Agregar";
        }

        private void OpenDetail(int id)
        {
            FacturaDetalle detalle;

            if (ReadOnly)
                return;

            try
            {
                detalle = new FacturaDetalle(id);
                if (detalle == null || detalle.NotSet)
                    return;

                FacturaDetalleID = detalle.ID;
                if (!detalle.EsNota)
                {
                    ProductoID = detalle.ProductoID;
                    lblProductoCodigo.Text = detalle.ProductoID == -1 ? "-" : detalle.Producto.Codigo;
                    txbConcepto.Text = detalle.Concepto;
                    txbCantidad.Text = detalle.Cantidad.ToString("#,##0.##");
                    if (ddlUnidadMedida.Items.FindByValue(detalle.UnidadMedidaID.ToString()) != null)
                        ddlUnidadMedida.SelectedValue = detalle.UnidadMedidaID.ToString();
                    txbPrecioUnit.Text = detalle.PrecioUnitario.ToString("#,##0.####");
                    txbDescuento.Text = detalle.Descuento.ToString("#,##0.####");
                    txbOrdenCompra.Text = detalle.OrdenCompra;
                }
                else
                {
                    txbConceptoNota.Text = detalle.Concepto;
                    SetModoAgregarNota(true);
                }

                btnSaveDetail.Text = "Guardar";
                btnAddNota.Visible = false;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos del concepto");
            }
        }

        private bool SaveDetail()
        {
            double cantidad, precio_unit, descuento;
            FacturaDetalle detalle;
            Producto producto;

            if (ReadOnly)
                return false;

            cantidad = txbCantidad.Text == "" ? 0 : Convert.ToDouble(txbCantidad.Text);
            precio_unit = txbPrecioUnit.Text == "" ? 0 : Convert.ToDouble(txbPrecioUnit.Text);
            descuento = txbDescuento.Text == "" ? 0 : Convert.ToDouble(txbDescuento.Text);

            if (!AgregarNota && cantidad == 0)
                lblErrorMessageDetail.Text = "La cantidad debe ser mayor que 0";
            else
            {
                try
                {
                    if (ProductoID == -1)
                        producto = null;
                    else
                        producto = new Producto(ProductoID);

                    if (FacturaDetalleID == -1)
                        detalle = new FacturaDetalle { FacturaID = FacturaID };
                    else
                        detalle = new FacturaDetalle(FacturaDetalleID);
                    if (!AgregarNota)
                    {
                        detalle.ProductoID = ProductoID;
                        detalle.Codigo = producto == null || producto.NotSet ? null : producto.Codigo;
                        detalle.Concepto = txbConcepto.Text;
                        detalle.Cantidad = cantidad;
                        detalle.UnidadMedidaID = Convert.ToInt32(ddlUnidadMedida.SelectedValue);
                        detalle.UnidadMedida = ddlUnidadMedida.SelectedItem.Text;
                        detalle.PrecioUnitario = precio_unit;
                        detalle.Descuento = descuento;
                        detalle.OrdenCompra = txbOrdenCompra.Text.Trim();
                        detalle.EsNota = false;

                        detalle.AplicarInventario = producto == null ? false : producto.AplicarInventario;
                    }
                    else
                    {
                        detalle.Concepto = txbConceptoNota.Text;
                        detalle.EsNota = true;
                    }
                    detalle.Factura.NoEsCFDI = true;
                    detalle.Save();

                    return true;
                }
                catch (ASSafeMessageException e)
                {
                    ShowErrorMessageBox(e.Message);
                }
                catch (Exception e)
                {
                    lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos del concepto");
                }
            }

            return false;
        }

        private bool DeleteDetail(int id)
        {
            if (ReadOnly)
                return false;

            try
            {
                if (id == -1)
                    return false;
                FacturaDetalle.Delete(id, true);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el concepto seleccionado");
            }

            return false;
        }
        #endregion

        private void CambiarCliente(int clienteId)
        {
            Cliente cliente;

            try
            {
                cliente = new Cliente(clienteId);
                if (cliente != null && !cliente.NotSet)
                {
                    ClienteID = cliente.ID;
                    lblCliente.Text = cliente.RFC + (string.IsNullOrEmpty(cliente.RFC) ? "" : " - ") + cliente.Nombre;
                }
            }
            catch (Exception e)
            {
                lblErrorMessageHeader.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cambiar el cliente");
            }
        }

        private void BuscarProductos(string codigo)
        {
            Producto producto;

            try
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    BuscarProducto.Abrir(EmpresaID);
                else
                {
                    producto = Producto.GetByCodigo(EmpresaID, codigo);
                    if (producto == null || producto.NotSet)
                        producto = Producto.GetByCodigoBarras(EmpresaID, codigo);
                    if (producto == null || producto.NotSet)
                    {
                        if (FacturaDetalleID == -1)
                            ClearFieldsDetail();

                        BuscarProducto.Buscar(EmpresaID, codigo);
                    }
                    else
                    {
                        SeleccionarProducto(producto);
                        BuscarProducto.Cerrar();
                    }
                }
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar buscar producto");
                return;
            }
        }

        private void SeleccionarProducto(Producto producto)
        {
            double precioUnit;
            Factura factura;

            try
            {
                factura = new Factura(FacturaID);
                precioUnit = Moneda.ConvertirTipoCambio(producto.PrecioUnitario, producto.MonedaPrecioClave, factura.Moneda.Clave, factura.TipoCambio);

                ProductoID = producto.ID;
                lblProductoCodigo.Text = string.IsNullOrEmpty(producto.Codigo) ? "-" : producto.Codigo;
                txbConcepto.Text = producto.Nombre;
                if (ddlUnidadMedida.Items.FindByValue(producto.UnidadMedidaSalidaID.ToString()) != null)
                    ddlUnidadMedida.SelectedValue = producto.UnidadMedidaSalidaID.ToString();
                txbPrecioUnit.Text = precioUnit.ToString("#,##0.00##");

                divInventarios.Visible = producto.AplicarInventario;
                if (producto.AplicarInventario)
                    ConsultarProductoExistencia();
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar seleccionar producto");
            }
        }

        private void Imprimir(bool proforma = false)
        {
            DocumentoPDF docPdf = new DocumentoPDF();

            try
            {
                docPdf.Invoice(new Factura(FacturaID), proforma);
                docPdf.ShowPDF(string.Format("Invoice {0}", lblFacturaNumero.Text));
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar imprimir el comprobante"));
            }
        }

        private void ConsultarProductoExistencia()
        {
            double existencia;
            UnidadMedida unidadMedida;
            Producto producto;

            if (ProductoID != -1 && ddlConsultaAlmacen.SelectedValue == "-1")
            {
                lblProductoExistencia.Text = "-";
                lblProductoExistenciaUM.Text = "";
                lblProductoExistencia.ForeColor = Color.Red;
            }
            else if (ProductoID != -1)
            {
                unidadMedida = new UnidadMedida(ddlUnidadMedida.SelectedValue);
                producto = new Producto(ProductoID);
                if (producto.AplicarInventario)
                {
                    existencia = ASInventarios.GetCantidadEnExistencia(producto,
                        new Almacen(ddlConsultaAlmacen.SelectedValue),
                        null,
                        unidadMedida.ID);

                    lblProductoExistencia.Text = existencia.ToString("#,##0.##");
                    lblProductoExistenciaUM.Text = unidadMedida.Abreviacion;
                    lblProductoExistencia.ForeColor = existencia <= 0 ? Color.Red : Color.Green;
                }
            }
        }

        private bool ProcesarInventario(int almacenId)
        {
            Factura factura;

            try
            {
                factura = new Factura(FacturaID);
                factura.Procesar(almacenId, procesarSoloConStock: InventarioParcial);

                return true;
            }
            catch (ASInventarioNoToStockException)
            {
                MessageBox.ShowDialog("InventarioParcial", @"Uno o mas productos en la factura no cuenta con suficiente existencia en inventario.<br /><br />
                    ¿Deseas procesar el inventario parcialmente?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar procesar el inventario"));
            }

            return false;
        }
        #endregion
    }
}