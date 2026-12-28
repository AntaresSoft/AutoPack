using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.CatalogosSAT;
using AntaresSoft.Modulos;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.facturacion
{
    public partial class nota_credito : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int NotaCreditoID
        {
            get => (int)(ViewState["HeaderID"] ?? -1);
            set => ViewState.Add("HeaderID", value);
        }
        private int NotaCreditoDetalleID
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
                ClearFieldsDetail();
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

        protected void btnEnviar_Click(object sender, EventArgs e)
        {

        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Cancelar", "¿Deseas cancelar esta nota de crédito?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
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
            AgregarComprobanteCfdiRelacionado.Open(new NotaCredito(NotaCreditoID));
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
                        case "I": Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("factura.aspx?id={0}", id), string.Format("factura.aspx?id={0}", NotaCreditoID))); break;
                        case "E": Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("nota_credito.aspx?id={0}", id), string.Format("factura.aspx?id={0}", NotaCreditoID))); break;
                        case "P": Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("comprobante_pago.aspx?id={0}", id), string.Format("factura.aspx?id={0}", NotaCreditoID))); break;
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

        protected void ddlUnidadMedida_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetClaveUnidad();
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

        protected void AgregarComprobanteCfdiRelacionado_Agregado(object sender, EventArgs e)
        {
            ReadHeader();
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "Cancelar":
                        if (!new Factura(NotaCreditoID).Timbrado)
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

        private void ReadDataSources()
        {
            try
            {
                ddlMoneda.DataSource = Moneda.GetList().OrderBy(x => x.Clave);
                ddlMoneda.DataBind();

                ddlMetodoPago.DataSource = CatMetodoPago.GetCatalogo();
                ddlMetodoPago.DataBind();

                ddlFormaPago.DataSource = CatFormaPago.GetCatalogo();
                ddlFormaPago.DataBind();

                ddlTipoRelacion.DataSource = ASFacturas.GetListaTipoRelacionByTipoComprobante(new NotaCredito(NotaCreditoID), true);
                ddlTipoRelacion.DataBind();

                ddlExportacion.DataSource = CatExportacion.GetCatalogo().OrderBy(e => e.Clave);
                ddlExportacion.DataBind();

                ddlUnidadMedida.DataSource = UnidadMedida.GetList(EmpresaID, true).OrderBy(um => um.Abreviacion);
                ddlUnidadMedida.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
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
            lblMoneda.Visible = !edit;
            lblTipoCambio.Visible = !edit;
            lblMetodoPago.Visible = !edit;
            lblFormaPago.Visible = !edit;
            lblCondicionesPago.Visible = !edit;
            lblExportacion.Visible = !edit;
            lblUsoCFDI.Visible = !edit;
            lblTipoRelacion.Visible = !edit;
            lblLugarExpedicion.Visible = !edit;
            lblNota.Visible = !edit;

            txbFecha.Visible = edit;
            htxbFecha.Visible = edit;
            ddlMoneda.Visible = edit;
            txbTipoCambio.Visible = edit;
            ddlMetodoPago.Visible = edit;
            ddlFormaPago.Visible = edit;
            txbCondicionesPago.Visible = edit;
            ddlExportacion.Visible = edit;
            ddlUsoCfdi.Visible = edit;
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
            NotaCredito notaCredito;

            try
            {
                if (!IsPostBack)
                {
                    NotaCreditoID = string.IsNullOrWhiteSpace(Request.QueryString["id"]) ? -1 : Convert.ToInt32(Request.QueryString["id"]);
                    if (NotaCreditoID == -1)
                        ReturnPage();
                    SetEditHeader(false);
                }

                notaCredito = new NotaCredito(NotaCreditoID);
                if (notaCredito == null || notaCredito.NotSet)
                    ReturnPage();

                if (!IsPostBack)
                    LeerCatalogosUsoCfdi(notaCredito.Cliente);

                // Leer datos del objeto
                ReadOnly = notaCredito.Guardado || !notaCredito.EsEditable;

                EmpresaID = notaCredito.EmpresaID;
                NotaCreditoID = notaCredito.ID;
                ClienteID = notaCredito.ClienteID;

                lblEmpresa.Text = notaCredito.Empresa.RFC + " - " + (!string.IsNullOrEmpty(notaCredito.Empresa.NombreFiscal) ? notaCredito.Empresa.NombreFiscal : notaCredito.Empresa.Nombre);
                lblNotaCreditoNumero.Text = notaCredito.SerieNumero;

                lblFecha.Text = AppUtilities.GetFechaEspanol(notaCredito.Fecha.ToString("dd/MMM/yyyy HH:mm:ss"));
                txbFecha.Text = notaCredito.Fecha.ToString(AppConstants.StringFormats.GenericDateFormat);
                htxbFecha.Inicializar(notaCredito.Fecha);
                lblCliente.Text = notaCredito.Cliente.RFC + (string.IsNullOrEmpty(notaCredito.Cliente.RFC) ? "" : " - ") + notaCredito.Cliente.Nombre;
                hfldClienteCorreo.Value = notaCredito.Cliente.Direccion.Correo;

                lblMoneda.Text = notaCredito.Moneda.Clave;
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(notaCredito.Moneda.Clave).Value;
                hfldTipoCambio.Value = notaCredito.TipoCambio.ToString();
                if (notaCredito.MonedaID != -1 && notaCredito.Moneda.Clave != "MXN")
                {
                    lblTipoCambio.Text = notaCredito.TipoCambio.ToString("0.00####");
                    txbTipoCambio.Text = notaCredito.TipoCambio.ToString("0.00####");
                    txbTipoCambio.Enabled = true;
                }
                else
                {
                    lblTipoCambio.Text = "1";
                    txbTipoCambio.Text = "1";
                    txbTipoCambio.Enabled = false;
                }

                lblMetodoPago.Text = string.IsNullOrEmpty(notaCredito.MetodoPago) ? "" : CatMetodoPago.GetCatalogo().GetDescripcionByClave(notaCredito.MetodoPago);
                if (!string.IsNullOrEmpty(notaCredito.MetodoPago))
                    ddlMetodoPago.SelectedValue = notaCredito.MetodoPago;
                lblFormaPago.Text = string.IsNullOrEmpty(notaCredito.FormaPago) ? "" : CatFormaPago.GetCatalogo().GetDescripcionByClave(notaCredito.FormaPago);
                if (!string.IsNullOrEmpty(notaCredito.FormaPago))
                    ddlFormaPago.SelectedValue = notaCredito.FormaPago;
                lblCondicionesPago.Text = notaCredito.CondicionesPago;
                txbCondicionesPago.Text = notaCredito.CondicionesPago;
                lblLugarExpedicion.Text = notaCredito.LugarExpedicion;
                txbLugarExpedicion.Text = notaCredito.LugarExpedicion;
                lblExportacion.Text = string.IsNullOrEmpty(notaCredito.UsoCFDI) ? "" : CatExportacion.GetCatalogo().GetDescripcionByClave(notaCredito.Exportacion);
                if (!string.IsNullOrEmpty(notaCredito.Exportacion))
                    ddlExportacion.SelectedValue = notaCredito.Exportacion;
                lblUsoCFDI.Text = string.IsNullOrEmpty(notaCredito.UsoCFDI) ? "" : CatUsoCFDI.GetCatalogo().GetDescripcionByClave(notaCredito.UsoCFDI);
                if (!string.IsNullOrEmpty(notaCredito.UsoCFDI))
                    ddlUsoCfdi.SelectedValue = notaCredito.UsoCFDI;
                lblTipoRelacion.Text = string.IsNullOrEmpty(notaCredito.TipoRelacion) ? "" : CatTipoRelacion.GetCatalogo().GetDescripcionByClave(notaCredito.TipoRelacion);
                if (!string.IsNullOrEmpty(notaCredito.TipoRelacion))
                    ddlTipoRelacion.SelectedValue = notaCredito.TipoRelacion;
                lblNota.Text = notaCredito.Nota;
                txbNota.Text = notaCredito.Nota;
                lblEstatus.Text = notaCredito.Estatus.ToUpper();
                lblEstatus.ForeColor = notaCredito.Cancelado || notaCredito.CancelacionPendiente ? Color.Red : Color.Green;
                divDatosCancelacion.Visible = notaCredito.Cancelado;
                lblFechaCancelacion.Text = !notaCredito.Cancelado ? "" : notaCredito.FechaCancelacion.Value.ToString("dd/MMM/yyyy").ToUpper().Replace(".", "");
                lblMotivoCancelacion.Text = notaCredito.MotivoCancelacion;
                lblUsuarioTimbra.Text = notaCredito.UsuarioTimbraID != -1 ? notaCredito.UsuarioTimbra.Name : "";
                lblUsuarioCancela.Text = notaCredito.UsuarioCancelaID != -1 ? notaCredito.UsuarioCancela.Name : "";
                divTimbradaPor.Visible = notaCredito.Timbrado;
                divCanceladaPor.Visible = notaCredito.Cancelado;
                // Acuse de cancelacion
                if (notaCredito.Cancelado)
                {
                    lblAcuseCancelacionFechaCancelacion.Text = AppUtilities.GetFechaEspanol(notaCredito.FechaCancelacion?.ToString("dd/MMM/yyyy HH:mm:ss"));
                    lblAcuseCancelacionMotivoCancelacion.Text = string.IsNullOrEmpty(notaCredito.ClaveMotivoCancelacion) ? "-" : string.Format("({0}) {1}", notaCredito.ClaveMotivoCancelacion,
                        CatMotivoCancelacion.GetCatalogo().GetDescripcionByClave(notaCredito.ClaveMotivoCancelacion));
                    lblAcuseCancelacionFolioRelacion.Text = string.IsNullOrEmpty(notaCredito.FolioSustitucionCancelacion) ? "-" : notaCredito.FolioSustitucionCancelacion;
                }
                divAcuseCancelacion.Visible = notaCredito.Cancelado && notaCredito.Timbrado;
                SetEditHeader(false);

                lblSubtotal.Text = notaCredito.Subtotal.ToString("#,##0.00");
                lblDescuento.Text = notaCredito.Descuento.ToString("#,##0.00");
                lblIEPS.Text = notaCredito.IEPS.ToString("#,##0.00");
                divIEPS.Visible = notaCredito.IEPS > 0;
                repIVA.DataSource = notaCredito.NotaCreditoDetalle.Where(ncd => !ncd.EsNota && ncd.IVAPorc > 0).GroupBy(ncd => ncd.IVAPorc).Select(ncd => new { IVAPorc = ncd.Key * 100, IVA = ncd.Sum(iva => iva.IVA) }).OrderBy(ncd => ncd.IVAPorc);
                repIVA.DataBind();
                lblRetISR.Text = notaCredito.RetISR.ToString("#,##0.00");
                lblRetIVA.Text = notaCredito.RetIVA.ToString("#,##0.00");
                divRetIVA.Visible = notaCredito.RetIVA > 0;
                divRetISR.Visible = notaCredito.RetISR > 0;
                lblTotal.Text = notaCredito.Total.ToString("#,##0.00");

                // Habilitar botones y paneles según estatus
                btnGuardar.Visible = !notaCredito.Guardado && notaCredito.EsEditable;
                btnEditar.Visible = notaCredito.Guardado && notaCredito.EsEditable;
                btnSellar.Visible = notaCredito.Guardado && notaCredito.EsEditable;
                btnXml.Visible = notaCredito.Timbrado;
                btnXmlPreview.Visible = !notaCredito.Timbrado && UserInfo.IsUserSysAdmin;
                btnAcuseCancelacion.Visible = notaCredito.Timbrado && notaCredito.Cancelado && !notaCredito.CancelacionPendiente;
                //btnEnviar.Visible = factura.Timbrado;
                btnCancelar.Visible = !notaCredito.Cancelado;

                // Comprobantes relacionados
                repComprobantesRelacionados.DataSource = notaCredito.ComprobantesRelacionados;
                repComprobantesRelacionados.DataBind();

                // Leer detalle
                GetDetail(notaCredito);

                // Sellos
                divSellos.Visible = notaCredito.Timbrado;
                if (notaCredito.Timbrado)
                {
                    lblCertificadoSAT.Text = notaCredito.CertificadoSerieSAT;
                    lblUUID.Text = notaCredito.UUID;
                    lblFechaCertificacion.Text = AppUtilities.GetFechaEspanol(notaCredito.FechaTimbrado?.ToString("dd/MMM/yyyy HH:mm:ss"));
                    lblCadenaOriginalTimbre.Text = ASFacturas.FixSelloDigital(notaCredito.CadenaOriginalTimbre, 120, "<br/>");
                    lblSelloDigitalCFD.Text = ASFacturas.FixSelloDigital(notaCredito.Sello, 120, "<br/>");
                    lblSelloDigitalSAT.Text = ASFacturas.FixSelloDigital(notaCredito.SelloSAT, 120, "<br/>");
                    imgQRCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(ASFacturas.GenerarImgCodigoQRAsStream(notaCredito.UUID,
                        notaCredito.EmisorRFC, notaCredito.ReceptorRFC, notaCredito.Total, notaCredito.Sello, notaCredito.VersionComprobante).ToArray());
                    imgQRCode.Visible = true;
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
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer la nota de crédito"));
            }
        }

        private bool SaveHeader()
        {
            NotaCredito notaCredito;

            if (ReadOnly)
                return false;

            try
            {
                notaCredito = new NotaCredito(NotaCreditoID);
                if (notaCredito == null || notaCredito.NotSet)
                    return false;

                if (notaCredito.ClienteID != ClienteID)
                    notaCredito.ClienteID = ClienteID;

                notaCredito.Fecha = htxbFecha.AsDateTime(Convert.ToDateTime(txbFecha.Text)).Value;
                if (ddlMoneda.SelectedIndex >= 0)
                    notaCredito.MonedaID = Convert.ToInt32(ddlMoneda.SelectedValue);
                notaCredito.TipoCambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);
                notaCredito.MetodoPago = ddlMetodoPago.SelectedValue;
                notaCredito.FormaPago = ddlFormaPago.SelectedValue;
                notaCredito.CondicionesPago = txbCondicionesPago.Text;
                notaCredito.LugarExpedicion = txbLugarExpedicion.Text;
                notaCredito.Exportacion = ddlExportacion.SelectedValue;
                notaCredito.UsoCFDI = ddlUsoCfdi.SelectedValue;
                notaCredito.TipoRelacion = ddlTipoRelacion.SelectedValue;
                notaCredito.Nota = txbNota.Text;

                notaCredito.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageHeader.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos de la nota de crédito");
            }

            return false;
        }

        private void GuardarComprobante()
        {
            NotaCredito notaCredito;

            try
            {
                notaCredito = new NotaCredito(NotaCreditoID);
                if (notaCredito.ComprobantesRelacionados.Count > 0 && string.IsNullOrEmpty(notaCredito.TipoRelacion))
                    throw new ASSafeMessageException("Debe indicar el tipo de relación de los comprobantes relacionados");
                else
                {
                    notaCredito.SetGuardado();
                    ReadHeader();
                }
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar la nota de crédito"));
            }
        }

        private void EditarComprobante()
        {
            try
            {
                new NotaCredito(NotaCreditoID).SetEditar();
                ReadHeader();
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar editar la nota de crédito"));
            }
        }

        private void CancelarComprobante(string claveMotivoCancelacion = null, string folioSustitucion = null, string clavePrivada = null, string keyPath = null, string certPath = null, string motivoCancelacion = null)
        {
            NotaCredito notaCredito;

            try
            {
                notaCredito = new NotaCredito(NotaCreditoID);

                notaCredito.Cancelar(claveMotivoCancelacion, folioSustitucion, clavePrivada, keyPath, certPath, motivoCancelacion);
                ReadHeader();
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cancelar la nota de crédito"));
            }
        }

        private void SellarComprobante()
        {
            NotaCredito notaCredito;

            try
            {
                notaCredito = new NotaCredito(NotaCreditoID);
                notaCredito.CrearPDF += DocumentoPDF.CrearNotaCreditoPDF;
                ASFacturas.SellarCFDI(notaCredito,
                    ClavePrivadaCSDControl.ClavePrivada,
                    ClavePrivadaCSDControl.KeyFilePath,
                    true,
                    FrameworkUtilities.GetFilesPath(folder: string.Format("comprobantes/empresa_{0}/{1}", EmpresaID, DateTime.Now.ToString("yyMM"))));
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
            NotaCredito notaCredito;

            try
            {
                notaCredito = new NotaCredito(NotaCreditoID);
                notaCredito.BorrarComprobanteRelacionado(id);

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

        private void GetDetail(NotaCredito notaCredito = null)
        {
            try
            {
                if (notaCredito == null)
                    notaCredito = new NotaCredito(NotaCreditoID);

                dlstDetail.DataSource = notaCredito.NotaCreditoDetalle;
                dlstDetail.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer el detalle del objeto"));
            }
        }

        private void ClearFieldsDetail()
        {
            NotaCreditoDetalleID = -1;
            ProductoID = -1;
            lblProductoCodigo.Text = "-";
            txbConcepto.Text = "";
            txbCantidad.Text = "";
            if (ddlUnidadMedida.Items.FindByText("ACT") != null)
                ddlUnidadMedida.SelectedValue = ddlUnidadMedida.Items.FindByText("ACT").Value;
            else
                ddlUnidadMedida.SelectedIndex = 0;
            txbPrecioUnit.Text = "";
            txbDescuento.Text = "";

            lblClaveProdServ.Text = "84111506";
            lblClaveUnidad.Text = "ACT";

            txbConceptoNota.Text = "";

            SetModoAgregarNota(false);
            btnSaveDetail.Text = "Agregar";
        }

        private void OpenDetail(int id)
        {
            NotaCreditoDetalle detalle;

            if (ReadOnly)
                return;

            try
            {
                detalle = new NotaCreditoDetalle(id);
                if (detalle == null || detalle.NotSet)
                    return;

                NotaCreditoDetalleID = detalle.ID;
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

                    lblClaveProdServ.Text = detalle.ClaveProdServ;
                    lblClaveUnidad.Text = detalle.ClaveUnidad;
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
            NotaCreditoDetalle detalle;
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

                    if (NotaCreditoDetalleID == -1)
                        detalle = new NotaCreditoDetalle { NotaCreditoID = NotaCreditoID };
                    else
                        detalle = new NotaCreditoDetalle(NotaCreditoDetalleID);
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
                        detalle.ClaveProdServ = lblClaveProdServ.Text;
                        detalle.ClaveUnidad = lblClaveUnidad.Text;
                        detalle.EsNota = false;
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
                NotaCreditoDetalle.Delete(id);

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
                        if (NotaCreditoDetalleID == -1)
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
            NotaCredito notaCredito;

            try
            {
                notaCredito = new NotaCredito(NotaCreditoID);
                precioUnit = Moneda.ConvertirTipoCambio(producto.PrecioUnitario, producto.MonedaPrecioClave, notaCredito.Moneda.Clave, notaCredito.TipoCambio);

                ProductoID = producto.ID;
                lblProductoCodigo.Text = string.IsNullOrEmpty(producto.Codigo) ? "-" : producto.Codigo;
                txbConcepto.Text = producto.Nombre;
                if (ddlUnidadMedida.Items.FindByValue(producto.UnidadMedidaSalidaID.ToString()) != null)
                    ddlUnidadMedida.SelectedValue = producto.UnidadMedidaSalidaID.ToString();
                txbPrecioUnit.Text = precioUnit.ToString("#,##0.00##");

                if (!string.IsNullOrWhiteSpace(producto.ConfigCFDI()?.CatClaveProdServ))
                    lblClaveProdServ.Text = producto.ConfigCFDI()?.CatClaveProdServ;
                else
                    lblClaveProdServ.Text = "84111506";
                if (!string.IsNullOrWhiteSpace(producto.UnidadMedidaEntrada?.CatClaveUnidad))
                    lblClaveUnidad.Text = producto.UnidadMedidaEntrada?.CatClaveUnidad;
                else
                    lblClaveUnidad.Text = "ACT";
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar seleccionar producto");
            }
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

        private void Imprimir()
        {
            NotaCredito notaCredito;

            try
            {
                notaCredito = new NotaCredito(NotaCreditoID);

                notaCredito.AbrirPDF += DocumentoPDF.DescargarNotaCreditoPDF;
                notaCredito.CrearPDF += DocumentoPDF.CrearNotaCreditoPDF;
                notaCredito.DescargarPDF();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar imprimir el comprobante"));
            }
        }

        private void AbrirXML(bool preview = false)
        {
            NotaCredito notaCredito;

            try
            {
                notaCredito = new NotaCredito(NotaCreditoID);
                notaCredito.DescargarXML(preview);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar descargar el XML"));
            }
        }

        private void AbrirAcuseCancelacion()
        {
            NotaCredito notaCredito;

            try
            {
                notaCredito = new NotaCredito(NotaCreditoID);

                notaCredito.AbrirAcuseCancelacion += DocumentoPDF.DescargarAcuseCancelacionPDF;
                notaCredito.DescargarAcuseCancelacion();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar descargar el acuse de cancelacion"));
            }
        }
        #endregion
    }
}