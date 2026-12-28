using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.BuscadoresControls
{
    public partial class BuscarProveedorContacto : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler AgregarNuevo;
        #endregion

        #region Private Properties
        private int ProveedorID
        {
            get => (int)(ViewState["ProveedorID"] ?? -1);
            set => ViewState.Add("ProveedorID", value);
        }
        #endregion

        #region Public Properties
        public int ProveedorContactoID
        {
            get => Convert.ToInt32(ddlContactos.SelectedValue);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            divBusqueda.Visible = false;
        }

        protected void ibtnAbrirBusqueda_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            IniciarBuscador();
            txbBuscar.Focus();
        }

        protected void ibtnAgregar_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            AgregarNuevo?.Invoke(this, EventArgs.Empty);
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar(txbBuscar.Text);
            txbBuscar.Focus();
        }

        protected void repResultados_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;

            switch (e.CommandName)
            {
                case "Seleccionar":
                    id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
                    Seleccionar(id);
                    break;
            }
        }
        #endregion

        #region Private Methods
        private void ReadDataSources()
        {
            ddlContactos.DataSource = ProveedorContacto.GetListByProveedorID(ProveedorID, true);
            ddlContactos.DataBind();
        }

        private void ClearSeleccionado()
        {
            ddlContactos.SelectedIndex = 0;
        }

        private void IniciarBuscador()
        {
            txbBuscar.Text = "";
            divBusqueda.Visible = true;
            divPanelResultados.Visible = false;
            divResultados.Visible = false;
            divNoResultados.Visible = false;
        }

        private void Buscar(string buscar = null)
        {
            // Buscar contactos
            List<ProveedorContacto> encontrados;

            IniciarBuscador();

            encontrados = null;
            buscar = buscar?.Trim();

            if (string.IsNullOrWhiteSpace(buscar))
                encontrados = BuscarTodos();
            else
                encontrados = ProveedorContacto.Buscar(ProveedorContacto.GetListByProveedorID(ProveedorID), buscar);

            if (encontrados != null)
                MostrarResultados(encontrados.OrderBy(c => c.Nombre).ToList());
        }

        private List<ProveedorContacto> BuscarTodos() => ProveedorContacto.GetListByProveedorID(ProveedorID);

        private void MostrarResultados(List<ProveedorContacto> encontrados)
        {
            divPanelResultados.Visible = true;

            if (encontrados.Count > 0)
                divResultados.Visible = true;
            else
                divNoResultados.Visible = true;

            repResultados.DataSource = encontrados;
            repResultados.DataBind();
        }
        #endregion

        #region Public Methods
        public void Inicializar(int proveedorId)
        {
            ProveedorID = proveedorId;
            ReadDataSources();
            ClearSeleccionado();

            repResultados.DataSource = null;
            repResultados.DataBind();
        }

        public void Seleccionar(int id, bool cerrarVentana = true)
        {
            if (ddlContactos.Items.FindByValue(id.ToString()) != null)
                ddlContactos.SelectedValue = id.ToString();
        }
        #endregion
    }
}