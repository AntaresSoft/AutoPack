using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.gastos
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
                ASFiltroFechas.SetFechaDia(DateTime.Now);
                ReadDataSources();
                ReadList();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("/operaciones/default.aspx");
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            GastoControl.Add();
        }

        protected void btnCanceladas_Click(object sender, EventArgs e)
        {
            MostrarCanceladas = !MostrarCanceladas;
            btnCanceladas.Text = MostrarCanceladas ? "Ocultar cancelados" : "Mostrar cancelados";
            ReadList();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ReadList();
        }

        protected void btnReporte_Click(object sender, EventArgs e)
        {
            GeneradorReportesControl.Abrir("Gastos", "Reporte de Gastos");
        }

        protected void GastoControl_Updated(object sender, EventArgs e)
        {
            ReadList();
        }

        protected void ASPanelAbrirBuscar_Abrir(object sender, EventArgs e)
        {
            BuscarPorNumero(ASPanelAbrirBuscar.TextoAbrir);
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
            ReadList();
        }

        protected void lbtnCancelarFiltros_Click(object sender, EventArgs e)
        {
            ddlFiltroClientes.SelectedIndex = 0;
            txbFiltroFactura.Text = "";
            txbFiltroOrdenCompra.Text = "";
            ReadList();
        }

        protected void ASFiltroFechas_FechaSeleccionada(object sender, EventArgs e)
        {
            ReadList();
        }

        protected void ASPageControl_PageChanged(object sender, EventArgs e)
        {
            ReadList(false);
        }

        protected void dlstGastos_ItemCommand(object source, DataListCommandEventArgs e)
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

        private List<Gasto> ReadList(bool refresh = true)
        {
            string ordenCompraFolio;
            Factura filtroFactura;
            OrdenCompra filtroOrdenCompra;
            List<Gasto> gastos;

            gastos = new List<Gasto>();
            try
            {
                gastos = Gasto.GetList(EmpresaID, MostrarCanceladas).OrderByDescending(c => c.Numero).ToList();

                // Filtrar por fechas
                gastos = gastos.Where(g => g.Fecha >= ASFiltroFechas.FechaInicial && g.Fecha < ASFiltroFechas.FechaFinal).ToList();

                // Busqueda
                gastos = Gasto.Buscar(gastos, ASPanelAbrirBuscar.TextoBuscar);

                // Aplicar filtros
                if (ddlFiltroClientes.SelectedValue != "-1")
                    gastos = gastos.Where(g => g.ClienteID == Convert.ToInt32(ddlFiltroClientes.SelectedValue)).ToList();
                if (!string.IsNullOrWhiteSpace(txbFiltroFactura.Text))
                {
                    filtroFactura = Factura.GetComprobanteByFolio<Factura>(EmpresaID, ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.Emitido, txbFiltroFactura.Text);
                    gastos = gastos.Where(g => g.FacturaID == (filtroFactura == null ? 0 : filtroFactura.ID)).ToList();
                }
                if (!string.IsNullOrWhiteSpace(txbFiltroOrdenCompra.Text))
                {
                    ordenCompraFolio = txbFiltroOrdenCompra.Text.ToLower();

                    filtroOrdenCompra = OrdenCompra.GetEmitidoByNumero(EmpresaID, ordenCompraFolio);
                    gastos = gastos.Where(g => g.OrdenCompraID == (filtroOrdenCompra == null || filtroOrdenCompra.NotSet ? 0 : filtroOrdenCompra.ID)).ToList();
                }

                ASPageControl.SetDataSource(Views.GastoVistas.GetGastosVista(EmpresaID, gastos), refresh);
                dlstGastos.DataSource = ASPageControl.DataSource;
                dlstGastos.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el listado"));
            }

            return gastos;
        }

        private void OpenObject(int id)
        {
            GastoControl.Edit(id);
        }

        private void BuscarPorNumero(string numero)
        {
            int iNumero;
            string serie;
            Gasto gasto;

            serie = ControlFolio.GetSerieSingleSerie(EmpresaID, ControlFolio.TipoFolio.Gastos);
            if (serie != null)
                numero = numero.ToLower().Replace(serie.ToLower(), "").Trim();

            gasto = null;
            if (int.TryParse(numero, out iNumero))
                gasto = Gasto.GetByNumero(EmpresaID, iNumero);
            if (gasto == null || gasto.ID == -1)
                MessageBox.ShowDialog("Número de gasto no encontrado", icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            else
                OpenObject(gasto.ID);
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                generateReport.Reporte = Reports.GetReporteGastos(ReadList(false));
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }
        #endregion
    }
}