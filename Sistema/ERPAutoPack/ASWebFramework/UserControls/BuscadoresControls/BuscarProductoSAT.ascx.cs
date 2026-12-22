using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.BuscadoresControls
{
    public partial class BuscarProductoSAT : System.Web.UI.UserControl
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
        private string Busqueda
        {
            get => ViewState["Busqueda"] as string;
            set => ViewState.Add("Busqueda", value);
        }
        #endregion

        #region Public Properties
        public bool MostrarNoEncontrado { get; set; }
        public string ClaveProdServClave
        {
            get => ViewState["ClaveProdServClave"] as string;
            set => ViewState.Add("ClaveProdServClave", value);
        }
        public string ClaveUnidad
        {
            get => ViewState["ClaveUnidad"] as string;
            set => ViewState.Add("ClaveUnidad", value);
        }
        public string Valor
        {
            get => ViewState["Valor"] as string;
            set => ViewState.Add("Valor", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            HidePanels();
            if (!IsPostBack)
                ReadDataSources();
        }

        protected void lbtnCerrar_Click(object sender, EventArgs e)
        {
            Click?.Invoke(this, EventArgs.Empty);
            Cerrar();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Busqueda = txbBuscar.Text;
            MostrarAgregados();

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnTodos_Click(object sender, EventArgs e)
        {
            Abrir(EmpresaID);

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void lbtnBuscarCatalogo_Click(object sender, EventArgs e)
        {
            Iniciar(EmpresaID);
            divBusqueda.Visible = true;
            pnlBuscar.Visible = false;
            divAgregarCatalogoSAT.Visible = true;
            divCatalogoSAT.Visible = false;
            lbtnBuscarCatalogo.Visible = false;
            lbtnMostrarAgregados.Visible = true;

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void lbtnMostrarAgregados_Click(object sender, EventArgs e)
        {
            Iniciar(EmpresaID);
            divBusqueda.Visible = true;
            pnlBuscar.Visible = true;
            divAgregarCatalogoSAT.Visible = false;
            if (!MostrarAgregados())
                divNoResultados.Visible = true;
            lbtnBuscarCatalogo.Visible = true;
            lbtnMostrarAgregados.Visible = false;

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void ddlTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            divDivision.Visible = true;
            divClase.Visible = false;
            divCatalogoSAT.Visible = false;
            divNoResultados.Visible = false;
            ASPageControl.Visible = false;
            txbBuscarSAT.Text = "";

            ddlClase.DataSource = CatClaveProdServDB.GetListaClase("0");
            ddlClase.DataBind();
            ddlDivision.DataSource = CatClaveProdServDB.GetListaDivision(ddlTipo.SelectedValue);
            ddlDivision.DataBind();

            if (ddlTipo.SelectedIndex == 0)
                divDivision.Visible = false;

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void ddlDivision_SelectedIndexChanged(object sender, EventArgs e)
        {
            divClase.Visible = true;
            divCatalogoSAT.Visible = false;
            divNoResultados.Visible = false;
            ASPageControl.Visible = false;
            txbBuscarSAT.Text = "";

            ddlClase.DataSource = CatClaveProdServDB.GetListaClase(ddlDivision.SelectedValue);
            ddlClase.DataBind();

            if (ddlDivision.SelectedValue == "00")
                divClase.Visible = false;

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void ddlClase_SelectedIndexChanged(object sender, EventArgs e)
        {
            divCatalogoSAT.Visible = false;
            divNoResultados.Visible = false;
            ASPageControl.Visible = false;
            txbBuscarSAT.Text = "";

            if (ddlClase.SelectedValue != "000000")
                BuscarCatClaveProdServ();

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnBuscarSAT_Click(object sender, EventArgs e)
        {
            txbBuscarSAT.Text = txbBuscarSAT.Text.Trim();
            if (txbBuscarSAT.Text != "" && txbBuscarSAT.Text.Length <= 3)
                lblErrorMessage.Text = "Ingrese más de 3 caracteres para buscar";
            else
                BuscarCatClaveProdServ(txbBuscarSAT.Text);

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void ASPageControl_PageChanged(object o, EventArgs e)
        {
            BuscarCatClaveProdServ(txbBuscarSAT.Text, false);

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void repClaveProdServBuscar_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string clave;

            switch (e.CommandName)
            {
                case "Seleccionar":
                    clave = ((HiddenField)e.Item.FindControl("hfldClaveProdServClave")).Value;
                    SeleccionarCatClaveProdServ(clave);
                    break;
            }

            Click?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessage.Text = "";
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
                ddlTipo.DataSource = CatClaveProdServDB.GetListaTipo();
                ddlTipo.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
            }
        }

        private void Iniciar(int empresa_id)
        {
            EmpresaID = empresa_id;
            Busqueda = "";
            ClaveProdServClave = "";
            ClaveUnidad = "";

            txbBuscar.Text = "";
            divBusqueda.Visible = false;
            pnlBuscar.Visible = true;
            divAgregarCatalogoSAT.Visible = true;
            divDivision.Visible = false;
            divClase.Visible = false;
            divCatalogoSAT.Visible = false;
            divNoResultados.Visible = false;
            lbtnBuscarCatalogo.Visible = false;
            lbtnMostrarAgregados.Visible = false;

            ASPageControl.Visible = false;

            txbBuscarSAT.Text = "";
            ddlTipo.SelectedIndex = 0;
        }

        private bool MostrarAgregados()
        {
            List<EmpresaSatClave> satClaves;

            satClaves = EmpresaSatClave.GetListByEmpresaID(EmpresaID, EmpresaSatClave.TipoCatalogo.ProductoServicio);
            if (satClaves.Count > 0 || !string.IsNullOrEmpty(Busqueda))
            {
                if (!string.IsNullOrEmpty(Busqueda))
                    satClaves = satClaves.Where(cve => cve.Clave.ToLower().Contains(Busqueda) || cve.Descripcion.ToLower().Contains(Busqueda)).ToList();

                repClaveProdServBuscar.DataSource = satClaves;
                repClaveProdServBuscar.DataBind();

                ASPageControl.Visible = true;
                divCatalogoSAT.Visible = true;

                return true;
            }

            return false;
        }

        private void BuscarCatClaveProdServ(string buscar = null, bool refresh = true)
        {
            List<CatClaveProdServDB> productosEncontrados;

            buscar = buscar != null ? buscar.Trim().ToUpper() : null;

            // Obtener lista de todos los productos/servicios del catalogo del SAT
            productosEncontrados = BuscarTodosCatalogoSAT();

            // Filtrar encontrados por las opciones seleccionadas
            if (ddlTipo.SelectedValue != "00")
                if (ddlDivision.SelectedValue == "00")
                    productosEncontrados = productosEncontrados.FindAll(p => p.Clave == "01010101" || p.Tipo == ddlTipo.SelectedValue);
                else if (ddlClase.SelectedValue == "000000")
                    productosEncontrados = productosEncontrados.FindAll(p => p.Clave == "01010101" || p.Division == ddlDivision.SelectedValue);
                else
                    productosEncontrados = productosEncontrados.FindAll(p => p.Clave == "01010101" || p.Clase == ddlClase.SelectedValue);

            if (!string.IsNullOrEmpty(buscar))
                productosEncontrados = productosEncontrados.FindAll(p => p.Clave == "01010101" || p.Clave.Contains(buscar) || p.Descripcion.ToUpper().Contains(buscar) || !string.IsNullOrEmpty(p.PalabrasSimilares) && p.PalabrasSimilares.ToUpper().Contains(buscar));
            else if (ddlTipo.SelectedValue == "00")
                productosEncontrados = productosEncontrados.FindAll(p => p.Clave == "01010101");

            productosEncontrados = productosEncontrados.OrderBy(p => p.Clave).ToList();
            MostrarResultadosCatalogoSAT(productosEncontrados, refresh);
        }

        private List<CatClaveProdServDB> BuscarTodosCatalogoSAT()
        {
            return CatClaveProdServDB.GetList(false).OrderBy(p => p.Tipo).ThenBy(p => p.Descripcion).ToList().FindAll(p => p.Mostrar);
        }

        private void MostrarResultadosCatalogoSAT(List<CatClaveProdServDB> catClaveProdServEncontrados, bool refresh = true)
        {
            ASPageControl.Visible = false;
            if (catClaveProdServEncontrados.Count == 0)
                divNoResultados.Visible = true;
            else
            {
                ASPageControl.Visible = true;
                divCatalogoSAT.Visible = true;
            }

            ASPageControl.SetDataSource(catClaveProdServEncontrados);
            repClaveProdServBuscar.DataSource = ASPageControl.DataSource;
            repClaveProdServBuscar.DataBind();
        }

        private void SeleccionarCatClaveProdServ(string clave)
        {
            ClaveProdServClave = clave;
            ClaveUnidad = EmpresaSatClave.AgregarClave(EmpresaID, EmpresaSatClave.TipoCatalogo.ProductoServicio, clave).Clave2;

            Cerrar(true);
        }
        #endregion

        #region Public Methods
        public void Abrir(int empresa_id)
        {
            // Abrir buscador mostrando todos los objetos

            Iniciar(empresa_id);
            divBusqueda.Visible = true;
            if (MostrarAgregados())
            {
                divAgregarCatalogoSAT.Visible = false;
                lbtnBuscarCatalogo.Visible = true;
            }
            else
            {
                pnlBuscar.Visible = false;
                txbBuscarSAT.Focus();
                lbtnMostrarAgregados.Visible = true;
            }
        }

        public void Cerrar(bool seleccionado = false)
        {
            // Cerrar buscador, indicar si se selecciono un objeto

            divBusqueda.Visible = false;

            if (seleccionado)
                Seleccionado?.Invoke(this, EventArgs.Empty);

            if (Cerrado != null)
                Cerrado(this, EventArgs.Empty);

            Valor = "";
        }
        #endregion
    }
}