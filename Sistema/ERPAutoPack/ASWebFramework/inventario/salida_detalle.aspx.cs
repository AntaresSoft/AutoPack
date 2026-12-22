using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.Inventarios;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.inventario
{
    public partial class salida_detalle : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int SalidaID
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
            MessageBox.ShowDialog("Procesar", "Una vez procesado la salida no podrá ser modificada.<br /><br />¿Deseas procesar esta salida?",
                AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Cancelar", "¿Deseas cancelar esta salida?",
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
            Response.Redirect(FrameworkUtilities.GetReturnUrl("salidas.aspx"));
        }

        private void ReadDataSources()
        {
            List<Almacen> almacenes;

            try
            {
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
            Salida salida;

            try
            {
                if (!IsPostBack)
                {
                    SalidaID = string.IsNullOrWhiteSpace(Request.QueryString["id"]) ? -1 : Convert.ToInt32(Request.QueryString["id"]);
                    if (SalidaID == -1)
                        ReturnPage();
                    SetEditHeader(false);
                }

                salida = new Salida(SalidaID);
                if (salida == null || salida.NotSet)
                    ReturnPage();

                // Leer datos del objeto
                ReadOnly = salida.Procesado || salida.Cancelado;

                EmpresaID = salida.EmpresaID;
                lblNumero.Text = salida.Numero.ToString();
                lblFecha.Text = AppUtilities.GetFechaEspanol(salida.Fecha);
                lblCreadoPor.Text = salida.CreadoPor.Name;
                lblReferencia.Text = salida.Referencia;
                txbReferencia.Text = salida.Referencia;
                lblNota.Text = salida.Nota;
                txbNota.Text = salida.Nota;
                lblOrigen.Text = salida.Origen;
                lblEstatus.Text = salida.Estatus;
                lblEstatus.ForeColor = salida.Cancelado ? Color.Red : salida.Procesado ? Color.Green : Color.FromArgb(170, 170, 0);
                lblFechaProcesado.Text = salida.FechaProcesado == null ? "" : AppUtilities.GetFechaEspanol(salida.FechaProcesado.Value);
                lblProcesadoPor.Text = salida.ProcesadoPor.Name;
                lblFechaCancelacion.Text = salida.FechaCancelado == null ? "" : AppUtilities.GetFechaEspanol(salida.FechaCancelado.Value);
                lblCanceladaPor.Text = salida.CanceladoPor.Name;

                // Leer detalle
                GetDetail(salida);

                btnProcesar.Visible = !salida.Procesado && !salida.Cancelado;
                btnCancelar.Visible = !salida.Cancelado;
                divProcesado.Visible = salida.Procesado;
                divCancelado.Visible = salida.Cancelado;
                divHeaderControls.Visible = !ReadOnly && !salida.Enlazado;
                pnlDetail.Visible = !ReadOnly;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos de la salida"));
            }
        }

        private void GetDetail(Salida salida = null)
        {
            try
            {
                if (salida == null)
                    salida = new Salida(SalidaID);

                dlstDetail.DataSource = salida.Detalle;
                dlstDetail.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer el detalle de la salida"));
            }
        }

        private bool SaveHeader()
        {
            Salida salida;

            if (ReadOnly)
                return false;

            try
            {
                salida = new Salida(SalidaID);
                if (salida == null || salida.NotSet)
                    return false;
                salida.Referencia = txbReferencia.Text;
                salida.Nota = txbNota.Text;
                salida.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageHeader.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos de la salida");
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

            btnSaveDetail.Text = "Agregar";
        }

        private void OpenDetail(int id)
        {
            SalidaDetalle detalle;

            if (ReadOnly)
                return;

            try
            {
                detalle = new SalidaDetalle(id);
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
            Almacen almacen;
            Localidad localidad;
            SalidaDetalle detalle;

            if (ReadOnly)
                return false;

            try
            {
                producto = new Producto(ProductoID);
                almacen = new Almacen(AlmacenID);
                localidad = divLocalidad.Visible ? new Localidad(Convert.ToInt32(ddlLocalidad.SelectedValue)) : null;

                if (!double.TryParse(txbCantidad.Text, out cantidad) || cantidad <= 0)
                    throw new ASSafeMessageException("La cantidad debe ser mayor que 0");
                else if (localidad == null && !ASInventarios.ValidarExistencia(producto, almacen, cantidad, producto.UnidadMedidaSalidaID))
                    throw new ASSafeMessageException("No hay suficiente existencia en el almacén seleccionado");
                else if (localidad != null && !ASInventarios.ValidarExistencia(producto, localidad, cantidad, producto.UnidadMedidaSalidaID))
                    throw new ASSafeMessageException("No hay suficiente existencia en la localidad seleccionada");

                if (DetalleID == -1)
                    detalle = new SalidaDetalle() { SalidaID = SalidaID };
                else
                    detalle = new SalidaDetalle(DetalleID);
                detalle.ProductoID = ProductoID;
                detalle.Cantidad = cantidad;
                detalle.AlmacenID = AlmacenID;
                detalle.LocalidadID = divLocalidad.Visible ? Convert.ToInt32(ddlLocalidad.SelectedValue) : -1;
                detalle.UnidadMedidaID = Convert.ToInt32(ddlUnidadMedida.SelectedValue);
                detalle.UnidadMedidaFactor = producto.GetUnidadMedidaFactor(producto.UnidadMedidaSalidaID, detalle.UnidadMedidaID);
                detalle.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar el detalle de la salida");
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

                SalidaDetalle.Delete(id);
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos del objeto");
            }

            return false;
        }

        private bool Procesar()
        {
            Salida salida;

            try
            {
                salida = new Salida(SalidaID);
                if (salida == null || salida.NotSet)
                    return false;

                salida.Procesar();
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar procesar la salida"));
            }

            return false;
        }

        private bool Cancelar()
        {
            Salida salida;

            try
            {
                salida = new Salida(SalidaID);
                if (salida == null || salida.NotSet)
                    return false;

                salida.Cancelar(WebAppUtilities.CurrentUserID);
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cancelar la salida"));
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