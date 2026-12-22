using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class ProductoControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Opened;
        public event EventHandler Saved;
        public event EventHandler Canceled;
        public event EventHandler Deleted;
        public event EventHandler Updated;
        public event EventHandler Closed;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private string MonedaLocal
        {
            get => ViewState["MonedaLocal"] as string;
            set => ViewState.Add("MonedaLocal", value);
        }
        #endregion

        #region Public Properties
        public int ProductoID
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
                ReadDataSources();
        }

        protected void ibtnAgregarUnidadMedida_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            UnidadMedidaControl.Add(EmpresaID);
            Show();
        }

        protected void UnidadMedidaControl_Click(object sender, EventArgs e)
        {
            Show();
        }

        protected void UnidadMedidaControl_Saved(object sender, EventArgs e)
        {
            ReadDataSources("UnidadesMedida");
            Show();
        }

        protected void lbtnUnidadesMedida_Click(object sender, EventArgs e)
        {
            ProductoUnidadesMedidaControl.Open(ProductoID);
            Show();
        }

        protected void ProductoUnidadesMedidaControl_Click(object sender, EventArgs e)
        {
            Show();
        }

        protected void btnHistorialCostos_Click(object sender, EventArgs e)
        {
            Show();

            if (GetHistorialCostos())
                pnlHistorialCostos.Visible = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveObject();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Delete", "¿Deseas borrar este producto/servicio?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            Show();
        }

        protected void Tabs_Selected(object sender, EventArgs e)
        {
            Page.Validate();
            if (Page.IsValid)
                CambiarSeccion(Tabs.SelectedID);
            else
                Tabs.SelectID(Tabs.PrevID);
            Show();
        }

        protected void btnBuscarClaveProdServ_Click(object sender, EventArgs e)
        {
            BuscarProductoSAT.Abrir(EmpresaID);
            Show();
        }

        protected void BuscarProductoSAT_Seleccionado(object sender, EventArgs e)
        {
            txbCatClaveProdServ.Text = BuscarProductoSAT.ClaveProdServClave;
            lblCatClaveProdServDesc.Text = CatClaveProdServDB.GetList(false).GetByClave(BuscarProductoSAT.ClaveProdServClave).Descripcion;
        }

        protected void BuscarProductoSAT_Click(object sender, EventArgs e)
        {
            Show();
        }

        protected void chbAplicarInventario_CheckedChanged(object sender, EventArgs e)
        {
            txbMinimo.Text = "";
            txbMaximo.Text = "";
            txbMinimo.Enabled = chbAplicarInventario.Checked;
            txbMaximo.Enabled = chbAplicarInventario.Checked;

            Show();
        }

        #region Historial Costos
        protected void ASPageControlHistorialCostos_PageChanged(object sender, EventArgs e)
        {
            Show();

            if (GetHistorialCostos(false))
                pnlHistorialCostos.Visible = true;
        }

        protected void btnCerrarHistorialCostos_Click(object sender, EventArgs e)
        {
            Show();
        }
        #endregion

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "Delete":
                        DeleteObject();
                        Close();
                        break;
                    default:
                        Show();
                        break;
                }
            else
                Show();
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
                pnlHistorialCostos.Visible = false;
            }
        }

        private void ShowErrorMessageBox(string message, string messageType = null)
        {
            MessageBox.ShowDialog(messageType, message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            Show();
        }

        private void ReadDataSources(string listName = null)
        {
            try
            {
                if (listName == null)
                {
                    Tabs.AddTabs("General");

                    ddlMonedaPrecio.DataSource = Moneda.GetList();
                    ddlMonedaPrecio.DataBind();
                    ddlMonedaCosto.DataSource = Moneda.GetList();
                    ddlMonedaCosto.DataBind();
                }

                if (listName == null || listName == "UnidadesMedida")
                {
                    ddlUnidadMedidaSalida.DataSource = UnidadMedida.GetList(EmpresaID, true).OrderBy(um => um.Abreviacion);
                    ddlUnidadMedidaSalida.DataBind();
                }
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
                Show();
            }
        }

        private void CambiarSeccion(int seccion)
        {
            divTabGeneral.Visible = false;
            divTabInventario.Visible = false;

            switch (seccion)
            {
                case 0: divTabGeneral.Visible = true; break;
                case 1: divTabInventario.Visible = true; break;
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
            ProductoID = -1;
            chbActivo.Checked = true;
            txbCodigo.Text = "";
            txbNombre.Text = "";
            ddlUnidadMedidaSalida.SelectedIndex = 0;
            txbPrecioUnitario.Text = "";
            if (ddlMonedaPrecio.Items.FindByText(MonedaLocal) != null)
                ddlMonedaPrecio.SelectedValue = ddlMonedaPrecio.Items.FindByText(MonedaLocal).Value;
            else if (ddlMonedaPrecio.Items.Count > 0)
                ddlMonedaPrecio.SelectedIndex = 0;
            txbCostoUnitario.Text = "";
            if (ddlMonedaCosto.Items.FindByText(MonedaLocal) != null)
                ddlMonedaCosto.SelectedValue = ddlMonedaCosto.Items.FindByText(MonedaLocal).Value;
            else if (ddlMonedaCosto.Items.Count > 0)
                ddlMonedaCosto.SelectedIndex = 0;
            txbCatClaveProdServ.Text = "";
            lblCatClaveProdServDesc.Text = "";

            chbAplicarInventario.Checked = false;
            txbMinimo.Text = "";
            txbMinimo.Enabled = true;
            txbMaximo.Text = "";
            txbMaximo.Enabled = true;

            Tabs.SelectID(0, true);

            divActivo.Visible = false;
            divAgregarUnidadesMedida.Visible = false;
            btnSave.Text = "Agregar";
            btnDelete.Visible = false;
        }

        private void SetEmpresa(int empresaId)
        {
            Empresa empresa;

            if (EmpresaID != empresaId)
            {
                empresa = new Empresa(empresaId);
                EmpresaID = empresa.ID;

                divCodigoSat.Visible = empresa.EsEmpresaMexicana();
                MonedaLocal = !string.IsNullOrEmpty(empresa.MonedaLocal) ? empresa.MonedaLocal : Moneda.MonedaLocalClave;
                ReadDataSources("UnidadesMedida");
            }
        }

        private void ReadObject(int id)
        {
            Producto producto;
            ProductoConfigCFDI productoConfigCFDI;

            try
            {
                producto = new Producto(id);
                productoConfigCFDI = producto.ConfigCFDI();
                if (producto == null || producto.NotSet)
                    throw new ASSafeMessageException("Producto/Servicio no encontrado");

                SetEmpresa(producto.EmpresaID);
                ProductoID = producto.ID;
                chbActivo.Checked = producto.Activo;
                txbCodigo.Text = producto.Codigo;
                txbNombre.Text = producto.Nombre;
                if (ddlUnidadMedidaSalida.Items.FindByValue(producto.UnidadMedidaSalidaID.ToString()) != null)
                    ddlUnidadMedidaSalida.SelectedValue = producto.UnidadMedidaSalidaID.ToString();
                txbPrecioUnitario.Text = producto.PrecioUnitario.ToString("#,##0.00##");
                if (ddlMonedaPrecio.Items.FindByValue(producto.MonedaPrecioID.ToString()) != null)
                    ddlMonedaPrecio.SelectedValue = producto.MonedaPrecioID.ToString();
                txbCostoUnitario.Text = producto.CostoUnitario.ToString("#,##0.00##");
                if (ddlMonedaCosto.Items.FindByValue(producto.MonedaCostoID.ToString()) != null)
                    ddlMonedaCosto.SelectedValue = producto.MonedaCostoID.ToString();
                txbCatClaveProdServ.Text = productoConfigCFDI.CatClaveProdServ;
                if (!string.IsNullOrEmpty(productoConfigCFDI.CatClaveProdServ))
                    lblCatClaveProdServDesc.Text = CatClaveProdServDB.GetList(false).GetByClave(productoConfigCFDI.CatClaveProdServ).Descripcion;
                else
                    lblCatClaveProdServDesc.Text = "";

                chbAplicarInventario.Checked = producto.AplicarInventario;
                txbMinimo.Text = producto.Minimo.ToString();
                txbMaximo.Text = producto.Maximo.ToString();
                txbMinimo.Enabled = producto.AplicarInventario;
                txbMaximo.Enabled = producto.AplicarInventario;

                divActivo.Visible = true;
                divAgregarUnidadesMedida.Visible = true;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to read object");
                Show();
            }
        }

        private void SaveObject()
        {
            Producto producto;
            ProductoConfigCFDI productoConfigCFDI;

            try
            {
                if (ProductoID == -1)
                    producto = new Producto() { EmpresaID = EmpresaID };
                else
                    producto = new Producto(ProductoID);
                producto.Activo = chbActivo.Checked;
                producto.Codigo = txbCodigo.Text;
                producto.Nombre = txbNombre.Text;
                producto.UnidadMedidaEntradaID = Convert.ToInt32(ddlUnidadMedidaSalida.SelectedValue);
                producto.UnidadMedidaSalidaID = Convert.ToInt32(ddlUnidadMedidaSalida.SelectedValue);
                producto.PrecioUnitario = string.IsNullOrEmpty(txbPrecioUnitario.Text) ? 0 : Convert.ToDouble(txbPrecioUnitario.Text);
                if (ddlMonedaPrecio.Items.Count > 0)
                    producto.MonedaPrecioID = Convert.ToInt32(ddlMonedaPrecio.SelectedValue);
                producto.CostoUnitario = string.IsNullOrEmpty(txbCostoUnitario.Text) ? 0 : Convert.ToDouble(txbCostoUnitario.Text);
                if (ddlMonedaCosto.Items.Count > 0)
                    producto.MonedaCostoID = Convert.ToInt32(ddlMonedaCosto.SelectedValue);

                producto.AplicarInventario = chbAplicarInventario.Checked;
                producto.Minimo = string.IsNullOrWhiteSpace(txbMinimo.Text) ? 0 : Convert.ToDouble(txbMinimo.Text);
                producto.Maximo = string.IsNullOrWhiteSpace(txbMaximo.Text) ? 0 : Convert.ToDouble(txbMaximo.Text);

                producto.Save();

                productoConfigCFDI = producto.ConfigCFDI();
                productoConfigCFDI.CatClaveProdServ = txbCatClaveProdServ.Text;
                productoConfigCFDI.Save();

                ProductoID = producto.ID;

                Saved?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);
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
        }

        private void DeleteObject()
        {
            Producto producto;

            try
            {
                producto = new Producto(ProductoID);
                producto.Delete();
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

        private bool GetHistorialCostos(bool refresh = true)
        {
            try
            {   
                ASPageControlHistorialCostos.SetDataSource(Views.InventarioVistas.GetProductoHistorialEntradas(ProductoID, false), refresh);
                dlstHistorialCostos.DataSource = ASPageControlHistorialCostos.DataSource;
                dlstHistorialCostos.DataBind();

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer el historial de costos");
            }

            return false;
        }
        #endregion

        #region Public Methods

        public void Close()
        {
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Add(int empresaId)
        {
            SetEmpresa(empresaId);
            ClearFields();
            Open();
            txbCodigo.Focus();
        }

        public void Edit(int id)
        {
            ClearFields();
            ReadObject(id);

            btnSave.Text = "Guardar";
            btnDelete.Visible = true;
            Open();
            txbCodigo.Focus();
        }
        #endregion
    }
}