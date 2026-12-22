using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.configuration
{
    public partial class terminos_condiciones : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int TerminoCondicionID
        {
            get => (int)(ViewState["TerminoCondicionID"] ?? -1);
            set => ViewState.Add("TerminoCondicionID", value);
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
                EmpresaID = EmpresaInfo.GetEmpresaSeleccionadaID(true);
                ReadDataSources();
                GetDetail();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void ddlAreas_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetDetail();
            ClearFields();
        }

        protected void btnSaveDetail_Click(object sender, EventArgs e)
        {
            if (SaveDetail())
            {
                GetDetail();
                ClearFields();
                txbTerminoCondicionDescripcion.Focus();
            }
        }

        protected void btnCancelDetail_Click(object sender, EventArgs e)
        {
            ClearFields();
            txbTerminoCondicionDescripcion.Focus();
        }

        protected void dlstTerminosCondiciones_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;
            TerminoCondicion detalle;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    OpenDetail(id);
                    txbTerminoCondicionDescripcion.Focus();
                    break;
                case "Delete":
                    MessageBox.Value = id.ToString();
                    MessageBox.ShowDialog("DeleteDetail", "¿Deseas borrar esta descripción?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
                    break;
                case "Subir":
                    detalle = new TerminoCondicion(id);
                    detalle.SubirOrden();
                    GetDetail();
                    break;
                case "Bajar":
                    detalle = new TerminoCondicion(id);
                    detalle.BajarOrden();
                    GetDetail();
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
                    case "DeleteDetail":
                        if (DeleteDetail(Convert.ToInt32(MessageBox.Value)))
                            GetDetail();
                        break;
                }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageDetail.Text = "";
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
            try
            {
                ddlAreas.DataSource = LocalConstants.TerminosCondiciones.Areas;
                ddlAreas.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void ClearFields()
        {
            TerminoCondicionID = -1;
            lblArea.Text = ddlAreas.SelectedItem.Text;
            txbTerminoCondicionDescripcion.Text = "";

            btnSaveDetail.Text = "Agregar";
        }

        private void GetDetail(bool refresh = true)
        {
            try
            {
                dlstTerminosCondiciones.DataSource = TerminoCondicion.GetList(EmpresaID).Where(tc => tc.Area == ddlAreas.SelectedValue).OrderBy(tc => tc.Sort);
                dlstTerminosCondiciones.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el listado"));
            }
        }

        private void OpenDetail(int id)
        {
            TerminoCondicion terminoCondicion;

            try
            {
                terminoCondicion = new TerminoCondicion(id);
                if (terminoCondicion == null || terminoCondicion.NotSet)
                    return;

                TerminoCondicionID = terminoCondicion.ID;
                txbTerminoCondicionDescripcion.Text = terminoCondicion.Descripcion;

                btnSaveDetail.Text = "Guardar";
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos del concepto");
            }
        }

        private bool SaveDetail()
        {
            TerminoCondicion terminoCondicion;

            try
            {
                if (TerminoCondicionID == -1)
                    terminoCondicion = new TerminoCondicion { EmpresaID = EmpresaID, Area = ddlAreas.SelectedValue };
                else
                    terminoCondicion = new TerminoCondicion(TerminoCondicionID);
                terminoCondicion.Descripcion = txbTerminoCondicionDescripcion.Text;
                terminoCondicion.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos del concepto");
            }

            return false;
        }

        private bool DeleteDetail(int id)
        {
            try
            {
                if (id == -1)
                    return false;
                new TerminoCondicion(id).Delete();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageDetail.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el concepto");
            }

            return false;
        }
        #endregion
    }
}