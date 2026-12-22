using ERPAutoPack.DataObjects.ASEntities;
using System;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class ProcesarInventarioControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler ProcesarInventario;
        public event EventHandler Cancelado;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        #endregion

        #region Public Properties
        public int AlmacenID
        {
            get => Convert.ToInt32(ViewState["AlmacenID"] ?? -1);
            set => ViewState.Add("AlmacenID", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            HidePanels();
        }

        protected void btnProcesar_Click(object sender, EventArgs e)
        {
            AlmacenID = Convert.ToInt32(ddlAlmacen.SelectedValue);
            ProcesarInventario?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancelado?.Invoke(this, EventArgs.Empty);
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
            AlmacenID = -1;

            ddlAlmacen.DataSource = Almacen.GetList(EmpresaID, addEmpty: true);
            ddlAlmacen.DataBind();
            if (ddlAlmacen.Items.FindByValue(Helper.AlmacenesIDs.Principal.ToString()) == null)
                ddlAlmacen.SelectedIndex = 0;
            else
                ddlAlmacen.SelectedValue = Helper.AlmacenesIDs.Principal.ToString();
            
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