using AntaresSoft;
using AntaresSoft.CatalogosSAT;
using AntaresSoft.Modulos;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class CancelarComprobanteCfdiControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Cancelado;
        #endregion

        #region Private Properties
        #endregion

        #region Public Properties
        public string ClaveMotivoCancelacion { get => ddlClaveMotivoCancelacion.SelectedValue; }
        public string FolioRelacionado
        {
            get => ViewState["FolioRelacionado"] as string;
            set => ViewState.Add("FolioRelacionado", value);
        }
        public string MotivoCancelacion { get => txbMotivoCancelacion.Text; }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            if (!IsPostBack)
                ReadDataSources();
        }

        protected void ddlClaveMotivoCancelacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            divFolioRelacionado.Visible = ddlClaveMotivoCancelacion.SelectedValue == "01";
            cvUUID.Enabled = ddlClaveMotivoCancelacion.SelectedValue == "01";
            txbUUID.Text = "";
        }

        protected void cvUUID_ServerValidate(object source, ServerValidateEventArgs args)
        {
            string validUuid;

            FolioRelacionado = "";
            if (!ASFacturas.ValidarUUID(txbUUID.Text, out validUuid))
                args.IsValid = false;
            else
                FolioRelacionado = validUuid;
        }

        protected void btnCancelarComprobante_Click(object sender, EventArgs e)
        {
            CancelarComprobante();
        }

        protected void btnCancelarComprobanteCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessage.Text = "";
        }

        private void ReadDataSources()
        {
            try
            {
                ddlClaveMotivoCancelacion.DataSource = CatMotivoCancelacion.GetCatalogo(true);
                ddlClaveMotivoCancelacion.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los catálogos");
            }
        }

        private void Inicializar()
        {
            ddlClaveMotivoCancelacion.SelectedIndex = 0;
            txbUUID.Text = "";
            FolioRelacionado = "";
            cvUUID.Enabled = false;
            divFolioRelacionado.Visible = false;
        }

        private void CancelarComprobante()
        {
            try
            {
                if (Page.IsValid)
                {
                    Cancelado.Invoke(this, EventArgs.Empty);
                    Close();
                }
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e);
            }
        }
        #endregion

        #region Public Methods
        public void Open()
        {
            Inicializar();
            pnlData.Visible = true;
            ddlClaveMotivoCancelacion.Focus();
        }

        public void Close()
        {
            pnlData.Visible = false;
        }
        #endregion
    }
}