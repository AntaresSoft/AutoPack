using System;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class SeleccionarProveedorControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler ProveedorSeleccionado;
        public event EventHandler NuevoProveedor;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        #endregion

        #region Public Properties
        public int ProveedorID
        {
            get => Convert.ToInt32(ViewState["ProveedorID"] ?? -1);
            set => ViewState.Add("ProveedorID", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            HidePanels();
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
            NuevoProveedor?.Invoke(this, EventArgs.Empty);
            Hide();
        }

        protected void btnNuevoProveedor_Click(object sender, EventArgs e)
        {
            NuevoProveedor?.Invoke(this, EventArgs.Empty);
            Hide();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Hide();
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
            ProveedorID = -1;
            txbBuscarProveedor.Text = "";
        }

        private void SeleccionarProveedor(int id)
        {
            ProveedorID = id;

            ProveedorSeleccionado?.Invoke(this, EventArgs.Empty);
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
        }
        #endregion
    }
}