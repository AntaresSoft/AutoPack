using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.Inventarios;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.remisiones
{
    public partial class remision : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int RemisionID
        {
            get => (int)(ViewState["HeaderID"] ?? -1);
            set => ViewState.Add("HeaderID", value);
        }
        private int RemisionDetalleID
        {
            get => (int)(ViewState["DetailID"] ?? -1);
            set => ViewState.Add("DetailID", value);
        }
        private int ProductoID
        {
            get => (int)(ViewState["ProductoID"] ?? -1);
            set => ViewState.Add("ProductoID", value);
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
        private int MonedaID
        {
            get => (int)(ViewState["MonedaID"] ?? -1);
            set => ViewState.Add("MonedaID", value);
        }
        private double TipoCambioFactor
        {
            get => (double)(ViewState["TipoCambioFactor"] ?? 1);
            set => ViewState.Add("TipoCambioFactor", value);
        }

        protected bool ReadOnly
        {
            get => (bool)(ViewState["ReadOnly"] ?? false);
            set => ViewState.Add("ReadOnly", value);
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
            if (SetGuardado())
                ReadHeader();
        }

        protected void btnEditar_Click(object sender, EventArgs e)
        {
            if (SetGuardado(false))
                ReadHeader();
        }

        protected void btnImprimir_Click(object sender, EventArgs e)
        {
            Imprimir();
        }

        protected void btnProcesarInventario_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("ProcesarInventario", "¿Deseas procesar el inventario de esta remisión?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void btnCrearFactura_Click(object sender, EventArgs e)
        {
            ComprobanteCFDIControl.Add(
                EmpresaID,
                UserControls.ObjectDataControls.ComprobanteCFDIControl.TiposComprobante.Factura,
                ClienteID,
                MonedaID,
                TipoCambioFactor);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Cancelar", "¿Deseas cancelar esta remisión?",
                AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void ProductoControl_Saved(object sender, EventArgs e)
        {
            SeleccionarProducto(new Producto(ProductoControl.ProductoID));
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

        protected void lbtnFactura_Click(object sender, EventArgs e)
        {
            AbrirFactura(Convert.ToInt32(lbtnFactura.CommandArgument));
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
        protected void rbtnlTipoConcepto_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeleccionarTipoConcepto();
            ClearFieldsDetail();
        }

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

        protected void ddlUnidadMedida_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConsultarProductoExistencia();
        }

        protected void ibtnAgregarUnidadMedida_Click(object sender, ImageClickEventArgs e)
        {
            UnidadMedidaControl.Add(EmpresaID);
        }

        protected void UnidadMedidaControl_Updated(object sender, EventArgs e)
        {
            ReadDataSources("UnidadMedida");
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
                txbDescripcion.Focus();
            }
        }

        protected void btnCancelDetail_Click(object sender, EventArgs e)
        {
            ClearFieldsDetail();
            txbDescripcion.Focus();
        }

        protected void dlstDetail_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    OpenDetail(id);
                    txbDescripcion.Focus();
                    break;
                case "Delete":
                    MessageBox.Value = id.ToString();
                    MessageBox.ShowDialog("DeleteDetail", "¿Deseas borrar este concepto?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
                    break;
            }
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

        protected void ComprobanteCFDIControl_Saved(object sender, EventArgs e)
        {
            if (CrearFactura(ComprobanteCFDIControl.ComprobanteCfdiID))
            {
                MessageBox.Value = ComprobanteCFDIControl.ComprobanteCfdiID.ToString();
                MessageBox.ShowDialog("FacturaCreada", "La factura ha sido creada");
            }
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "Cancelar":
                        if (Cancelar())
                            ReadHeader();
                        break;
                    case "DeleteDetail":
                        if (DeleteDetail(Convert.ToInt32(MessageBox.Value)))
                            ReadHeader();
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
                    case "FacturaCreada":
                        AbrirFactura(Convert.ToInt32(MessageBox.Value));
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
                    ddlMoneda.DataSource = Moneda.GetList().OrderBy(mon => mon.Clave);
                    ddlMoneda.DataBind();

                    ddlVendedor.DataSource = Vendedor.GetList(EmpresaID, true).OrderBy(v => v.Nombre);
                    ddlVendedor.DataBind();

                    ddlConsultaAlmacen.DataSource = Almacen.GetList(EmpresaID, addEmpty: true);
                    ddlConsultaAlmacen.DataBind();
                    if (ddlConsultaAlmacen.Items.FindByValue(Helper.AlmacenesIDs.Principal.ToString()) == null)
                        ddlConsultaAlmacen.SelectedIndex = 0;
                    else
                        ddlConsultaAlmacen.SelectedValue = Helper.AlmacenesIDs.Principal.ToString();
                }

                if (string.IsNullOrEmpty(dataSourceName) || dataSourceName == "UnidadMedida")
                    ReadDataSourcesUnidadMedida();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }
        private void ReadDataSourcesUnidadMedida(bool aplicaInventario = false, int productoId = -1)
        {
            Producto producto;
            List<UnidadMedida> unidadesMedida;

            if (!aplicaInventario || productoId == -1)
                unidadesMedida = UnidadMedida.GetList(EmpresaID, true);
            else
            {
                producto = new Producto(productoId);
                unidadesMedida = new List<UnidadMedida>();
                unidadesMedida.Add(producto.UnidadMedidaEntrada);
                unidadesMedida.AddRange(producto.UnidadesMedida.Select(pum => pum.UnidadMedida));
            }

            ddlUnidadMedida.DataSource = unidadesMedida.OrderBy(um => um.Abreviacion);
            ddlUnidadMedida.DataBind();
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

            lblMoneda.Visible = !edit;
            lblTipoCambio.Visible = !edit;
            lblDescripcion.Visible = !edit;
            lblVendedor.Visible = !edit;
            lblEstatusEntrega.Visible = !edit;
            lblOrdenCompra.Visible = !edit;
            lblNota.Visible = !edit;

            ddlMoneda.Visible = edit;
            txbTipoCambio.Visible = edit;
            txbDescripcion.Visible = edit;
            ddlVendedor.Visible = edit;
            rbtnlEstatusEntrega.Visible = edit;
            txbOrdenCompra.Visible = edit;
            divTipoCambio.Visible = edit || lblMoneda.Text != Moneda.MonedaLocalClave;
            txbNota.Visible = edit;

            divCambiarCliente.Visible = edit;

            btnEditHeader.Visible = !edit;
            btnSaveHeader.Visible = edit;
            btnCancelHeader.Visible = edit;

            btnGuardar.Enabled = !edit;

            if (!edit)
            {
                SeleccionarClienteControl.Close();
                ClienteControl.Close();
            }
        }

        private void ReadHeader()
        {
            Remision remision;

            try
            {
                if (!IsPostBack)
                {
                    RemisionID = string.IsNullOrWhiteSpace(Request.QueryString["id"]) ? -1 : Convert.ToInt32(Request.QueryString["id"]);
                    if (RemisionID == -1)
                        ReturnPage();
                    SetEditHeader(false);
                }

                remision = new Remision(RemisionID);
                if (remision == null || remision.NotSet || remision.Borrado)
                    ReturnPage();

                // Leer datos del objeto
                ReadOnly = remision.Guardado || remision.Cancelado;

                ClienteID = remision.ClienteID;
                lblTituloRemisionNumero.Text = ControlFolio.GetSerieSingleSerie(EmpresaID, ControlFolio.TipoFolio.Remisiones) + remision.Numero.ToString();
                lblFecha.Text = AppUtilities.GetFechaEspanol(remision.Fecha);
                lblEstatus.Text = remision.Estatus.ToUpper() + (remision.FacturaCreada ? " - Factura Creada" : "");
                lblEstatus.ForeColor = remision.Cancelado ? Color.Red : remision.Guardado ? Color.Green : Color.FromArgb(203, 203, 9);
                imgAplicarInventario.Visible = remision.AplicarInventario && !remision.InventarioProcesado;
                imgInventarioProcesado.Visible = remision.AplicarInventario && remision.InventarioProcesado;
                hfldClienteCorreo.Value = remision.Cliente.Direccion.Correo;
                lblClienteNumero.Text = remision.Cliente.Numero.ToString();
                lblClienteNombre.Text = remision.Cliente.Nombre;
                lblDescripcion.Text = remision.Descripcion;
                txbDescripcion.Text = remision.Descripcion;
                lblVendedor.Text = remision.VendedorNombre;
                if (ddlVendedor.Items.FindByValue(remision.VendedorID.ToString()) != null)
                    ddlVendedor.SelectedValue = remision.VendedorID.ToString();
                else
                    ddlVendedor.SelectedIndex = 0;
                lblEstatusEntrega.Text = remision.EstatusEntrega == 0 ? "En Progreso" : remision.EstatusEntrega == 1 ? "Parcial" : "Entregada";
                rbtnlEstatusEntrega.SelectedValue = remision.EstatusEntrega.ToString();
                lblOrdenCompra.Text = remision.OrdenCompra;
                txbOrdenCompra.Text = remision.OrdenCompra;
                lbtnFactura.Text = !remision.FacturaCreada ? "-" : remision.Factura.SerieNumero;
                lbtnFactura.CommandArgument = remision.FacturaID.ToString();
                lblCreadoPor.Text = remision.RegistryHeader.CreadoPor.Name;
                lblCanceladoPor.Text = remision.CanceladoPor.Name;
                lblFechaCancelado.Text = remision.FechaCancelado == null ? "-" : AppUtilities.GetFechaEspanol(remision.FechaCancelado.Value);
                divCanceladoPor.Visible = remision.Cancelado;
                lblNota.Text = Helper.FixTextoSaltoLinea(remision.Nota);
                txbNota.Text = remision.Nota;
                lblMoneda.Text = remision.Moneda.Clave;
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(remision.Moneda.Clave).Value;
                MonedaID = remision.MonedaID;
                hfldTipoCambio.Value = remision.TipoCambio.ToString();
                TipoCambioFactor = remision.TipoCambio;
                if (remision.MonedaID != -1 && remision.Moneda.Clave != MonedaLocal)
                {
                    lblTipoCambio.Text = remision.TipoCambio.ToString("0.00####");
                    txbTipoCambio.Text = remision.TipoCambio.ToString("0.00####");
                    txbTipoCambio.Enabled = true;
                }
                else
                {
                    lblTipoCambio.Text = "1";
                    txbTipoCambio.Text = "1";
                    txbTipoCambio.Enabled = false;
                }
                lblSubtotal.Text = remision.Subtotal.ToString("#,##0.00");
                lblDescuento.Text = remision.Descuento.ToString("#,##0.00");
                repIVA.DataSource = remision.Detalle.Where(rd => !rd.EsNota && rd.ImpuestoPorc > 0).GroupBy(rd => rd.ImpuestoPorc).Select(rd => new { ImpuestoPorc = rd.Key * 100, Impuesto = rd.Sum(iva => iva.Impuesto) }).OrderBy(rd => rd.ImpuestoPorc);
                repIVA.DataBind();
                lblTotal.Text = remision.Total.ToString("#,##0.00");

                // Habilitar botones y paneles según estatus
                btnGuardar.Visible = !ReadOnly;
                btnEditar.Visible = remision.Guardado && !remision.Cancelado && !remision.InventarioParcial && !remision.InventarioProcesado;
                btnProcesarInventario.Visible = remision.Guardado && !remision.Cancelado && remision.AplicarInventario && !remision.InventarioProcesado && !remision.FacturaCreada;
                btnCrearFactura.Visible = remision.Guardado && !remision.Cancelado && !remision.FacturaCreada;
                btnCancelar.Visible = !remision.Cancelado && !remision.FacturaCreada;

                divTipoCambio.Visible = remision.Moneda.Clave != MonedaLocal;

                // Leer detalle
                GetDetail();

                // Gastos
                divGastos.Visible = false;
                if (remision.Guardado && (remision.InventarioParcial || remision.InventarioProcesado))
                {
                    var gastos = Gasto.GetRemisionGastos(remision.ID);
                    if (gastos.Any())
                    {
                        divGastos.Visible = true;
                        dlstGastos.DataSource = Views.GastoVistas.GetGastosVista(EmpresaID, gastos);
                        dlstGastos.DataBind();
                    }
                }

                divHeaderControls.Visible = !ReadOnly;
                pnlDetail.Visible = !ReadOnly;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos del objeto"));
            }
        }

        private void GetDetail()
        {
            Remision remision;

            try
            {
                remision = new Remision(RemisionID);
                dlstDetail.DataSource = remision.Detalle;
                dlstDetail.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer el detalle del objeto"));
            }
        }

        private bool SaveHeader()
        {
            Remision remision;

            if (ReadOnly)
                return false;

            try
            {
                remision = new Remision(RemisionID);
                if (remision == null || remision.NotSet)
                    return false;

                remision.Descripcion = txbDescripcion.Text;
                remision.VendedorID = Convert.ToInt32(ddlVendedor.SelectedValue);
                remision.VendedorNombre = remision.Vendedor.Nombre;
                remision.EstatusEntrega = Convert.ToInt32(rbtnlEstatusEntrega.SelectedValue);
                remision.OrdenCompra = txbOrdenCompra.Text;
                remision.Nota = txbNota.Text;
                remision.MonedaID = Convert.ToInt32(ddlMoneda.SelectedValue);
                remision.TipoCambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);
                remision.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageHeader.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos del objeto");
            }

            return false;
        }

        private bool SetGuardado(bool guardar = true)
        {
            Remision remision;

            try
            {
                remision = new Remision(RemisionID);
                if (guardar)
                    remision.SetGuardado();
                else
                    remision.SetEditar();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar la remisión"));
            }

            return false;
        }

        private bool Cancelar()
        {
            Remision remision;

            try
            {
                remision = new Remision(RemisionID);
                remision.Cancelar();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cancelar la remisión"));
            }

            return false;
        }
        #endregion

        #region Detail
        private void ClearFieldsDetail()
        {
            ReadDataSources();

            rbtnlTipoConcepto.Enabled = true;

            RemisionDetalleID = -1;
            ProductoID = -1;
            lblProductoCodigo.Text = "-";
            txbConcepto.Text = "";
            txbCantidad.Text = "";
            ddlUnidadMedida.SelectedIndex = 0;
            ibtnAgregarUnidadMedida.Enabled = true;
            txbPrecioUnit.Text = "";
            txbDescuento.Text = "";
            txbOrdenCompraDetalle.Text = "";

            txbConceptoNota.Text = "";

            divInventarios.Visible = false;
            lblProductoExistencia.Text = "";
            lblProductoExistenciaUM.Text = "";

            btnSaveDetail.Text = "Agregar";
        }

        private void OpenDetail(int id)
        {
            RemisionDetalle detalle;

            if (ReadOnly)
                return;

            try
            {
                detalle = new RemisionDetalle(id);
                if (detalle == null || detalle.NotSet)
                    return;

                RemisionDetalleID = detalle.ID;
                if (!detalle.EsNota)
                {
                    ProductoID = detalle.ProductoID;
                    lblProductoCodigo.Text = detalle.ProductoID == -1 ? "-" : detalle.Producto.Codigo;
                    txbConcepto.Text = detalle.Concepto;
                    txbCantidad.Text = detalle.Cantidad.ToString("#,##0.##");
                    ReadDataSourcesUnidadMedida(detalle.Producto.AplicarInventario, detalle.ProductoID);
                    if (ddlUnidadMedida.Items.FindByValue(detalle.UnidadMedidaID.ToString()) != null)
                        ddlUnidadMedida.SelectedValue = detalle.UnidadMedidaID.ToString();
                    txbPrecioUnit.Text = detalle.PrecioUnitario.ToString("#,##0.####");
                    txbDescuento.Text = detalle.Descuento.ToString("#,##0.####");
                    txbOrdenCompraDetalle.Text = detalle.OrdenCompra;

                    rbtnlTipoConcepto.SelectedValue = "Producto";
                }
                else
                {
                    txbConceptoNota.Text = detalle.Concepto;

                    rbtnlTipoConcepto.SelectedValue = "Nota";
                }

                SeleccionarTipoConcepto();
                rbtnlTipoConcepto.Enabled = false;
                btnSaveDetail.Text = "Guardar";
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos del concepto");
            }
        }

        private bool SaveDetail()
        {
            double cantidad, precio_unit, descuento;
            RemisionDetalle detalle;
            Producto producto;

            if (ReadOnly)
                return false;

            cantidad = txbCantidad.Text == "" ? 0 : Convert.ToDouble(txbCantidad.Text);
            precio_unit = txbPrecioUnit.Text == "" ? 0 : Convert.ToDouble(txbPrecioUnit.Text);
            descuento = txbDescuento.Text == "" ? 0 : Convert.ToDouble(txbDescuento.Text);

            try
            {
                if (ProductoID == -1)
                    producto = null;
                else
                    producto = new Producto(ProductoID);

                if (rbtnlTipoConcepto.SelectedValue == "Producto" && cantidad <= 0)
                    throw new ASSafeMessageException("La cantidad debe ser mayor que 0");

                if (RemisionDetalleID == -1)
                    detalle = new RemisionDetalle { RemisionID = RemisionID };
                else
                    detalle = new RemisionDetalle(RemisionDetalleID);
                if (rbtnlTipoConcepto.SelectedValue == "Producto")
                {
                    detalle.ProductoID = ProductoID;
                    detalle.Codigo = producto == null || producto.NotSet ? null : producto.Codigo;
                    detalle.Concepto = txbConcepto.Text;
                    detalle.Cantidad = cantidad;
                    detalle.UnidadMedidaID = Convert.ToInt32(ddlUnidadMedida.SelectedValue);
                    detalle.UnidadMedida = ddlUnidadMedida.SelectedItem.Text;
                    detalle.PrecioUnitario = precio_unit;
                    detalle.Descuento = descuento;
                    detalle.OrdenCompra = txbOrdenCompraDetalle.Text.Trim();

                    detalle.AplicarInventario = producto == null ? false : producto.AplicarInventario;
                }
                else
                {
                    detalle.Concepto = txbConceptoNota.Text;
                    detalle.EsNota = true;
                }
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
                RemisionDetalle.Delete(id);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el concepto");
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
                    lblClienteNumero.Text = cliente.Numero.ToString();
                    lblClienteNombre.Text = cliente.Nombre;
                }
            }
            catch (Exception e)
            {
                lblErrorMessageHeader.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cambiar el cliente");
            }
        }

        private void SeleccionarTipoConcepto()
        {
            divAgregarProducto.Visible = rbtnlTipoConcepto.SelectedValue == "Producto";
            divAgregarNota.Visible = rbtnlTipoConcepto.SelectedValue == "Nota";
        }

        private void BuscarProductos(string codigo)
        {
            Producto producto;

            try
            {
                producto = Producto.GetByCodigoBarras(EmpresaID, codigo);
                if (producto == null || producto.NotSet)
                    producto = Producto.GetByCodigo(EmpresaID, codigo);
                if (producto == null || producto.NotSet)
                {
                    if (RemisionDetalleID == -1)
                        ClearFieldsDetail();
                    BuscarProducto.Buscar(EmpresaID, codigo);
                }
                else
                {
                    SeleccionarProducto(producto);
                    BuscarProducto.Cerrar();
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
            Remision remision;

            remision = new Remision(RemisionID);
            precioUnit = Moneda.ConvertirTipoCambio(producto.PrecioUnitario, producto.MonedaPrecioClave, remision.Moneda.Clave, remision.TipoCambio);

            ProductoID = producto.ID;
            ReadDataSourcesUnidadMedida(producto.AplicarInventario, ProductoID);

            lblProductoCodigo.Text = string.IsNullOrEmpty(producto.Codigo) ? "-" : producto.Codigo;
            txbConcepto.Text = producto.Nombre;
            if (ddlUnidadMedida.Items.FindByValue(producto.UnidadMedidaSalidaID.ToString()) != null)
                ddlUnidadMedida.SelectedValue = producto.UnidadMedidaSalidaID.ToString();
            txbPrecioUnit.Text = precioUnit.ToString("#,##0.00##");
            txbConcepto.Focus();

            ibtnAgregarUnidadMedida.Enabled = !producto.AplicarInventario;
            divInventarios.Visible = producto.AplicarInventario;
            if (producto.AplicarInventario)
                ConsultarProductoExistencia();
        }

        private void Imprimir()
        {
            DocumentoPDF docPdf = new DocumentoPDF();

            try
            {
                docPdf.Remision(new Remision(RemisionID));
                docPdf.ShowPDF(string.Format("Remision {0}", lblTituloRemisionNumero.Text));
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar imprimir remisión"));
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
                producto = new Producto(ProductoID);
                unidadMedida = producto.UnidadMedidaSalida;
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
            Remision remision;

            try
            {
                remision = new Remision(RemisionID);
                remision.Procesar(almacenId, procesarSoloConStock: InventarioParcial);

                return true;
            }
            catch (ASInventarioNoToStockException)
            {
                MessageBox.ShowDialog("InventarioParcial", @"Uno o mas productos en la remisión no cuenta con suficiente existencia en inventario.<br /><br />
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

        private bool CrearFactura(int facturaId)
        {
            Remision remision;

            try
            {
                remision = new Remision(RemisionID);
                remision.CrearFactura(facturaId);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar crear la factura"));
            }

            return false;
        }

        private void AbrirFactura(int facturaId)
        {
            if (facturaId != -1)
                Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("/facturacion/factura.aspx?id={0}", facturaId)));
        }
        #endregion
    }
}