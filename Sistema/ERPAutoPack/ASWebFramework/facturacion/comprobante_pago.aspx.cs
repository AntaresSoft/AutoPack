using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.CatalogosSAT;
using AntaresSoft.Modulos;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.facturacion
{
    public partial class comprobante_pago : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int ComprobantePagoID
        {
            get => (int)(ViewState["HeaderID"] ?? -1);
            set => ViewState.Add("HeaderID", value);
        }
        protected int SustituyeAComprobantePagoID
        {
            get => (int)(ViewState["SustituyeAComprobantePagoID"] ?? -1);
            set => ViewState.Add("SustituyeAComprobantePagoID", value);
        }
        private int ClienteID
        {
            get => (int)(ViewState["ClienteID"] ?? -1);
            set => ViewState.Add("ClienteID", value);
        }

        protected bool ReadOnly
        {
            get => (bool)(ViewState["ReadOnly"] ?? false);
            set => ViewState.Add("ReadOnly", value);
        }
        private bool UnirPagos
        {
            get => (bool)(ViewState["UnirPagos"] ?? false);
            set => ViewState.Add("UnirPagos", value);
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

                if (Convert.ToString(Request.QueryString["cancelado"]) == "1")
                    MessageBox.ShowDialog("Se ha cancelado el comprobante de pago y creado uno nuevo para sustituirlo");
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

        protected void btnNotaCredito_Click(object sender, EventArgs e)
        {

        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {

        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Cancelar", "¿Deseas cancelar este comprobante de pago?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        #region Header
        protected void lbtnCambiarCliente_Click(object sender, EventArgs e)
        {
            if (new ComprobantePago(ComprobantePagoID).ComprobantePagoDetalle.Any())
                MessageBox.ShowDialog("Para poder cambiar el cliente, elimina todos los pagos capturados");
            else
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
            AgregarComprobanteCfdiRelacionado.Open(new ComprobantePago(ComprobantePagoID));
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
                        case "I": Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("factura.aspx?id={0}", id), string.Format("comprobante_pago.aspx?id={0}", ComprobantePagoID))); break;
                        case "E": Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("nota_credito.aspx?id={0}", id), string.Format("comprobante_pago.aspx?id={0}", ComprobantePagoID))); break;
                        case "P": Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("comprobante_pago.aspx?id={0}", id), string.Format("comprobante_pago.aspx?id={0}", ComprobantePagoID))); break;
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
        protected void btnAgregarPago_Click(object sender, EventArgs e)
        {
            AgregarPagoFacturaControl.Agregar(ComprobantePagoID);
        }

        protected void btnUnirPagos_Click(object sender, EventArgs e)
        {
            if (!UnirPagos)
                SetUnirPagos(true);
            else
                MessageBox.ShowDialog("UnirPagos", "¿Deseas unir los pagos seleccionados?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNoCancel);
        }

        protected void btnCancelarUnirPagos_Click(object sender, EventArgs e)
        {
            SetUnirPagos(false);
        }

        protected void AgregarPagoFacturaControl_Actualizado(object sender, EventArgs e)
        {
            ReadHeader();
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
                    if (!UnirPagos)
                        OpenDetail(id);
                    else
                        ((CheckBox)e.Item.FindControl("chbSeleccionar")).Checked = !((CheckBox)e.Item.FindControl("chbSeleccionar")).Checked;
                    break;
                case "Delete":
                    MessageBox.Value = id.ToString();
                    MessageBox.ShowDialog("DeleteDetail", "¿Deseas borrar el pago seleccionado?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
                    break;
            }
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
                        if (!new ComprobantePago(ComprobantePagoID).Timbrado)
                            CancelarComprobante();
                        else
                            CancelarComprobanteCfdiControl.Open();
                        break;
                    case "SustituirComprobante":
                        CrearSusituirComprobante();
                        break;
                    case "DeleteDetail":
                        if (DeleteDetail(Convert.ToInt32(MessageBox.Value)))
                            ReadHeader();
                        break;
                    case "DeleteCompRel":
                        if (DeleteCompRel(Convert.ToInt32(MessageBox.Value)))
                            ReadHeader();
                        break;
                    case "UnirPagos":
                        if (UnirPagosSeleccionados())
                        {
                            SetUnirPagos(false);
                            ReadHeader();
                        }
                        break;
                }
            else if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Cancel)
            {
                switch (MessageBox.Type)
                {
                    case "UnirPagos":
                        SetUnirPagos(false);
                        break;
                }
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
                ddlTipoRelacion.DataSource = ASFacturas.GetListaTipoRelacionByTipoComprobante(new ComprobantePago(ComprobantePagoID), true);
                ddlTipoRelacion.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        #region Header
        private void SetEditHeader(bool edit)
        {
            if (ReadOnly)
                edit = false;

            lblFecha.Visible = !edit;
            lblTipoRelacion.Visible = !edit;
            lblLugarExpedicion.Visible = !edit;
            lblNota.Visible = !edit;

            txbFecha.Visible = edit;
            htxbFecha.Visible = edit;
            ddlTipoRelacion.Visible = edit;
            txbLugarExpedicion.Visible = edit;
            txbNota.Visible = edit;

            divCambiarCliente.Visible = edit;

            btnEditHeader.Visible = !edit;
            btnSaveHeader.Visible = edit;
            btnCancelHeader.Visible = edit;
            btnAgregarComprobanteRelacionado.Visible = !edit;
            if (SustituyeAComprobantePagoID == -1)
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
            ComprobantePago comprobantePago;

            try
            {
                if (!IsPostBack)
                {
                    ComprobantePagoID = string.IsNullOrWhiteSpace(Request.QueryString["id"]) ? -1 : Convert.ToInt32(Request.QueryString["id"]);
                    if (ComprobantePagoID == -1)
                        ReturnPage();
                    SetEditHeader(false);
                }

                comprobantePago = new ComprobantePago(ComprobantePagoID);
                if (comprobantePago == null || comprobantePago.NotSet)
                    ReturnPage();

                // Leer datos del objeto
                ReadOnly = comprobantePago.Guardado || !comprobantePago.EsEditable;

                EmpresaID = comprobantePago.EmpresaID;
                ComprobantePagoID = comprobantePago.ID;
                ClienteID = comprobantePago.ClienteID;

                lblEmpresa.Text = comprobantePago.Empresa.RFC + " - " + (!string.IsNullOrEmpty(comprobantePago.Empresa.NombreFiscal) ? comprobantePago.Empresa.NombreFiscal : comprobantePago.Empresa.Nombre);
                lblComprobantePagoNumero.Text = comprobantePago.SerieNumero;

                lblFecha.Text = AppUtilities.GetFechaEspanol(comprobantePago.Fecha.ToString("dd/MMM/yyyy HH:mm:ss"));
                txbFecha.Text = comprobantePago.Fecha.ToString(AppConstants.StringFormats.GenericDateFormat);
                htxbFecha.Inicializar(comprobantePago.Fecha);
                lblCliente.Text = comprobantePago.Cliente.RFC + (string.IsNullOrEmpty(comprobantePago.Cliente.RFC) ? "" : " - ") + comprobantePago.Cliente.Nombre;
                hfldClienteCorreo.Value = comprobantePago.Cliente.Direccion.Correo;

                lblLugarExpedicion.Text = comprobantePago.LugarExpedicion;
                txbLugarExpedicion.Text = comprobantePago.LugarExpedicion;
                lblTipoRelacion.Text = string.IsNullOrEmpty(comprobantePago.TipoRelacion) ? "" : CatTipoRelacion.GetCatalogo().GetDescripcionByClave(comprobantePago.TipoRelacion);
                if (!string.IsNullOrEmpty(comprobantePago.TipoRelacion))
                    ddlTipoRelacion.SelectedValue = comprobantePago.TipoRelacion;
                lblNota.Text = comprobantePago.Nota;
                txbNota.Text = comprobantePago.Nota;
                lblEstatus.Text = comprobantePago.Estatus.ToUpper();
                lblEstatus.ForeColor = comprobantePago.Cancelado || comprobantePago.CancelacionPendiente ? Color.Red : Color.Green;
                divDatosCancelacion.Visible = comprobantePago.Cancelado;
                lblFechaCancelacion.Text = !comprobantePago.Cancelado ? "" : comprobantePago.FechaCancelacion.Value.ToString("dd/MMM/yyyy").ToUpper().Replace(".", "");
                lblMotivoCancelacion.Text = comprobantePago.MotivoCancelacion;
                lblUsuarioTimbra.Text = comprobantePago.UsuarioTimbraID != -1 ? comprobantePago.UsuarioTimbra.Name : "";
                lblUsuarioCancela.Text = comprobantePago.UsuarioCancelaID != -1 ? comprobantePago.UsuarioCancela.Name : "";
                divTimbradaPor.Visible = comprobantePago.Timbrado;
                divCanceladaPor.Visible = comprobantePago.Cancelado;
                SustituyeAComprobantePagoID = comprobantePago.SustituyeAComprobantePagoID;
                lblSustituyeA.Text = comprobantePago.SustituyeA.SerieNumero + " (UUID: " + comprobantePago.SustituyeA.UUID + ")"; ;
                divSustituyeA.Visible = SustituyeAComprobantePagoID != -1;
                // Acuse de cancelacion
                if (comprobantePago.Cancelado)
                {
                    lblAcuseCancelacionFechaCancelacion.Text = AppUtilities.GetFechaEspanol(comprobantePago.FechaCancelacion?.ToString("dd/MMM/yyyy HH:mm:ss"));
                    lblAcuseCancelacionMotivoCancelacion.Text = string.IsNullOrEmpty(comprobantePago.ClaveMotivoCancelacion) ? "-" : string.Format("({0}) {1}", comprobantePago.ClaveMotivoCancelacion,
                        CatMotivoCancelacion.GetCatalogo().GetDescripcionByClave(comprobantePago.ClaveMotivoCancelacion));
                    lblAcuseCancelacionFolioRelacion.Text = string.IsNullOrEmpty(comprobantePago.FolioSustitucionCancelacion) ? "-" : comprobantePago.FolioSustitucionCancelacion;
                }
                divAcuseCancelacion.Visible = comprobantePago.Cancelado && comprobantePago.Timbrado;
                SetEditHeader(false);

                repTotal.DataSource = comprobantePago.ComprobantePagoDetalle.GroupBy(cpd => cpd.MonedaClave).Select(cpd => new { MonedaClave = cpd.Key, Total = cpd.Sum(total => total.Total) }).OrderBy(cpd => cpd.MonedaClave);
                repTotal.DataBind();
                lblTotal.Text = comprobantePago.TotalPago.ToString("#,##0.00");
                divTotalesDesglozados.Visible = comprobantePago.ComprobantePagoDetalle.Exists(cpd => cpd.MonedaClave != "MXN");

                // Habilitar botones y paneles según estatus
                btnGuardar.Visible = !comprobantePago.Guardado && comprobantePago.EsEditable;
                btnEditar.Visible = comprobantePago.Guardado && comprobantePago.EsEditable;
                btnSellar.Visible = comprobantePago.Guardado && comprobantePago.EsEditable;
                btnXml.Visible = comprobantePago.Timbrado;
                btnXmlPreview.Visible = !comprobantePago.Timbrado && UserInfo.IsUserSysAdmin;
                btnAcuseCancelacion.Visible = comprobantePago.Timbrado && comprobantePago.Cancelado && !comprobantePago.CancelacionPendiente;
                btnNotaCredito.Visible = false; // comprobantePago.Timbrado;
                //btnEnviar.Visible = comprobantePago.Timbrado;
                btnCancelar.Visible = !comprobantePago.Cancelado;

                // Comprobantes relacionados
                divComprobantesRelacionados.Visible = comprobantePago.TieneCFDIRelacionados;
                if (comprobantePago.TieneCFDIRelacionados)
                {
                    repComprobantesRelacionados.DataSource = comprobantePago.ComprobantesRelacionados;
                    repComprobantesRelacionados.DataBind();
                }

                // Leer detalle
                GetDetail(comprobantePago);

                // Sellos
                divSellos.Visible = comprobantePago.Timbrado;
                if (comprobantePago.Timbrado)
                {
                    lblCertificadoSAT.Text = comprobantePago.CertificadoSerieSAT;
                    lblUUID.Text = comprobantePago.UUID;
                    lblFechaCertificacion.Text = AppUtilities.GetFechaEspanol(comprobantePago.FechaTimbrado?.ToString("dd/MMM/yyyy HH:mm:ss"));
                    lblCadenaOriginalTimbre.Text = ASFacturas.FixSelloDigital(comprobantePago.CadenaOriginalTimbre, 120, "<br/>");
                    lblSelloDigitalCFD.Text = ASFacturas.FixSelloDigital(comprobantePago.Sello, 120, "<br/>");
                    lblSelloDigitalSAT.Text = ASFacturas.FixSelloDigital(comprobantePago.SelloSAT, 120, "<br/>");
                    imgQRCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(ASFacturas.GenerarImgCodigoQRAsStream(comprobantePago.UUID,
                        comprobantePago.EmisorRFC, comprobantePago.ReceptorRFC, comprobantePago.Total, comprobantePago.Sello, comprobantePago.VersionComprobante).ToArray());
                    imgQRCode.Visible = true;
                }

                divHeaderControls.Visible = !ReadOnly;
                divAgregarConcepto.Visible = !ReadOnly;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer el comprobante de pago"));
            }
        }

        private bool SaveHeader()
        {
            ComprobantePago comprobantePago;

            if (ReadOnly)
                return false;

            try
            {
                comprobantePago = new ComprobantePago(ComprobantePagoID);
                if (comprobantePago == null || comprobantePago.NotSet)
                    return false;

                if (comprobantePago.ClienteID != ClienteID)
                    comprobantePago.ClienteID = ClienteID;

                comprobantePago.Fecha = htxbFecha.AsDateTime(Convert.ToDateTime(txbFecha.Text)).Value;
                comprobantePago.LugarExpedicion = txbLugarExpedicion.Text;
                if (comprobantePago.SustituyeAComprobantePagoID == -1 && comprobantePago.TieneCFDIRelacionados)
                    comprobantePago.TipoRelacion = ddlTipoRelacion.SelectedValue;
                comprobantePago.Nota = txbNota.Text;

                comprobantePago.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageHeader.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos del comprobante de pago");
            }

            return false;
        }

        private void GuardarComprobante()
        {
            ComprobantePago comprobantePago;

            try
            {
                comprobantePago = new ComprobantePago(ComprobantePagoID);
                if (comprobantePago.ComprobantesRelacionados.Count > 0 && string.IsNullOrEmpty(comprobantePago.TipoRelacion))
                    throw new ASSafeMessageException("Debe indicar el tipo de relación de los comprobantes relacionados");
                else
                {
                    comprobantePago.SetGuardado();
                    ReadHeader();
                }
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar el comprobante de pago"));
            }
        }

        private void EditarComprobante()
        {
            try
            {
                new ComprobantePago(ComprobantePagoID).SetEditar();
                ReadHeader();
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar editar el comprobante de pago"));
            }
        }

        private void CancelarComprobante(string claveMotivoCancelacion = null, string folioSustitucion = null, string clavePrivada = null, string keyPath = null, string certPath = null, string motivoCancelacion = null)
        {
            ComprobantePago comprobantePago;

            try
            {
                comprobantePago = new ComprobantePago(ComprobantePagoID);

                comprobantePago.Cancelar(claveMotivoCancelacion, folioSustitucion, clavePrivada, keyPath, certPath, motivoCancelacion);
                ReadHeader();

                if (comprobantePago.Timbrado && claveMotivoCancelacion != "01")
                    MessageBox.ShowDialog("SustituirComprobante", "El comprobante de pago ha sido cancelado.<br /><br />¿Deseas crear un nuevo comprobante para sustituir el pago cancelado?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cancelar el comprobante de pago"));
            }
        }

        private void CrearSusituirComprobante()
        {
            ComprobantePago pago;

            try
            {
                pago = new ComprobantePago(ComprobantePagoID);
                pago.SustituirConNuevoPago();

                Response.Redirect(string.Format("comprobante_pago.aspx?id={0}&cancelado=1", pago.PagoCancelaID));
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar crear el comprobante que sustituye al cancelado"));
            }
        }

        private void SellarComprobante()
        {
            ComprobantePago comprobantePago;

            try
            {
                comprobantePago = new ComprobantePago(ComprobantePagoID);
                comprobantePago.CrearPDF += DocumentoPDF.CrearComprobantePagoPDF;
                ASFacturas.SellarCFDI(comprobantePago,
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
            ComprobantePago compronantePago;

            try
            {
                compronantePago = new ComprobantePago(ComprobantePagoID);
                compronantePago.BorrarComprobanteRelacionado(id);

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
        private void GetDetail(ComprobantePago comprobantePago = null)
        {
            try
            {
                if (comprobantePago == null)
                    comprobantePago = new ComprobantePago(ComprobantePagoID);

                dlstDetail.DataSource = comprobantePago.ComprobantePagoDetalle;
                dlstDetail.DataBind();

                divImpRetISR.Visible = false;
                divImpRetIVA.Visible = false;
                divImpRetIEPS.Visible = false;
                divImpTrasIVA16.Visible = false;
                divImpTrasIVA8.Visible = false;
                divImpTrasIVA0.Visible = false;
                divImpTrasIVAExento.Visible = false;
                if (comprobantePago.TotalRetISR > 0)
                {
                    divImpRetISR.Visible = true;
                    lblImpRetISRImporte.Text = comprobantePago.TotalRetISR.ToString("#,##0.00");
                }
                if (comprobantePago.TotalRetIVA > 0)
                {
                    divImpRetIVA.Visible = true;
                    lblImpRetIVAImporte.Text = comprobantePago.TotalRetIVA.ToString("#,##0.00");
                }
                if (comprobantePago.TotalRetIEPS > 0)
                {
                    divImpRetIEPS.Visible = true;
                    lblImpRetIEPSImporte.Text = comprobantePago.TotalRetIEPS.ToString("#,##0.00");
                }
                if (comprobantePago.TotalIVA16Base > 0)
                {
                    divImpTrasIVA16.Visible = true;
                    lblImpTrasIVA16Base.Text = comprobantePago.TotalIVA16Base.ToString("#,##0.00");
                    lblImpTrasIVA16Importe.Text = comprobantePago.TotalIVA16.ToString("#,##0.00");
                }
                if (comprobantePago.TotalIVA8Base > 0)
                {
                    divImpTrasIVA8.Visible = true;
                    lblImpTrasIVA8Base.Text = comprobantePago.TotalIVA8Base.ToString("#,##0.00");
                    lblImpTrasIVA8Importe.Text = comprobantePago.TotalIVA8.ToString("#,##0.00");
                }
                if (comprobantePago.TotalIVA0Base > 0)
                {
                    divImpTrasIVA0.Visible = true;
                    lblImpTrasIVA0Base.Text = comprobantePago.TotalIVA0Base.ToString("#,##0.00");
                    lblImpTrasIVA0Importe.Text = comprobantePago.TotalIVA0.ToString("#,##0.00");
                }
                if (comprobantePago.TotalIVAExentoBase > 0)
                {
                    divImpTrasIVAExento.Visible = true;
                    lblImpTrasIVAExentoBase.Text = comprobantePago.TotalIVAExentoBase.ToString("#,##0.00");
                }
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer el detalle del objeto"));
            }
        }

        private void OpenDetail(int id)
        {
            AgregarPagoFacturaControl.Editar(ComprobantePagoID, id);
        }

        private bool DeleteDetail(int id)
        {
            if (ReadOnly)
                return false;

            try
            {
                if (id == -1)
                    return false;
                ComprobantePagoDetalle.Delete(id);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el pago seleccionado");
            }

            return false;
        }

        private void SetUnirPagos(bool unir)
        {
            UnirPagos = unir;
            foreach (DataListItem item in dlstDetail.Items)
                item.FindControl("divSelect").Visible = UnirPagos;

            btnAgregarPago.Visible = !UnirPagos;
            btnUnirPagos.Text = UnirPagos ? "Unir" : "Unir Pagos";
            btnUnirPagos.CssClass = UnirPagos ? "as-btn-save" : "";
            btnCancelarUnirPagos.Visible = UnirPagos;
        }

        private bool UnirPagosSeleccionados()
        {
            int comprobantePagoDetalleId;
            List<int> detallesId;

            try
            {
                detallesId = new List<int>();
                foreach (DataListItem item in dlstDetail.Items)
                    if (((CheckBox)item.FindControl("chbSeleccionar")).Checked)
                    {
                        comprobantePagoDetalleId = Convert.ToInt32(((HiddenField)item.FindControl("hfldID")).Value);
                        detallesId.Add(comprobantePagoDetalleId);
                    }

                if (detallesId.Count <= 1)
                    lblErrorMessageDetail.Text = "Selecciona dos o mas pagos que deseas unir";
                else
                {
                    foreach (int id in detallesId.Skip(1))
                        ComprobantePagoDetalle.UnirCon(detallesId[0], id);

                    return true;
                }
            }
            catch (ASSafeMessageException e)
            {
                lblErrorMessageDetail.Text = e.Message;
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar unir los pagos seleccionados");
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

        private void Imprimir()
        {
            ComprobantePago comprobantePago;

            try
            {
                comprobantePago = new ComprobantePago(ComprobantePagoID);

                comprobantePago.AbrirPDF += DocumentoPDF.DescargarComprobantePagoPDF;
                comprobantePago.CrearPDF += DocumentoPDF.CrearComprobantePagoPDF;
                comprobantePago.DescargarPDF();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar imprimir el comprobante"));
            }
        }

        private void AbrirXML(bool preview = false)
        {
            ComprobantePago comprobantePago;

            try
            {
                comprobantePago = new ComprobantePago(ComprobantePagoID);
                comprobantePago.DescargarXML(preview);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar descargar el XML"));
            }
        }

        private void AbrirAcuseCancelacion()
        {
            ComprobantePago comprobantePago;

            try
            {
                comprobantePago = new ComprobantePago(ComprobantePagoID);

                comprobantePago.AbrirAcuseCancelacion += DocumentoPDF.DescargarAcuseCancelacionPDF;
                comprobantePago.DescargarAcuseCancelacion();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar descargar el acuse de cancelacion"));
            }
        }
        #endregion
    }
}