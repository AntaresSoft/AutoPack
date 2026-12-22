using AntaresSoft.CatalogosSAT;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.BuscadoresControls
{
    public partial class BuscarUnidadMedidaSAT : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Cerrado;
        public event EventHandler Seleccionado;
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
        public string ClaveUnidad
        {
            get => ViewState["ClaveUnidad"] as string;
            set => ViewState.Add("ClaveUnidad", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txbBuscar.Text != "")
            {
                Buscar(txbBuscar.Text);
                btnTodos.Text = "Agregados";
            }

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnTodos_Click(object sender, EventArgs e)
        {
            if (btnTodos.Text == "Todos")
            {
                Buscar();
                btnTodos.Text = "Agregados";
            }
            else
            {
                MostrarAgregados();
                btnTodos.Text = "Todos";
            }

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void lbtnCerrar_Click(object sender, EventArgs e)
        {
            Cerrar();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void repResultados_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string clave;

            switch (e.CommandName)
            {
                case "Seleccionar":
                    clave = ((HiddenField)e.Item.FindControl("hfldClave")).Value;
                    Seleccionar(clave);
                    break;
            }
        }
        #endregion

        #region Private Methods
        private void Iniciar(int empresa_id)
        {
            EmpresaID = empresa_id;
            ClaveUnidad = "";

            txbBuscar.Text = "";
            divBusqueda.Visible = false;
            divResultados.Visible = false;
            divNoResultados.Visible = false;
            btnTodos.Text = "Todos";
        }

        private void MostrarAgregados()
        {
            List<EmpresaSatClave> satClaves;

            satClaves = EmpresaSatClave.GetListByEmpresaID(EmpresaID, EmpresaSatClave.TipoCatalogo.UnidadMedida);
            if (satClaves.Count > 0)
            {
                repResultados.DataSource = satClaves;
                repResultados.DataBind();

                divResultados.Visible = true;
            }
        }

        private void Buscar(string buscar = null)
        {
            CatClaveUnidad unidad;
            List<CatalogoSAT> encontrados;

            encontrados = null;
            buscar = buscar != null ? buscar.Trim().ToUpper() : null;

            if (String.IsNullOrEmpty(buscar))
                encontrados = BuscarTodos();
            else
            {
                unidad = (CatClaveUnidad)CatClaveUnidad.GetCatalogo().GetByClave(buscar);
                if (unidad != null)
                    Seleccionar(unidad.Clave);
                else
                {
                    encontrados = CatClaveUnidad.GetCatalogo().FindAll(u => u.Clave.ToUpper().Contains(buscar) || u.Descripcion.ToUpper().Contains(buscar)).OrderBy(u => u.Descripcion).ToList();
                }
            }
            if (encontrados != null)
                MostrarResultados(encontrados);
        }

        private List<CatalogoSAT> BuscarTodos()
        {
            return CatClaveUnidad.GetCatalogo().OrderBy(m => m.Descripcion).ToList();
        }

        private void MostrarResultados(List<CatalogoSAT> encontrados)
        {
            if (encontrados.Count == 0)
            {
                divResultados.Visible = false;
                divNoResultados.Visible = true;
            }

            repResultados.DataSource = encontrados;
            repResultados.DataBind();

            divResultados.Visible = true;
        }

        private void Seleccionar(string clave)
        {
            ClaveUnidad = clave;
            EmpresaSatClave.AgregarClave(EmpresaID, EmpresaSatClave.TipoCatalogo.UnidadMedida, clave);

            Cerrar(true);
        }
        #endregion

        #region Public Methods
        public void Abrir(int empresa_id)
        {
            Iniciar(empresa_id);
            divBusqueda.Visible = true;
            MostrarAgregados();
        }

        public void Cerrar(bool seleccionado = false)
        {
            divBusqueda.Visible = false;

            if (seleccionado)
            {
                if (Seleccionado != null)
                    Seleccionado(this, EventArgs.Empty);
            }
            else
                if (Cerrado != null)
                Cerrado(this, EventArgs.Empty);
        }
        #endregion
    }
}