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
    public partial class clientes : System.Web.UI.Page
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
                ReadClientes();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            ClienteControl.Add(EmpresaID);
        }

        protected void btnReporte_Click(object sender, EventArgs e)
        {
            GeneradorReportesControl.Abrir("Cliente", "Reporte de Clientes");
        }

        protected void ClienteControl_Updated(object sender, EventArgs e)
        {
            ReadClientes();
        }

        protected void ASPanelAbrirBuscar_Abrir(object sender, EventArgs e)
        {
            OpenCliente(ASPanelAbrirBuscar.TextoAbrir);
        }

        protected void ASPanelAbrirBuscar_Buscar(object sender, EventArgs e)
        {
            ReadClientes();
        }

        protected void ASPageControl_PageChanged(object sender, EventArgs e)
        {
            ReadClientes(false);
        }

        protected void dlstClientes_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    ClienteControl.Edit(id);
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

        private List<Cliente> ReadClientes(bool refresh = true)
        {
            List<Cliente> clientes;

            clientes = new List<Cliente>();
            try
            {
                clientes = Cliente.GetList(EmpresaID, false).OrderBy(c => c.Nombre).ToList();

                // Busqueda
                clientes = Cliente.Buscar(clientes, ASPanelAbrirBuscar.TextoBuscar);

                ASPageControl.SetDataSource(clientes, refresh);
                dlstClientes.DataSource = ASPageControl.DataSource;
                dlstClientes.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer listado de clientes"));
            }

            return clientes;
        }

        private void OpenCliente(string numero)
        {
            int iNumero;
            Cliente cliente;

            try
            {
                if (!Int32.TryParse(numero, out iNumero))
                    iNumero = 0;
                cliente = Cliente.GetByNumero(EmpresaID, iNumero);
                if (cliente == null || cliente.NotSet)
                    throw new ASSafeMessageException("Número de cliente no encontrado");
                else
                    ClienteControl.Edit(cliente.ID);
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar abrir cliente por número"));
            }
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                generateReport.Reporte = Reports.GetReporteClientes(ReadClientes(false));
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }
        #endregion
    }
}