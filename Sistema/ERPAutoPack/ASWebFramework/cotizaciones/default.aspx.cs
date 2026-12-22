using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.cotizaciones
{
    public partial class _default1 : System.Web.UI.Page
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
            CotizacionControl.Add(EmpresaID);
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
            GeneradorReportesControl.Abrir("Cotizaciones", "Reporte de Cotizaciones");
        }

        protected void CotizacionControl_Created(object sender, EventArgs e)
        {
            OpenObject(CotizacionControl.CotizacionID);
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
            ddlFiltroVendedor.SelectedIndex = 0;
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

        protected void dlstCotizaciones_ItemCommand(object source, DataListCommandEventArgs e)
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
            string page = "Cotizaciones";

            if (ASFiltroFechas.Modo == UserControls.ASUserControls.ASFiltroFechas.ModosFiltro.Mes)
                FrameworkUtilities.SetPageSearchFilter(page, "f", ASFiltroFechas.FechaInicial.ToString("yyyy-MM-dd"));
            else if (ASFiltroFechas.Modo == UserControls.ASUserControls.ASFiltroFechas.ModosFiltro.Dia)
                FrameworkUtilities.SetPageSearchFilter(page, "fd", ASFiltroFechas.FechaInicial.ToString("yyyy-MM-dd"));
            else if (ASFiltroFechas.Modo == UserControls.ASUserControls.ASFiltroFechas.ModosFiltro.Año)
                FrameworkUtilities.SetPageSearchFilter(page, "fa", ASFiltroFechas.FechaInicial.ToString("yyyy-MM-dd"));
            else
            {
                FrameworkUtilities.SetPageSearchFilter(page, "fi", ASFiltroFechas.FechaInicial.ToString("yyyy-MM-dd"));
                FrameworkUtilities.SetPageSearchFilter(page, "ff", ASFiltroFechas.FechaFinal.ToString("yyyy-MM-dd"));
            }
            if (!string.IsNullOrEmpty(ASPanelAbrirBuscar.TextoBuscar))
                FrameworkUtilities.SetPageSearchFilter(page, "busc", ASPanelAbrirBuscar.TextoBuscar);
            if (ASPageControl.CurrentPage > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "pag", ASPageControl.CurrentPage.ToString());
            if (ddlFiltroClientes.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "cliente", ddlFiltroClientes.SelectedValue);
            if (ddlFiltroVendedor.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "vendedor", ddlFiltroVendedor.SelectedValue);
        }

        private void GetPageSearchFilters()
        {
            DateTime? fi, ff;
            bool fechaDia, fechaAño;
            bool verFiltros = false;

            fi = ff = null;
            fechaDia = fechaAño = false;
            foreach (var filter in FrameworkUtilities.GetPageSearchFilters("Cotizaciones"))
            {
                switch (filter.Key)
                {
                    case "f":
                    case "fd":
                    case "fa":
                    case "fi":
                        fi = Convert.ToDateTime(filter.Value);
                        fechaDia = filter.Key == "fd";
                        fechaAño = filter.Key == "fa";
                        break;
                    case "ff":
                        ff = Convert.ToDateTime(filter.Value);
                        break;
                    case "busc":
                        ASPanelAbrirBuscar.SetBusqueda(filter.Value);
                        break;
                    case "pag":
                        ASPageControl.InitialPage = Convert.ToInt32(filter.Value);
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

            if (fi != null && ff == null)
            {
                if (fechaDia)
                {
                    ASFiltroFechas.SetModo(UserControls.ASUserControls.ASFiltroFechas.ModosFiltro.Dia);
                    ASFiltroFechas.SetFechaDia(fi.Value);
                }
                else if (fechaAño)
                {
                    ASFiltroFechas.SetModo(UserControls.ASUserControls.ASFiltroFechas.ModosFiltro.Año);
                    ASFiltroFechas.SetFechaAño(fi.Value.Year);
                }
                else
                {
                    ASFiltroFechas.SetModo(UserControls.ASUserControls.ASFiltroFechas.ModosFiltro.Mes);
                    ASFiltroFechas.SetFechaMes(fi.Value);
                }
            }
            else if (fi != null & ff != null)
            {
                ASFiltroFechas.SetModo(UserControls.ASUserControls.ASFiltroFechas.ModosFiltro.Rango);
                ASFiltroFechas.SetFecha(fi.Value, ff.Value);
            }

            if (verFiltros)
                ASPanelBotonFiltros.SetAbrirFiltrosOnLoad();
        }

        private List<Cotizacion> ReadList(bool refresh = true)
        {
            List<Cotizacion> cotizaciones;

            cotizaciones = new List<Cotizacion>();
            try
            {
                cotizaciones = Cotizacion.GetList(EmpresaID, MostrarCanceladas).OrderByDescending(c => c.Numero).ToList();

                // Filtrar por fechas
                cotizaciones = cotizaciones.Where(c => c.Fecha >= ASFiltroFechas.FechaInicial && c.Fecha < ASFiltroFechas.FechaFinal).ToList();

                // Busqueda
                cotizaciones = Cotizacion.Buscar(cotizaciones, ASPanelAbrirBuscar.TextoBuscar);

                // Aplicar filtros
                if (ddlFiltroClientes.SelectedValue != "-1")
                    cotizaciones = cotizaciones.Where(c => c.ClienteID == Convert.ToInt32(ddlFiltroClientes.SelectedValue)).ToList();
                if (ddlFiltroVendedor.SelectedValue != "-1")
                    cotizaciones = cotizaciones.Where(c => c.VendedorID == Convert.ToInt32(ddlFiltroVendedor.SelectedValue)).ToList();

                ASPageControl.SetDataSource(Views.CotizacionVistas.GetCotizacionesVista(EmpresaID, cotizaciones), refresh);
                dlstCotizaciones.DataSource = ASPageControl.DataSource;
                dlstCotizaciones.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el listado"));
            }

            return cotizaciones;
        }

        private void OpenObject(int id)
        {
            SetPageSearchFilters();
            Response.Redirect(string.Format("cotizacion.aspx?id={0}", id), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void BuscarPorNumero(string numero)
        {
            Cotizacion cotizacion;

            cotizacion = null;
            cotizacion = Cotizacion.GetByNumero(EmpresaID, numero);
            if (cotizacion == null || cotizacion.ID == -1)
                MessageBox.ShowDialog("Número de cotizacion no encontrado", icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            else
                OpenObject(cotizacion.ID);
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                generateReport.Reporte = Reports.GetReporteCotizaciones(ReadList(false));
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }
        #endregion
    }
}