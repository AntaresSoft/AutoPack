using System;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class SeleccionarClienteControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler ClienteSeleccionado;
        public event EventHandler NuevoCliente;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        #endregion

        #region Public Properties
        public int ClienteID
        {
            get => Convert.ToInt32(ViewState["ClienteID"] ?? -1);
            set => ViewState.Add("ClienteID", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            HidePanels();
        }

        protected void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            BuscarCliente.Buscar(EmpresaID, txbBuscarCliente.Text);
        }

        protected void BuscarCliente_Seleccionado(object sender, EventArgs e)
        {
            SeleccionarCliente(BuscarCliente.ClienteID);
        }

        protected void BuscarCliente_NuevoCliente(object sender, EventArgs e)
        {
            NuevoCliente?.Invoke(this, EventArgs.Empty);
            Hide();
        }

        protected void btnNuevoCliente_Click(object sender, EventArgs e)
        {
            NuevoCliente?.Invoke(this, EventArgs.Empty);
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
            ClienteID = -1;
            txbBuscarCliente.Text = "";
        }

        private void SeleccionarCliente(int id)
        {
            ClienteID = id;

            ClienteSeleccionado?.Invoke(this, EventArgs.Empty);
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