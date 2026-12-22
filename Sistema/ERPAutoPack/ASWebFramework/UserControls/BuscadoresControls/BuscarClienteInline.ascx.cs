using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.BuscadoresControls
{
    public partial class BuscarClienteInline : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Cerrado;
        public event EventHandler Seleccionado;
        public event EventHandler Cancelado;
        public event EventHandler NuevoCliente;
        public event EventHandler NoEncontrado;
        public event EventHandler Click;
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
        public string NombreSeleccionado => txbSeleccionado.Text.Trim();
        public bool MostrarNoEncontrado { get; set; }
        public bool BotonAgregar
        {
            get => (bool)(ViewState["BotonAgregar"] ?? false);
            set
            {
                ViewState.Add("BotonAgregar", value);
                ibtnAgregar.Visible = value;
            }
        }
        public bool Enabled
        {
            get => (bool)(ViewState["Enabled"] ?? true);
            set
            {
                ViewState.Add("Enabled", value);
                ibtnAbrirBusqueda.Visible = value;
                ibtnAgregar.Visible = value;
                if (!value)
                    ibtnCancelar.Visible = value;
            }
        }   
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            divBusqueda.Visible = false;
        }

        protected void ibtnAbrirBusqueda_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            Abrir();

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void ibtnAgregar_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            NuevoCliente?.Invoke(this, EventArgs.Empty);
            Cerrar();

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void ibtnCancelar_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearSeleccionado();
            IniciarBuscador();

            Cancelado?.Invoke(this, EventArgs.Empty);
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar(txbBuscar.Text);

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void lbtnCerrar_Click(object sender, EventArgs e)
        {
            Cerrar();

            Click?.Invoke(this, EventArgs.Empty);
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

            Click?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region Private Methods
        private void IniciarBuscador()
        {
            txbBuscar.Text = "";

            ibtnAbrirBusqueda.Visible = Enabled;
            ibtnAgregar.Visible = BotonAgregar && Enabled;
            if (ClienteID == -1)
                ibtnCancelar.Visible = false;

            divBusqueda.Visible = false;
            divResultados.Visible = true;
            divNoResultados.Visible = false;
        }

        private void ClearSeleccionado()
        {
            ClienteID = -1;
            txbSeleccionado.Text = "";
            txbSeleccionado.ReadOnly = true;
            ibtnAgregar.Visible = BotonAgregar && Enabled;
            ibtnCancelar.Visible = false;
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
        #endregion

        #region Public Methods
        public void Inicializar(int empresaId)
        {
            EmpresaID = empresaId;
            ClearSeleccionado();
            IniciarBuscador();
        }

        public void Abrir()
        {
            // Abrir buscador mostrando todos los objetos
            Buscar();
        }

        public void Cerrar(bool seleccionado = false)
        {
            // Cerrar buscador, indicar si se selecciono un objeto

            divBusqueda.Visible = false;

            if (seleccionado)
                Seleccionado?.Invoke(this, EventArgs.Empty);

            Cerrado?.Invoke(this, EventArgs.Empty);
        }

        public void Buscar(string buscar = null)
        {
            // Buscar contactos
            List<Cliente> encontrados;

            IniciarBuscador();

            encontrados = null;
            buscar = buscar != null ? buscar.Trim() : null;

            if (string.IsNullOrWhiteSpace(buscar))
                encontrados = BuscarTodos();
            else
                encontrados = Cliente.Buscar(Cliente.GetList(EmpresaID), buscar);

            if (encontrados != null)
                MostrarResultados(encontrados.OrderBy(c => c.Nombre).ToList());
        }

        public void Seleccionar(int id, bool cerrarVentana = true)
        {
            Cliente seleccionado;

            if (id == -1)
                ClearSeleccionado();
            else
            {
                seleccionado = new Cliente(id);
                ClienteID = seleccionado.ID;
                txbSeleccionado.Text = seleccionado.Nombre;
                ibtnCancelar.Visible = Enabled;
            }

            if (cerrarVentana)
                Cerrar(true);
        }
        #endregion
    }
}