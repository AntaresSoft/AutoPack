using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.CatalogosSAT;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.facturacion
{
    public partial class _default : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private bool EmpresaMexicana
        {
            get => (bool)(ViewState["EmpresaMexicana"] ?? false);
            set => ViewState.Add("EmpresaMexicana", value);
        }
        private string MonedaLocal
        {
            get => ViewState["MonedaLocal"] as string;
            set => ViewState.Add("MonedaLocal", value);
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
                SetEmpresa(EmpresaInfo.GetEmpresaSeleccionadaID());
                ASFiltroFechas.SetFechaDia(DateTime.Now);
                ReadDataSources();
                GetPageSearchFilters();
                ReadList();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect(FrameworkUtilities.GetReturnUrl("/operaciones/default.aspx"));
        }

        protected void btnAddFactura_Click(object sender, EventArgs e)
        {
            ComprobanteCFDIControl.Add(EmpresaID, UserControls.ObjectDataControls.ComprobanteCFDIControl.TiposComprobante.Factura);
        }

        protected void btnAddNotaCredito_Click(object sender, EventArgs e)
        {
            ComprobanteCFDIControl.Add(EmpresaID, UserControls.ObjectDataControls.ComprobanteCFDIControl.TiposComprobante.NotaCrédito, metodoPago: "PUE");
        }

        protected void btnAddComprobantePago_Click(object sender, EventArgs e)
        {
            ComprobanteCFDIControl.Add(EmpresaID, UserControls.ObjectDataControls.ComprobanteCFDIControl.TiposComprobante.ComprobantePago);
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ReadList();
        }

        protected void btnReporte_Click(object sender, EventArgs e)
        {
            string reporteNombre, reporteTitulo;

            reporteNombre = reporteTitulo = "";
            switch (ASTabs.SelectedID)
            {
                case 0: reporteNombre = "Facturas"; reporteTitulo = "Reporte de Facturas"; break;
                case 1: reporteNombre = "NotasCredito"; reporteTitulo = "Reporte de Notas de Crédito"; break;
                case 2: reporteNombre = "ComprobantesPago"; reporteTitulo = "Reporte de Comprobantes de Pago"; break;
            }
            GeneradorReportesControl.Abrir(reporteNombre, reporteTitulo);
        }

        protected void ComprobanteCFDIControl_Saved(object sender, EventArgs e)
        {
            AbrirComprobante(ComprobanteCFDIControl.ComprobanteCfdiID);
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
            ddlFiltroFormaPago.SelectedIndex = 0;
            ddlFiltroMetodoPago.SelectedIndex = 0;
            rbtnlFiltroVigenteCancelado.SelectedValue = "0";
            rbtnlFiltroTrimbrado.SelectedValue = "0";
            chbFiltroFacturasPendientePago.Checked = false;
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

        protected void ASTabs_Selected(object sender, EventArgs e)
        {
            CambiarSeccion(ASTabs.SelectedID);
            ReadList();
        }

        protected void dlstFacturas_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    AbrirComprobante(id);
                    break;
            }
        }

        protected void dlstNotasCredito_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    AbrirComprobante(id);
                    break;
            }
        }

        protected void dlstComprobantesPago_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    AbrirComprobante(id);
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
                ASTabs.AddTabs("Facturas", "Notas de Crédito", "Comprobantes de Pago");
                if (!EmpresaMexicana)
                {
                    ASTabs.HideTab("Notas de Crédito");
                    ASTabs.HideTab("Comprobantes de Pago");
                }

                ddlFiltroMetodoPago.DataSource = CatMetodoPago.GetCatalogo(true);
                ddlFiltroMetodoPago.DataBind();

                ddlFiltroFormaPago.DataSource = CatFormaPago.GetCatalogo(true);
                ddlFiltroFormaPago.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void SetPageSearchFilters()
        {
            string page = "Facturacion";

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
            if (ASTabs.SelectedID != -1)
                FrameworkUtilities.SetPageSearchFilter(page, "pest", ASTabs.SelectedID.ToString());
            if (ASPageControl.CurrentPage > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "pag", ASPageControl.CurrentPage.ToString());
            if (ddlFiltroFormaPago.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "formaPago", ddlFiltroFormaPago.SelectedValue);
            if (ddlFiltroMetodoPago.SelectedIndex > 0)
                FrameworkUtilities.SetPageSearchFilter(page, "metodoPago", ddlFiltroMetodoPago.SelectedValue);
            if (chbFiltroFacturasPendientePago.Checked)
                FrameworkUtilities.SetPageSearchFilter(page, "factPendPago", "1");
            if (rbtnlFiltroVigenteCancelado.SelectedValue != "0")
                FrameworkUtilities.SetPageSearchFilter(page, "est", rbtnlFiltroVigenteCancelado.SelectedValue);
            if (rbtnlFiltroTrimbrado.SelectedValue != "0")
                FrameworkUtilities.SetPageSearchFilter(page, "timb", rbtnlFiltroTrimbrado.SelectedValue);
            if (!string.IsNullOrWhiteSpace(txbFiltroOrdenCompra.Text))
                FrameworkUtilities.SetPageSearchFilter(page, "ordenCompra", txbFiltroOrdenCompra.Text.Trim());
            if (chbFiltroInventarioPendiente.Checked)
                FrameworkUtilities.SetPageSearchFilter(page, "factInvPend", "1");
        }

        private void GetPageSearchFilters()
        {
            DateTime? fi, ff;
            bool fechaDia, fechaAño;
            bool verFiltros = false;

            fi = ff = null;
            fechaDia = fechaAño = false;
            foreach (var filter in FrameworkUtilities.GetPageSearchFilters("Facturacion"))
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
                    case "pest":
                        ASTabs.SelectID(Convert.ToInt32(filter.Value));
                        break;
                    case "pag":
                        ASPageControl.InitialPage = Convert.ToInt32(filter.Value);
                        break;
                    case "formaPago":
                        verFiltros = true;
                        ddlFiltroFormaPago.SelectedValue = filter.Value;
                        break;
                    case "metodoPago":
                        verFiltros = true;
                        ddlFiltroMetodoPago.SelectedValue = filter.Value;
                        break;
                    case "factPendPago":
                        verFiltros = true;
                        chbFiltroFacturasPendientePago.Checked = filter.Value == "1";
                        break;
                    case "est":
                        verFiltros = true;
                        rbtnlFiltroVigenteCancelado.SelectedValue = filter.Value;
                        break;
                    case "timb":
                        verFiltros = true;
                        rbtnlFiltroTrimbrado.SelectedValue = filter.Value;
                        break;
                    case "ordenCompra":
                        txbFiltroOrdenCompra.Text = filter.Value;
                        break;
                    case "factInvPend":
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

        private void CambiarSeccion(int seccion)
        {
            pnlFacturas.Visible = false;
            pnlNotasCredito.Visible = false;
            pnlComprobantesPago.Visible = false;

            switch (seccion)
            {
                case 0: pnlFacturas.Visible = true; break;
                case 1: pnlNotasCredito.Visible = true; break;
                case 2: pnlComprobantesPago.Visible = true; break;
            }
        }

        private void SetEmpresa(int empresaId)
        {
            Empresa empresa;

            if (EmpresaID != empresaId)
            {
                empresa = new Empresa(empresaId);
                EmpresaID = empresa.ID;
                EmpresaMexicana = empresa.EsEmpresaMexicana();
                MonedaLocal = !string.IsNullOrEmpty(empresa.MonedaLocal) ? empresa.MonedaLocal : Moneda.MonedaLocalClave;

                btnAddNotaCredito.Visible = EmpresaMexicana;
                btnAddComprobantePago.Visible = EmpresaMexicana;
                lblMonedaLabel.Text = MonedaLocal;
            }
        }

        private void ReadList(bool refresh = true)
        {
            switch (ASTabs.SelectedID)
            {
                case 0: ReadFacturas(refresh); break;
                case 1: ReadNotasCredito(refresh); break;
                case 2: ReadComprobantesPago(refresh); break;
            }
        }

        private List<Factura> ReadFacturas(bool refresh = true)
        {
            string buscarOrdenCompra;
            double total;
            List<Factura> facturas;

            facturas = null;
            try
            {
                buscarOrdenCompra = string.IsNullOrWhiteSpace(txbFiltroOrdenCompra.Text) ? null : txbFiltroOrdenCompra.Text;
                facturas = Factura.GetFacturasEmitidas(EmpresaID, incluir_cancelados: true, buscarOrdenCompra: buscarOrdenCompra).OrderByDescending(c => c.Fecha.Date).ThenByDescending(c => Convert.ToInt32(c.Numero)).ToList();

                if (string.IsNullOrWhiteSpace(ASPanelAbrirBuscar.TextoBuscar))
                    // Filtrar por fechas
                    facturas = facturas.Where(f => f.Fecha >= ASFiltroFechas.FechaInicial && f.Fecha < ASFiltroFechas.FechaFinal).ToList();
                else
                    // Busqueda
                    facturas = Factura.BuscarEmitidas(facturas, ASPanelAbrirBuscar.TextoBuscar);

                // Aplicar filtros
                if (chbFiltroFacturasPendientePago.Checked)
                {
                    ddlFiltroFormaPago.SelectedIndex = 0;
                    ddlFiltroMetodoPago.SelectedValue = "PPD";
                    rbtnlFiltroVigenteCancelado.SelectedValue = "1";
                    rbtnlFiltroTrimbrado.SelectedValue = "1";
                    facturas = facturas.Where(f => !f.Pagada).ToList();
                }
                if (chbFiltroInventarioPendiente.Checked)
                    facturas = facturas.Where(f => f.AplicarInventario && !f.InventarioProcesado).ToList();
                facturas = AplicarFiltros<Factura>(facturas);

                // Totales
                total = facturas.Where(f => !f.Cancelado && f.Timbrado).Sum(f => f.Total * f.TipoCambio);
                lblTotal.Text = total.ToString("#,##0.00");

                ASPageControl.SetDataSource(Views.FacturacionVistas.GetFacturasVista(EmpresaID, facturas), refresh);
                dlstFacturas.DataSource = ASPageControl.DataSource;
                dlstFacturas.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el listado de facturas"));
            }

            return facturas;
        }

        private List<NotaCredito> ReadNotasCredito(bool refresh = true)
        {
            double total;
            List<NotaCredito> notasCredito;

            notasCredito = null;
            try
            {
                notasCredito = NotaCredito.GetNotasCreditoEmitidas(EmpresaID, incluir_cancelados: true).OrderByDescending(c => c.Fecha.Date).ThenByDescending(c => Convert.ToInt32(c.Numero)).ToList();

                if (string.IsNullOrWhiteSpace(ASPanelAbrirBuscar.TextoBuscar))
                    // Filtrar por fechas
                    notasCredito = notasCredito.Where(nc => nc.Fecha >= ASFiltroFechas.FechaInicial && nc.Fecha < ASFiltroFechas.FechaFinal).ToList();
                else
                    // Busqueda
                    notasCredito = NotaCredito.BuscarEmitidas(notasCredito, ASPanelAbrirBuscar.TextoBuscar);

                // Aplicar filtros
                notasCredito = AplicarFiltros<NotaCredito>(notasCredito);

                // Totales
                total = notasCredito.Where(f => !f.Cancelado && f.Timbrado).Sum(nc => nc.Total * nc.TipoCambio);
                lblTotal.Text = total.ToString("#,##0.00");

                ASPageControl.SetDataSource(Views.FacturacionVistas.GetNotasCreditoVista(EmpresaID, notasCredito), refresh);
                dlstNotasCredito.DataSource = ASPageControl.DataSource;
                dlstNotasCredito.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el listado de notas de crédito"));
            }

            return notasCredito;
        }

        private List<ComprobantePago> ReadComprobantesPago(bool refresh = true)
        {
            double total;
            List<ComprobantePago> pagos;

            pagos = null;
            try
            {
                pagos = ComprobantePago.GetComprobantesPagoEmitidos(EmpresaID, incluir_cancelados: true).OrderByDescending(c => c.Fecha.Date).ThenByDescending(c => Convert.ToInt32(c.Numero)).ToList();

                if (string.IsNullOrWhiteSpace(ASPanelAbrirBuscar.TextoBuscar))
                    // Filtrar por fechas
                    pagos = pagos.Where(cp => cp.Fecha >= ASFiltroFechas.FechaInicial && cp.Fecha < ASFiltroFechas.FechaFinal).ToList();
                else
                    // Busqueda
                    pagos = ComprobantePago.BuscarEmitidos(pagos, ASPanelAbrirBuscar.TextoBuscar);

                // Aplicar filtros
                chbFiltroFacturasPendientePago.Checked = false;
                pagos = AplicarFiltros<ComprobantePago>(pagos);

                // Totales
                total = pagos.Where(f => !f.Cancelado && f.Timbrado).Sum(cp => cp.TotalPago);
                lblTotal.Text = total.ToString("#,##0.00");

                ASPageControl.SetDataSource(Views.FacturacionVistas.GetComprobantesPagoVista(EmpresaID, pagos), refresh);
                dlstComprobantesPago.DataSource = ASPageControl.DataSource;
                dlstComprobantesPago.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el listado de comprobantes de pago"));
            }

            return pagos;
        }

        private List<T> AplicarFiltros<T>(List<T> comprobantes) where T : ComprobanteCFDI
        {
            if (ddlFiltroFormaPago.SelectedIndex > 0)
                comprobantes = comprobantes.FindAll(f => f.FormaPago == ddlFiltroFormaPago.SelectedValue);
            if (ddlFiltroMetodoPago.SelectedIndex > 0)
                comprobantes = comprobantes.FindAll(f => f.MetodoPago == ddlFiltroMetodoPago.SelectedValue);
            if (rbtnlFiltroVigenteCancelado.SelectedValue == "1")
                comprobantes = comprobantes.FindAll(f => !f.Cancelado);
            else if (rbtnlFiltroVigenteCancelado.SelectedValue == "2")
                comprobantes = comprobantes.FindAll(f => f.Cancelado);
            if (rbtnlFiltroTrimbrado.SelectedValue == "1")
                comprobantes = comprobantes.FindAll(f => f.Timbrado);
            else if (rbtnlFiltroTrimbrado.SelectedValue == "2")
                comprobantes = comprobantes.FindAll(f => !f.Timbrado);

            return comprobantes;
        }

        private void AbrirComprobante(int id)
        {
            ComprobanteCFDI comprobante;

            SetPageSearchFilters();
            comprobante = ComprobanteCFDI.GetComprobanteByID(id);
            switch (comprobante.TipoComprobante)
            {
                case "I":
                    if (EmpresaMexicana)
                        Response.Redirect("factura.aspx?id=" + id.ToString(), false);
                    else
                        Response.Redirect("invoice.aspx?id=" + id.ToString(), false);
                    break;
                case "E": Response.Redirect("nota_credito.aspx?id=" + id.ToString(), false); break;
                case "P": Response.Redirect("comprobante_pago.aspx?id=" + id.ToString(), false); break;
            }
            Context.ApplicationInstance.CompleteRequest();
        }

        private void BuscarPorNumero(string numero)
        {
            ComprobanteCFDI comprobante;

            try
            {
                switch (ASTabs.SelectedID)
                {
                    case 0: comprobante = Factura.GetComprobanteByFolioUUIDQR<Factura>(EmpresaID, numero, ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.Emitido); break;
                    case 1: comprobante = NotaCredito.GetComprobanteByFolioUUIDQR<NotaCredito>(EmpresaID, numero, ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.Emitido); break;
                    case 2: comprobante = ComprobantePago.GetComprobanteByFolioUUIDQR<ComprobantePago>(EmpresaID, numero, ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.Emitido); break;
                    default: return;
                }

                if (comprobante == null || comprobante.ID == -1)
                    MessageBox.ShowDialog("Comprobante no encontrado.", icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
                else
                    AbrirComprobante(comprobante.ID);
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar abrir el comprobante."));
            }
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                switch (ASTabs.SelectedID)
                {
                    case 0: generateReport.Reporte = Reports.GetReporteFacturas(ReadFacturas()); break;
                    case 1: generateReport.Reporte = Reports.GetReporteNotasCredito(ReadNotasCredito()); break;
                    case 2: generateReport.Reporte = Reports.GetReporteComprobantesPago(ReadComprobantesPago()); break;
                }
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }
        #endregion
    }
}