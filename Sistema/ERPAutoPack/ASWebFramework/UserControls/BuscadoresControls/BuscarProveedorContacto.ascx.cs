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
        public event EventHandler Cerrado;
        public event EventHandler Seleccionado;
        public event EventHandler NoEncontrado;
        #endregion

        #region Private Properties
        private int ProveedorID
        {
            get => (int)(ViewState["ProveedorID"] ?? -1);
            set => ViewState.Add("ProveedorID", value);
        }
        private int PrevSeleccionadoID
        {
            get => (int)(ViewState["PrevSeleccionadoID"] ?? -1);
            set => ViewState.Add("PrevSeleccionadoID", value);
        }
        #endregion

        #region Public Properties
        public int ProveedorContactoID
        {
            get => (int)(ViewState["ProveedorContactoID"] ?? -1);
            set => ViewState.Add("ProveedorContactoID", value);
        }
        public bool Nuevo
        {
            get => (bool)(ViewState["Nuevo"] ?? false);
            set => ViewState.Add("Nuevo", value);
        }
        public string NombreSeleccionado => txbSeleccionado.Text.Trim();
        public bool MostrarNoEncontrado { get; set; }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            divBusqueda.Visible = false;
        }

        protected void ibtnAbrirBusqueda_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            Abrir();
        }

        protected void ibtnAgregar_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            Agregar();
        }

        protected void ibtnCancelar_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearSeleccionado();
            if (Nuevo && PrevSeleccionadoID != -1)
                Seleccionar(PrevSeleccionadoID, false);
            else
                PrevSeleccionadoID = -1;
            IniciarBuscador();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar(txbBuscar.Text);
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
        private void IniciarBuscador()
        {
            Nuevo = false;

            txbBuscar.Text = "";

            ibtnAbrirBusqueda.Visible = true;
            ibtnAgregar.Visible = true;
            if (ProveedorContactoID == -1)
                ibtnCancelar.Visible = false;

            divBusqueda.Visible = false;
            divResultados.Visible = true;
            divNoResultados.Visible = false;
        }

        private void ClearSeleccionado()
        {
            ProveedorContactoID = -1;
            txbSeleccionado.Text = "";
            txbSeleccionado.ReadOnly = true;
        }

        private List<ProveedorContacto> BuscarTodos()
        {
            // Regresar lista de todos los objetos;

            return ProveedorContacto.GetListByProveedorID(ProveedorID);
        }

        private void MostrarResultados(List<ProveedorContacto> encontrados)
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
        public void Inicializar(int proveedorId)
        {
            ProveedorID = proveedorId;
            ClearSeleccionado();
            PrevSeleccionadoID = -1;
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
            List<ProveedorContacto> encontrados;

            IniciarBuscador();

            encontrados = null;
            buscar = buscar != null ? buscar.Trim() : null;

            if (string.IsNullOrWhiteSpace(buscar))
                encontrados = BuscarTodos();
            else
                encontrados = ProveedorContacto.Buscar(ProveedorContacto.GetListByProveedorID(ProveedorID), buscar);

            if (encontrados != null)
                MostrarResultados(encontrados.OrderBy(c => c.Contacto).ToList());
        }

        public void Agregar(bool addOnly = false)
        {
            ClearSeleccionado();
            IniciarBuscador();

            Nuevo = true;
            txbSeleccionado.Text = "";
            txbSeleccionado.ReadOnly = false;
            txbSeleccionado.Focus();

            ibtnAbrirBusqueda.Visible = false;
            ibtnAgregar.Visible = false;
            ibtnCancelar.Visible = !addOnly;
        }

        public void Seleccionar(int id, bool cerrarVentana = true)
        {
            ProveedorContacto seleccionado;

            if (id == -1)
                ClearSeleccionado();
            else
            {
                seleccionado = new ProveedorContacto(id);
                ProveedorContactoID = seleccionado.ID;
                txbSeleccionado.Text = seleccionado.Contacto;
                ibtnCancelar.Visible = true;
            }
            PrevSeleccionadoID = id;

            if (cerrarVentana)
                Cerrar(true);
        }
        #endregion
    }
}