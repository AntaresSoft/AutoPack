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
    public partial class productos : System.Web.UI.Page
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
                ReadProductos();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            ProductoControl.Add(EmpresaID);
        }

        protected void btnReporte_Click(object sender, EventArgs e)
        {
            GeneradorReportesControl.Abrir("Productos", "Reporte de Productos");
        }

        protected void ProductoControl_Updated(object sender, EventArgs e)
        {
            ReadProductos();
        }

        protected void ASPanelAbrirBuscar_Abrir(object sender, EventArgs e)
        {
            OpenProducto(ASPanelAbrirBuscar.TextoAbrir);
        }

        protected void ASPanelAbrirBuscar_Buscar(object sender, EventArgs e)
        {
            ReadProductos();
        }

        protected void lbtnAplicarFiltros_Click(object sender, EventArgs e)
        {
            ReadProductos();
        }

        protected void lbtnCancelarFiltros_Click(object sender, EventArgs e)
        {
            rbtnlFiltroInventario.SelectedIndex = 0;
            ReadProductos();
        }

        protected void ASPageControl_PageChanged(object sender, EventArgs e)
        {
            ReadProductos(false);
        }

        protected void dlstProductos_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    ProductoControl.Edit(id);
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

        private List<Producto> ReadProductos(bool refresh = true)
        {
            List<Producto> productos;

            productos = new List<Producto>();
            try
            {
                productos = Producto.GetList(EmpresaID, false).OrderBy(p => p.Nombre).ToList();

                // Busqueda
                productos = Producto.Buscar(productos, ASPanelAbrirBuscar.TextoBuscar);

                // Filtros
                if (rbtnlFiltroInventario.SelectedValue == "Inventario")
                    productos = productos.Where(pr => pr.AplicarInventario).ToList();
                else if (rbtnlFiltroInventario.SelectedValue == "NoInventario")
                    productos = productos.Where(pr => !pr.AplicarInventario).ToList();

                ASPageControl.SetDataSource(productos, refresh);
                dlstProductos.DataSource = ASPageControl.DataSource;
                dlstProductos.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer listado de productos/servicios"));
            }

            return productos;
        }

        private void OpenProducto(string codigo)
        {
            Producto producto;

            try
            {
                producto = Producto.GetByCodigo(EmpresaID, codigo);
                if (producto == null || producto.NotSet)
                    throw new ASSafeMessageException("Código de producto/servicio no encontrado");
                else
                    ProductoControl.Edit(producto.ID);
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar abrir producto/servicio por código"));
            }
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                generateReport.Reporte = Reports.GetReporteProductos(ReadProductos(false));
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }
        #endregion
    }
}