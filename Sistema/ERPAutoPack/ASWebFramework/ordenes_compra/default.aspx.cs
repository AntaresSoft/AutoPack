using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.ordenes_compra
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

        protected bool VerEmitidas
        {
            get => (bool)(ViewState["VerEmitidas"] ?? true);
            set => ViewState.Add("VerEmitidas", value);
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
            OrdenCompraControl.Add(EmpresaID);
        }

        protected void btnAddRecibida_Click(object sender, EventArgs e)
        {
            OrdenCompraRecibidaControl.Add(EmpresaID);
        }

        protected void btnRecibir_Click(object sender, EventArgs e)
        {
            RecibirOrdenCompraConFacturaControl.Abrir(EmpresaID);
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
            GeneradorReportesControl.Abrir("OrdenesCompra", "Reporte de Ordenes de Compra");
        }

        protected void OrdenCompraControl_Created(object sender, EventArgs e)
        {
            OpenObject(OrdenCompraControl.OrdenCompraID);
        }

        protected void OrdenCompraRecibidaControl_Created(object sender, EventArgs e)
        {
            if (ASTabs.SelectedID != 1)
                ASTabs.SelectID(1, true);
            else
                ReadList();
        }

        protected void OrdenCompraRecibidaControl_OrdenCancelada(object sender, EventArgs e)
        {
            ReadList();
        }

        protected void RecibirOrdenCompraConFacturaControl_Recibido(object sender, EventArgs e)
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
            ddlFiltroProveedores.SelectedIndex = 0;
            ddlFiltroClientes.SelectedIndex = 0;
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

        protected void ASTabs_Selected(object sender, EventArgs e)
        {
            ReadList();
        }

        protected void dlstOrdenesCompra_ItemCommand(object source, DataListCommandEventArgs e)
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
                ASTabs.AddTabs("Mis Compras", "Ordenes de Clientes");

                ddlFiltroProveedores.DataSource = Proveedor.GetList(EmpresaID, addEmpty: true).OrderBy(prov => prov.Nombre);
                ddlFiltroProveedores.DataBind();

                ddlFiltroClientes.DataSource = Cliente.GetList(EmpresaID, addEmpty: true).OrderBy(cte => cte.Nombre);
                ddlFiltroClientes.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void SetPageSearchFilters()
        {
            string page = "OrdenesCompra";

            if (ASTabs.SelectedID != -1)
                FrameworkUtilities.SetPageSearchFilter(page, "pest", ASTabs.SelectedID.ToString());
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
            if (ddlFiltroProveedores.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "proveedor", ddlFiltroProveedores.SelectedValue);
            if (ddlFiltroClientes.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "cliente", ddlFiltroClientes.SelectedValue);
        }

        private void GetPageSearchFilters()
        {
            DateTime? fi, ff;
            bool fechaDia, fechaAño;
            bool verFiltros = false;

            fi = ff = null;
            fechaDia = fechaAño = false;
            foreach (var filter in FrameworkUtilities.GetPageSearchFilters("OrdenesCompra"))
            {
                switch (filter.Key)
                {
                    case "pest":
                        ASTabs.SelectID(Convert.ToInt32(filter.Value));
                        break;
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
                    case "proveedor":
                        verFiltros = true;
                        ddlFiltroProveedores.SelectedValue = filter.Value;
                        break;
                    case "cliente":
                        verFiltros = true;
                        ddlFiltroClientes.SelectedValue = filter.Value;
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

        private List<OrdenCompra> ReadList(bool refresh = true)
        {
            List<OrdenCompra> ordenesCompra;

            ordenesCompra = new List<OrdenCompra>();
            try
            {
                switch (ASTabs.SelectedID)
                {
                    case 0:
                        VerEmitidas = true;
                        ordenesCompra = OrdenCompra.GetListEmitidos(EmpresaID, MostrarCanceladas).OrderByDescending(c => c.Numero).ToList();
                        break;
                    case 1:
                        VerEmitidas = false;
                        ordenesCompra = OrdenCompra.GetListRecibidos(EmpresaID, MostrarCanceladas).OrderByDescending(c => c.Fecha).ThenByDescending(oc => oc.ID).ToList();
                        break;
                }
                

                // Filtrar por fechas
                ordenesCompra = ordenesCompra.Where(p => p.Fecha >= ASFiltroFechas.FechaInicial && p.Fecha < ASFiltroFechas.FechaFinal).ToList();

                // Busqueda
                ordenesCompra = OrdenCompra.Buscar(ordenesCompra, ASPanelAbrirBuscar.TextoBuscar, OrdenCompra.TiposOrdenCompra.Emitido);

                // Aplicar filtros
                if (ASTabs.SelectedID == 0 && ddlFiltroProveedores.SelectedValue != "-1")
                    ordenesCompra = ordenesCompra.Where(c => c.ProveedorID == Convert.ToInt32(ddlFiltroProveedores.SelectedValue)).ToList();
                if (ASTabs.SelectedID == 1 && ddlFiltroClientes.SelectedValue != "-1")
                    ordenesCompra = ordenesCompra.Where(c => c.ClienteID == Convert.ToInt32(ddlFiltroClientes.SelectedValue)).ToList();

                ASPageControl.SetDataSource(Views.OrdenCompraVistas.GetOrdenesCompraVista(EmpresaID, ordenesCompra), refresh);
                dlstOrdenesCompra.DataSource = ASPageControl.DataSource;
                dlstOrdenesCompra.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el listado"));
            }

            return ordenesCompra;
        }

        private void OpenObject(int id)
        {
            if (VerEmitidas)
            {
                SetPageSearchFilters();
                Response.Redirect(string.Format("orden_compra.aspx?id={0}", id), false);
                Context.ApplicationInstance.CompleteRequest();
            }
            else
                OrdenCompraRecibidaControl.Edit(id);
        }

        private void BuscarPorNumero(string numero)
        {
            OrdenCompra ordenCompra;

            ordenCompra = null;
            if (VerEmitidas)
                ordenCompra = OrdenCompra.GetEmitidoByNumero(EmpresaID, numero);
            else
                ordenCompra = OrdenCompra.GetRecibidoByNumero(EmpresaID, numero, Convert.ToInt32(ddlFiltroClientes.SelectedValue));
            if (ordenCompra == null || ordenCompra.ID == -1)
                MessageBox.ShowDialog("Número de orden de compra no encontrado", icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            else
                OpenObject(ordenCompra.ID);
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                generateReport.Reporte = Reports.GetReporteOrdenesCompra(ReadList(false), VerEmitidas);
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }
        #endregion
    }
}