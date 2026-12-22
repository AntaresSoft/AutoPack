using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.catalogos
{
    public partial class proveedores : System.Web.UI.Page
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
                ReadProveedores();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            ProveedorControl.Add(EmpresaID);
        }

        protected void btnReporte_Click(object sender, EventArgs e)
        {
            GeneradorReportesControl.Abrir("Proveedor", "Reporte de Proveedores");
        }

        protected void ProveedorControl_Updated(object sender, EventArgs e)
        {
            ReadProveedores();
        }

        protected void ASPanelAbrirBuscar_Abrir(object sender, EventArgs e)
        {
            OpenProveedor(ASPanelAbrirBuscar.TextoAbrir);
        }

        protected void ASPanelAbrirBuscar_Buscar(object sender, EventArgs e)
        {
            ReadProveedores();
        }

        protected void ASPageControl_PageChanged(object sender, EventArgs e)
        {
            ReadProveedores(false);
        }

        protected void dlstProveedores_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    ProveedorControl.Edit(id);
                    break;
            }
        }

        protected void GeneradorReportesControl_GenerarReporte(object sender, GenerateReportEventArgs e)
        {
            Reporte(e);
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

        private List<Proveedor> ReadProveedores(bool refresh = true)
        {
            List<Proveedor> proveedores;

            proveedores = new List<Proveedor>();
            try
            {
                proveedores = Proveedor.GetList(EmpresaID, false).OrderBy(c => c.Nombre).ToList();

                // Busqueda
                proveedores = Proveedor.Buscar(proveedores, ASPanelAbrirBuscar.TextoBuscar);

                ASPageControl.SetDataSource(proveedores, refresh);
                dlstProveedores.DataSource = ASPageControl.DataSource;
                dlstProveedores.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer listado de proveedores"));
            }

            return proveedores;
        }

        private void OpenProveedor(string numero)
        {
            int iNumero;
            Proveedor proveedor;

            try
            {
                if (!Int32.TryParse(numero, out iNumero))
                    iNumero = 0;
                proveedor = Proveedor.GetByNumero(EmpresaID, iNumero);
                if (proveedor == null || proveedor.NotSet)
                    throw new ASSafeMessageException("Número de proveedor no encontrado");
                else
                    ProveedorControl.Edit(proveedor.ID);
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar abrir proveedor por número"));
            }
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                generateReport.Reporte = Reports.GetReporteProveedores(ReadProveedores(false));
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }
        #endregion
    }
}