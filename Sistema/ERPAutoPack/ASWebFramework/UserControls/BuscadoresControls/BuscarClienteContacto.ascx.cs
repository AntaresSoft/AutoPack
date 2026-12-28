using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.BuscadoresControls
{
    public partial class BuscarClienteContacto : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler AgregarNuevo;
        #endregion

        #region Private Properties
        private int ClienteID
        {
            get => (int)(ViewState["ClienteID"] ?? -1);
            set => ViewState.Add("ClienteID", value);
        }
        #endregion

        #region Public Properties
        public int ClienteContactoID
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
            ddlContactos.DataSource = ClienteContacto.GetListByClienteID(ClienteID, true);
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
            List<ClienteContacto> encontrados;

            IniciarBuscador();

            encontrados = null;
            buscar = buscar?.Trim();

            if (string.IsNullOrWhiteSpace(buscar))
                encontrados = BuscarTodos();
            else
                encontrados = ClienteContacto.Buscar(ClienteContacto.GetListByClienteID(ClienteID), buscar);

            if (encontrados != null)
                MostrarResultados(encontrados.OrderBy(c => c.Nombre).ToList());
        }

        private List<ClienteContacto> BuscarTodos() => ClienteContacto.GetListByClienteID(ClienteID);

        private void MostrarResultados(List<ClienteContacto> encontrados)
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
        public void Inicializar(int clienteId)
        {
            ClienteID = clienteId;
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