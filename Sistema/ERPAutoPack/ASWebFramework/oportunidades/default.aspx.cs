using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.oportunidades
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
        private string DataListSort
        {
            get => ViewState["DataListSort"] as string;
            set => ViewState.Add("DataListSort", value);
        }

        protected string OrderByFolio => DataListSort == "Folio" ? "order-asc" : DataListSort == "FolioD" ? "order-desc" : "";
        protected string OrderByFechaCreado => DataListSort == "FechaCreado" ? "order-asc" : DataListSort == "FechaCreadoD" ? "order-desc" : "";
        protected string OrderByPlanta => DataListSort == "Planta" ? "order-asc" : DataListSort == "PlantaD" ? "order-desc" : "";
        protected string OrderByCliente => DataListSort == "Cliente" ? "order-asc" : DataListSort == "ClienteD" ? "order-desc" : "";
        protected string OrderByProyecto => DataListSort == "Proyecto" ? "order-asc" : DataListSort == "ProyectoD" ? "order-desc" : "";
        protected string OrderByMonto => DataListSort == "Monto" ? "order-asc" : DataListSort == "MontoD" ? "order-desc" : "";
        protected string OrderByFechaTerminado => DataListSort == "FechaTerminado" ? "order-asc" : DataListSort == "FechaTerminadoD" ? "order-desc" : "";
        protected string OrderByPrioridad => DataListSort == "Prioridad" ? "order-asc" : DataListSort == "PrioridadD" ? "order-desc" : "";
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
                GetPageSearchFilters();
                ReadList();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("/operaciones/default.aspx");
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            OportunidadControl.Add(EmpresaID);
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
            GeneradorReportesControl.Abrir("Oportunidades", "Oportunidades");
        }

        protected void OportunidadControl_Saved(object sender, EventArgs e)
        {
            OpenOportunidad(OportunidadControl.OportunidadID);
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
            rbtnlFiltroTipo.SelectedIndex = 0;
            rbtnlFiltroPrioridad.SelectedIndex = 0;
            rbtnlFiltroEstatus.SelectedIndex = 0;
            rbtnlFiltroFechaConclusion.SelectedIndex = 0;
            ddlFiltroMonedas.SelectedIndex = 0;
            ddlFiltroPlantas.SelectedIndex = 0;
            ddlFiltroClientes.SelectedIndex = 0;
            ddlFiltroVendedor.SelectedIndex = 0;
            ReadList();
        }

        protected void ASPageControl_PageChanged(object sender, EventArgs e)
        {
            ReadList(false);
        }

        protected void dlstOportunidades_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            switch (e.CommandName)
            {
                case "Sort":
                    string sort = (string)e.CommandArgument;

                    if (DataListSort == sort) DataListSort = sort + "D";
                    else if (DataListSort == sort + "D") DataListSort = "";
                    else DataListSort = sort;
                    ReadList();
                    break;
                case "Edit":
                    id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
                    OpenOportunidad(id);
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
            List<Oportunidad> oportunidades;

            try
            {
                oportunidades = Oportunidad.GetList(EmpresaID, true, true);

                ddlFiltroMonedas.DataSource = Moneda.GetList(true).OrderBy(m => m.Clave);
                ddlFiltroMonedas.DataBind();

                ddlFiltroPlantas.DataSource = oportunidades.Select(op => (op.Planta ?? "").Trim()).Distinct().OrderBy(cte => cte);
                ddlFiltroPlantas.DataBind();

                ddlFiltroClientes.DataSource = Cliente.GetList(EmpresaID, addEmpty: true).OrderBy(cte => cte.Nombre);
                ddlFiltroClientes.DataBind();

                ddlFiltroVendedor.DataSource = Vendedor.GetList(EmpresaID, addEmpty: true).OrderBy(vnd => vnd.Nombre);
                ddlFiltroVendedor.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void SetPageSearchFilters()
        {
            string page = "Oportunidades";

            if (MostrarCanceladas)
                FrameworkUtilities.SetPageSearchFilter(page, "cancel", "1");
            if (!string.IsNullOrEmpty(ASPanelAbrirBuscar.TextoBuscar))
                FrameworkUtilities.SetPageSearchFilter(page, "busc", ASPanelAbrirBuscar.TextoBuscar);
            if (ASPageControl.CurrentPage > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "pag", ASPageControl.CurrentPage.ToString());
            if (rbtnlFiltroTipo.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "tipo", rbtnlFiltroTipo.SelectedValue);
            if (rbtnlFiltroPrioridad.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "prioridad", rbtnlFiltroPrioridad.SelectedValue);
            if (rbtnlFiltroEstatus.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "estatus", rbtnlFiltroEstatus.SelectedValue);
            if (rbtnlFiltroFechaConclusion.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "fconclu", rbtnlFiltroFechaConclusion.SelectedValue);
            if (ddlFiltroMonedas.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "moneda", ddlFiltroMonedas.SelectedValue);
            if (ddlFiltroPlantas.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "planta", ddlFiltroPlantas.SelectedValue);
            if (ddlFiltroClientes.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "cliente", ddlFiltroClientes.SelectedValue);
            if (ddlFiltroVendedor.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "vendedor", ddlFiltroVendedor.SelectedValue);
        }

        private void GetPageSearchFilters()
        {
            bool verFiltros = false;

            foreach (var filter in FrameworkUtilities.GetPageSearchFilters("Oportunidades"))
            {
                switch (filter.Key)
                {
                    case "cancel":
                        MostrarCanceladas = true;
                        btnCanceladas.Text = "Ocultar canceladas";
                        break;
                    case "busc":
                        ASPanelAbrirBuscar.SetBusqueda(filter.Value);
                        break;
                    case "pag":
                        ASPageControl.InitialPage = Convert.ToInt32(filter.Value);
                        break;
                    case "tipo":
                        verFiltros = true;
                        rbtnlFiltroTipo.SelectedValue = filter.Value;
                        break;
                    case "prioridad":
                        verFiltros = true;
                        rbtnlFiltroPrioridad.SelectedValue = filter.Value;
                        break;
                    case "estatus":
                        verFiltros = true;
                        rbtnlFiltroEstatus.SelectedValue = filter.Value;
                        break;
                    case "fconclu":
                        verFiltros = true;
                        rbtnlFiltroFechaConclusion.SelectedValue = filter.Value;
                        break;
                    case "moneda":
                        verFiltros = true;
                        ddlFiltroMonedas.SelectedValue = filter.Value;
                        break;
                    case "planta":
                        verFiltros = true;
                        ddlFiltroPlantas.SelectedValue = filter.Value;
                        break;
                    case "cliente":
                        verFiltros = true;
                        ddlFiltroClientes.SelectedValue = filter.Value;
                        break;
                    case "vendedor":
                        verFiltros = true;
                        ddlFiltroVendedor.SelectedValue = filter.Value;
                        break;
                }
            }

            if (verFiltros)
                ASPanelBotonFiltros.SetAbrirFiltrosOnLoad();
        }

        private List<Oportunidad> ReadList(bool refresh = true)
        {
            List<Oportunidad> oportunidades;

            oportunidades = new List<Oportunidad>();
            try
            {
                oportunidades = Oportunidad.GetList(EmpresaID, MostrarCanceladas).OrderBy(op => op.Numero).ToList();

                // Sort
                oportunidades = Oportunidad.SortBy(oportunidades, DataListSort);

                // Aplicar filtros
                if (rbtnlFiltroTipo.SelectedIndex > 0)
                    oportunidades = oportunidades.Where(op => op.TipoProyecto == (rbtnlFiltroTipo.SelectedValue == "Q" ? Oportunidad.TiposProyecto.Maquinado : Oportunidad.TiposProyecto.MRO)).ToList();
                if (rbtnlFiltroPrioridad.SelectedIndex > 0)
                    oportunidades = oportunidades.Where(op => op.Prioridad == Convert.ToInt32(rbtnlFiltroPrioridad.SelectedValue)).ToList();
                if (rbtnlFiltroEstatus.SelectedIndex > 0)
                    switch (rbtnlFiltroEstatus.SelectedValue)
                    {
                        case "I":
                            oportunidades = oportunidades.Where(op => op.Estatus == Oportunidad.TiposEstatus.EnProceso).ToList();
                            break;
                        case "G":
                            oportunidades = oportunidades.Where(op => op.Estatus == Oportunidad.TiposEstatus.Ganada).ToList();
                            break;
                        case "P":
                            oportunidades = oportunidades.Where(op => op.Estatus == Oportunidad.TiposEstatus.Perdida).ToList();
                            break;
                        case "S":
                            oportunidades = oportunidades.Where(op => op.Estatus == Oportunidad.TiposEstatus.StandBy).ToList();
                            break;
                    }
                else
                    oportunidades = oportunidades.Where(op => op.Estatus != Oportunidad.TiposEstatus.Ganada && op.Estatus != Oportunidad.TiposEstatus.Perdida).ToList();
                if (rbtnlFiltroFechaConclusion.SelectedIndex > 0)
                    switch (rbtnlFiltroFechaConclusion.SelectedValue)
                    {
                        case "1":
                            oportunidades = oportunidades.Where(op => !op.FechaPorVencer && !op.FechaVencida).ToList();
                            break;
                        case "2":
                            oportunidades = oportunidades.Where(op => op.FechaPorVencer).ToList();
                            break;
                        case "3":
                            oportunidades = oportunidades.Where(op => op.FechaVencida).ToList();
                            break;
                    }
                if (ddlFiltroMonedas.SelectedIndex > 0)
                    oportunidades = oportunidades.Where(op => op.MonedaID == Convert.ToInt32(ddlFiltroMonedas.SelectedValue)).ToList();
                if (ddlFiltroPlantas.SelectedIndex > 0)
                    oportunidades = oportunidades.Where(op => (op.Planta ?? "").Trim() == ddlFiltroPlantas.SelectedValue).ToList();
                if (ddlFiltroClientes.SelectedIndex > 0)
                    oportunidades = oportunidades.Where(op => op.ClienteID == Convert.ToInt32(ddlFiltroClientes.SelectedValue)).ToList();
                if (ddlFiltroVendedor.SelectedValue != "-1")
                    oportunidades = oportunidades.Where(op => op.VendedoresID.Any(vId => vId == Convert.ToInt32(ddlFiltroVendedor.SelectedValue))).ToList();

                ASPageControl.SetDataSource(Views.OportunidadesVistas.GetOportunidadesVista(EmpresaID, oportunidades, DataListSort, ASPanelAbrirBuscar.TextoBuscar), refresh);
                dlstOportunidades.DataSource = ASPageControl.DataSource;
                dlstOportunidades.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el listado"));
            }

            return oportunidades;
        }

        private void OpenOportunidad(int id)
        {
            SetPageSearchFilters();
            Response.Redirect(string.Format("oportunidad.aspx?id={0}", id), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void BuscarPorNumero(string numero)
        {
            int iNumero;
            Oportunidad oportunidad;

            oportunidad = null;
            if (int.TryParse(numero, out iNumero))
                oportunidad = Oportunidad.GetByNumero(EmpresaID, iNumero);
            if (oportunidad == null || oportunidad.ID == -1)
                MessageBox.ShowDialog("Número de oportunidad no encontrado", icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            else
                OpenOportunidad(oportunidad.ID);
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                generateReport.Reporte = Reports.GetReporteOportunidades(ReadList(false), DataListSort, ASPanelAbrirBuscar.TextoBuscar);
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }
        #endregion
    }
}