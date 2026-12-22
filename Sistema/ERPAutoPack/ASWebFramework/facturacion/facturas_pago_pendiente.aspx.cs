using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.facturacion
{
    public partial class facturas_pago_pendiente : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int FacturaID
        {
            get => (int)(ViewState["FacturaID"] ?? -1);
            set => ViewState.Add("FacturaID", value);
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
                ReadFacturas();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ReadFacturas();
        }

        protected void btnReporte_Click(object sender, EventArgs e)
        {
            GeneradorReportesControl.Abrir("CuentasPorCobrar", "Cuentas por Cobrar");
        }

        protected void ASPanelAbrirBuscar_Buscar(object sender, EventArgs e)
        {
            ReadFacturas();
        }

        protected void ASPanelAbrirBuscar_Todos(object sender, EventArgs e)
        {
            ReadFacturas();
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

            ReadFacturas();
        }

        protected void lbtnCancelarFiltros_Click(object sender, EventArgs e)
        {
            ddlFiltroClientes.SelectedIndex = 0;
            ddlFiltroVendedor.SelectedIndex = 0;
            txbFiltroOrdenCompra.Text = "";
            rbtnlFiltroEstatus.SelectedValue = "0";
            txbFiltroFechaI.Text = "";
            txbFiltroFechaF.Text = "";
            ReadFacturas();
        }

        protected void ASPageControl_PageChanged(object sender, EventArgs e)
        {
            ReadFacturas(false);
        }

        protected void dlstFacturas_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    if (AbrirFactura(id))
                        pnlFactura.Visible = true;
                    break;
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (SaveFactura())
                ReadFacturas();
            else
                pnlFactura.Visible = true;
        }

        protected void btnVerFactura_Click(object sender, EventArgs e)
        {
            VerFactura(FacturaID);
            pnlFactura.Visible = true;
        }

        protected void GeneradorReportesControl_GenerarReporte(object sender, GenerateReportEventArgs e)
        {
            Reporte(e);
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageFactura.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlFactura.Visible = false;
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

                ddlVendedor.DataSource = Vendedor.GetList(EmpresaID, true).OrderBy(v => v.Nombre);
                ddlVendedor.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private List<Factura> ReadFacturas(bool refresh = true)
        {
            double total;
            List<Factura> facturas;

            facturas = null;
            try
            {
                facturas = Factura.GetFacturasEmitidasPendientePago(EmpresaID, incluirPagadas: true);

                if (!string.IsNullOrWhiteSpace(ASPanelAbrirBuscar.TextoBuscar))
                    // Busqueda
                    facturas = Factura.BuscarEmitidas(facturas, ASPanelAbrirBuscar.TextoBuscar);

                // Aplicar filtros
                if (ddlFiltroClientes.SelectedValue != "-1")
                    facturas = facturas.Where(f => f.ClienteID == Convert.ToInt32(ddlFiltroClientes.SelectedValue)).ToList();
                if (ddlFiltroVendedor.SelectedValue != "-1")
                    facturas = facturas.Where(f => f.VendedorID == Convert.ToInt32(ddlFiltroVendedor.SelectedValue)).ToList();
                if (!string.IsNullOrWhiteSpace(txbFiltroOrdenCompra.Text))
                    facturas = facturas.Where(f => f.OrdenCompraFolio?.ToLower() == txbFiltroOrdenCompra.Text.ToLower()).ToList();
                if (rbtnlFiltroEstatus.SelectedIndex == 0)
                    facturas = facturas.Where(f => !f.Pagada).ToList();
                else if (rbtnlFiltroEstatus.SelectedIndex == 1)
                    facturas = facturas.Where(f => f.Pagada).ToList();
               if (!string.IsNullOrEmpty(txbFiltroFechaI.Text) && !string.IsNullOrEmpty(txbFiltroFechaI.Text))
                    facturas = facturas.Where(f => f.Fecha >= Convert.ToDateTime(txbFiltroFechaI.Text) && f.Fecha < Convert.ToDateTime(txbFiltroFechaF.Text).AddDays(1)).ToList();

                // Totales
                total = facturas.Sum(f => f.Saldo * f.TipoCambio);
                lblTotal.Text = total.ToString("#,##0.00");

                ASPageControl.SetDataSource(Views.FacturacionVistas.GetFacturasVista(EmpresaID, facturas).OrderBy(c => c.FechaSort).ToList(), refresh);
                dlstFacturas.DataSource = ASPageControl.DataSource;
                dlstFacturas.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el listado de facturas"));
            }

            return facturas;
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                generateReport.Reporte = Reports.GetReporteFacturasPagoPendiente(ReadFacturas());
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }

        private bool AbrirFactura(int id)
        {
            Factura factura;

            try
            {
                factura = new Factura(id);
                if (factura == null || factura.NotSet)
                    return false;

                FacturaID = factura.ID;
                lblFacturaNumero.Text = factura.SerieNumero;
                lblFacturaCliente.Text = factura.Cliente.NombreFiscal;
                if (ddlVendedor.Items.FindByValue(factura.VendedorID.ToString()) != null)
                    ddlVendedor.SelectedValue = factura.VendedorID.ToString();
                else
                    ddlVendedor.SelectedIndex = 0;
                txbFacturaOrdenCompra.Text = factura.OrdenCompraFolio;
                lblFacturaTotal.Text = factura.Total.ToString("#,##0.00");
                lblFacturaPago.Text = factura.Pago.ToString("#,##0.00");
                lblFacturaPagoPendiente.Text = factura.PagoPendiente.ToString("#,##0.00");
                lblFacturaSaldo.Text = factura.Saldo.ToString("#,##0.00");
                lblFacturaFecha.Text = AppUtilities.GetFechaEspanol(factura.Fecha);
                lblFacturaFechaTimbrado.Text = factura.FechaTimbrado == null ? "-" : AppUtilities.GetFechaEspanol(factura.FechaTimbrado.Value);
                txbFacturaFechaProgramadaPago.Text = factura.FechaProgramadaPago != null ? factura.FechaProgramadaPago?.ToString(AppConstants.StringFormats.GenericDateFormat) :
                    Factura.GetFechaProgramacionPago(factura)?.ToString(AppConstants.StringFormats.GenericDateFormat);
                txbFacturaFechaProgramadaPago.ReadOnly = factura.Pagada || factura.Cancelado;

                return true;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar abrir la factura"));
            }

            return false;
        }

        private bool SaveFactura()
        {
            Factura factura;

            try
            {
                factura = new Factura(FacturaID);
                if (factura == null || factura.NotSet)
                    return false;

                factura.VendedorID = Convert.ToInt32(ddlVendedor.SelectedValue);
                factura.VendedorNombre = factura.Vendedor.Nombre;
                factura.OrdenCompraFolio = txbFacturaOrdenCompra.Text;
                factura.FechaProgramadaPago = string.IsNullOrEmpty(txbFacturaFechaProgramadaPago.Text) ? null : (DateTime?)Convert.ToDateTime(txbFacturaFechaProgramadaPago.Text);
                factura.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                lblErrorMessageFactura.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar la fecha de programación de pago");
            }

            return false;
        }

        private void VerFactura(int id)
        {
            Response.Write(string.Format("<script>window.open('factura.aspx?id={0}');</script>", id));
        }
        #endregion
    }
}