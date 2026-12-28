using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class OrdenCompraControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Opened;
        public event EventHandler Created;
        public event EventHandler Canceled;
        public event EventHandler Closed;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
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
        private bool Copiar
        {
            get => (bool)(ViewState["Copiar"] ?? false);
            set => ViewState.Add("Copiar", value);
        }
        public int CopiarDeOrdenCompraID
        {
            get => Convert.ToInt32(ViewState["CopiarDeOrdenCompraID"] ?? -1);
            set => ViewState.Add("CopiarDeOrdenCompraID", value);
        }
        #endregion

        #region Public Properties
        public int OrdenCompraID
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

        protected void btnBuscarProveedor_Click(object sender, EventArgs e)
        {
            BuscarProveedor.Buscar(EmpresaID, txbBuscarProveedor.Text);
        }

        protected void BuscarProveedor_Seleccionado(object sender, EventArgs e)
        {
            SeleccionarProveedor(BuscarProveedor.ProveedorID);
        }

        protected void BuscarProveedor_NuevoProveedor(object sender, EventArgs e)
        {
            NuevoProveedor();
        }

        protected void BuscarProveedor_NoEncontrado(object sender, EventArgs e)
        {
            BuscarProveedor.MostrarNoEncontrado = false;
            MessageBox.ShowDialog("ProveedorNoEncontrado", "Proveedor no encontrado.<br /><br />Ingresa sus datos para darlo de alta.");
        }

        protected void ProveedorControl_Canceled(object sender, EventArgs e)
        {
            Show();
            txbBuscarProveedor.Focus();
        }

        protected void ProveedorControl_Saved(object sender, EventArgs e)
        {
            Show();
            SeleccionarProveedor(ProveedorControl.ProveedorID);
        }

        protected void BuscarProveedorContacto_AgregarNuevo(object sender, EventArgs e)
        {
            ContactoControl.Add();
            ContactoControl.SetProveedor(ProveedorID);
        }

        protected void ContactoControl_Saved(object sender, EventArgs e)
        {
            SeleccionarContacto(ContactoControl.ProveedorContactoID);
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
                    txbTipoCambio.Text = TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00####");
                txbTipoCambio.Enabled = true;
                txbTipoCambio.Focus();
            }
        }

        protected void btnCrearOrdenCompra_Click(object sender, EventArgs e)
        {
            if (CrearOrdenCompra())
                Close();
        }

        protected void btnCambiarProveedor_Click(object sender, EventArgs e)
        {
            ClearFields();
            pnlBuscarProveedor.Visible = true;
            pnlCrear.Visible = false;
            txbBuscarProveedor.Focus();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "ProveedorNoEncontrado":
                        NuevoProveedor();
                        break;
                }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageBuscar.Text = "";
            lblErrorMessageCrear.Text = "";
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

        private void ReadDataSources()
        {
            string msg;

            try
            {
                ddlMoneda.DataSource = Moneda.GetList(true).OrderBy(m => m.Clave);
                ddlMoneda.DataBind();
            }
            catch (Exception e)
            {
                msg = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
                lblErrorMessageBuscar.Text = msg;
                lblErrorMessageCrear.Text = msg;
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
            pnlBuscarProveedor.Visible = true;
            pnlCrear.Visible = false;
        }

        private void Hide()
        {
            pnlData.Visible = false;
        }

        private void Cancel()
        {
            Canceled?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void ClearFields()
        {
            OrdenCompraID = -1;
            ProveedorID = -1;
            lblNombre.Text = "";
            lblTelefono.Text = "";
            lblCorreo.Text = "";

            lblCreadoPor.Text = new AppUser(UserInfo.UserID).Name;
            if (ddlMoneda.Items.FindByText(MonedaLocal) != null)
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(MonedaLocal).Value;
            else
                ddlMoneda.SelectedIndex = 0;
            txbTipoCambio.Text = "1";
            txbTipoCambio.Enabled = false;
            txbImpuesto.Text = "0";
        }

        private void SetEmpresa(int empresaId)
        {
            Empresa empresa;

            if (EmpresaID != empresaId)
            {
                empresa = new Empresa(empresaId);
                EmpresaID = empresa.ID;
                lblImpuestoLabel.Text = empresa.EsEmpresaMexicana() ? "IVA" : "Tax";

                MonedaLocal = !string.IsNullOrEmpty(empresa.MonedaLocal) ? empresa.MonedaLocal : Moneda.MonedaLocalClave;
            }
        }

        private void NuevoProveedor()
        {
            ProveedorControl.Add(EmpresaID);
            ProveedorControl.SetNombre = txbBuscarProveedor.Text;
            Hide();
        }

        private void LeerProveedor()
        {
            Proveedor proveedor;

            try
            {
                proveedor = new Proveedor();
                proveedor.Read(ProveedorID);

                lblNombre.Text = proveedor.Nombre;
                lblTelefono.Text = proveedor.Direccion.Telefono;
                lblCorreo.Text = proveedor.Direccion.Correo;
                txbImpuesto.Text = (proveedor.ImpuestoPorc * 100).ToString("0.##");

                // Contactos
                BuscarProveedorContacto.Inicializar(ProveedorID);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                string msg = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos del proveedor");
                lblErrorMessageBuscar.Text = msg;
                lblErrorMessageCrear.Text = msg;
            }
        }

        private bool CrearOrdenCompra()
        {
            // Guardar datos del objeto
            int moneda_id;
            double tipo_cambio;
            double impuesto;
            OrdenCompra ordenCompra;

            try
            {
                moneda_id = Convert.ToInt32(ddlMoneda.SelectedValue);
                tipo_cambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);
                if (!double.TryParse(txbImpuesto.Text, out impuesto))
                    impuesto = 0;
                else
                    impuesto = impuesto / 100;
                ordenCompra = new OrdenCompra()
                {
                    EmpresaID = EmpresaID,
                    ProveedorID = ProveedorID,
                    ImpuestoPorc = impuesto,
                    MonedaID = moneda_id,
                    TipoCambio = tipo_cambio,
                    ProveedorContactoID = BuscarProveedorContacto.ProveedorContactoID
                };
                ordenCompra.Save();

                OrdenCompraID = ordenCompra.ID;

                // Actualizar tipo de cambio
                if (ddlMoneda.SelectedValue != "-1" && ddlMoneda.SelectedItem.Text != MonedaLocal &&
                    (MonedaLocal == LocalConstants.MonedasClaves.PesosMexicanos || MonedaLocal == LocalConstants.MonedasClaves.DolaresAmericanos) &&
                    tipo_cambio != TipoCambio.GetTipoCambio().Tipocambio)
                    TipoCambio.SetTipoCambio(tipo_cambio);

                // Actualizar porcentaje iva del proveedor
                if (ordenCompra.Proveedor.ImpuestoPorc != impuesto)
                {
                    ordenCompra.Proveedor.ImpuestoPorc = impuesto;
                    ordenCompra.Proveedor.Save();
                }

                if (Copiar)
                {
                    ordenCompra.Copiar(CopiarDeOrdenCompraID);
                    CopiarArchivos(ordenCompra, CopiarDeOrdenCompraID);
                }

                Created?.Invoke(this, EventArgs.Empty);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageCrear.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar crear la nueva orden de compra");
            }

            return false;
        }

        private void SeleccionarContacto(int proveedorContactoId)
        {
            BuscarProveedorContacto.Inicializar(ProveedorID);
            BuscarProveedorContacto.Seleccionar(proveedorContactoId);
        }

        private void CopiarArchivos(OrdenCompra newOrdenCompra, int copiarDeOrdenCompraId)
        {
            string savedPath;
            OrdenCompra fromOrdenCompra;

            try
            {
                fromOrdenCompra = new OrdenCompra(copiarDeOrdenCompraId);
                foreach (Archivo archivo in fromOrdenCompra.Folder.Archivos)
                {
                    FrameworkUtilities.GetSaveFilePath(
                        string.Format("{0}/{1}", LocalConstants.FolderNames.ArchivosOrdenesCompra, newOrdenCompra.ID.ToString()),
                        System.IO.Path.GetFileName(archivo.Path),
                        out savedPath,
                        true);

                    Helper.CopiarArchivo(archivo.Path, savedPath);

                    newOrdenCompra.AdjuntarArchivo(savedPath);
                }
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar copiar los archivos de la orden de compra", e);
            }
        }
        #endregion

        #region Public Methods

        public void Close()
        {
            Hide();
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Add(int empresaId)
        {
            SetEmpresa(empresaId);
            ClearFields();
            Open();
            txbBuscarProveedor.Focus();
        }

        public void SeleccionarProveedor(int id)
        {
            ProveedorID = id;

            txbBuscarProveedor.Text = "";
            pnlBuscarProveedor.Visible = false;
            pnlCrear.Visible = true;

            LeerProveedor();
            BuscarProveedorContacto.Focus();
        }

        public void CopiarOrdenCompra(int empresaId, int copiarDeOrdenCompraId)
        {
            Add(empresaId);

            Copiar = true;
            CopiarDeOrdenCompraID = copiarDeOrdenCompraId;
        }
        #endregion
    }
}