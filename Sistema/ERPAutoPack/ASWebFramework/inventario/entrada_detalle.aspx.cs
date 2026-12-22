using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.inventario
{
    public partial class entrada_detalle : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int EntradaID
        {
            get => (int)(ViewState["HeaderID"] ?? -1);
            set => ViewState.Add("HeaderID", value);
        }
        private int DetalleID
        {
            get => (int)(ViewState["DetailID"] ?? -1);
            set => ViewState.Add("DetailID", value);
        }
        private int ProductoID
        {
            get => Convert.ToInt32(hfldProductoID.Value);
            set => hfldProductoID.Value = value.ToString();
        }
        private int AlmacenID => Convert.ToInt32(ddlAlmacen.SelectedValue);
        private int AlmacenPrincipalID
        {
            get => (int)(ViewState["AlmacenPrincipalID"] ?? -1);
            set => ViewState.Add("AlmacenPrincipalID", value);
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
                EmpresaInfo.GetEmpresaSeleccionadaID();

                ReadDataSources();
                ReadHeader();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            ReturnPage();
        }

        protected void btnProcesar_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Procesar", "Una vez procesado la entrada no podrá ser modificada.<br /><br />¿Deseas procesar esta entrada?",
                AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Cancelar", "¿Deseas cancelar esta entrada?",
                AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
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

        protected void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            BuscarProductos(txbProducto.Text);
            txbProducto.Text = "";
        }

        protected void BuscarProducto_Seleccionado(object sender, EventArgs e)
        {   
            SeleccionarProducto(BuscarProducto.Producto);
            txbProducto.Text = "";
        }

        protected void ddlAlmacen_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReadDataSourcesAlmacenes();
        }

        protected void btnSaveDetail_Click(object sender, EventArgs e)
        {
            if (SaveDetail())
            {
                GetDetail();
                ClearFieldsDetail();
                txbProductoCodigo.Focus();
            }
        }

        protected void btnCancelDetail_Click(object sender, EventArgs e)
        {
            ClearFieldsDetail();
            txbProductoCodigo.Focus();
        }

        protected void dlstDetail_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    OpenDetail(id);
                    txbProductoCodigo.Focus();
                    break;
                case "Delete":
                    MessageBox.Value = id.ToString();
                    MessageBox.ShowDialog("DeleteDetail", "¿Deseas borrar este detalle?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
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
                    case "AlmacenNoExiste":
                        ReturnPage();
                        break;
                    case "DeleteDetail":
                        if (DeleteDetail(Convert.ToInt32(MessageBox.Value)))
                        {
                            ClearFieldsDetail();
                            GetDetail();
                        }
                        break;
                    case "Procesar":
                        if (Procesar())
                        {
                            ReadHeader();
                            SetEditHeader(false);
                        }
                        break;
                    case "Cancelar":
                        if (Cancelar())
                        {
                            ReadHeader();
                            SetEditHeader(false);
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
            Response.Redirect(FrameworkUtilities.GetReturnUrl("entradas.aspx"));
        }

        private void ReadDataSources()
        {
            List<Almacen> almacenes;

            try
            {
                hfldMonedaID.Value = Moneda.GetMonedaByClave(Moneda.MonedaLocalClave).ID.ToString();
                hfldTipoCambio.Value = "1";
                lblMonedaClave.Text = Moneda.MonedaLocalClave;

                almacenes = Almacen.GetList(EmpresaInfo.EmpresaID);
                AlmacenPrincipalID = Helper.AlmacenesIDs.Principal;

                if (AlmacenPrincipalID == -1 || !almacenes.Any(a => a.ID == AlmacenPrincipalID))
                {
                    ShowErrorMessageBox("Almacen \"Principal\" no encontrado.<br /><br />Agrega y configura el almacén principal para continuar", "AlmacenNoExiste");
                    return;
                }

                ddlAlmacen.DataSource = Almacen.GetList(EmpresaInfo.EmpresaID);
                ddlAlmacen.DataBind();
                ddlAlmacen.SelectedValue = AlmacenPrincipalID.ToString();

                ReadDataSourcesAlmacenes();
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
        private void ReadDataSourcesAlmacenes()
        {
            List<Localidad> localidades;

            try
            {
                localidades = Localidad.GetListByAlmacen(AlmacenID);

                divLocalidad.Visible = false;
                if (localidades.Any())
                {
                    divLocalidad.Visible = true;
                    ddlLocalidad.DataSource = localidades;
                    ddlLocalidad.DataBind();
                }
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void SetEditHeader(bool edit)
        {
            if (ReadOnly)
                edit = false;

            lblReferencia.Visible = !edit;
            lblNota.Visible = !edit;

            txbReferencia.Visible = edit;
            txbNota.Visible = edit;

            btnEditHeader.Visible = !edit;
            btnSaveHeader.Visible = edit;
            btnCancelHeader.Visible = edit;
        }

        private void ReadHeader()
        {
            Entrada entrada;

            try
            {
                if (!IsPostBack)
                {
                    EntradaID = string.IsNullOrWhiteSpace(Request.QueryString["id"]) ? -1 : Convert.ToInt32(Request.QueryString["id"]);
                    if (EntradaID == -1)
                        ReturnPage();
                    SetEditHeader(false);
                }

                entrada = new Entrada(EntradaID);
                if (entrada == null || entrada.NotSet)
                    ReturnPage();

                // Leer datos del objeto
                ReadOnly = entrada.Procesado || entrada.Cancelado;

                EmpresaID = entrada.EmpresaID;
                lblNumero.Text = entrada.Numero.ToString();
                lblFecha.Text = AppUtilities.GetFechaEspanol(entrada.Fecha);
                lblCreadoPor.Text = entrada.CreadoPor.Name;
                lblReferencia.Text = entrada.Referencia;
                txbReferencia.Text = entrada.Referencia;
                lblNota.Text = entrada.Nota;
                txbNota.Text = entrada.Nota;
                lblOrigen.Text = entrada.Origen;
                lblEstatus.Text = entrada.Estatus;
                lblEstatus.ForeColor = entrada.Cancelado ? Color.Red : entrada.Procesado ? Color.Green : Color.FromArgb(170, 170, 0);
                lblFechaProcesado.Text = entrada.FechaProcesado == null ? "" : AppUtilities.GetFechaEspanol(entrada.FechaProcesado.Value);
                lblProcesadoPor.Text = entrada.ProcesadoPor.Name;
                lblFechaCancelacion.Text = entrada.FechaCancelado == null ? "" : AppUtilities.GetFechaEspanol(entrada.FechaCancelado.Value);
                lblCanceladaPor.Text = entrada.CanceladoPor.Name;

                // Leer detalle
                GetDetail(entrada);

                btnProcesar.Visible = !entrada.Procesado && !entrada.Cancelado;
                btnCancelar.Visible = !entrada.Cancelado;
                divProcesado.Visible = entrada.Procesado;
                divCancelado.Visible = entrada.Cancelado;
                divHeaderControls.Visible = !ReadOnly && !entrada.Enlazado;
                pnlDetail.Visible = !ReadOnly;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos de la entrada"));
            }
        }

        private void GetDetail(Entrada entrada = null)
        {
            try
            {
                if (entrada == null)
                    entrada = new Entrada(EntradaID);

                dlstDetail.DataSource = entrada.Detalle;
                dlstDetail.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer el detalle de la entrada"));
            }
        }

        private bool SaveHeader()
        {
            Entrada entrada;

            if (ReadOnly)
                return false;

            try
            {
                entrada = new Entrada(EntradaID);
                if (entrada == null || entrada.NotSet)
                    return false;
                entrada.Referencia = txbReferencia.Text;
                entrada.Nota = txbNota.Text;
                entrada.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageHeader.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos de la entrada");
            }

            return false;
        }

        private void ClearFieldsDetail()
        {
            DetalleID = -1;
            ProductoID = -1;
            txbProductoCodigo.Text = "";
            lblProductoNombre.Text = "";
            txbCantidad.Text = "";
            ddlUnidadMedida.Items.Clear();
            txbCosto.Text = "";
            hfldMonedaID.Value = Moneda.GetMonedaByClave(Moneda.MonedaLocalClave).ID.ToString();
            hfldTipoCambio.Value = "1";
            lblMonedaClave.Text = Moneda.MonedaLocalClave;

            btnSaveDetail.Text = "Agregar";
        }

        private void OpenDetail(int id)
        {
            EntradaDetalle detalle;

            if (ReadOnly)
                return;

            try
            {
                detalle = new EntradaDetalle(id);
                if (detalle == null || detalle.NotSet)
                    return;
                DetalleID = detalle.ID;
                ProductoID = detalle.ProductoID;
                txbProductoCodigo.Text = detalle.Producto.Codigo;
                lblProductoNombre.Text = detalle.Producto.Nombre;
                txbCantidad.Text = detalle.Cantidad.ToString();
                ReadDataSourcesUnidadMedida(detalle.Producto.AplicarInventario, detalle.ProductoID);
                if (ddlUnidadMedida.Items.FindByValue(detalle.UnidadMedidaID.ToString()) != null)
                    ddlUnidadMedida.SelectedValue = detalle.UnidadMedidaID.ToString();
                if (ddlAlmacen.Items.FindByValue(detalle.AlmacenID.ToString()) != null)
                    ddlAlmacen.SelectedValue = detalle.AlmacenID.ToString();
                ReadDataSourcesAlmacenes();
                if (ddlLocalidad.Items.Count > 0 && ddlLocalidad.Items.FindByValue(detalle.LocalidadID.ToString()) != null)
                    ddlLocalidad.SelectedValue = detalle.LocalidadID.ToString();
                txbCosto.Text = detalle.Costo.ToString("#,##0.####");
                hfldMonedaID.Value = detalle.MonedaID.ToString();
                hfldTipoCambio.Value = detalle.TipoCambio.ToString();
                lblMonedaClave.Text = detalle.Moneda.Clave;

                btnSaveDetail.Text = "Guardar";
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar abrir el detalle");
            }
        }

        private bool SaveDetail()
        {
            double cantidad;
            Producto producto;
            EntradaDetalle detalle;

            if (ReadOnly)
                return false;

            try
            {
                producto = new Producto(ProductoID);
                if (!double.TryParse(txbCantidad.Text, out cantidad) || cantidad <= 0)
                    throw new ASSafeMessageException("La cantidad debe ser mayor que 0");

                if (DetalleID == -1)
                    detalle = new EntradaDetalle() { EntradaID = EntradaID };
                else
                    detalle = new EntradaDetalle(DetalleID);
                detalle.ProductoID = ProductoID;
                detalle.Cantidad = cantidad;
                detalle.AlmacenID = AlmacenID;
                detalle.LocalidadID = divLocalidad.Visible ? Convert.ToInt32(ddlLocalidad.SelectedValue) : -1;
                detalle.UnidadMedidaID = Convert.ToInt32(ddlUnidadMedida.SelectedValue);
                detalle.UnidadMedidaFactor = producto.GetUnidadMedidaFactor(producto.UnidadMedidaEntradaID, detalle.UnidadMedidaID);
                detalle.Costo = string.IsNullOrEmpty(txbCosto.Text) ? 0 : Convert.ToDouble(txbCosto.Text);
                detalle.MonedaID = Convert.ToInt32(hfldMonedaID.Value);
                detalle.TipoCambio = Convert.ToDouble(hfldTipoCambio.Value);
                detalle.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar el detalle de la entrada");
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

                EntradaDetalle.Delete(id);
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el detalle");
            }

            return false;
        }

        private bool Procesar()
        {
            Entrada entrada;

            try
            {
                entrada = new Entrada(EntradaID);
                if (entrada == null || entrada.NotSet)
                    return false;

                entrada.Procesar();
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar procesar la entrada"));
            }

            return false;
        }

        private bool Cancelar()
        {
            Entrada entrada;

            try
            {
                entrada = new Entrada(EntradaID);
                if (entrada == null || entrada.NotSet)
                    return false;

                entrada.Cancelar(WebAppUtilities.CurrentUserID);
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cancelar la entrada"));
            }

            return false;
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
                    if (DetalleID == -1)
                        ClearFieldsDetail();
                    BuscarProducto.Buscar(EmpresaID, codigo);
                }
                else
                {
                    SeleccionarProducto(producto);
                    BuscarProducto.Cerrar();
                }
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar buscar producto");
                return;
            }
        }

        private void SeleccionarProducto(Producto producto)
        {
            try
            {
                if (!producto.AplicarInventario)
                    throw new ASSafeMessageException("Producto/Servicio seleccionado no aplica inventario");

                ProductoID = producto.ID;
                ReadDataSourcesUnidadMedida(producto.AplicarInventario, ProductoID);
                txbProductoCodigo.Text = producto.Codigo;
                lblProductoNombre.Text = producto.Nombre;
                if (ddlUnidadMedida.Items.FindByValue(producto.UnidadMedidaSalidaID.ToString()) != null)
                    ddlUnidadMedida.SelectedValue = producto.UnidadMedidaSalidaID.ToString();
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar buscar producto");
            }
        }
        #endregion
    }
}