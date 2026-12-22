using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.CatalogosSAT;
using AntaresSoft.Inventarios;
using AntaresSoft.Modulos;
using ERPAutoPack.DataObjects.ASEntities;
using ERPAutoPack.DataObjects.Exceptions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.facturacion
{
    public partial class factura : System.Web.UI.Page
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
        protected bool NoAgregarProductos
        {
            get => (bool)(ViewState["NoAgregarProductos"] ?? false);
            set => ViewState.Add("NoAgregarProductos", value);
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
                ReadHeader();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            ReturnPage();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarComprobante();
        }

        protected void btnEditar_Click(object sender, EventArgs e)
        {
            EditarComprobante();
        }

        protected void btnSellar_Click(object sender, EventArgs e)
        {
            ClavePrivadaCSDControl.Open(EmpresaID, true, "Sellar");
        }

        protected void btnImprimir_Click(object sender, EventArgs e)
        {
            Imprimir();
        }

        protected void btnXml_Click(object sender, EventArgs e)
        {
            AbrirXML();
        }

        protected void btnXmlPreview_Click(object sender, EventArgs e)
        {
            AbrirXML(true);
        }

        protected void btnAcuseCancelacion_Click(object sender, EventArgs e)
        {
            AbrirAcuseCancelacion();
        }

        protected void btnComprobantePago_Click(object sender, EventArgs e)
        {
            //Factura factura;

            //factura = new Factura(FacturaID);
            //if (!factura.Pagada && factura.Saldo - factura.PagoPendiente <= 0)
            //    ShowErrorMessageBox("La factura tiene un pago pendiente de aplicar que saldaría la factura. <br /><br />No se puede generar comprobante de pago.");
            //else
            //{
            //    divCrearComprobantePagoSeleccionar.Visible = false;
            //    pnlCrearComprobantePago.Visible = true;
            //    rbtnlCrearComprobantePago.SelectedValue = "Nuevo";
            //}
        }

        protected void btnNotaCredito_Click(object sender, EventArgs e)
        {
            ComprobanteCFDIControl.Add(EmpresaID,
                UserControls.ObjectDataControls.ComprobanteCFDIControl.TiposComprobante.NotaCrédito,
                clienteId: ClienteID,
                metodoPago: "PUE");
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {

        }

        protected void btnProcesarInventario_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("ProcesarInventario", "¿Deseas procesar el inventario de esta factura?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void btnGenerarCostosPendientes_Click(object sender, EventArgs e)
        {
            if (GenerarCostosPendientes())
            {
                MessageBox.ShowDialog("Los gastos provenientes de remisión pendientes han sido generados");
                ReadHeader();
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Cancelar", "¿Deseas cancelar esta factura?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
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

        protected void ddlPeriodicidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReadDataSourcesMeses();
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

        protected void btnAgregarComprobanteRelacionado_Click(object sender, EventArgs e)
        {
            AgregarComprobanteCfdiRelacionado.Open(new Factura(FacturaID));
        }

        protected void repComprobantesRelacionados_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string id;
            ComprobanteCFDI comprobante;

            id = Convert.ToString(e.CommandArgument);
            if (e.CommandName == "Open" && id != "-1")
            {
                comprobante = ComprobanteCFDI.GetComprobanteByID(Convert.ToInt32(id));
                if (comprobante != null && comprobante.ID != -1)
                {
                    switch (comprobante.TipoComprobante)
                    {
                        case "I": Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("factura.aspx?id={0}", id), string.Format("factura.aspx?id={0}", FacturaID))); break;
                        case "E": Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("nota_credito.aspx?id={0}", id), string.Format("factura.aspx?id={0}", FacturaID))); break;
                        case "P": Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("comprobante_pago.aspx?id={0}", id), string.Format("factura.aspx?id={0}", FacturaID))); break;
                    }
                }
            }
            else if (e.CommandName == "Delete")
            {
                MessageBox.Value = id;
                MessageBox.ShowDialog("DeleteCompRel", "¿Deseas borrar el comprobante relacionado seleccionado?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            }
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

        protected void BuscarProducto_SeleccionadoSat(object sender, EventArgs e)
        {
            SeleccionarCatClaveProdServ(BuscarProducto.CatClaveProdServ, BuscarProducto.ClaveUnidad);
            txbProducto.Text = "";
        }

        protected void ddlUnidadMedida_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetClaveUnidad();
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

        protected void lbtnCambiarClaveProdServ_Click(object sender, EventArgs e)
        {
            BuscarProductoSAT.Abrir(EmpresaID);
        }

        protected void lbtnCambiarClaveUnidad_Click(object sender, EventArgs e)
        {
            BuscarUnidadMedidaSAT.Abrir(EmpresaID);
        }

        protected void BuscarProductoSAT_Seleccionado(object sender, EventArgs e)
        {
            lblClaveProdServ.Text = BuscarProductoSAT.ClaveProdServClave;
            if (string.IsNullOrEmpty(lblClaveUnidad.Text))
                lblClaveUnidad.Text = BuscarProductoSAT.ClaveUnidad;
        }

        protected void BuscarUnidadMedidaSAT_Seleccionado(object sender, EventArgs e)
        {
            lblClaveUnidad.Text = BuscarUnidadMedidaSAT.ClaveUnidad;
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

        protected void dlstComprobantesPago_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    AbrirComprobante("P", id);
                    break;
            }
        }

        protected void ProductoControl_Saved(object sender, EventArgs e)
        {
            SeleccionarProducto(new Producto(ProductoControl.ProductoID));
        }
        #endregion

        protected void ClavePrivadaCSDControl_ClaveCorrecta(object sender, EventArgs e)
        {
            switch (ClavePrivadaCSDControl.Valor)
            {
                case "Sellar": SellarComprobante(); break;
                case "Cancelar":
                    CancelarComprobante(CancelarComprobanteCfdiControl.ClaveMotivoCancelacion, CancelarComprobanteCfdiControl.FolioRelacionado,
                        ClavePrivadaCSDControl.ClavePrivada, ClavePrivadaCSDControl.KeyFilePath, ClavePrivadaCSDControl.CertFilePath,
                        CancelarComprobanteCfdiControl.MotivoCancelacion);
                    break;
            }
        }

        protected void CancelarComprobanteCfdiControl_Cancelado(object sender, EventArgs e)
        {
            ClavePrivadaCSDControl.Open(EmpresaID, false, "Cancelar");
        }

        protected void ComprobanteCFDIControl_Saved(object sender, EventArgs e)
        {
            ComprobanteCfdiCreado(ComprobanteCFDIControl.ComprobanteCfdiID, ComprobanteCFDIControl.TipoComprobante);
        }

        protected void AgregarComprobanteCfdiRelacionado_Agregado(object sender, EventArgs e)
        {
            ReadHeader();
        }

        protected void AgregarPagoFacturaControl_Actualizado(object sender, EventArgs e)
        {
            Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("comprobante_pago.aspx?id={0}", AgregarPagoFacturaControl.ComprobantePagoID),
                string.Format("factura.aspx?id={0}", FacturaID)));
        }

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
                    case "Cancelar":
                        if (!new Factura(FacturaID).Timbrado)
                            CancelarComprobante();
                        else
                            CancelarComprobanteCfdiControl.Open();
                        break;
                    case "DeleteDetail":
                        if (DeleteDetail(Convert.ToInt32(MessageBox.Value)))
                        {
                            ClearFieldsDetail();
                            ReadHeader();
                        }
                        break;
                    case "DeleteCompRel":
                        if (DeleteCompRel(Convert.ToInt32(MessageBox.Value)))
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
                    ddlPeriodicidad.DataSource = CatPeriodicidad.GetCatalogo().OrderBy(p => p.Clave);
                    ddlPeriodicidad.DataBind();
                    ReadDataSourcesMeses();
                    txbAño.Text = DateTime.Now.Year.ToString();

                    ddlMoneda.DataSource = Moneda.GetList().OrderBy(x => x.Clave);
                    ddlMoneda.DataBind();

                    ddlMetodoPago.DataSource = CatMetodoPago.GetCatalogo();
                    ddlMetodoPago.DataBind();

                    ddlFormaPago.DataSource = CatFormaPago.GetCatalogo();
                    ddlFormaPago.DataBind();

                    ddlTipoRelacion.DataSource = ASFacturas.GetListaTipoRelacionByTipoComprobante(new Factura(FacturaID), true);
                    ddlTipoRelacion.DataBind();

                    ddlExportacion.DataSource = CatExportacion.GetCatalogo().OrderBy(e => e.Clave);
                    ddlExportacion.DataBind();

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
        private void ReadDataSourcesMeses()
        {
            if (ddlPeriodicidad.SelectedValue == "05")
                ddlMeses.DataSource = CatMeses.GetCatalogo().Where(m => string.IsNullOrEmpty(m.Clave) || Convert.ToInt32(m.Clave) >= 13 && Convert.ToInt32(m.Clave) <= 18).OrderBy(m => m.Clave);
            else
                ddlMeses.DataSource = CatMeses.GetCatalogo().Where(m => string.IsNullOrEmpty(m.Clave) || Convert.ToInt32(m.Clave) >= 1 && Convert.ToInt32(m.Clave) <= 12).OrderBy(m => m.Clave);
            ddlMeses.DataBind();
        }
        private void LeerCatalogosUsoCfdi(Cliente cliente)
        {
            try
            {
                ddlUsoCfdi.DataSource = CatUsoCFDI.GetCatalogo().FindAll(c => cliente.TipoPersona == "F" && ((CatUsoCFDI)c).Fisica || cliente.TipoPersona == "M" && ((CatUsoCFDI)c).Moral);
                ddlUsoCfdi.DataBind();
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar leer catálogo de usos de cfdi", e);
            }
        }

        #region Header
        private void SetEditHeader(bool edit)
        {
            if (ReadOnly)
                edit = false;

            lblFecha.Visible = !edit;
            lblPeriodicidad.Visible = !edit;
            lblMeses.Visible = !edit;
            lblAño.Visible = !edit;
            lblMoneda.Visible = !edit;
            lblTipoCambio.Visible = !edit;
            lblMetodoPago.Visible = !edit;
            lblFormaPago.Visible = !edit;
            lblCondicionesPago.Visible = !edit;
            lblExportacion.Visible = !edit;
            lblUsoCFDI.Visible = !edit;
            lblVendedor.Visible = !edit;
            lblOrdenCompra.Visible = !edit;
            lblTipoRelacion.Visible = !edit;
            lblLugarExpedicion.Visible = !edit;
            lblNota.Visible = !edit;

            txbFecha.Visible = edit;
            htxbFecha.Visible = edit;
            ddlPeriodicidad.Visible = edit;
            ddlMeses.Visible = edit;
            txbAño.Visible = edit;
            ddlMoneda.Visible = edit;
            txbTipoCambio.Visible = edit;
            ddlMetodoPago.Visible = edit;
            ddlFormaPago.Visible = edit;
            txbCondicionesPago.Visible = edit;
            ddlExportacion.Visible = edit;
            ddlUsoCfdi.Visible = edit;
            ddlVendedor.Visible = edit;
            txbOrdenCompraFactura.Visible = edit;
            ddlTipoRelacion.Visible = edit;
            txbLugarExpedicion.Visible = edit;
            txbNota.Visible = edit;

            divCambiarCliente.Visible = edit;

            btnEditHeader.Visible = !edit;
            btnSaveHeader.Visible = edit;
            btnCancelHeader.Visible = edit;
            btnAgregarComprobanteRelacionado.Visible = !edit;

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

                if (!IsPostBack)
                    LeerCatalogosUsoCfdi(factura.Cliente);

                // Leer datos del objeto
                ReadOnly = factura.Guardado || !factura.EsEditable;
                NoAgregarProductos = factura.InventarioParcial || factura.InventarioProcesado;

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

                divFacturaGlobal.Visible = factura.InformacionGlobal;
                if (factura.InformacionGlobal)
                {
                    lblPeriodicidad.Text = CatPeriodicidad.GetCatalogo().GetDescripcionByClave(factura.GlobalPeriodicidad);
                    if (ddlPeriodicidad.Items.FindByValue(factura.GlobalPeriodicidad) != null)
                        ddlPeriodicidad.SelectedValue = factura.GlobalPeriodicidad;
                    ReadDataSourcesMeses();
                    lblMeses.Text = CatMeses.GetCatalogo().GetDescripcionByClave(factura.GlobalMeses);
                    if (ddlMeses.Items.FindByValue(factura.GlobalMeses) != null)
                        ddlMeses.SelectedValue = factura.GlobalMeses;
                    lblAño.Text = factura.GlobalAño.ToString();
                    txbAño.Text = factura.GlobalAño.ToString();
                }
                SetFacturaGlobal(factura.InformacionGlobal);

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

                lblMetodoPago.Text = string.IsNullOrEmpty(factura.MetodoPago) ? "" : CatMetodoPago.GetCatalogo().GetDescripcionByClave(factura.MetodoPago);
                if (!string.IsNullOrEmpty(factura.MetodoPago))
                    ddlMetodoPago.SelectedValue = factura.MetodoPago;
                lblFormaPago.Text = string.IsNullOrEmpty(factura.FormaPago) ? "" : CatFormaPago.GetCatalogo().GetDescripcionByClave(factura.FormaPago);
                if (!string.IsNullOrEmpty(factura.FormaPago))
                    ddlFormaPago.SelectedValue = factura.FormaPago;
                lblCondicionesPago.Text = factura.CondicionesPago;
                txbCondicionesPago.Text = factura.CondicionesPago;
                lblLugarExpedicion.Text = factura.LugarExpedicion;
                txbLugarExpedicion.Text = factura.LugarExpedicion;
                lblExportacion.Text = string.IsNullOrEmpty(factura.UsoCFDI) ? "" : CatExportacion.GetCatalogo().GetDescripcionByClave(factura.Exportacion);
                if (!string.IsNullOrEmpty(factura.Exportacion))
                    ddlExportacion.SelectedValue = factura.Exportacion;
                lblUsoCFDI.Text = string.IsNullOrEmpty(factura.UsoCFDI) ? "" : CatUsoCFDI.GetCatalogo().GetDescripcionByClave(factura.UsoCFDI);
                if (!string.IsNullOrEmpty(factura.UsoCFDI))
                    ddlUsoCfdi.SelectedValue = factura.UsoCFDI;
                lblVendedor.Text = factura.VendedorNombre;
                if (ddlVendedor.Items.FindByValue(factura.VendedorID.ToString()) != null)
                    ddlVendedor.SelectedValue = factura.VendedorID.ToString();
                else
                    ddlVendedor.SelectedIndex = 0;
                hfldOrdenCompraID.Value = factura.OrdenCompraID.ToString();
                lblOrdenCompra.Text = factura.OrdenCompraFolio;
                txbOrdenCompraFactura.Text = factura.OrdenCompraFolio;
                hfldOrdenCompraFactura.Value = factura.OrdenCompraFolio;
                //txbOrdenCompra.Text = factura.OrdenCompra;
                lblTipoRelacion.Text = string.IsNullOrEmpty(factura.TipoRelacion) ? "" : CatTipoRelacion.GetCatalogo().GetDescripcionByClave(factura.TipoRelacion);
                if (!string.IsNullOrEmpty(factura.TipoRelacion))
                    ddlTipoRelacion.SelectedValue = factura.TipoRelacion;
                lblNota.Text = factura.Nota;
                txbNota.Text = factura.Nota;
                lblEstatus.Text = factura.Estatus.ToUpper();
                lblEstatus.ForeColor = factura.Cancelado || factura.CancelacionPendiente ? Color.Red : Color.Green;
                imgAplicarInventario.Visible = factura.AplicarInventario && !factura.InventarioProcesado;
                imgInventarioProcesado.Visible = factura.AplicarInventario && factura.InventarioProcesado;
                divDatosCancelacion.Visible = factura.Cancelado;
                lblFechaCancelacion.Text = !factura.Cancelado ? "" : factura.FechaCancelacion.Value.ToString("dd/MMM/yyyy").ToUpper().Replace(".", "");
                lblMotivoCancelacion.Text = factura.MotivoCancelacion;
                lblUsuarioTimbra.Text = factura.UsuarioTimbraID != -1 ? factura.UsuarioTimbra.Name : "";
                lblUsuarioCancela.Text = factura.UsuarioCancelaID != -1 ? factura.UsuarioCancela.Name : "";
                divTimbradaPor.Visible = factura.Timbrado;
                divCanceladaPor.Visible = factura.Cancelado;
                // Acuse de cancelacion
                if (factura.Cancelado)
                {
                    lblAcuseCancelacionFechaCancelacion.Text = AppUtilities.GetFechaEspanol(factura.FechaCancelacion?.ToString("dd/MMM/yyyy HH:mm:ss"));
                    lblAcuseCancelacionMotivoCancelacion.Text = string.IsNullOrEmpty(factura.ClaveMotivoCancelacion) ? "-" : string.Format("({0}) {1}", factura.ClaveMotivoCancelacion,
                        CatMotivoCancelacion.GetCatalogo().GetDescripcionByClave(factura.ClaveMotivoCancelacion));
                    lblAcuseCancelacionFolioRelacion.Text = string.IsNullOrEmpty(factura.FolioSustitucionCancelacion) ? "-" : factura.FolioSustitucionCancelacion;
                }
                divAcuseCancelacion.Visible = factura.Cancelado && factura.Timbrado;
                SetEditHeader(false);

                lblSubtotal.Text = factura.Subtotal.ToString("#,##0.00");
                lblDescuento.Text = factura.Descuento.ToString("#,##0.00");
                lblIEPS.Text = factura.IEPS.ToString("#,##0.00");
                divIEPS.Visible = factura.IEPS > 0;
                repIVA.DataSource = factura.FacturaDetalle.Where(fd => !fd.EsNota && fd.IVAPorc > 0).GroupBy(fm => fm.IVAPorc).Select(fm => new { IVAPorc = fm.Key * 100, IVA = fm.Sum(iva => iva.IVA) }).OrderBy(fm => fm.IVAPorc);
                repIVA.DataBind();
                lblRetISR.Text = factura.RetISR.ToString("#,##0.00");
                lblRetIVA.Text = factura.RetIVA.ToString("#,##0.00");
                divRetIVA.Visible = factura.RetIVA > 0;
                divRetISR.Visible = factura.RetISR > 0;
                lblTotal.Text = factura.Total.ToString("#,##0.00");
                lblPagado.Text = factura.Pago.ToString("#,##0.00");
                lblSaldo.Text = factura.Saldo.ToString("#,##0.00");
                lblPagoPendiente.Text = factura.PagoPendiente.ToString("#,##0.00");
                divPagos.Visible = factura.Timbrado && factura.MetodoPago == "PPD";

                // Habilitar botones y paneles según estatus
                btnGuardar.Visible = !factura.Guardado && factura.EsEditable;
                btnEditar.Visible = factura.Guardado && factura.EsEditable;
                btnSellar.Visible = factura.Guardado && factura.EsEditable;
                btnXml.Visible = factura.Timbrado;
                btnXmlPreview.Visible = !factura.Timbrado && UserInfo.IsUserSysAdmin;
                btnAcuseCancelacion.Visible = factura.Timbrado && factura.Cancelado && !factura.CancelacionPendiente;
                btnNotaCredito.Visible = factura.Timbrado;
                //btnEnviar.Visible = factura.Timbrado;
                btnProcesarInventario.Visible = !factura.Cancelado && factura.Timbrado && factura.AplicarInventario && !factura.InventarioProcesado;
                btnGenerarCostosPendientes.Visible = !factura.Cancelado && factura.Guardado && !factura.Timbrado && (factura.InventarioParcial || factura.InventarioProcesado);
                btnCancelar.Visible = !factura.Cancelado;

                // Comprobantes relacionados
                divComprobantesRelacionados.Visible = factura.TieneCFDIRelacionados;
                if (factura.TieneCFDIRelacionados)
                {
                    repComprobantesRelacionados.DataSource = factura.ComprobantesRelacionados;
                    repComprobantesRelacionados.DataBind();
                }

                // Leer detalle
                GetDetail(factura);

                // Sellos
                divSellos.Visible = factura.Timbrado;
                if (factura.Timbrado)
                {
                    lblCertificadoSAT.Text = factura.CertificadoSerieSAT;
                    lblUUID.Text = factura.UUID;
                    lblFechaCertificacion.Text = AppUtilities.GetFechaEspanol(factura.FechaTimbrado?.ToString("dd/MMM/yyyy HH:mm:ss"));
                    lblCadenaOriginalTimbre.Text = ASFacturas.FixSelloDigital(factura.CadenaOriginalTimbre, 120, "<br/>");
                    lblSelloDigitalCFD.Text = ASFacturas.FixSelloDigital(factura.Sello, 120, "<br/>");
                    lblSelloDigitalSAT.Text = ASFacturas.FixSelloDigital(factura.SelloSAT, 120, "<br/>");
                    imgQRCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(ASFacturas.GenerarImgCodigoQRAsStream(factura.UUID,
                        factura.EmisorRFC, factura.ReceptorRFC, factura.Total, factura.Sello, factura.VersionComprobante).ToArray());
                    imgQRCode.Visible = true;
                }

                // Comprobantes de pago relacionados
                divComprobantesPago.Visible = false;
                if (factura.Timbrado && factura.MetodoPago == "PPD")
                {
                    divComprobantesPago.Visible = true;
                    dlstComprobantesPago.DataSource = ComprobantePago.GetComprobantesPagoByFactura(factura.ID);
                    dlstComprobantesPago.DataBind();
                }

                // Gastos
                divGastos.Visible = false;
                if (factura.Timbrado || factura.InventarioParcial || factura.InventarioProcesado)
                {
                    var gastos = Gasto.GetFacturaGastos(factura.ID);
                    if (gastos.Any())
                    {
                        divGastos.Visible = true;
                        dlstGastos.DataSource = Views.GastoVistas.GetGastosVista(EmpresaID, gastos);
                        dlstGastos.DataBind();
                    }
                }

                divHeaderControls.Visible = !ReadOnly;
                pnlDetail.Visible = !ReadOnly && !NoAgregarProductos;
                pnlBuscarProducto.Visible = !NoAgregarProductos;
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
            OrdenCompra ordenCompra;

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
                if (ddlMoneda.SelectedIndex >= 0)
                    factura.MonedaID = Convert.ToInt32(ddlMoneda.SelectedValue);
                factura.TipoCambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);
                factura.MetodoPago = ddlMetodoPago.SelectedValue;
                factura.FormaPago = ddlFormaPago.SelectedValue;
                factura.CondicionesPago = txbCondicionesPago.Text;
                factura.LugarExpedicion = txbLugarExpedicion.Text;
                factura.Exportacion = ddlExportacion.SelectedValue;
                factura.UsoCFDI = ddlUsoCfdi.SelectedValue;
                factura.VendedorID = Convert.ToInt32(ddlVendedor.SelectedValue);
                factura.VendedorNombre = factura.Vendedor.Nombre;

                if (string.IsNullOrWhiteSpace(txbOrdenCompraFactura.Text))
                {
                    factura.OrdenCompraID = -1;
                    factura.OrdenCompraFolio = null;
                }
                else if (hfldOrdenCompraID.Value == "-1" || txbOrdenCompraFactura.Text != factura.OrdenCompraFolio)
                {
                    ordenCompra = OrdenCompra.GetRecibidoByNumero(EmpresaID, txbOrdenCompraFactura.Text, ClienteID);
                    if (ordenCompra == null || ordenCompra.NotSet || ordenCompra.Borrado)
                        throw new ASSafeMessageException("Orden de compra no encontrada");
                    else
                    {
                        factura.OrdenCompraID = ordenCompra.ID;
                        factura.OrdenCompraFolio = ordenCompra.Numero;
                    }
                }

                if (factura.TieneCFDIRelacionados)
                    factura.TipoRelacion = ddlTipoRelacion.SelectedValue;
                factura.Nota = txbNota.Text;

                if (factura.InformacionGlobal)
                {
                    factura.GlobalPeriodicidad = ddlPeriodicidad.SelectedValue;
                    factura.GlobalMeses = ddlMeses.SelectedValue;
                    factura.GlobalAño = Convert.ToInt16(txbAño.Text);
                }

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

        private void GuardarComprobante()
        {
            Factura factura;

            try
            {
                factura = new Factura(FacturaID);
                if (factura.ComprobantesRelacionados.Count > 0 && string.IsNullOrEmpty(factura.TipoRelacion))
                    throw new ASSafeMessageException("Debe indicar el tipo de relación de los comprobantes relacionados");
                else
                {
                    factura.SetGuardado();
                    ReadHeader();
                }
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar la factura"));
            }
        }

        private void EditarComprobante()
        {
            try
            {
                new Factura(FacturaID).SetEditar();
                ReadHeader();
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar editar la factura"));
            }
        }

        private void CancelarComprobante(string claveMotivoCancelacion = null, string folioSustitucion = null, string clavePrivada = null, string keyPath = null, string certPath = null, string motivoCancelacion = null)
        {
            Factura factura;

            try
            {
                factura = new Factura(FacturaID);

                factura.Cancelar(claveMotivoCancelacion, folioSustitucion, clavePrivada, keyPath, certPath, motivoCancelacion);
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

        private void SellarComprobante()
        {
            Factura factura;
            try
            {
                factura = new Factura(FacturaID);
                factura.CrearPDF += DocumentoPDF.CrearFacturaPDF;
                ASFacturas.SellarCFDI(factura,
                    ClavePrivadaCSDControl.ClavePrivada,
                    ClavePrivadaCSDControl.KeyFilePath,
                    true,
                    FrameworkUtilities.GetFilesPath(folder: string.Format("comprobantes/empresa_{0}/{1}", EmpresaID, DateTime.Now.ToString("yyMM"))));
                ReadHeader();
            }
            catch (ASAfterSelladoException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Warning);
                ReadHeader();
            }
            catch (ASSafeMessageException e)
            {
                ClavePrivadaCSDControl.ShowError(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar sellar el comprobante"));
            }
        }

        private bool DeleteCompRel(int id)
        {
            Factura factura;

            try
            {
                factura = new Factura(FacturaID);
                factura.BorrarComprobanteRelacionado(id);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar comprobante relacionado"));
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
            pnlDetail.Visible = !NoAgregarProductos;
            SetReadOnlyDetailFields(false);
            ReadDataSources();

            FacturaDetalleID = -1;
            ProductoID = -1;
            lblProductoCodigo.Text = "-";
            txbConcepto.Text = "";
            txbCantidad.Text = "";
            ddlUnidadMedida.SelectedIndex = 0;
            ibtnAgregarUnidadMedida.Enabled = true;
            txbPrecioUnit.Text = "";
            txbDescuento.Text = "";
            //txbOrdenCompra.Text = hfldOrdenCompraFactura.Value;

            lblClaveProdServ.Text = "";
            lblClaveUnidad.Text = "";

            txbConceptoNota.Text = "";

            divInventarios.Visible = false;
            lblProductoExistencia.Text = "";
            lblProductoExistenciaUM.Text = "";

            SetModoAgregarNota(false);
            btnSaveDetail.Text = "Agregar";
        }

        private void SetReadOnlyDetailFields(bool readOnly)
        {
            txbConcepto.Enabled = !readOnly;
            txbCantidad.Enabled = !readOnly;
            ddlUnidadMedida.Enabled = !readOnly;
            ibtnAgregarUnidadMedida.Visible = !readOnly;
            txbPrecioUnit.Enabled = !readOnly;
            txbDescuento.Enabled = !readOnly;
            txbOrdenCompra.Enabled = !readOnly;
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
                    ReadDataSourcesUnidadMedida(detalle.Producto.AplicarInventario, detalle.ProductoID);
                    if (ddlUnidadMedida.Items.FindByValue(detalle.UnidadMedidaID.ToString()) != null)
                        ddlUnidadMedida.SelectedValue = detalle.UnidadMedidaID.ToString();
                    txbPrecioUnit.Text = detalle.PrecioUnitario.ToString("#,##0.####");
                    txbDescuento.Text = detalle.Descuento.ToString("#,##0.####");
                    txbOrdenCompra.Text = detalle.OrdenCompra;

                    lblClaveProdServ.Text = detalle.ClaveProdServ;
                    lblClaveUnidad.Text = detalle.ClaveUnidad;

                    pnlDetail.Visible = true;
                    SetReadOnlyDetailFields(detalle.InventarioProcesado);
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
            else if (!AgregarNota && string.IsNullOrWhiteSpace(lblClaveProdServ.Text))
                lblErrorMessageDetail.Text = "El código de producto/servicio del SAT es requerido";
            else if (!AgregarNota && string.IsNullOrWhiteSpace(lblClaveUnidad.Text))
                lblErrorMessageDetail.Text = "La unidad de medida del SAT es requerida";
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
                        detalle.ClaveProdServ = lblClaveProdServ.Text;
                        detalle.ClaveUnidad = lblClaveUnidad.Text;
                        detalle.EsNota = false;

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
                FacturaDetalle.Delete(id);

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
            string usoCfdi;
            Cliente cliente;

            try
            {
                cliente = new Cliente(clienteId);
                if (cliente != null && !cliente.NotSet)
                {
                    ClienteID = cliente.ID;
                    lblCliente.Text = cliente.RFC + (string.IsNullOrEmpty(cliente.RFC) ? "" : " - ") + cliente.Nombre;

                    usoCfdi = ddlUsoCfdi.SelectedValue;
                    LeerCatalogosUsoCfdi(cliente);
                    if (ddlUsoCfdi.Items.FindByValue(cliente.ConfigCFDI().UsoCFDI) != null)
                        ddlUsoCfdi.SelectedValue = cliente.ConfigCFDI().UsoCFDI;
                    else if (ddlUsoCfdi.Items.FindByValue(usoCfdi) != null)
                        ddlUsoCfdi.SelectedValue = usoCfdi;

                    divFacturaGlobal.Visible = cliente.EsPublicoEnGeneral;
                    SetFacturaGlobal(cliente.EsPublicoEnGeneral);
                    if (cliente.EsPublicoEnGeneral)
                    {
                        ddlMetodoPago.SelectedValue = "PUE";
                        txbCondicionesPago.Text = "";
                        ddlExportacion.SelectedValue = "01";
                        ddlUsoCfdi.SelectedValue = "S01";
                    }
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
            CatClaveProdServDB catClaveProd;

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

                        catClaveProd = codigo?.Trim().Length == 8 ? CatClaveProdServDB.BuscarByClave(codigo).FirstOrDefault() : null;
                        if (catClaveProd != null && !catClaveProd.NotSet)
                        {
                            SeleccionarCatClaveProdServ(catClaveProd, null);
                            BuscarProducto.Cerrar();
                        }
                        else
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
                ReadDataSourcesUnidadMedida(producto.AplicarInventario, ProductoID);

                lblProductoCodigo.Text = string.IsNullOrEmpty(producto.Codigo) ? "-" : producto.Codigo;
                txbConcepto.Text = producto.Nombre;
                if (ddlUnidadMedida.Items.FindByValue(producto.UnidadMedidaSalidaID.ToString()) != null)
                    ddlUnidadMedida.SelectedValue = producto.UnidadMedidaSalidaID.ToString();
                txbPrecioUnit.Text = precioUnit.ToString("#,##0.00##");

                lblClaveProdServ.Text = producto.ConfigCFDI()?.CatClaveProdServ;
                lblClaveUnidad.Text = producto.UnidadMedidaEntrada?.CatClaveUnidad;

                ibtnAgregarUnidadMedida.Enabled = !producto.AplicarInventario;
                divInventarios.Visible = producto.AplicarInventario;
                if (producto.AplicarInventario)
                    ConsultarProductoExistencia();
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar seleccionar producto");
            }
        }

        private void SeleccionarCatClaveProdServ(CatClaveProdServDB catClaveProd, string claveUnidad)
        {
            ProductoID = -1;
            lblProductoCodigo.Text = "-";
            divInventarios.Visible = false;

            txbConcepto.Text = catClaveProd.Descripcion;
            lblClaveProdServ.Text = catClaveProd.Clave;
            if (!string.IsNullOrEmpty(lblClaveUnidad.Text) && !string.IsNullOrEmpty(claveUnidad))
                lblClaveUnidad.Text = claveUnidad;
        }

        private void GetClaveUnidad()
        {
            UnidadMedida unidadMedida;

            try
            {
                unidadMedida = new UnidadMedida(ddlUnidadMedida.SelectedValue);
                if (unidadMedida != null && !unidadMedida.NotSet && !string.IsNullOrWhiteSpace(unidadMedida.CatClaveUnidad))
                    lblClaveUnidad.Text = unidadMedida.CatClaveUnidad;
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar seleccionar unidad de medida");
            }
        }

        private void SetFacturaGlobal(bool cfdiGlobal)
        {
            ddlMetodoPago.Enabled = !cfdiGlobal;
            txbCondicionesPago.Enabled = !cfdiGlobal;
            ddlExportacion.Enabled = !cfdiGlobal;
            ddlUsoCfdi.Enabled = !cfdiGlobal;
        }

        private void Imprimir()
        {
            Factura factura;

            try
            {
                factura = new Factura(FacturaID);

                factura.AbrirPDF += DocumentoPDF.DescargarFacturaPDF;
                factura.CrearPDF += DocumentoPDF.CrearFacturaPDF;
                factura.DescargarPDF();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar imprimir el comprobante"));
            }
        }

        private void AbrirXML(bool preview = false)
        {
            Factura factura;

            try
            {
                factura = new Factura(FacturaID);
                factura.DescargarXML(preview);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar descargar el XML"));
            }
        }

        private void AbrirAcuseCancelacion()
        {
            Factura factura;

            try
            {
                factura = new Factura(FacturaID);

                factura.AbrirAcuseCancelacion += DocumentoPDF.DescargarAcuseCancelacionPDF;
                factura.DescargarAcuseCancelacion();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar descargar el acuse de cancelacion"));
            }
        }

        private void ComprobanteCfdiCreado(int comprobante_cfdi_id, UserControls.ObjectDataControls.ComprobanteCFDIControl.TiposComprobante tipoComprobante)
        {
            switch (tipoComprobante)
            {
                case UserControls.ObjectDataControls.ComprobanteCFDIControl.TiposComprobante.ComprobantePago:
                    Factura factura;

                    factura = new Factura(FacturaID);
                    AgregarPagoFacturaControl.Agregar(comprobante_cfdi_id,
                        factura_id: FacturaID,
                        importe: factura.Saldo - factura.PagoPendiente,
                        moneda_id: factura.MonedaID,
                        bloquearImporte: false);
                    break;
                case UserControls.ObjectDataControls.ComprobanteCFDIControl.TiposComprobante.NotaCrédito:
                    NotaCredito notaCredito = new NotaCredito(comprobante_cfdi_id);
                    notaCredito.AgregarComprobanteRelacionado(FacturaID);

                    AbrirComprobante(notaCredito.TipoComprobante, notaCredito.ID);
                    break;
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

        private bool GenerarCostosPendientes()
        {
            Factura factura;

            try
            {
                factura = new Factura(FacturaID);
                factura.GenerarCostosPendientes();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar los gastos pendientes"));
            }

            return false;
        }

        private void AbrirComprobante(string tipoComprobante, int id)
        {
            switch (tipoComprobante)
            {
                case "E":
                    Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("nota_credito.aspx?id={0}", id),
                        string.Format("factura.aspx?id={0}", FacturaID)), false);
                    break;
                case "P":
                    Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("comprobante_pago.aspx?id={0}", id),
                        string.Format("factura.aspx?id={0}", FacturaID)), false);
                    break;
            }
            Context.ApplicationInstance.CompleteRequest();
        }
        #endregion
    }
}