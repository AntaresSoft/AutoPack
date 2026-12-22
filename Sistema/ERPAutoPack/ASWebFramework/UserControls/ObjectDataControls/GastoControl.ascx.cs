using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class GastoControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Opened;
        public event EventHandler Saved;
        public event EventHandler Canceled;
        public event EventHandler Deleted;
        public event EventHandler Updated;
        public event EventHandler Closed;
        public event EventHandler Click;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        #endregion

        #region Public Properties
        public int GastoID
        {
            get => Convert.ToInt32(ViewState["ObjetoID"] ?? -1);
            set => ViewState.Add("ObjetoID", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            HidePanels();
            if (!IsPostBack)
            {
                EmpresaID = EmpresaInfo.EmpresaID;
                ReadDataSources();
                BuscarClienteInline.Inicializar(EmpresaID);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool adding;

            adding = GastoID == -1;
            if (SaveObject() && adding)
                Edit(GastoID);
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCancelGasto_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("CancelarGasto", "¿Deseas cancelar este gasto?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            Show();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void Importe_TextChanged(object sender, EventArgs e)
        {
            Show();
            if (string.IsNullOrEmpty(txbIVA.Text))
                return;
            CalcularImporte(((TextBox)sender).ID == txbTotal.ID);
        }

        protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMoneda.SelectedValue == "-1" || ddlMoneda.SelectedItem.Text == Moneda.MonedaLocalClave)
            {
                txbTipoCambio.Text = "1";
                txbTipoCambio.Enabled = false;
            }
            else
            {
                txbTipoCambio.Text = TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00####");
                txbTipoCambio.Enabled = true;
                txbTipoCambio.Focus();
            }
            Show();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void BuscarClienteInline_Click(object sender, EventArgs e)
        {
            Show();
        }

        protected void ibtnBuscarProducto_Click(object sender, ImageClickEventArgs e)
        {
            SeleccionarProductoControl.Abrir(EmpresaID);
            Show();
        }

        protected void SeleccionarProductoControl_Click(object sender, EventArgs e)
        {
            Show();
        }

        protected void SeleccionarProductoControl_ProductoSeleccionado(object sender, EventArgs e)
        {
            SeleccionarProducto(SeleccionarProductoControl.ProductoID);
        }

        #region Archivos
        protected void btnAdjuntarArchivo_Click(object sender, EventArgs e)
        {
            AdjuntarArchivosControl.Abrir(
                LocalConstants.FolderNames.ArchivosGastos,
                GastoID.ToString(),
                GastoID.ToString());

            Show();
        }

        protected void AdjuntarArchivosControl_ArchivoAdjuntado(object sender, AdjuntarArchivoEventArgs e)
        {
            AdjuntarArchivo(Convert.ToInt32(AdjuntarArchivosControl.Valores[0]), e.FilePath);
            Show();
        }

        protected void AdjuntarArchivosControl_MessageReturned(object sender, ReturnMessageEventArgs e)
        {
            MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            Show();
        }

        protected void AdjuntarArchivosControl_Cerrado(object sender, EventArgs e)
        {
            Edit(Convert.ToInt32(AdjuntarArchivosControl.Valores[0]));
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
            Show();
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

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "CancelarGasto":
                        CancelarGasto();
                        Close();
                        break;
                    case "DeleteArchivo":
                        DeleteArchivo(Convert.ToInt32(MessageBox.Value));
                        GetArchivos();
                        Show();
                        break;
                    default:
                        Show();
                        break;
                }
            else
                Show();
            Click?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessage.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlData.Visible = false;
            }
        }

        private void ShowErrorMessageBox(string message, string messageType = null)
        {
            MessageBox.ShowDialog(messageType, message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            Show();
        }

        private void ReadDataSources()
        {
            try
            {
                ddlMoneda.DataSource = Moneda.GetList();
                ddlMoneda.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
                Show();
            }
        }

        private void Open()
        {
            Show();
            Opened?.Invoke(this, EventArgs.Empty);
        }

        private void Show()
        {
            pnlData.Visible = true;
        }

        private void Cancel()
        {
            Canceled?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void ClearFields()
        {
            GastoID = -1;
            divNumero.Visible = false;
            lblNumero.Text = "";
            txbFecha.Text = DateTime.Today.ToString(AppConstants.StringFormats.GenericDateFormat);
            txbConcepto.Text = "";
            txbSubtotal.Text = "";
            txbIVA.Text = "";
            txbTotal.Text = "";
            if (ddlMoneda.Items.FindByText(Moneda.MonedaLocalClave) != null)
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(Moneda.MonedaLocalClave).Value;
            else
                ddlMoneda.SelectedIndex = 0;
            txbTipoCambio.Text = "1";
            txbTipoCambio.Enabled = false;
            BuscarClienteInline.Seleccionar(-1, false);
            hfldFacturaID.Value = "-1";
            txbFacturaFolio.Text = "";
            hfldFacturaDetalleID.Value = "-1";
            hfldProductoID.Value = "-1";
            txbProductoCodigo.Text = "";
            hfldOrdenCompraID.Value = "-1";
            txbOrdenCompraFolio.Text = "";
            divCostoUnitario.Visible = false;
            lblCostoUnitario.Text = "";
            lblCantidad.Text = "";

            divTabArchivos.Visible = false;

            btnSave.Text = "Agregar";
            btnCancel.Text = "Cancelar";
            btnSave.Visible = true;
            btnCancelGasto.Visible = false;
        }

        private void ReadObject(int id)
        {
            Gasto gasto;

            try
            {
                gasto = new Gasto(id);
                if (gasto.ID == -1 || gasto.NotSet)
                    return;

                GastoID = gasto.ID;
                divNumero.Visible = true;
                lblNumero.Text = string.Format("{0}{1}", ControlFolio.GetSerieSingleSerie(EmpresaID, ControlFolio.TipoFolio.Gastos), gasto.Numero);
                txbFecha.Text = gasto.Fecha.ToString(AppConstants.StringFormats.GenericDateFormat);
                txbConcepto.Text = gasto.Concepto;
                txbSubtotal.Text = gasto.Subtotal.ToString("#,##0.00");
                txbIVA.Text = (gasto.IVA * 100).ToString("0.######");
                txbTotal.Text = gasto.Total.ToString("#,##0.00");
                if (ddlMoneda.Items.FindByValue(gasto.MonedaID.ToString()) != null)
                    ddlMoneda.SelectedValue = gasto.MonedaID.ToString();
                else if (ddlMoneda.Items.FindByText(Moneda.MonedaLocalClave) != null)
                    ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(Moneda.MonedaLocalClave).Value;
                else
                    ddlMoneda.SelectedIndex = 0;
                txbTipoCambio.Text = gasto.TipoCambio.ToString("0.####");
                txbTipoCambio.Enabled = gasto.Moneda.Clave != Moneda.MonedaLocalClave;
                BuscarClienteInline.Seleccionar(gasto.ClienteID);
                hfldFacturaID.Value = gasto.FacturaID.ToString();
                txbFacturaFolio.Text = gasto.FacturaFolio;
                hfldFacturaDetalleID.Value = gasto.FacturaDetalleID.ToString();
                hfldProductoID.Value = gasto.ProductoID.ToString();
                txbProductoCodigo.Text = gasto.ProductoCodigo;
                hfldOrdenCompraID.Value = gasto.OrdenCompraID.ToString();
                txbOrdenCompraFolio.Text = gasto.OrdenCompraFolio;
                if (gasto.FacturaDetalleID != -1)
                {
                    divCostoUnitario.Visible = true;
                    lblCostoUnitario.Text = gasto.CostoUnitario.ToString("#,##0.00");
                    lblCantidad.Text = gasto.Cantidad.ToString("#,##0.####");
                }

                btnSave.Visible = !gasto.Cancelado;
                btnCancelGasto.Visible = !gasto.Cancelado;

                GetArchivos(gasto);

                divTabArchivos.Visible = true;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to read object");
                Show();
            }
        }

        private bool SaveObject()
        {
            int facturaId, facturaDetalleId, productoId, ordenCompraId;
            string facturaFolio, productoCodigo, ordenCompraFolio;
            double subtotal, iva, tipoCambio;
            bool buscarProducto;
            Gasto gasto;
            Factura factura;
            FacturaDetalle facturaDetalle;
            Producto producto;
            OrdenCompra ordenCompra;

            try
            {
                buscarProducto = false;

                facturaId = Convert.ToInt32(hfldFacturaID.Value);
                facturaFolio = txbFacturaFolio.Text?.Trim();
                facturaDetalleId = Convert.ToInt32(hfldFacturaDetalleID.Value);
                productoId = Convert.ToInt32(hfldProductoID.Value);
                productoCodigo = txbProductoCodigo.Text?.Trim();
                ordenCompraId = Convert.ToInt32(hfldOrdenCompraID.Value);
                ordenCompraFolio = txbOrdenCompraFolio.Text?.Trim();

                if (!double.TryParse(txbSubtotal.Text, out subtotal))
                    subtotal = 0;
                if (!double.TryParse(txbIVA.Text, out iva))
                    iva = 0;
                iva = iva / 100;
                if (!double.TryParse(txbTipoCambio.Text, out tipoCambio) || tipoCambio <= 0)
                    tipoCambio = 1;

                if (GastoID == -1)
                    gasto = new Gasto { EmpresaID = EmpresaID };
                else
                    gasto = new Gasto(GastoID);

                if (string.IsNullOrWhiteSpace(productoCodigo))
                    productoId = -1;
                if (string.IsNullOrWhiteSpace(facturaFolio))
                {
                    facturaId = -1;
                    facturaDetalleId = -1;
                    buscarProducto = true;
                }
                else
                {
                    factura = null;
                    if (facturaFolio.ToLower() != gasto.FacturaFolio?.ToLower())
                    {
                        factura = Factura.GetComprobanteByFolio<Factura>(EmpresaID, ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.Emitido, facturaFolio);
                        if (factura == null || factura.NotSet)
                            throw new ASSafeMessageException(string.Format("Factura no encontrada. Folio: {0}", facturaFolio));
                        else if (factura.Cancelado)
                            throw new ASSafeMessageException(string.Format("La factura se encuentra cancelada, no se le pueden agregar gastos. Folio: {0}", facturaFolio));
                        else
                        {
                            facturaId = factura.ID;
                            facturaFolio = factura.SerieNumero;
                        }
                    }

                    if (string.IsNullOrWhiteSpace(productoCodigo))
                        facturaDetalleId = -1;
                    else if (facturaFolio.ToLower() != gasto.FacturaFolio?.ToLower() || productoCodigo.ToLower() != gasto.ProductoCodigo?.ToLower())
                    {
                        if (factura == null)
                            factura = new Factura(facturaId);
                        facturaDetalle = factura.FacturaDetalle.Where(dtl => dtl.Codigo?.ToLower() == productoCodigo.ToLower()).FirstOrDefault();
                        if (facturaDetalle != null && !facturaDetalle.NotSet)
                        {
                            facturaDetalleId = facturaDetalle.ID;
                            productoId = facturaDetalle.ProductoID;
                            productoCodigo = facturaDetalle.Codigo;
                        }
                        else
                        {
                            facturaDetalleId = -1;
                            buscarProducto = true;
                        }
                    }
                }

                if (buscarProducto && productoCodigo.ToLower() != gasto.ProductoCodigo?.ToLower())
                {
                    if (string.IsNullOrWhiteSpace(productoCodigo))
                    {
                        productoId = -1;
                        productoCodigo = null;
                    }
                    else
                    {
                        producto = Producto.GetByCodigo(EmpresaID, productoCodigo);
                        if (producto == null || producto.NotSet)
                            throw new ASSafeMessageException(string.Format("Número de parte no encontrado. Número de parte: {0}", productoCodigo));
                        productoId = producto.ID;
                        productoCodigo = producto.Codigo;
                    }
                }

                if (string.IsNullOrWhiteSpace(ordenCompraFolio))
                    ordenCompraId = -1;
                else if (ordenCompraFolio.ToLower() != gasto.OrdenCompraFolio?.ToLower())
                {
                    ordenCompra = OrdenCompra.GetEmitidoByNumero(EmpresaID, ordenCompraFolio);
                    if (ordenCompra == null || ordenCompra.NotSet || ordenCompra.Borrado)
                        throw new ASSafeMessageException(string.Format("Orden de Compra no encontrada. Folio: {0}", ordenCompraFolio));
                    else
                    {
                        ordenCompraId = ordenCompra.ID;
                        ordenCompraFolio = ordenCompra.Folio;
                    }
                }

                if (subtotal <= 0)
                    throw new ASSafeMessageException("El importe del gasto debe ser mayor de 0");

                gasto.Fecha = Convert.ToDateTime(txbFecha.Text);
                gasto.Concepto = txbConcepto.Text;
                gasto.Subtotal = subtotal;
                gasto.IVA = iva;
                gasto.MonedaID = Convert.ToInt32(ddlMoneda.SelectedValue);
                gasto.TipoCambio = tipoCambio;
                gasto.ClienteID = BuscarClienteInline.ClienteID;
                gasto.FacturaID = facturaId;
                gasto.FacturaFolio = facturaFolio;
                gasto.FacturaDetalleID = facturaDetalleId;
                gasto.ProductoID = productoId;
                gasto.ProductoCodigo = productoCodigo;
                gasto.OrdenCompraID = ordenCompraId;
                gasto.OrdenCompraFolio = ordenCompraFolio;
                gasto.Save();

                GastoID = gasto.ID;

                Saved?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to save object");
                Show();
            }

            return false;
        }

        private void DeleteObject()
        {
            try
            {
                new Gasto(GastoID).Delete();

                Deleted?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to delete object");
                Show();
            }
        }

        private void CancelarGasto()
        {
            try
            {
                new Gasto(GastoID).Cancelar();

                Updated?.Invoke(this, EventArgs.Empty);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cancelar el gasto");
                Show();
            }
        }

        private void SeleccionarProducto(int productoId)
        {
            Producto producto;

            producto = new Producto(productoId);
            if (producto != null && !producto.NotSet)
                txbProductoCodigo.Text = producto.Codigo;
        }

        private void CalcularImporte(bool totalModificado)
        {
            double subtotal, iva, total;

            if (!double.TryParse(txbSubtotal.Text, out subtotal))
                subtotal = 0;
            if (!double.TryParse(txbIVA.Text, out iva))
                iva = 0;
            iva = iva / 100;
            if (!double.TryParse(txbTotal.Text, out total))
                total = 0;

            if (!totalModificado)
                total = subtotal * (1 + iva);
            else
                subtotal = total / (1 + iva);

            txbSubtotal.Text = subtotal.ToString("#,##0.00");
            txbIVA.Text = (iva * 100).ToString("0.######");
            txbTotal.Text = total.ToString("#,##0.00");
        }

        #region Archivos
        private void GetArchivos(Gasto gasto = null)
        {
            if (gasto == null)
                gasto = new Gasto(GastoID);

            dlstArchivos.DataSource = gasto.Folder.Archivos.OrderBy(a => a.Fecha);
            dlstArchivos.DataBind();
        }

        private void AdjuntarArchivo(int gastoId, string filePath)
        {
            Gasto gasto;

            try
            {
                gasto = new Gasto(gastoId);
                gasto.AdjuntarArchivo(filePath);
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
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el archivo seleccionado");
            }
        }
        #endregion
        #endregion

        #region Public Methods

        public void Close()
        {
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Add()
        {
            ClearFields();
            Open();
            txbFecha.Focus();
        }

        public void Edit(int id)
        {
            ClearFields();
            ReadObject(id);

            btnSave.Text = "Guardar";
            btnCancel.Text = "Cerrar";
            Open();
            txbConcepto.Focus();
        }
        #endregion
    }
}