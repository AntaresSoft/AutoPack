using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.configuration
{
    public partial class monedas : System.Web.UI.Page
    {
        #region Private Properties
        private int MonedaID
        {
            get => (int)(ViewState["MonedaID"] ?? -1);
            set => ViewState.Add("MonedaID", value);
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
                ReadDataSources();
                ReadMonedas();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            ClearFieldMoneda();
            pnlMoneda.Visible = true;
            ddlMoneda.Focus();
        }

        #region Window Moneda
        protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblClave.Text = ddlMoneda.SelectedValue;
            txbDescripcion.Text = ddlMoneda.SelectedItem.Text;
            pnlMoneda.Visible = true;
        }

        protected void btnSaveMoneda_Click(object sender, EventArgs e)
        {
            if (SaveMoneda())
                ReadMonedas();
            else
                pnlMoneda.Visible = true;
        }

        protected void btnDeleteMoneda_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("DeleteMoneda", "¿Deseas borrar esta moneda?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            pnlMoneda.Visible = true;
        }
        #endregion

        protected void dlstMonedas_ItemCommand(object source, System.Web.UI.WebControls.DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    ReadMoneda(id);
                    ddlMoneda.Focus();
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
                    case "Moneda":
                        pnlMoneda.Visible = true;
                        break;
                    case "DeleteMoneda":
                        if (DeleteMoneda())
                            ReadMonedas();
                        else
                            pnlMoneda.Visible = true;
                        break;
                }
            else if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Cancel)
                switch (MessageBox.Type)
                {
                    case "DeleteMoneda":
                        pnlMoneda.Visible = true;
                        break;
                }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageMoneda.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlMoneda.Visible = false;
            }
        }

        private void ShowErrorMessageBox(string message, string messageType = null)
        {
            MessageBox.ShowDialog(messageType, message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
        }

        private void ReadDataSources()
        {
            try
            {
                ddlMoneda.DataSource = AntaresSoft.CatalogosSAT.CatMoneda.GetCatalogo(true).OrderBy(m => m.Descripcion);
                ddlMoneda.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void ReadMonedas(bool refresh = true)
        {
            try
            {
                dlstMonedas.DataSource = Moneda.GetList().OrderBy(um => um.Clave);
                dlstMonedas.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer listado de monedas"));
            }
        }

        private void ClearFieldMoneda()
        {
            MonedaID = -1;
            ddlMoneda.SelectedIndex = 0;
            lblClave.Text = "";
            txbDescripcion.Text = "";
            ddlMoneda.Enabled = true;

            btnSaveMoneda.Text = "Agregar";
            btnDeleteMoneda.Visible = false;
            btnDeleteMoneda.Enabled = true;
        }

        private void ReadMoneda(int monedaId)
        {
            Moneda moneda;

            try
            {
                ClearFieldMoneda();

                moneda = new Moneda(monedaId);
                if (moneda == null || moneda.NotSet)
                    return;

                MonedaID = moneda.ID;
                ddlMoneda.SelectedValue = moneda.Clave;
                lblClave.Text = moneda.Clave;
                txbDescripcion.Text = moneda.Descripcion;

                if (moneda.Clave == Moneda.MonedaLocalClave || moneda.Clave == "MXN" || moneda.Clave == "USD")
                {
                    ddlMoneda.Enabled = false;
                    btnDeleteMoneda.Enabled = false;
                }

                btnSaveMoneda.Text = "Guardar";
                btnDeleteMoneda.Visible = true;

                pnlMoneda.Visible = true;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar abrir moneda"));
            }
        }

        private bool SaveMoneda()
        {
            Moneda moneda;

            try
            {
                if (MonedaID == -1)
                    moneda = new Moneda();
                else
                    moneda = new Moneda(MonedaID);
                moneda.Clave = ddlMoneda.SelectedValue;
                moneda.Descripcion = txbDescripcion.Text;
                moneda.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message, "Moneda");
            }
            catch (Exception e)
            {
                lblErrorMessageMoneda.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar moneda");
            }
            return false;
        }

        private bool DeleteMoneda()
        {
            try
            {
                Moneda.Delete(MonedaID);
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message, "Moneda");
            }
            catch (Exception e)
            {
                lblErrorMessageMoneda.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar moneda");
            }
            return false;
        }
        #endregion
    }
}