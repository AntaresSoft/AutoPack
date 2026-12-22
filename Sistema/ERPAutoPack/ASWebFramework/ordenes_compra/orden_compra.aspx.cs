using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.ordenes_compra
{
    public partial class orden_compra : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int OrdenCompraID
        {
            get => (int)(ViewState["HeaderID"] ?? -1);
            set => ViewState.Add("HeaderID", value);
        }
        private int OrdenCompraDetalleID
        {
            get => (int)(ViewState["DetailID"] ?? -1);
            set => ViewState.Add("DetailID", value);
        }
        private int ProductoID
        {
            get => (int)(ViewState["ProductoID"] ?? -1);
            set => ViewState.Add("ProductoID", value);
        }
        private int ProveedorID
        {
            get => (int)(ViewState["ProveedorID"] ?? -1);
            set => ViewState.Add("ProveedorID", value);
        }
        private string MonedaLocal
        {
            get => ViewState["MonedaLocal"] as string;
            set => ViewState.Add("MonedaLocal", value);
        }
        private bool EmpresaMexicana
        {
            get => (bool)(ViewState["EmpresaMexicana"] ?? false);
            set => ViewState.Add("EmpresaMexicana", value);
        }

        protected bool ReadOnly
        {
            get => (bool)(ViewState["ReadOnly"] ?? false);
            set => ViewState.Add("ReadOnly", value);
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

        protected void BuscarClienteInline_Seleccionado(object sender, EventArgs e)
        {
            hfldOrdenCompraRelacionadaID.Value = "-1";
            txbOrdenCompraRelacionada.Text = "";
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

        protected void btnRecibir_Click(object sender, EventArgs e)
        {
            RecibirOrdenCompraConFacturaControl.AbrirConOrdenCompra(OrdenCompraID);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Cancelar", "¿Deseas cancelar esta orden de compra?",
                AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void ibtnAgregarDireccion_Click(object sender, ImageClickEventArgs e)
        {
            DireccionControl.Add();
        }

        protected void DireccionControl_Saved(object sender, EventArgs e)
        {
            if (AddDireccionEnvio(DireccionControl.DireccionID))
            {
                ReadDireccionesEnvio();
                if (ddlDireccionEnvio.Items.FindByValue(DireccionControl.DireccionID.ToString()) != null)
                    ddlDireccionEnvio.SelectedValue = DireccionControl.DireccionID.ToString();
            }
        }

        protected void ProductoControl_Saved(object sender, EventArgs e)
        {
            SeleccionarProducto(new Producto(ProductoControl.ProductoID));
        }

        protected void RecibirOrdenCompraConFacturaControl_Recibido(object sender, EventArgs e)
        {
            ReadHeader();
        }

        protected void RecibirOrdenCompraConFacturaControl_Error(object sender, EventArgs e)
        {
            this.SetPageErrorMessage(RecibirOrdenCompraConFacturaControl.ErrorMessage);
        }

        #region Header

        protected void lbtnCambiarProveedor_Click(object sender, EventArgs e)
        {
            SeleccionarProveedorControl.Abrir(EmpresaID);
        }

        protected void SeleccionarProveedorControl_ProveedorSeleccionado(object sender, EventArgs e)
        {
            CambiarProveedor(SeleccionarProveedorControl.ProveedorID);
        }

        protected void SeleccionarProveedorControl_NuevoProveedor(object sender, EventArgs e)
        {
            ProveedorControl.Add(EmpresaID);
        }

        protected void ProveedorControl_Saved(object sender, EventArgs e)
        {
            CambiarProveedor(ProveedorControl.ProveedorID);
        }

        protected void ProveedorControl_Canceled(object sender, EventArgs e)
        {
            SeleccionarProveedorControl.Abrir(EmpresaID);
        }

        protected void btnCambiarProveedor_Click(object sender, EventArgs e)
        {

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

        protected void ibtnAgregarUnidadMedida_Click(object sender, ImageClickEventArgs e)
        {
            UnidadMedidaControl.Add(EmpresaID);
        }

        protected void UnidadMedidaControl_Updated(object sender, EventArgs e)
        {
            ReadDataSources("UnidadMedida");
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
            OrdenCompraDetalle detalle;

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
                case "Subir":
                    detalle = new OrdenCompraDetalle(id);
                    detalle.SubirOrden();
                    GetDetail();
                    break;
                case "Bajar":
                    detalle = new OrdenCompraDetalle(id);
                    detalle.BajarOrden();
                    GetDetail();
                    break;
            }
        }
        #endregion

        #region Archivos
        protected void btnAdjuntar_Click(object sender, EventArgs e)
        {
            AdjuntarArchivosControl.Abrir(
                LocalConstants.FolderNames.ArchivosOrdenesCompra,
                OrdenCompraID.ToString());
        }

        protected void AdjuntarArchivosControl_ArchivoAdjuntado(object sender, AdjuntarArchivoEventArgs e)
        {
            AdjuntarArchivo(e.FilePath);
        }

        protected void AdjuntarArchivosControl_MessageReturned(object sender, ReturnMessageEventArgs e)
        {
            MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
        }

        protected void dlstArchivos_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    OpenArchivo(id);
                    break;
                case "Delete":
                    MessageBox.Value = id.ToString();
                    MessageBox.ShowDialog("DeleteArchivo", "¿Deseas borrar el archivo seleccionado?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
                    break;
            }
        }

        protected void dlstArchivos_ItemCreated(object sender, DataListItemEventArgs e)
        {
            LinkButton button;
            DataListItem item = e.Item;

            if (item.ItemIndex >= 0)
            {
                button = (LinkButton)e.Item.FindControl("lbtnSelect");
                ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(button);
            }
        }
        #endregion

        protected void dlstFacturasProveedor_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Delete":
                    MessageBox.Value = id.ToString();
                    MessageBox.ShowDialog("DeleteFactura", "¿Deseas borrar esta factura?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
                    break;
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
                    case "DeleteArchivo":
                        DeleteArchivo(Convert.ToInt32(MessageBox.Value));
                        GetArchivos();
                        break;
                    case "DeleteFactura":
                        if (DeleteFactura(Convert.ToInt32(MessageBox.Value)))
                            ReadHeader();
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
                EmpresaMexicana = empresa.EsEmpresaMexicana();
                lblImpuestoLecturaLabel.Text = empresa.EsEmpresaMexicana() ? "IVA" : "Tax";
                lblImpuestoEscrituraLabel.Text = empresa.EsEmpresaMexicana() ? "IVA" : "Tax";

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
            lblContacto.Visible = !edit;
            lblDireccionEnvio.Visible = !edit;
            lblTerminosPago.Visible = !edit;
            lblNota.Visible = !edit;
            lblDescuento.Visible = !edit;
            divImpuestoPorcLectura.Visible = !edit;
            lblOrdenCompraRelacionadaCliente.Visible = !edit;
            lblOrdenCompraRelacionada.Visible = !edit;

            ddlMoneda.Visible = edit;
            txbTipoCambio.Visible = edit;
            txbDescripcion.Visible = edit;
            BuscarProveedorContacto.Visible = edit;
            ddlDireccionEnvio.Visible = edit;
            ibtnAgregarDireccion.Visible = edit;
            divTipoCambio.Visible = edit || lblMoneda.Text != Moneda.MonedaLocalClave;
            txbTerminosPago.Visible = edit;
            txbNota.Visible = edit;
            txbDescuento.Visible = edit;
            divImpuestoPorcEscritura.Visible = edit;
            txbOrdenCompraRelacionada.Visible = edit;
            BuscarClienteInline.Visible = edit;

            divCambiarProveedor.Visible = edit;

            btnEditHeader.Visible = !edit;
            btnSaveHeader.Visible = edit;
            btnCancelHeader.Visible = edit;

            btnGuardar.Enabled = !edit;

            if (!edit)
            {
                SeleccionarProveedorControl.Close();
                ProveedorControl.Close();
            }
        }

        private void ReadHeader()
        {
            OrdenCompra ordenCompra;

            try
            {
                if (!IsPostBack)
                {
                    OrdenCompraID = string.IsNullOrWhiteSpace(Request.QueryString["id"]) ? -1 : Convert.ToInt32(Request.QueryString["id"]);
                    if (OrdenCompraID == -1)
                        ReturnPage();
                    SetEditHeader(false);
                }

                ordenCompra = new OrdenCompra(OrdenCompraID);
                if (ordenCompra == null || ordenCompra.NotSet || ordenCompra.Borrado || ordenCompra.TipoOrdenCompra != OrdenCompra.TiposOrdenCompra.Emitido)
                    ReturnPage();

                // Leer datos del objeto
                ReadOnly = ordenCompra.Guardado || ordenCompra.Cancelado;

                EmpresaID = ordenCompra.EmpresaID;
                ProveedorID = ordenCompra.ProveedorID;
                lblTituloOrdenCompraNumero.Text = ordenCompra.Folio;
                lblFecha.Text = AppUtilities.GetFechaEspanol(ordenCompra.Fecha);
                lblEstatus.Text = ordenCompra.Estatus.ToUpper();
                lblEstatus.ForeColor = ordenCompra.Cancelado ? Color.Red :
                    ordenCompra.Recibido ? Color.Green : ordenCompra.RecibidoParcial ? Color.FromArgb(203, 203, 9) :
                    ordenCompra.Aprobado || ordenCompra.Guardado ? new Color() : Color.FromArgb(203, 203, 9);
                imgAprobado.Visible = ordenCompra.Aprobado;
                hfldProveedorCorreo.Value = ordenCompra.Proveedor.Direccion.Correo;
                lblProveedorNumero.Text = ordenCompra.Proveedor.Numero.ToString();
                lblProveedorNombre.Text = ordenCompra.Proveedor.Nombre;
                lblDescripcion.Text = ordenCompra.Descripcion;
                txbDescripcion.Text = ordenCompra.Descripcion;
                lblContacto.Text = ordenCompra.ProveedorContacto.Contacto;

                if (!IsPostBack)
                    ReadDireccionesEnvio();
                lblDireccionEnvio.Text = ordenCompra.DireccionEnvio.NotSet ? ordenCompra.Empresa.Direccion.DireccionCompleta : ordenCompra.DireccionEnvio.DireccionCompleta;
                if (!ordenCompra.DireccionEnvio.NotSet && ddlDireccionEnvio.Items.FindByValue(ordenCompra.DireccionEnvioID.ToString()) != null)
                    ddlDireccionEnvio.SelectedValue = ordenCompra.DireccionEnvioID.ToString();
                else if (ddlDireccionEnvio.Items.FindByValue(ordenCompra.Empresa.DireccionID.ToString()) != null)
                    ddlDireccionEnvio.SelectedValue = ordenCompra.Empresa.DireccionID.ToString();
                else
                    ddlDireccionEnvio.SelectedIndex = 0;

                lblTerminosPago.Text = ordenCompra.TerminosPago;
                txbTerminosPago.Text = ordenCompra.TerminosPago;
                lblTotalRecibido.Text = ordenCompra.TotalRecibido.ToString("#,##0.00");
                lblSaldoPorRecibir.Text = ordenCompra.SaldoPorRecibir.ToString("#,##0.00");
                lblCreadoPor.Text = ordenCompra.RegistryHeader.CreadoPor.Name;
                lblCanceladoPor.Text = ordenCompra.CanceladoPor.Name;
                lblFechaCancelado.Text = ordenCompra.FechaCancelado == null ? "-" : AppUtilities.GetFechaEspanol(ordenCompra.FechaCancelado.Value);
                divCanceladoPor.Visible = ordenCompra.Cancelado;

                if (!IsPostBack)
                    BuscarClienteInline.Inicializar(EmpresaID);
                lblOrdenCompraRelacionadaCliente.Text = ordenCompra.OrdenCompraRelacionada?.Cliente.Nombre;
                BuscarClienteInline.Seleccionar(ordenCompra.OrdenCompraRelacionadaID == -1 ? -1 : ordenCompra.OrdenCompraRelacionada.ClienteID);
                lblOrdenCompraRelacionada.Text = ordenCompra.OrdenCompraRelacionada?.Numero;
                txbOrdenCompraRelacionada.Text = ordenCompra.OrdenCompraRelacionada?.Numero;
                hfldOrdenCompraRelacionadaID.Value = ordenCompra.OrdenCompraRelacionadaID.ToString();
                hfldPrevOrdenCompraRelacionadaNumero.Value = ordenCompra.OrdenCompraRelacionada?.Numero;

                lblNota.Text = Helper.FixTextoSaltoLinea(ordenCompra.Nota);
                txbNota.Text = ordenCompra.Nota;
                lblMoneda.Text = ordenCompra.Moneda.Clave;
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(ordenCompra.Moneda.Clave).Value;
                hfldTipoCambio.Value = ordenCompra.TipoCambio.ToString();
                if (ordenCompra.MonedaID != -1 && ordenCompra.Moneda.Clave != MonedaLocal)
                {
                    lblTipoCambio.Text = ordenCompra.TipoCambio.ToString("0.00####");
                    txbTipoCambio.Text = ordenCompra.TipoCambio.ToString("0.00####");
                    txbTipoCambio.Enabled = true;
                }
                else
                {
                    lblTipoCambio.Text = "1";
                    txbTipoCambio.Text = "1";
                    txbTipoCambio.Enabled = false;
                }
                lblSubtotal.Text = ordenCompra.Subtotal.ToString("#,##0.00");
                lblDescuento.Text = ordenCompra.Descuento.ToString("#,##0.00");
                txbDescuento.Text = ordenCompra.Descuento.ToString("#,##0.00");
                lblImpuestoPorc.Text = (ordenCompra.ImpuestoPorc * 100).ToString("0.##");
                lblImpuesto.Text = ordenCompra.Impuesto.ToString("#,##0.00");
                txbImpuesto.Text = ordenCompra.ImpuestoPorc == 0 ? "" : (ordenCompra.ImpuestoPorc * 100).ToString("0.##");
                lblTotal.Text = ordenCompra.Total.ToString("#,##0.00");

                lblMoneda2.Text = ordenCompra.Moneda.Clave;

                // Contactos
                BuscarProveedorContacto.Inicializar(ordenCompra.ProveedorID);
                if (!ordenCompra.Proveedor.Contactos.Any())
                    BuscarProveedorContacto.Agregar(true);
                else if (ordenCompra.ProveedorContactoID != -1)
                    BuscarProveedorContacto.Seleccionar(ordenCompra.ProveedorContactoID);

                // Habilitar botones y paneles según estatus
                btnGuardar.Visible = !ReadOnly;
                btnEditar.Visible = ordenCompra.Guardado && !ordenCompra.Aprobado && !ordenCompra.Cancelado;
                btnRecibir.Visible = ordenCompra.Guardado && !ordenCompra.Cancelado;
                btnRecibir.Enabled = !ordenCompra.Recibido;
                btnCancelar.Visible = !ordenCompra.Cancelado;

                divTipoCambio.Visible = ordenCompra.Moneda.Clave != MonedaLocal;
                divImpuesto.Visible = !ReadOnly || ReadOnly && ordenCompra.Impuesto > 0;

                // Leer detalle
                GetDetail();

                // Leer comentarios
                PanelComentariosControl.LoadComentarios(ordenCompra);

                // Facturas del proveedor
                dlstFacturasProveedor.DataSource = ordenCompra.FacturasProveedor;
                dlstFacturasProveedor.DataBind();

                // Archios
                GetArchivos(ordenCompra);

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
            OrdenCompra ordenCompra;

            try
            {
                ordenCompra = new OrdenCompra(OrdenCompraID);
                dlstDetail.DataSource = ordenCompra.Detalle.OrderBy(dtl => dtl.Sort);
                dlstDetail.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer el detalle del objeto"));
            }
        }

        private bool SaveHeader()
        {
            int proveedor_contacto_id;
            OrdenCompra ordenCompra, ordenCompraCliente;
            ProveedorContacto proveedorContacto;

            if (ReadOnly)
                return false;

            try
            {
                ordenCompra = new OrdenCompra(OrdenCompraID);
                if (ordenCompra == null || ordenCompra.NotSet)
                    return false;

                if (string.IsNullOrWhiteSpace(txbOrdenCompraRelacionada.Text))
                    hfldOrdenCompraRelacionadaID.Value = "-1";
                else if (hfldOrdenCompraRelacionadaID.Value == "-1" && BuscarClienteInline.ClienteID == -1)
                    throw new ASSafeMessageException("Seleccione el cliente para poder agregar la orden de compra relacionada");
                else if (txbOrdenCompraRelacionada.Text != hfldPrevOrdenCompraRelacionadaNumero.Value)
                {
                    ordenCompraCliente = OrdenCompra.GetRecibidoByNumero(EmpresaID, txbOrdenCompraRelacionada.Text, BuscarClienteInline.ClienteID);
                    if (ordenCompraCliente == null || ordenCompraCliente.NotSet || ordenCompraCliente.Borrado)
                        throw new ASSafeMessageException("Orden de compra relacionada no encontrada");
                    else
                        hfldOrdenCompraRelacionadaID.Value = ordenCompraCliente.ID.ToString();
                }

                // Crear contacto
                proveedor_contacto_id = BuscarProveedorContacto.ProveedorContactoID;
                if (BuscarProveedorContacto.Nuevo && !string.IsNullOrWhiteSpace(BuscarProveedorContacto.NombreSeleccionado))
                {
                    proveedorContacto = ordenCompra.Proveedor.AgregarContacto(BuscarProveedorContacto.NombreSeleccionado);
                    proveedor_contacto_id = proveedorContacto.ID;
                }

                if (ordenCompra.ProveedorID != ProveedorID)
                    ordenCompra.ProveedorID = ProveedorID;

                ordenCompra.Descripcion = txbDescripcion.Text;
                ordenCompra.ProveedorContactoID = proveedor_contacto_id;
                ordenCompra.DireccionEnvioID = Convert.ToInt32(ddlDireccionEnvio.SelectedValue) == ordenCompra.Empresa.DireccionID ? -1 : Convert.ToInt32(ddlDireccionEnvio.SelectedValue);
                ordenCompra.TerminosPago = txbTerminosPago.Text;
                ordenCompra.OrdenCompraRelacionadaID = Convert.ToInt32(hfldOrdenCompraRelacionadaID.Value);
                ordenCompra.Nota = txbNota.Text;
                ordenCompra.MonedaID = Convert.ToInt32(ddlMoneda.SelectedValue);
                ordenCompra.TipoCambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);
                ordenCompra.Descuento = txbDescuento.Text == "" ? 0 : Convert.ToDouble(txbDescuento.Text);
                ordenCompra.ImpuestoPorc = string.IsNullOrEmpty(txbImpuesto.Text) ? 0 : Convert.ToDouble(txbImpuesto.Text) / 100;
                ordenCompra.Save();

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
            OrdenCompra ordenCompra;

            try
            {
                ordenCompra = new OrdenCompra(OrdenCompraID);
                if (guardar)
                    ordenCompra.SetGuardado();
                else
                    ordenCompra.SetEditar();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar la Orden de Compra"));
            }

            return false;
        }

        private bool Cancelar()
        {
            OrdenCompra ordenCompra;

            try
            {
                ordenCompra = new OrdenCompra(OrdenCompraID);
                ordenCompra.Cancelar();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cancelar la Orden de Compra"));
            }

            return false;
        }

        private void ReadDireccionesEnvio()
        {
            Empresa empresa;
            List<Direccion> direcciones;

            empresa = new Empresa(EmpresaID);

            direcciones = DireccionEnvio.GetListByEmpresaID(EmpresaID, true);
            direcciones.Add(empresa.Direccion);
            ddlDireccionEnvio.DataSource = direcciones.OrderBy(dir => dir.DireccionCompleta);
            ddlDireccionEnvio.DataBind();
        }

        private bool AddDireccionEnvio(int direccionId)
        {
            DireccionEnvio direccionEnvio;

            try
            {
                direccionEnvio = new DireccionEnvio();
                direccionEnvio.EmpresaID = EmpresaID;
                direccionEnvio.DireccionID = direccionId;
                direccionEnvio.Save();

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
        private void ClearFieldsDetail()
        {
            ReadDataSources();

            rbtnlTipoConcepto.Enabled = true;

            OrdenCompraDetalleID = -1;
            ProductoID = -1;
            lblProductoCodigo.Text = "-";
            txbProductoCodigoProveedor.Text = "";
            txbConcepto.Text = "";
            txbCantidad.Text = "";
            ddlUnidadMedida.SelectedIndex = 0;
            ibtnAgregarUnidadMedida.Enabled = true;
            txbPrecioUnit.Text = "";

            txbConceptoNota.Text = "";

            btnSaveDetail.Text = "Agregar";
        }

        private void OpenDetail(int id)
        {
            OrdenCompraDetalle detalle;

            if (ReadOnly)
                return;

            try
            {
                detalle = new OrdenCompraDetalle(id);
                if (detalle == null || detalle.NotSet)
                    return;

                OrdenCompraDetalleID = detalle.ID;
                if (!detalle.EsNota)
                {
                    ProductoID = detalle.ProductoID;
                    lblProductoCodigo.Text = detalle.ProductoID == -1 ? "-" : detalle.Producto.Codigo;
                    txbProductoCodigoProveedor.Text = detalle.CodigoProveedor;
                    txbConcepto.Text = detalle.Concepto;
                    txbCantidad.Text = detalle.Cantidad.ToString("#,##0.##");
                    ReadDataSourcesUnidadMedida(detalle.Producto.AplicarInventario, detalle.ProductoID);
                    if (ddlUnidadMedida.Items.FindByValue(detalle.UnidadMedidaID.ToString()) != null)
                        ddlUnidadMedida.SelectedValue = detalle.UnidadMedidaID.ToString();
                    txbPrecioUnit.Text = detalle.PrecioUnitario.ToString("#,##0.####");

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
            double cantidad, precio_unit;
            OrdenCompraDetalle detalle;
            Producto producto;

            if (ReadOnly)
                return false;

            cantidad = txbCantidad.Text == "" ? 0 : Convert.ToDouble(txbCantidad.Text);
            precio_unit = txbPrecioUnit.Text == "" ? 0 : Convert.ToDouble(txbPrecioUnit.Text);

            try
            {
                if (ProductoID == -1)
                    producto = null;
                else
                    producto = new Producto(ProductoID);

                if (rbtnlTipoConcepto.SelectedValue == "Producto" && cantidad <= 0)
                    throw new ASSafeMessageException("La cantidad debe ser mayor que 0");

                if (OrdenCompraDetalleID == -1)
                    detalle = new OrdenCompraDetalle { OrdenCompraID = OrdenCompraID };
                else
                    detalle = new OrdenCompraDetalle(OrdenCompraDetalleID);
                if (rbtnlTipoConcepto.SelectedValue == "Producto")
                {
                    detalle.ProductoID = ProductoID;
                    detalle.Concepto = txbConcepto.Text;
                    detalle.CodigoProveedor = txbProductoCodigoProveedor.Text;
                    detalle.Cantidad = cantidad;
                    detalle.UnidadMedidaID = Convert.ToInt32(ddlUnidadMedida.SelectedValue);
                    detalle.UnidadMedida = ddlUnidadMedida.SelectedItem.Text;
                    detalle.PrecioUnitario = precio_unit;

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
                OrdenCompraDetalle.Delete(id);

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

        private void CambiarProveedor(int proveedorId)
        {
            Proveedor proveedor;

            try
            {
                proveedor = new Proveedor(proveedorId);
                if (proveedor != null && !proveedor.NotSet)
                {
                    ProveedorID = proveedor.ID;
                    lblProveedorNumero.Text = proveedor.Numero.ToString();
                    lblProveedorNombre.Text = proveedor.Nombre;
                }
            }
            catch (Exception e)
            {
                lblErrorMessageHeader.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cambiar el proveedor");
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
                    if (OrdenCompraDetalleID == -1)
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
            OrdenCompra ordenCompra;

            ordenCompra = new OrdenCompra(OrdenCompraID);
            precioUnit = Moneda.ConvertirTipoCambio(producto.CostoUnitario, producto.MonedaCostoClave, ordenCompra.Moneda.Clave, ordenCompra.TipoCambio);

            ProductoID = producto.ID;
            ReadDataSourcesUnidadMedida(producto.AplicarInventario, ProductoID);
            lblProductoCodigo.Text = string.IsNullOrEmpty(producto.Codigo) ? "-" : producto.Codigo;
            txbProductoCodigoProveedor.Text = producto.Codigo;
            txbConcepto.Text = producto.Nombre;
            if (ddlUnidadMedida.Items.FindByValue(producto.UnidadMedidaSalidaID.ToString()) != null)
                ddlUnidadMedida.SelectedValue = producto.UnidadMedidaSalidaID.ToString();
            txbPrecioUnit.Text = precioUnit.ToString("#,##0.00##");
            txbConcepto.Focus();

            ibtnAgregarUnidadMedida.Enabled = !producto.AplicarInventario;
        }

        private void Imprimir()
        {
            DocumentoPDF docPdf = new DocumentoPDF();

            try
            {
                docPdf.OrdenCompra(new OrdenCompra(OrdenCompraID));
                if (EmpresaMexicana)
                    docPdf.ShowPDF(string.Format("OrdenCompra {0}", lblTituloOrdenCompraNumero.Text));
                else
                    docPdf.ShowPDF(string.Format("PO{0}", lblTituloOrdenCompraNumero.Text));
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar imprimir orden de compra"));
            }
        }

        private bool DeleteFactura(int id)
        {
            try
            {
                if (id == -1)
                    return false;
                OrdenCompraFactura.Delete(id);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar la factura"));
            }

            return false;
        }

        #region Archivos
        private void GetArchivos(OrdenCompra ordenCompra = null)
        {
            if (ordenCompra == null)
                ordenCompra = new OrdenCompra(OrdenCompraID);

            dlstArchivos.DataSource = ordenCompra.Folder.Archivos.OrderBy(a => a.Fecha);
            dlstArchivos.DataBind();
        }

        private void AdjuntarArchivo(string filePath)
        {
            OrdenCompra ordenCompra;

            try
            {
                ordenCompra = new OrdenCompra(OrdenCompraID);
                ordenCompra.AdjuntarArchivo(filePath);
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar adjuntar archivo");
            }
        }

        private void OpenArchivo(int id)
        {
            Helper.AbrirArchivoPopup(Context, id);
        }

        private void DeleteArchivo(int id)
        {
            try
            {
                Archivo.Delete(id);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el archivo seleccionado"));
            }
        }
        #endregion

        #endregion
    }
}