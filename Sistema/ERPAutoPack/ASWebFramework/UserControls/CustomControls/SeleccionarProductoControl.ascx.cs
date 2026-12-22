using System;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class SeleccionarProductoControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler ProductoSeleccionado;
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
        public int ProductoID
        {
            get => Convert.ToInt32(ViewState["ProductoID"] ?? -1);
            set => ViewState.Add("ProductoID", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            HidePanels();
        }

        protected void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            BuscarProducto.Buscar(EmpresaID, txbBuscarProducto.Text);
            txbBuscarProducto.Text = "";

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void BuscarProducto_Click(object sender, EventArgs e)
        {
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void BuscarProducto_Seleccionado(object sender, EventArgs e)
        {
            SeleccionarProducto(BuscarProducto.ProductoID);

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Hide();

            Click?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
            }
        }

        private void Show()
        {
            pnlData.Visible = true;
        }

        private void Hide()
        {
            pnlData.Visible = false;
        }

        private void ClearFields()
        {
            ProductoID = -1;
            txbBuscarProducto.Text = "";
        }

        private void SeleccionarProducto(int id)
        {
            ProductoID = id;

            ProductoSeleccionado?.Invoke(this, EventArgs.Empty);
            Hide();
        }
        #endregion

        #region Public Methods
        public void Close()
        {
            Hide();
        }

        public void Abrir(int empresaId)
        {
            EmpresaID = empresaId;
            ClearFields();

            Show();
            txbBuscarProducto.Focus();
        }
        #endregion
    }
}