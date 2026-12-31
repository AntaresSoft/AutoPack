using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ASWebFramework.UserControls.ObjectDataControls;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.cotizaciones
{
    public partial class cotizacion : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int CotizacionID
        {
            get => (int)(ViewState["HeaderID"] ?? -1);
            set => ViewState.Add("HeaderID", value);
        }
        private int CotizacionDetalleID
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
        private bool EmpresaMexicana
        {
            get => (bool)(ViewState["EmpresaMexicana"] ?? false);
            set => ViewState.Add("EmpresaMexicana", value);
        }
        private bool AplicarRetISR
        {
            get => (bool)(ViewState["AplicarRetISR"] ?? false);
            set => ViewState.Add("AplicarRetISR", value);
        }
        private bool ClientePersonaMoral
        {
            get => (bool)(ViewState["ClientePersonaMoral"] ?? false);
            set => ViewState.Add("ClientePersonaMoral", value);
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

        protected void btnCopiar_Click(object sender, EventArgs e)
        {
            CotizacionControl.CopiarCotizacion(EmpresaID, CotizacionID);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Cancelar", "¿Deseas cancelar esta cotización?",
                AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void ProductoControl_Saved(object sender, EventArgs e)
        {
            SeleccionarProducto(new Producto(ProductoControl.ProductoID));
        }

        protected void CotizacionControl_Created(object sender, EventArgs e)
        {
            Response.Redirect(string.Format("cotizacion.aspx?id={0}", CotizacionControl.CotizacionID), false);
            Context.ApplicationInstance.CompleteRequest();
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

        protected void BuscarClienteContacto_AgregarNuevo(object sender, EventArgs e)
        {
            ContactoControl.Add();
            ContactoControl.SetCliente(ClienteID);
        }

        protected void ContactoControl_Saved(object sender, EventArgs e)
        {
            SeleccionarContacto(ContactoControl.ClienteContactoID);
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

        protected void btnTerminosCondiciones_Click(object sender, EventArgs e)
        {
            TerminosCondicionesControl.Open(CotizacionID);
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
                txbConcepto.Focus();
            }
        }

        protected void btnCancelDetail_Click(object sender, EventArgs e)
        {
            ClearFieldsDetail();
            txbConcepto.Focus();
        }

        protected void dlstDetail_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;
            CotizacionDetalle detalle;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    OpenDetail(id);
                    txbConcepto.Focus();
                    break;
                case "Delete":
                    MessageBox.Value = id.ToString();
                    MessageBox.ShowDialog("DeleteDetail", "¿Deseas borrar este concepto?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
                    break;
                case "Subir":
                    detalle = new CotizacionDetalle(id);
                    detalle.SubirOrden();
                    GetDetail();
                    break;
                case "Bajar":
                    detalle = new CotizacionDetalle(id);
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
                LocalConstants.FolderNames.ArchivosCotizaciones,
                CotizacionID.ToString());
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

        protected void chbImprimir_CheckedChanged(object sender, EventArgs e)
        {
            SaveIncluirImagenes();
        }
        #endregion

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
                AplicarRetISR = empresa.DatosFiscales().RetISR;
            }
        }

        #region Header
        private void SetEditHeader(bool edit)
        {
            if (ReadOnly)
                edit = false;

            lblMoneda.Visible = !edit;
            lblTipoCambio.Visible = !edit;
            lblContacto.Visible = !edit;
            lblTiempoEntrega.Visible = !edit;
            lblTerminosPago.Visible = !edit;
            lblReferencia.Visible = !edit;
            lblNota.Visible = !edit;
            divDescuentoLectura.Visible = !edit || hfldModificarDescuento.Value == "0";
            divImpuestoPorcLectura.Visible = !edit;

            ddlMoneda.Visible = edit;
            txbTipoCambio.Visible = edit;
            BuscarClienteContacto.Visible = edit;
            divTipoCambio.Visible = edit || lblMoneda.Text != Moneda.MonedaLocalClave;
            txbTiempoEntrega.Visible = edit;
            txbTerminosPago.Visible = edit;
            txbReferencia.Visible = edit;
            txbNota.Visible = edit;
            divDescuentoEscritura.Visible = edit && hfldModificarDescuento.Value == "1";
            divImpuestoPorcEscritura.Visible = edit;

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
            Cotizacion cotizacion;

            try
            {
                if (!IsPostBack)
                {
                    CotizacionID = string.IsNullOrWhiteSpace(Request.QueryString["id"]) ? -1 : Convert.ToInt32(Request.QueryString["id"]);
                    if (CotizacionID == -1)
                        ReturnPage();
                    SetEditHeader(false);
                }

                cotizacion = new Cotizacion(CotizacionID);
                if (cotizacion == null || cotizacion.NotSet || cotizacion.Borrado)
                    ReturnPage();

                // Leer datos del objeto
                ReadOnly = cotizacion.Guardado || cotizacion.Cancelado;

                ClienteID = cotizacion.ClienteID;
                lblTituloCotizacionNumero.Text = cotizacion.Folio;
                lblFecha.Text = AppUtilities.GetFechaEspanol(cotizacion.Fecha);
                lblEstatus.Text = cotizacion.Estatus.ToUpper();
                lblEstatus.ForeColor = cotizacion.Cancelado ? Color.Red : cotizacion.Aprobado || cotizacion.Guardado ? Color.Green : Color.FromArgb(203, 203, 9);
                imgAprobado.Visible = cotizacion.Aprobado;
                hfldClienteCorreo.Value = cotizacion.Cliente.Direccion.Correo;
                lblClienteNumero.Text = cotizacion.Cliente.Numero.ToString();
                lblClienteNombre.Text = cotizacion.Cliente.Nombre;
                ClientePersonaMoral = cotizacion.Cliente.TipoPersona == "M";
                lblContacto.Text = cotizacion.ClienteContacto.Nombre;
                lblTiempoEntrega.Text = cotizacion.TiempoEntrega;
                txbTiempoEntrega.Text = cotizacion.TiempoEntrega;
                lblTerminosPago.Text = cotizacion.TerminosPago;
                txbTerminosPago.Text = cotizacion.TerminosPago;
                lblReferencia.Text = cotizacion.Referencia;
                txbReferencia.Text = cotizacion.Referencia;
                lblCreadoPor.Text = cotizacion.RegistryHeader.CreadoPor.Name;
                lblCanceladoPor.Text = cotizacion.CanceladoPor.Name;
                lblFechaCancelado.Text = cotizacion.FechaCancelado == null ? "-" : AppUtilities.GetFechaEspanol(cotizacion.FechaCancelado.Value);
                divCanceladoPor.Visible = cotizacion.Cancelado;
                lblNota.Text = Helper.FixTextoSaltoLinea(cotizacion.Nota);
                txbNota.Text = cotizacion.Nota;
                lblMoneda.Text = cotizacion.Moneda.Clave;
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(cotizacion.Moneda.Clave).Value;
                hfldTipoCambio.Value = cotizacion.TipoCambio.ToString();
                if (cotizacion.MonedaID != -1 && cotizacion.Moneda.Clave != MonedaLocal)
                {
                    lblTipoCambio.Text = cotizacion.TipoCambio.ToString("0.00####");
                    txbTipoCambio.Text = cotizacion.TipoCambio.ToString("0.00####");
                    txbTipoCambio.Enabled = true;
                }
                else
                {
                    lblTipoCambio.Text = "1";
                    txbTipoCambio.Text = "1";
                    txbTipoCambio.Enabled = false;
                }
                lblSubtotal.Text = cotizacion.Subtotal.ToString("#,##0.00");
                hfldModificarDescuento.Value = cotizacion.Subtotal == 0 || cotizacion.Descuento != 0 && cotizacion.DescuentoPorc == 0 ? "0" : "1";
                lblDescuentoPorc.Text = cotizacion.DescuentoPorc == 0 ? "" : String.Format(" ({0}%)", cotizacion.DescuentoPorc * 100);
                lblDescuento.Text = cotizacion.Descuento.ToString("#,##0.00");
                txbDescuentoPorc.Text = cotizacion.DescuentoPorc == 0 ? "" : (cotizacion.DescuentoPorc * 100).ToString("0.##");
                divDetalleDescuento.Visible = cotizacion.DescuentoPorc == 0;
                lblImpuestoPorc.Text = (cotizacion.ImpuestoPorc * 100).ToString("0.##");
                lblImpuesto.Text = cotizacion.Impuesto.ToString("#,##0.00");
                txbImpuesto.Text = cotizacion.ImpuestoPorc == 0 ? "" : (cotizacion.ImpuestoPorc * 100).ToString("0.##");
                lblRetISRPorc.Text = (cotizacion.RetISRPorc * 100).ToString("0.##");
                lblRetISR.Text = cotizacion.RetISR.ToString("#,##0.00");
                txbRetISRPorc.Text = cotizacion.RetISRPorc == 0 ? "" : (cotizacion.RetISRPorc * 100).ToString("0.##");
                lblTotal.Text = cotizacion.Total.ToString("#,##0.00");

                lblMoneda2.Text = cotizacion.Moneda.Clave;

                // Contactos
                BuscarClienteContacto.Inicializar(cotizacion.ClienteID);
                if (cotizacion.ClienteContactoID != -1)
                    BuscarClienteContacto.Seleccionar(cotizacion.ClienteContactoID);

                // Habilitar botones y paneles según estatus
                btnGuardar.Visible = !ReadOnly;
                btnAdjuntar.Visible = !ReadOnly;
                btnEditar.Visible = cotizacion.Guardado && !cotizacion.Aprobado && !cotizacion.Cancelado;
                btnCopiar.Visible = cotizacion.Guardado;
                btnCancelar.Visible = !cotizacion.Cancelado;

                divTipoCambio.Visible = cotizacion.Moneda.Clave != MonedaLocal;
                divDescuento.Visible = !ReadOnly || ReadOnly && cotizacion.Descuento > 0;
                divImpuesto.Visible = !ReadOnly || ReadOnly && cotizacion.Impuesto + cotizacion.RetISR > 0;
                divRetISRLectura.Visible = AplicarRetISR && ClientePersonaMoral;
                divRetISREscritura.Visible = AplicarRetISR && ClientePersonaMoral;

                // Leer detalle
                GetDetail();

                // Leer comentarios
                PanelComentariosControl.LoadComentarios(cotizacion);

                // Archios
                GetArchivos(cotizacion);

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
            Cotizacion cotizacion;

            try
            {
                cotizacion = new Cotizacion(CotizacionID);
                dlstDetail.DataSource = cotizacion.Detalle.OrderBy(dtl => dtl.Sort);
                dlstDetail.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer el detalle del objeto"));
            }
        }

        private bool SaveHeader()
        {
            Cotizacion cotizacion;

            if (ReadOnly)
                return false;

            try
            {
                cotizacion = new Cotizacion(CotizacionID);
                if (cotizacion == null || cotizacion.NotSet)
                    return false;

                if (cotizacion.ClienteID != ClienteID)
                    cotizacion.ClienteID = ClienteID;

                cotizacion.ClienteContactoID = BuscarClienteContacto.ClienteContactoID;
                cotizacion.TiempoEntrega = txbTiempoEntrega.Text;
                cotizacion.TerminosPago = txbTerminosPago.Text;
                cotizacion.Referencia = txbReferencia.Text;
                cotizacion.Nota = txbNota.Text;
                cotizacion.MonedaID = Convert.ToInt32(ddlMoneda.SelectedValue);
                cotizacion.TipoCambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);
                cotizacion.ImpuestoPorc = string.IsNullOrEmpty(txbImpuesto.Text) ? 0 : Convert.ToDouble(txbImpuesto.Text) / 100;
                cotizacion.RetISRPorc = !(AplicarRetISR && ClientePersonaMoral) || string.IsNullOrEmpty(txbRetISRPorc.Text) ? 0 : Convert.ToDouble(txbRetISRPorc.Text) / 100;
                cotizacion.Save();

                // Guardar descuento general
                if (hfldModificarDescuento.Value == "1")
                    cotizacion.SetDescuentoPorc(string.IsNullOrEmpty(txbDescuentoPorc.Text) ? 0 : Convert.ToDouble(txbDescuentoPorc.Text) / 100);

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

        private void SeleccionarContacto(int clienteContactoId)
        {
            BuscarClienteContacto.Inicializar(ClienteID);
            BuscarClienteContacto.Seleccionar(clienteContactoId);
        }

        private bool SetGuardado(bool guardar = true)
        {
            Cotizacion cotizacion;

            try
            {
                cotizacion = new Cotizacion(CotizacionID);
                if (guardar)
                    cotizacion.SetGuardado();
                else
                    cotizacion.SetEditar();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar la Cotización"));
            }

            return false;
        }

        private bool Cancelar()
        {
            Cotizacion cotizacion;

            try
            {
                cotizacion = new Cotizacion(CotizacionID);
                cotizacion.Cancelar();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cancelar la Cotización"));
            }

            return false;
        }
        #endregion

        #region Detail
        private void ClearFieldsDetail()
        {
            ReadDataSources();

            rbtnlTipoConcepto.Enabled = true;

            CotizacionDetalleID = -1;
            ProductoID = -1;
            lblProductoCodigo.Text = "-";
            txbConcepto.Text = "";
            txbCantidad.Text = "";
            ddlUnidadMedida.SelectedIndex = 0;
            ibtnAgregarUnidadMedida.Enabled = true;
            txbPrecioUnit.Text = "";
            txbDescuento.Text = "";
            rbtnlTipoDescuento.SelectedValue = "P";

            txbConceptoNota.Text = "";

            btnSaveDetail.Text = "Agregar";
        }

        private void OpenDetail(int id)
        {
            CotizacionDetalle detalle;

            if (ReadOnly)
                return;

            try
            {
                detalle = new CotizacionDetalle(id);
                if (detalle == null || detalle.NotSet)
                    return;

                CotizacionDetalleID = detalle.ID;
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
                    txbDescuento.Text = detalle.DescuentoPorc > 0 ? (detalle.DescuentoPorc * 100).ToString("0.##") : detalle.Descuento.ToString("#,##0.####");
                    rbtnlTipoDescuento.SelectedValue = detalle.Descuento == 0 || detalle.DescuentoPorc > 0 ? "P" : "I";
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
            CotizacionDetalle detalle;

            if (ReadOnly)
                return false;

            cantidad = txbCantidad.Text == "" ? 0 : Convert.ToDouble(txbCantidad.Text);
            precio_unit = txbPrecioUnit.Text == "" ? 0 : Convert.ToDouble(txbPrecioUnit.Text);
            descuento = txbDescuento.Text == "" ? 0 : Convert.ToDouble(txbDescuento.Text);

            try
            {
                if (rbtnlTipoConcepto.SelectedValue == "Producto" && cantidad <= 0)
                    throw new ASSafeMessageException("La cantidad debe ser mayor que 0");

                if (CotizacionDetalleID == -1)
                    detalle = new CotizacionDetalle { CotizacionID = CotizacionID };
                else
                    detalle = new CotizacionDetalle(CotizacionDetalleID);
                if (rbtnlTipoConcepto.SelectedValue == "Producto")
                {
                    detalle.ProductoID = ProductoID;
                    detalle.Concepto = txbConcepto.Text;
                    detalle.Cantidad = cantidad;
                    detalle.UnidadMedidaID = Convert.ToInt32(ddlUnidadMedida.SelectedValue);
                    detalle.UnidadMedida = ddlUnidadMedida.SelectedItem.Text;
                    detalle.PrecioUnitario = precio_unit;
                    if (rbtnlTipoDescuento.SelectedValue == "P" && descuento > 0)
                        detalle.DescuentoPorc = descuento / 100;
                    else
                    {
                        detalle.DescuentoPorc = 0;
                        detalle.Descuento = descuento;
                    }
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
                CotizacionDetalle.Delete(id);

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

                    ClientePersonaMoral = cliente.TipoPersona == "M";
                    divRetISRLectura.Visible = AplicarRetISR && ClientePersonaMoral;
                    divRetISREscritura.Visible = AplicarRetISR && ClientePersonaMoral;
                    txbRetISRPorc.Text = !(AplicarRetISR && ClientePersonaMoral) ? "0" : (EmpresaDatosFiscales.GetRetISRPorcByEmpresaID(EmpresaID, out _) * 100).ToString("0.##");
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
                    if (CotizacionDetalleID == -1)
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
            Cotizacion cotizacion;

            cotizacion = new Cotizacion(CotizacionID);
            precioUnit = Moneda.ConvertirTipoCambio(producto.PrecioUnitario, producto.MonedaPrecioClave, cotizacion.Moneda.Clave, cotizacion.TipoCambio);

            ProductoID = producto.ID;
            ReadDataSourcesUnidadMedida(producto.AplicarInventario, ProductoID);
            lblProductoCodigo.Text = string.IsNullOrEmpty(producto.Codigo) ? "-" : producto.Codigo;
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
                docPdf.Cotizacion(new Cotizacion(CotizacionID));
                if (EmpresaMexicana)
                    docPdf.ShowPDF(string.Format("Cotizacion {0}", lblTituloCotizacionNumero.Text));
                else
                    docPdf.ShowPDF(string.Format("Quote{0}", lblTituloCotizacionNumero.Text));
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar imprimir cotización"));
            }
        }

        #region Archivos
        private void GetArchivos(Cotizacion cotizacion = null)
        {
            int id;
            CheckBox chbImprimir;

            if (cotizacion == null)
                cotizacion = new Cotizacion(CotizacionID);

            dlstArchivos.DataSource = cotizacion.Folder.Archivos.OrderBy(a => a.Fecha);
            dlstArchivos.DataBind();

            foreach (DataListItem item in dlstArchivos.Items)
            {
                id = Convert.ToInt32(((HiddenField)item.FindControl("hfldID")).Value);
                chbImprimir = (CheckBox)item.FindControl("chbImprimir");
                if (cotizacion.IncluirImagenesIDs.Contains(id))
                    chbImprimir.Checked = true;
            }
        }

        private void AdjuntarArchivo(string filePath)
        {
            Cotizacion cotizacion;

            try
            {
                cotizacion = new Cotizacion(CotizacionID);
                cotizacion.AdjuntarArchivo(filePath);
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

        private void SaveIncluirImagenes()
        {
            int id;
            string incluirImagenesIds;
            CheckBox chbImprimir;
            Cotizacion cotizacion;

            try
            {
                incluirImagenesIds = "";
                foreach (DataListItem item in dlstArchivos.Items)
                {
                    id = Convert.ToInt32(((HiddenField)item.FindControl("hfldID")).Value);
                    chbImprimir = (CheckBox)item.FindControl("chbImprimir");
                    if (chbImprimir.Checked)
                        incluirImagenesIds += string.Format("{0}|", id);

                }

                cotizacion = new Cotizacion(CotizacionID);
                cotizacion.SetIncluirImagenesIDs(incluirImagenesIds);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar incluir imagen a cotización"));
            }
        }
        #endregion

        #endregion
    }
}