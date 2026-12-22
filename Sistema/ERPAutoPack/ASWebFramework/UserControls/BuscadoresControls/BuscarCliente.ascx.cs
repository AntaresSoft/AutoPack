using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.BuscadoresControls
{
    public partial class BuscarCliente : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Cerrado;
        public event EventHandler Seleccionado;
        public event EventHandler NuevoCliente;
        public event EventHandler NoEncontrado;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        #endregion

        #region Public Properties
        public int ClienteID
        {
            get => (int)(ViewState["ClienteID"] ?? -1);
            set => ViewState.Add("ClienteID", value);
        }
        public bool MostrarNoEncontrado { get; set; }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            divBusqueda.Visible = false;
        }

        protected void lbtnNuevoCliente_Click(object sender, EventArgs e)
        {
            NuevoCliente?.Invoke(this, EventArgs.Empty);
            Cerrar(throwCerradoEvent: false);
        }

        protected void lbtnCerrar_Click(object sender, EventArgs e)
        {
            Cerrar();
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
        private void Iniciar(int empresa_id)
        {
            EmpresaID = empresa_id;
            ClienteID = -1;

            divBusqueda.Visible = false;
            divResultados.Visible = true;
            divNoResultados.Visible = false;
        }

        private List<Cliente> BuscarTodos()
        {
            // Regresar lista de todos los objetos;

            return Cliente.GetList(EmpresaID);
        }

        private void MostrarResultados(List<Cliente> encontrados)
        {
            MostrarNoEncontrado = true;
            if (encontrados.Count == 0)
            {
                divResultados.Visible = false;
                divNoResultados.Visible = true;

                NoEncontrado?.Invoke(this, EventArgs.Empty);
            }

            repResultados.DataSource = encontrados;
            repResultados.DataBind();

            if (encontrados.Count > 0 || MostrarNoEncontrado)
                divBusqueda.Visible = true;
        }

        private void Seleccionar(int id)
        {
            ClienteID = id;
            Cerrar(true);
        }
        #endregion

        #region Public Methods
        public void Abrir(int empresa_id)
        {
            // Abrir buscador mostrando todos los objetos

            Buscar(empresa_id);
        }

        public void Cerrar(bool seleccionado = false, bool throwCerradoEvent = true)
        {
            // Cerrar buscador, indicar si se selecciono un objeto

            divBusqueda.Visible = false;

            if (seleccionado)
                Seleccionado?.Invoke(this, EventArgs.Empty);

            if (throwCerradoEvent)
                Cerrado?.Invoke(this, EventArgs.Empty);
        }

        public void Buscar(int empresa_id, string buscar = null)
        {
            // Buscar clientes
            List<Cliente> encontrados;

            Iniciar(empresa_id);

            encontrados = null;
            buscar = buscar != null ? buscar.Trim() : null;

            if (string.IsNullOrWhiteSpace(buscar))
                encontrados = BuscarTodos();
            else
                encontrados = Cliente.Buscar(Cliente.GetList(EmpresaID), buscar);

            if (encontrados != null)
                MostrarResultados(encontrados.OrderBy(c => c.Nombre).ToList());
        }
        #endregion
    }
}