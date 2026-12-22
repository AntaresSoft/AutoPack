using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.reportes
{
    public partial class rep_ordenes_compra : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private string DataListSort
        {
            get => ViewState["DataListSort"] as string;
            set => ViewState.Add("DataListSort", value);
        }

        protected string OrderByFecha => DataListSort == "Fecha" ? "order-asc" : DataListSort == "FechaD" ? "order-desc" : "";
        protected string OrderByFactura => DataListSort == "Factura" ? "order-asc" : DataListSort == "FacturaD" ? "order-desc" : "";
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
                GetReporte();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            GetReporte();
        }

        protected void btnReporte_Click(object sender, EventArgs e)
        {
            GeneradorReportesControl.Abrir("PurchaseOrdersReport", "Purchase Orders Report");
        }

        protected void lbtnAplicarFiltros_Click(object sender, EventArgs e)
        {
            GetReporte();
        }

        protected void lbtnCancelarFiltros_Click(object sender, EventArgs e)
        {
            ddlFiltroClientes.SelectedIndex = 0;
            GetReporte();
        }

        protected void ASPageControl_PageChanged(object sender, EventArgs e)
        {
            GetReporte(false);
        }

        protected void dlstReporte_ItemCommand(object source, DataListCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "Sort":
                    string sort = (string)e.CommandArgument;

                    if (DataListSort == sort) DataListSort = sort + "D";
                    else if (DataListSort == sort + "D") DataListSort = "";
                    else DataListSort = sort;
                    GetReporte();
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
                ddlFiltroClientes.DataSource = Cliente.GetList(EmpresaID, addEmpty: true).OrderBy(cte => cte.Nombre);
                ddlFiltroClientes.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private List<Views.ReportesVistas.OrdenesCompraVista> GetReporte(bool refresh = true)
        {
            List<Views.ReportesVistas.OrdenesCompraVista> reporte;

            reporte = null;
            try
            {
                reporte = Views.ReportesVistas.GetReporteOrdenesCompra(EmpresaID);

                if (ddlFiltroClientes.SelectedValue != "-1")
                    reporte = reporte.Where(rep => rep.OrdenCompraClienteID == Convert.ToInt32(ddlFiltroClientes.SelectedValue)).ToList();

                ASPageControl.SetDataSource(reporte, refresh);
                dlstReporte.DataSource = ASPageControl.DataSource;
                dlstReporte.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el reporte"));
            }

            return reporte;
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                generateReport.Reporte = Reports.GetReporteOrdenesCompra(GetReporte());
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }
        #endregion
    }
}