using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.cuentas_pagar
{
    public partial class _default : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private bool MostrarCanceladas
        {
            get => (bool)(ViewState["MostrarCanceladas"] ?? false);
            set => ViewState.Add("MostrarCanceladas", value);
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
            Response.Redirect(FrameworkUtilities.GetReturnUrl("/operaciones/default.aspx"));
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            CuentaPagarControl.Add(EmpresaID);
        }

        protected void btnCanceladas_Click(object sender, EventArgs e)
        {
            MostrarCanceladas = !MostrarCanceladas;
            btnCanceladas.Text = MostrarCanceladas ? "Ocultar canceladas" : "Mostrar canceladas";
            ReadList();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ReadList();
        }

        protected void btnReporte_Click(object sender, EventArgs e)
        {
            GeneradorReportesControl.Abrir("CuentasPorPagar", "Cuentas por Pagar");
        }

        protected void ASPanelAbrirBuscar_Buscar(object sender, EventArgs e)
        {
            // Preparar busqueda de la lista
            ReadList();
        }

        protected void ASPanelAbrirBuscar_Todos(object sender, EventArgs e)
        {
            // Limpiar parámetros de búsqueda
            ReadList();
        }

        protected void lbtnAplicarFiltros_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txbFiltroFechaI.Text) && !string.IsNullOrEmpty(txbFiltroFechaI.Text))
            {
                DateTime filtroFechaI, filtroFechaF;
                if (!DateTime.TryParse(txbFiltroFechaI.Text, out filtroFechaI))
                    DateTime.TryParse(txbFiltroFechaF.Text, out filtroFechaI);
                if (!DateTime.TryParse(txbFiltroFechaF.Text, out filtroFechaF))
                    DateTime.TryParse(txbFiltroFechaI.Text, out filtroFechaF);
                if (filtroFechaI > filtroFechaF)
                {
                    DateTime fechaTmp = filtroFechaI;
                    filtroFechaI = filtroFechaF;
                    filtroFechaF = fechaTmp;
                }
                txbFiltroFechaI.Text = filtroFechaI.ToString(AppConstants.StringFormats.GenericDateFormat);
                txbFiltroFechaF.Text = filtroFechaF.ToString(AppConstants.StringFormats.GenericDateFormat);
            }

            ReadList();
        }

        protected void lbtnCancelarFiltros_Click(object sender, EventArgs e)
        {
            ddlProveedores.SelectedIndex = 0;
            rbtnlFiltroEstatus.SelectedValue = "0";
            txbFiltroFechaI.Text = "";
            txbFiltroFechaF.Text = "";
            ReadList();
        }

        protected void ASPageControl_PageChanged(object sender, EventArgs e)
        {
            ReadList(false);
        }

        protected void btnActualizarTipoCambio_Click(object sender, EventArgs e)
        {
            ActualizarTipoCambio();
        }

        protected void dlstCuentasPorPagar_ItemCommand(object source, DataListCommandEventArgs e)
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

        protected void GeneradorReportesControl_GenerarReporte(object sender, GenerateReportEventArgs e)
        {
            Reporte(e);
        }

        protected void CuentaPagarControl_Updated(object sender, EventArgs e)
        {
            ReadList();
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
                ddlProveedores.DataSource = Proveedor.GetList(EmpresaID, addEmpty: true).OrderBy(prv => prv.Nombre);
                ddlProveedores.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private List<CuentaPorPagar> ReadList(bool refresh = true)
        {
            double total;
            List<CuentaPorPagar> cuentasPagar;
            List<Views.CuentasPorPagarVistas.CuentaPorPagarVista> cuentasPagarVista;

            cuentasPagar = new List<CuentaPorPagar>();
            try
            {
                txbTipoCambio.Text = TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00##");

                cuentasPagar = CuentaPorPagar.GetList(EmpresaID, MostrarCanceladas);

                // Aplicar filtros
                if (rbtnlFiltroEstatus.SelectedIndex == 0)
                    cuentasPagar = cuentasPagar.Where(cpp => !cpp.Pagado).ToList();
                else if (rbtnlFiltroEstatus.SelectedIndex == 1)
                    cuentasPagar = cuentasPagar.Where(cpp => cpp.Pagado).ToList();
                if (!string.IsNullOrEmpty(txbFiltroFechaI.Text) && !string.IsNullOrEmpty(txbFiltroFechaI.Text))
                    cuentasPagar = cuentasPagar.Where(cpp => cpp.FechaEmision >= Convert.ToDateTime(txbFiltroFechaI.Text) && cpp.FechaEmision < Convert.ToDateTime(txbFiltroFechaF.Text).AddDays(1)).ToList();

                if (ddlProveedores.SelectedValue != "-1")
                    cuentasPagar = cuentasPagar.Where(cpp => cpp.ProveedorID == Convert.ToInt32(ddlProveedores.SelectedValue)).ToList();

                cuentasPagarVista = Views.CuentasPorPagarVistas.GetCuentasPorPagarVista(EmpresaID, cuentasPagar, TipoCambio.GetTipoCambio().Tipocambio, ASPanelAbrirBuscar.TextoBuscar)
                    .OrderBy(cpp => cpp.FechaSort).ToList();

                // Totales
                total = cuentasPagarVista.Where(cpp => !cpp.Cancelado).Sum(cpp => cpp.SaldoMXN);
                lblTotal.Text = total.ToString("#,##0.00");

                ASPageControl.SetDataSource(cuentasPagarVista, refresh);
                dlstCuentasPorPagar.DataSource = ASPageControl.DataSource;
                dlstCuentasPorPagar.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el listado"));
            }

            return cuentasPagar;
        }

        private void OpenObject(int id)
        {
            CuentaPagarControl.Edit(id);
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                generateReport.Reporte = Reports.GetReporteCuentasPorPagar(ReadList(false), ASPanelAbrirBuscar.TextoBuscar);
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }

        private void ActualizarTipoCambio()
        {
            if (txbTipoCambio.Text == "")
                txbTipoCambio.Text = TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00##");
            else
            {
                TipoCambio.SetTipoCambio(Convert.ToDouble(txbTipoCambio.Text));
                ReadList();
            }
        }
        #endregion
    }
}