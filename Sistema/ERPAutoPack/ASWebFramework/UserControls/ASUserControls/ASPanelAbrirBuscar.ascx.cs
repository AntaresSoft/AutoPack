using System;

namespace ASWebFramework.UserControls.ASUserControls
{
    public partial class ASPanelAbrirBuscar : System.Web.UI.UserControl
    {
        #region Enumerators
        public enum TiposPanel { Abrir, Buscador, AbrirBuscador }
        #endregion

        #region Event Handlers
        public event EventHandler Buscar;
        public event EventHandler Abrir;
        public event EventHandler Todos;
        #endregion

        #region Public Properties
        public string TextoAbrir => hfldAbrir.Value;
        public string TextoBuscar => hfldBuscar.Value;
        public TiposPanel TipoPanel
        {
            set
            {
                switch (value)
                {
                    case TiposPanel.Abrir:
                        divAbrir.Visible = true;
                        divBuscar.Visible = false;
                        break;
                    case TiposPanel.Buscador:
                        divAbrir.Visible = false;
                        divBuscar.Visible = true;
                        break;
                    case TiposPanel.AbrirBuscador:
                        divBuscar.Visible = true;
                        divAbrir.Visible = true;
                        break;
                }
            }
        }
        public bool BotonTodos
        {
            set => btnTodos.Visible = value;
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!divAbrir.Visible && !divBuscar.Visible)
                TipoPanel = TiposPanel.Buscador;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            SetBusqueda(txbBuscar.Text);
            txbBuscar.Text = "";
            txbBuscar.Focus();

            Buscar?.Invoke(this, EventArgs.Empty);
        }

        protected void btnTodos_Click(object sender, EventArgs e)
        {
            SetBusqueda("");
            txbBuscar.Text = "";
            txbBuscar.Focus();

            if (Todos != null)
                Todos(this, EventArgs.Empty);
            else
                Buscar?.Invoke(this, EventArgs.Empty);
        }

        protected void btnAbrir_Click(object sender, EventArgs e)
        {
            hfldAbrir.Value = txbAbrir.Text.Trim();
            txbAbrir.Text = "";
            txbAbrir.Focus();

            Abrir?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public void SetBusqueda(string buscar)
        {
            buscar = buscar.Trim();
            lblBusquedaTexto.Text = buscar;
            divBusquedaTexto.Visible = !String.IsNullOrEmpty(buscar);
            hfldBuscar.Value = buscar.ToLower();
        }
        #endregion
    }
}