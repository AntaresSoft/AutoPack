using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.inventario
{
    public partial class entradas : System.Web.UI.Page
    {
        #region Private Properties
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
                ReadList();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ReadList();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            int id;

            if (AddObject(out id))
                OpenObject(id);
        }

        protected void ASPageControl_PageChanged(object sender, EventArgs e)
        {
            ReadList(false);
        }

        protected void dlstDataList_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    OpenObject(id);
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

        private void ReadList(bool refresh = true)
        {
            List<Entrada> entradas;

            try
            {
                entradas = Entrada.GetList(EmpresaID).OrderByDescending(e => e.Numero).ToList();

                ASPageControl.SetDataSource(entradas, refresh);
                dlstDataList.DataSource = ASPageControl.DataSource;
                dlstDataList.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el listado"));
            }
        }

        private bool AddObject(out int id)
        {
            Entrada entrada;

            id = -1;
            try
            {
                entrada = new Entrada();
                entrada.EmpresaID = EmpresaID;
                entrada.Save();
                id = entrada.ID;

                return true;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar crear nueva entrada"));
            }

            return false;
        }

        private void OpenObject(int id)
        {
            Response.Redirect(string.Format("entrada_detalle.aspx?id={0}", id));
        }
        #endregion
    }
}