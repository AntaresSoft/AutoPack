using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.catalogos
{
    public partial class unidades_medida : System.Web.UI.Page
    {
        #region Private Properties
        private int UnidadMedidaID
        {
            get => (int)(ViewState["UnidadMedidaID"] ?? -1);
            set => ViewState.Add("UnidadMedidaID", value);
        }
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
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
                EmpresaID = EmpresaInfo.GetEmpresaSeleccionadaID();
                ReadDataSources();
                ReadUnidadesMedida();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            UnidadMedidaControl.Add(EmpresaID);
        }

        protected void UnidadMedidaControl_Updated(object sender, EventArgs e)
        {
            ReadUnidadesMedida();
        }

        protected void dlstUnidadesMedida_ItemCommand(object source, System.Web.UI.WebControls.DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    UnidadMedidaControl.Edit(id);
                    break;
            }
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

        private void ReadDataSources()
        {
            try
            {
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void ReadUnidadesMedida(bool refresh = true)
        {
            try
            {
                dlstUnidadesMedida.DataSource = UnidadMedida.GetList(EmpresaID).OrderBy(um => um.Nombre);
                dlstUnidadesMedida.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer listado de unidades de medida"));
            }
        }
        #endregion
    }
}