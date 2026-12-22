using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.remisiones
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
            RemisionControl.Add(EmpresaID);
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
            GeneradorReportesControl.Abrir("Remisiones", "Reporte de Remisiones");
        }

        protected void RemisionControl_Created(object sender, EventArgs e)
        {
            OpenObject(RemisionControl.RemisionID);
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
            rbtnlFiltroEstatusEntrega.SelectedIndex = 0;
            ddlFiltroClientes.SelectedIndex = 0;
            ddlFiltroVendedor.SelectedIndex = 0;
            chbFiltroInventarioPendiente.Checked = false;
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

        protected void dlstRemisiones_ItemCommand(object source, DataListCommandEventArgs e)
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
            string page = "Remisiones";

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
            if (rbtnlFiltroEstatusEntrega.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "estatus", rbtnlFiltroEstatusEntrega.SelectedValue);
            if (ddlFiltroClientes.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "cliente", ddlFiltroClientes.SelectedValue);
            if (ddlFiltroVendedor.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "vendedor", ddlFiltroVendedor.SelectedValue);
            if (chbFiltroInventarioPendiente.Checked)
                FrameworkUtilities.SetPageSearchFilter(page, "invPend", "1");
        }

        private void GetPageSearchFilters()
        {
            DateTime? fi, ff;
            bool fechaDia, fechaAño;
            bool verFiltros = false;

            fi = ff = null;
            fechaDia = fechaAño = false;
            foreach (var filter in FrameworkUtilities.GetPageSearchFilters("Remisiones"))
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
                    case "estatus":
                        verFiltros = true;
                        rbtnlFiltroEstatusEntrega.SelectedValue = filter.Value;
                        break;
                    case "cliente":
                        verFiltros = true;
                        ddlFiltroClientes.SelectedValue = filter.Value;
                        break;
                    case "vendedor":
                        verFiltros = true;
                        ddlFiltroVendedor.SelectedValue = filter.Value;
                        break;
                    case "invPend":
                        verFiltros = true;
                        chbFiltroInventarioPendiente.Checked = filter.Value == "1";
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

        private List<Remision> ReadList(bool refresh = true)
        {
            List<Remision> remisiones;

            remisiones = new List<Remision>();
            try
            {
                remisiones = Remision.GetList(EmpresaID, MostrarCanceladas).OrderByDescending(c => c.Numero).ToList();

                // Filtrar por fechas
                remisiones = remisiones.Where(r => r.Fecha >= ASFiltroFechas.FechaInicial && r.Fecha < ASFiltroFechas.FechaFinal).ToList();

                // Busqueda
                remisiones = Remision.Buscar(remisiones, ASPanelAbrirBuscar.TextoBuscar);

                // Aplicar filtros
                if (rbtnlFiltroEstatusEntrega.SelectedValue != "-1")
                    remisiones = remisiones.Where(r => r.EstatusEntrega == Convert.ToInt32(rbtnlFiltroEstatusEntrega.SelectedValue)).ToList();
                if (ddlFiltroClientes.SelectedValue != "-1")
                    remisiones = remisiones.Where(r => r.ClienteID == Convert.ToInt32(ddlFiltroClientes.SelectedValue)).ToList();
                if (ddlFiltroVendedor.SelectedValue != "-1")
                    remisiones = remisiones.Where(r => r.VendedorID == Convert.ToInt32(ddlFiltroVendedor.SelectedValue)).ToList();
                if (chbFiltroInventarioPendiente.Checked)
                    remisiones = remisiones.Where(r => r.AplicarInventario && !r.InventarioProcesado).ToList();

                ASPageControl.SetDataSource(Views.RemisionVistas.GetRemisionesVista(EmpresaID, remisiones), refresh);
                dlstRemisiones.DataSource = ASPageControl.DataSource;
                dlstRemisiones.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el listado"));
            }

            return remisiones;
        }

        private void OpenObject(int id)
        {
            SetPageSearchFilters();
            Response.Redirect(string.Format("remision.aspx?id={0}", id), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void BuscarPorNumero(string numero)
        {
            int iNumero;
            string serie;
            Remision remision;

            serie = ControlFolio.GetSerieSingleSerie(EmpresaID, ControlFolio.TipoFolio.Remisiones);
            if (serie != null)
                numero = numero.ToLower().Replace(serie.ToLower(), "").Trim();

            remision = null;
            if (int.TryParse(numero, out iNumero))
                remision = Remision.GetByNumero(EmpresaID, iNumero);
            if (remision == null || remision.ID == -1)
                MessageBox.ShowDialog("Número de remisión no encontrado", icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            else
                OpenObject(remision.ID);
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                generateReport.Reporte = Reports.GetReporteRemisiones(ReadList(false));
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }
        #endregion
    }
}