using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.inventario
{
    public partial class inventario : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int AlmacenID
        {
            get => (int)(ViewState["AlmacenID"] ?? -1);
            set => ViewState.Add("AlmacenID", value);
        }
        private int LocalidadID => Convert.ToInt32(ddlLocalidades.SelectedValue);
        private int ConsultaAlmacenID
        {
            get => (int)(ViewState["ConsultaAlmacenID"] ?? -1);
            set => ViewState.Add("ConsultaAlmacenID", value);
        }
        private int ConsultaLocalidadID
        {
            get => (int)(ViewState["ConsultaLocalidadID"] ?? -1);
            set => ViewState.Add("ConsultaLocalidadID", value);
        }
        private int ConsultaProductoID
        {
            get => (int)(ViewState["ConsultaProductoID"] ?? -1);
            set => ViewState.Add("ConsultaProductoID", value);
        }
        private int ConsultaUnidadMedidaID
        {
            get => (int)(ViewState["ConsultaUnidadMedidaID"] ?? -1);
            set => ViewState.Add("ConsultaUnidadMedidaID", value);
        }
        private int ProductoID
        {
            get => (int)(ViewState["ProductoID"] ?? -1);
            set => ViewState.Add("ProductoID", value);
        }
        private int ExistenciaCostoID
        {
            get => (int)(ViewState["ExistenciaCostoID"] ?? -1);
            set => ViewState.Add("ExistenciaCostoID", value);
        }
        private bool AjusteInventario
        {
            get => (bool)(ViewState["AjusteInventario"] ?? false);
            set => ViewState.Add("AjusteInventario", value);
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
                ReadInventario();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnImportar_Click(object sender, EventArgs e)
        {
            Response.Redirect(FrameworkUtilities.SetReturnUrl(string.Format("/options/importar.aspx?tipo={0}", Importar.TiposImportacion.Inventario.ToString())));
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ReadInventario();
            if (ProductoID != -1 && divExistenciaCostos.Visible)
                GetHistorialCostos();
        }

        protected void btnReporte_Click(object sender, EventArgs e)
        {
            GeneradorReportesControl.Abrir("Inventario", "Reporte de Inventario");
        }

        protected void rbtnlConsultaPor_SelectedIndexChanged(object sender, EventArgs e)
        {
            divConsultaAlmacen.Visible = rbtnlConsultaPor.SelectedValue == "Almacen";
            pnlConsultaProducto.Visible = rbtnlConsultaPor.SelectedValue == "Producto";
            divExistenciaCostos.Visible = rbtnlConsultaPor.SelectedValue == "Producto" && ProductoID != -1;

            ReadInventario();
        }

        protected void ddlAlmacenes_SelectedIndexChanged(object sender, EventArgs e)
        {
            AlmacenID = Convert.ToInt32(ddlAlmacenes.SelectedValue);
            ReadDataSorcesLocalidades();
            ReadInventario();
        }

        protected void ddlLocalidades_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReadInventario();
        }

        protected void btnConsultarProducto_Click(object sender, EventArgs e)
        {
            divProductoInfo.Visible = false;
            divExistenciaCostos.Visible = false;
            divExistenciaCostosLista.Visible = false;

            if (BuscarProducto(txbProductoCodigo.Text))
            {
                divProductoInfo.Visible = true;
                divExistenciaCostos.Visible = true;
                ReadInventario();
            }

            txbProductoCodigo.Text = "";
            txbProductoCodigo.Focus();
        }

        protected void ASPageControl_PageChanged(object sender, EventArgs e)
        {
            ReadInventario(false);
        }

        protected void dlstInventario_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int almacenId, localidadId, productoId;

            almacenId = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldAlmacenID")).Value);
            localidadId = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldLocalidadID")).Value);
            productoId = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldProductoID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    OpenConsultaLocalidad(almacenId, localidadId, productoId);
                    break;
            }
        }

        protected void btnVerExistenciaCostos_Click(object sender, EventArgs e)
        {
            divExistenciaCostosLista.Visible = false;
            if (GetHistorialCostos())
                divExistenciaCostosLista.Visible = true;
        }

        protected void ASPageControlHistorialCostos_PageChanged(object sender, EventArgs e)
        {
            divExistenciaCostosLista.Visible = false;
            if (GetHistorialCostos(false))
                divExistenciaCostosLista.Visible = true;
        }

        protected void dlstExistenciaCostos_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int existenciaCostoId;

            existenciaCostoId = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldExistenciaCostoID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    if (OpenAjusteExistenciaCosto(existenciaCostoId))
                        pnlAjusteInventario.Visible = true;
                    break;
            }
        }

        #region Ajustes
        protected void btnAjusteConsulta_Click(object sender, EventArgs e)
        {
            AjusteInventario = true;

            pnlConsulta.Visible = true;
            pnlAjusteInventario.Visible = true;
            lblAjusteCantidadActual.Text = lblConsultaCantidad.Text;
            lblAjusteUnidadMedidaActual.Text = lblConsultaUnidadMedida.Text;
            lblAjusteUnidadMedida.Text = lblConsultaUnidadMedida.Text;
            txbAjusteCantidad.Text = lblConsultaCantidad.Text;
            txbAjusteCantidad.Focus();
        }

        protected void btnAplicarAjuste_Click(object sender, EventArgs e)
        {
            if (AjusteInventario)
                if (AplicarAjuste(ConsultaAlmacenID, ConsultaLocalidadID, ConsultaProductoID, Convert.ToDouble(txbAjusteCantidad.Text), ConsultaUnidadMedidaID))
                {
                    MessageBox.ShowDialog("AjusteRealizado", "El ajuste ha sido aplicado");
                    ReadInventario();
                    OpenConsultaLocalidad(ConsultaAlmacenID, ConsultaLocalidadID, ConsultaProductoID);
                }
                else
                {
                    pnlConsulta.Visible = true;
                    pnlAjusteInventario.Visible = true;
                }
            else
            {
                if (AplicarAjusteExistenciaCosto(ExistenciaCostoID, Convert.ToDouble(txbAjusteCantidad.Text)))
                {
                    MessageBox.ShowDialog("AjusteCostoRealizado", "El ajuste ha sido aplicado");
                    GetHistorialCostos();
                }
                else
                {
                    pnlAjusteInventario.Visible = true;
                }
            }
        }

        protected void btnAjusteCancelar_Click(object sender, EventArgs e)
        {
            if (AjusteInventario)
                pnlConsulta.Visible = true;
        }
        #endregion

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "ProductoNoEncontrado":
                        txbProductoCodigo.Focus();
                        break;
                    case "AjusteRealizado":
                        pnlConsulta.Visible = true;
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
            lblErrorMessageConsulta.Text = "";
            lblErrorMessageAjuste.Text = "";
            lblErrorMessageExistenciaCostos.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlConsulta.Visible = false;
                pnlAjusteInventario.Visible = false;
            }
        }

        private void ReadDataSources()
        {
            List<Almacen> almacenes;

            try
            {
                almacenes = Almacen.GetList(EmpresaID, true, true).OrderBy(a => a.Nombre).ToList();
                almacenes.Insert(1, new Almacen { ID = -2, Nombre = "Todos los almacenes" });
                ddlAlmacenes.DataSource = almacenes;
                ddlAlmacenes.DataBind();

                AlmacenID = -1;
                ReadDataSorcesLocalidades();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }
        private void ReadDataSorcesLocalidades()
        {
            List<Localidad> localidades;

            try
            {
                localidades = Localidad.GetListByAlmacen(AlmacenID).OrderBy(l => l.Codigo).ToList();
                if (AlmacenID != -1)
                    localidades.Insert(0, new Localidad { ID = -2, Nombre = "Todas las localidades" });
                if (AlmacenID != -1 && AlmacenID != -2)
                    localidades.Insert(1, new Localidad { ID = -1, Nombre = "Sin localidad" });
                ddlLocalidades.DataSource = localidades;
                ddlLocalidades.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private List<Views.InventarioVistas.Inventario> ReadInventario(bool refresh = true)
        {
            List<Views.InventarioVistas.Inventario> inventario;

            inventario = null;
            try
            {
                if (rbtnlConsultaPor.SelectedValue == "Almacen" && AlmacenID != -1)
                    if (AlmacenID == -2)
                        inventario = Views.InventarioVistas.GetInventario(EmpresaID).OrderBy(i => i.ProductoCodigo).ToList();
                    else if (LocalidadID == -2)
                        inventario = Views.InventarioVistas.GetInventario(EmpresaID, AlmacenID).OrderBy(i => i.ProductoCodigo).ToList();
                    else
                        inventario = Views.InventarioVistas.GetInventario(EmpresaID, AlmacenID, LocalidadID).OrderBy(i => i.ProductoCodigo).ToList();
                else if (rbtnlConsultaPor.SelectedValue == "Producto" && ProductoID != -1)
                    inventario = Views.InventarioVistas.GetInventarioProducto(ProductoID).OrderBy(i => i.Almacen).ThenBy(i => i.Localidad).ToList();
                else
                    inventario = new List<Views.InventarioVistas.Inventario>();

                ASPageControl.SetDataSource(inventario, refresh);
                dlstInventario.DataSource = ASPageControl.DataSource;
                dlstInventario.DataBind();

                if (rbtnlConsultaPor.SelectedValue == "Producto" && ProductoID != -1)
                {
                    repProductoCantidad.DataSource = inventario.GroupBy(i => i.UnidadMedida).Select(i => new { UM = i.Key, Cantidad = i.Sum(c => c.Cantidad) });
                    repProductoCantidad.DataBind();
                }
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener el inventario"));
            }

            return inventario;
        }

        private bool GetHistorialCostos(bool refresh = true)
        {
            try
            {
                ASPageControlHistorialCostos.SetDataSource(Views.InventarioVistas.GetProductoHistorialCostos(ProductoID, true).OrderBy(hist => hist.Fecha).ToList(),
                    refresh);
                dlstExistenciaCostos.DataSource = ASPageControlHistorialCostos.DataSource;
                dlstExistenciaCostos.DataBind();

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageExistenciaCostos.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer la existencia por costos");
            }

            return false;
        }

        private bool BuscarProducto(string codigo)
        {
            Producto producto;

            if (string.IsNullOrWhiteSpace(codigo))
            {
                ProductoID = -1;
                return false;
            }
            try
            {
                producto = Producto.GetByCodigo(EmpresaID, codigo);
                if (producto == null || producto.NotSet)
                {
                    ProductoID = -1;
                    MessageBox.ShowDialog("ProductoNoEncontrado", "Código no encontrado", icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
                    return false;
                }
                else if (!producto.AplicarInventario)
                {
                    ProductoID = -1;
                    MessageBox.ShowDialog("ProductoNoEncontrado", "Producto/Servicio seleccionado no aplica inventario", icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
                    return false;
                }

                ProductoID = producto.ID;
                lblProductoCodigo.Text = producto.Codigo;
                lblProductoNombre.Text = producto.Nombre;
                lblProductoUM.Text = producto.UnidadMedidaSalida.Abreviacion;

                return true;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar buscar producto"));
            }

            return false;
        }

        private void OpenConsultaLocalidad(int almacenId, int localidadId, int productoId)
        {
            Almacen almacen;
            Localidad localidad;
            Producto producto;
            List<Existencia> existencias;

            try
            {
                almacen = null;
                localidad = null;

                if (almacenId == -1 && localidadId == -1 || productoId == -1)
                    return;

                almacen = new Almacen(almacenId);
                if (almacen == null || almacen.NotSet)
                    return;
                if (localidadId != -1)
                {
                    localidad = new Localidad(localidadId);
                    if (localidad == null || localidad.NotSet)
                        return;
                }
                producto = new Producto(productoId);
                if (producto == null || producto.NotSet)
                    return;

                if (localidadId == -1)
                    existencias = Existencia.GetExistenciaProducto(producto.ID, almacenId, -1)
                    .Where(e => e.LocalidadID == -1 && e.UnidadMedidaID == producto.UnidadMedidaSalidaID).ToList();
                else
                    existencias = Existencia.GetExistenciaProducto(producto.ID, localidad.AlmacenID, localidad.ID)
                        .Where(e => e.UnidadMedidaID == producto.UnidadMedidaSalidaID).ToList();

                ConsultaAlmacenID = almacen.ID;
                ConsultaLocalidadID = localidad == null ? -1 : localidad.ID;
                ConsultaProductoID = producto.ID;
                ConsultaUnidadMedidaID = producto.UnidadMedidaSalidaID;

                lblConsultaAlmacen.Text = almacen.Nombre;
                lblConsultaLocalidad.Text = localidad?.Codigo ?? "-";
                lblConsultaProductoCodigo.Text = producto.Codigo;
                lblConsultaProductoNombre.Text = producto.Nombre;
                lblConsultaCantidad.Text = existencias.Sum(e => e.Cantidad).ToString("#,##0.##");
                lblConsultaUnidadMedida.Text = producto.UnidadMedidaSalida.Abreviacion;

                pnlConsulta.Visible = true;
                btnAjusteConsulta.Visible = Security.GetPermission(LocalConstants.SecuritySpecialOptions.InventarioAjustes);
                //&& !ConteoCiclico.IsLocalidadBloqueada(localidad.ID);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar consultar la localidad"));
            }
        }

        private bool AplicarAjuste(int almacenId, int localidadId, int productoId, double cantidad, int unidadMedidaId)
        {
            try
            {
                if (localidadId == -1)
                    ASInventarios.AddAjuste(
                        new Producto(productoId),
                        new Almacen(almacenId),
                        cantidad,
                        unidadMedidaId,
                        UserInfo.Username);
                else
                    ASInventarios.AddAjuste(
                        new Producto(productoId),
                        new Localidad(localidadId),
                        cantidad,
                        unidadMedidaId,
                        UserInfo.Username);

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageAjuste.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar aplicar ajuste al inventario");
            }

            return false;
        }

        private bool OpenAjusteExistenciaCosto(int existenciaCostoId)
        {
            ExistenciaCosto existenciaCosto;

            ExistenciaCostoID = -1;
            try
            {
                existenciaCosto = new ExistenciaCosto(existenciaCostoId);

                AjusteInventario = false;
                ExistenciaCostoID = existenciaCosto.ID;
                lblAjusteCantidadActual.Text = existenciaCosto.Cantidad.ToString("#,##0.##");
                lblAjusteUnidadMedidaActual.Text = existenciaCosto.Existencia.UnidadMedida.Abreviacion;
                lblAjusteUnidadMedida.Text = existenciaCosto.Existencia.UnidadMedida.Abreviacion;
                txbAjusteCantidad.Text = existenciaCosto.Cantidad.ToString("#,##0.##");
                txbAjusteCantidad.Focus();

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageExistenciaCostos.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer existencia");
            }

            return false;
        }

        private bool AplicarAjusteExistenciaCosto(int existenciaCostoId, double cantidad)
        {
            ExistenciaCosto existenciaCosto;

            try
            {
                existenciaCosto = new ExistenciaCosto(existenciaCostoId);
                existenciaCosto.Cantidad = cantidad;
                existenciaCosto.Save();

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageAjuste.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar aplicar ajuste al inventario de costo");
            }

            return false;
        }

        private void Reporte(GenerateReportEventArgs generateReport)
        {
            try
            {
                generateReport.Reporte = Reports.GetReporteInventario(ReadInventario(false));
            }
            catch (Exception e)
            {
                generateReport.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar reporte"));
            }
        }
        #endregion
    }
}