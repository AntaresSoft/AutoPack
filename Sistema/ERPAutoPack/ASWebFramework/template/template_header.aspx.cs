using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.template
{
    public partial class template_header : System.Web.UI.Page
    {
        #region Private Properties
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            Security.GetPermission();

            ClearMessages();
            HidePanels();
            if (!IsPostBack)
            {
                ASFiltroFechas.SetFechaDia(DateTime.Now);
                ReadDataSources();
                ReadList();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            int id;

            if (AddObject(out id))
                OpenObject(id);
        }

        protected void ASFiltroFechas_FechaSeleccionada(object sender, EventArgs e)
        {
            ReadList();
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
            //List<Object> objs;

            try
            {
                //objs = Object.GetList().OrderByDescending(e => e.Numero).ToList();

                // Filtrar por fechas
                //objs = objs.Where(p => p.Fecha >= ASFiltroFechas.FechaInicial && p.Fecha < ASFiltroFechas.FechaFinal).ToList();

                //ASPageControl.SetDataSource(objs, refresh);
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
            //Object obj;

            id = -1;
            try
            {
                //obj = new Entrada();
                // ...
                //obj.Save();
                //id = obj.ID;

                return true;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar crear nuevo objeto"));
            }

            return false;
        }

        private void OpenObject(int id)
        {
            Response.Redirect(string.Format("template_detail.aspx?id={0}", id));
        }
        #endregion
    }
}