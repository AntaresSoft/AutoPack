using AntaresSoft;
using AntaresSoft.Modulos;
using ERPAutoPack.DataObjects.ASEntities;
using System;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class AgregarComprobanteCfdiRelacionado : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Agregado;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int ComprobanteCFDIID
        {
            get => (int)(ViewState["ComprobanteCFDIID"] ?? -1);
            set => ViewState.Add("ComprobanteCFDIID", value);
        }
        #endregion

        #region Public Properties
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            HidePanels();
        }

        protected void btnGuardarCompRel_Click(object sender, EventArgs e)
        {
            AgregarCompRel();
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

        private void ReadDataSources(ComprobanteCFDI comprobante)
        {
            try
            {
                ddlTipoRelacion.DataSource = ASFacturas.GetListaTipoRelacionByTipoComprobante(comprobante, true);
                ddlTipoRelacion.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los catálogos");
            }
        }

        private void Inicializar(ComprobanteCFDI comprobante)
        {
            ReadDataSources(comprobante);

            EmpresaID = comprobante.EmpresaID;
            ComprobanteCFDIID = comprobante.ID;
            if (!String.IsNullOrEmpty(comprobante.TipoRelacion))
                ddlTipoRelacion.SelectedValue = comprobante.TipoRelacion;
            else
                ddlTipoRelacion.SelectedIndex = 0;
            txbUUIDCompRel.Text = "";
        }

        private void AgregarCompRel()
        {
            ComprobanteCFDI comprobante;

            try
            {
                comprobante = ComprobanteCFDI.GetComprobanteByID(ComprobanteCFDIID);
                comprobante.AgregarComprobanteRelacionado(ddlTipoRelacion.SelectedValue, txbUUIDCompRel.Text);

                Agregado?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e);
                pnlData.Visible = true;
            }
        }
        #endregion

        #region Public Methods
        public void Open(ComprobanteCFDI comprobante)
        {
            Inicializar(comprobante);

            pnlData.Visible = true;
            ddlTipoRelacion.Focus();
        }

        public void Close()
        {
            pnlData.Visible = false;
        }
        #endregion
    }
}