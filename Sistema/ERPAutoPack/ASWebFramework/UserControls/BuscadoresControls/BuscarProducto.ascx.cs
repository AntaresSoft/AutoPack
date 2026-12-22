using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.BuscadoresControls
{
    public partial class BuscarProducto : System.Web.UI.UserControl
    {
        #region Local Objects
        private struct ProductoItem
        {
            public int ID { get; set; }
            public string Codigo { get; set; }
            public string Nombre { get; set; }
            public bool EsLabel { get; set; }
            public bool Producto { get; set; }
            public bool ProductoSAT { get; set; }
            public bool EsProducto => Producto || ProductoSAT;
        }
        #endregion

        #region Enumerators
        public enum TiposImporte { Precio, Costo }
        #endregion

        #region Event Handlers
        public event EventHandler Cerrado;
        public event EventHandler Seleccionado;
        public event EventHandler SeleccionadoSat;
        public event EventHandler NoEncontrado;
        public event EventHandler Click;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private string TextoBuscar
        {
            get => ViewState["TextoBuscar"] as string;
            set => ViewState.Add("TextoBuscar", value);
        }
        private bool CatalogosCargados
        {
            get => (bool)(ViewState["CatalogosCargados"] ?? false);
            set => ViewState.Add("CatalogosCargados", value);
        }

        private bool seleccionadoSat;
        #endregion

        #region Public Properties
        public int ProductoID
        {
            get => (int)(ViewState["ProductoID"] ?? -1);
            set => ViewState.Add("ProductoID", value);
        }
        public Producto Producto { get; private set; }
        public CatClaveProdServDB CatClaveProdServ { get; private set; }
        public string ClaveUnidad
        {
            get => ViewState["ClaveUnidad"] as string;
            set => ViewState.Add("ClaveUnidad", value);
        }

        public bool MostrarNoEncontrado { get; set; }
        public bool MostrarProductosSAT { get; set; }
        public TiposImporte TipoImporte
        {
            get => (TiposImporte)(ViewState["TipoImporte"] ?? TiposImporte.Precio);
            set => ViewState.Add("TipoImporte", value);
        }
        public bool SoloInventario
        {
            get => (bool)(ViewState["SoloInventario"] ?? false);
            set => ViewState.Add("SoloInventario", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                ReadDataSources();
        }

        protected void lbtnCerrar_Click(object sender, EventArgs e)
        {
            Click?.Invoke(this, EventArgs.Empty);
            Cerrar();
        }

        protected void lbtnBuscarCatalogo_Click(object sender, EventArgs e)
        {
            string tmpTextoBuscar = TextoBuscar;
            Iniciar(EmpresaID);
            TextoBuscar = tmpTextoBuscar;

            divBusqueda.Visible = true;
            divAgregarCatalogoSAT.Visible = true;
            divProductos.Visible = false;
            lbtnBuscarCatalogo.Visible = false;
            lbtnMostrarAgregados.Visible = true;

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void lbtnMostrarAgregados_Click(object sender, EventArgs e)
        {
            Buscar(EmpresaID, TextoBuscar);

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void ddlTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            divDivision.Visible = true;
            divClase.Visible = false;
            divProductos.Visible = false;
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
            divProductos.Visible = false;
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
            divProductos.Visible = false;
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

        protected void repProductos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            bool productoSat;
            string claveProdServ;

            switch (e.CommandName)
            {
                case "Seleccionar":
                    id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
                    productoSat = Convert.ToBoolean(((HiddenField)e.Item.FindControl("hfldProductoSAT")).Value);
                    claveProdServ = ((HiddenField)e.Item.FindControl("hfldClaveProdServClave")).Value;
                    if (!productoSat)
                        Seleccionar(id);
                    else
                        SeleccionarCatClaveProdServ(claveProdServ);
                    break;
            }

            Click?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region Private Methods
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
            ProductoID = -1;
            CatClaveProdServ = null;
            ClaveUnidad = "";
            TextoBuscar = "";

            divBusqueda.Visible = false;
            divAgregarCatalogoSAT.Visible = true;
            divDivision.Visible = false;
            divClase.Visible = false;
            divProductos.Visible = true;
            divNoResultados.Visible = false;
            lbtnBuscarCatalogo.Visible = false;
            lbtnMostrarAgregados.Visible = false;

            ASPageControl.Visible = false;

            txbBuscarSAT.Text = "";
            ddlTipo.SelectedIndex = 0;
        }

        private List<Producto> BuscarTodos()
        {
            return !SoloInventario ? Producto.GetList(EmpresaID) : Producto.GetList(EmpresaID).Where(p => p.AplicarInventario).ToList();
        }

        private void MostrarResultados(List<Producto> encontrados, List<EmpresaSatClave> encontradosSatClaves)
        {
            List<ProductoItem> productos;

            MostrarNoEncontrado = true;
            if ((encontrados == null || encontrados.Count == 0) &&
                (encontradosSatClaves == null || encontradosSatClaves.Count == 0))
            {
                divProductos.Visible = false;
                divNoResultados.Visible = true;

                NoEncontrado?.Invoke(this, EventArgs.Empty);
            }

            //if (TipoImporte == TiposImporte.Costo)
            //    encontrados = Producto.LlenarPreciosProveedor(encontrados, ProveedorID);

            productos = new List<ProductoItem>();
            if (MostrarProductosSAT)
                productos.Add(new ProductoItem { ID = -1, Nombre = "Catálogo Productos/Servicios", EsLabel = true });
            if (encontrados != null)
                productos.AddRange(
                    encontrados.Select(prod => new ProductoItem
                    {
                        ID = prod.ID,
                        Codigo = prod.Codigo,
                        Nombre = prod.Nombre,
                        Producto = true
                    }));
            if (MostrarProductosSAT)
            {
                productos.Add(new ProductoItem { ID = -1, Nombre = "Catálogo Productos SAT", EsLabel = true });
                if (encontradosSatClaves != null)
                    productos.AddRange(
                        encontradosSatClaves.Select(prod => new ProductoItem
                        {
                            ID = -1,
                            Codigo = prod.Clave,
                            Nombre = prod.Descripcion,
                            ProductoSAT = true
                        }));
            }

            repProductos.DataSource = productos;
            repProductos.DataBind();

            if (productos.Count > 0 || MostrarNoEncontrado)
                divBusqueda.Visible = true;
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
            List<ProductoItem> productos;

            ASPageControl.Visible = false;
            if (catClaveProdServEncontrados.Count == 0)
                divNoResultados.Visible = true;
            else
            {
                ASPageControl.Visible = true;
                divProductos.Visible = true;
            }

            productos = new List<ProductoItem>(); 
            productos.AddRange(
                 catClaveProdServEncontrados.Select(prod => new ProductoItem
                 {
                     ID = -1,
                     Codigo = prod.Clave,
                     Nombre = prod.Descripcion,
                     ProductoSAT = true
                 }));
            ASPageControl.SetDataSource(productos);
            repProductos.DataSource = ASPageControl.DataSource;
            repProductos.DataBind();
        }

        private void Seleccionar(int id)
        {
            ProductoID = id;
            Producto = new Producto();
            Producto.Read(ProductoID);

            seleccionadoSat = false;
            Cerrar(true);
        }

        private void SeleccionarCatClaveProdServ(string clave)
        {
            CatClaveProdServ = CatClaveProdServDB.BuscarByClave(clave).FirstOrDefault();
            ClaveUnidad = EmpresaSatClave.AgregarClave(EmpresaID, EmpresaSatClave.TipoCatalogo.ProductoServicio, clave).Clave2;

            seleccionadoSat = true;
            Cerrar(true);
        }
        #endregion

        #region Public Methods
        public void Abrir(int empresa_id)
        {
            // Abrir buscador mostrando todos los objetos

            Buscar(empresa_id);
        }

        public void Cerrar(bool seleccionado = false)
        {
            // Cerrar buscador, indicar si se selecciono un objeto

            divBusqueda.Visible = false;

            if (seleccionado && !seleccionadoSat)
                Seleccionado?.Invoke(this, EventArgs.Empty);
            else if (seleccionado && seleccionadoSat)
                SeleccionadoSat?.Invoke(this, EventArgs.Empty);

            Cerrado?.Invoke(this, EventArgs.Empty);
        }

        public void Buscar(int empresa_id, string buscar = null)
        {
            Producto producto;
            List<Producto> encontrados;
            List<EmpresaSatClave> encontradosSatClaves;

            Iniciar(empresa_id);
            divAgregarCatalogoSAT.Visible = false;
            lbtnBuscarCatalogo.Visible = MostrarProductosSAT;

            encontrados = null;
            encontradosSatClaves = null;
            buscar = buscar != null ? buscar.Trim() : null;
            TextoBuscar = buscar;

            if (string.IsNullOrWhiteSpace(buscar))
            {
                encontrados = BuscarTodos();
                encontradosSatClaves = EmpresaSatClave.GetListByEmpresaID(EmpresaID, EmpresaSatClave.TipoCatalogo.ProductoServicio);
            }
            else
            {
                producto = Producto.GetByCodigo(EmpresaID, buscar);
                if (producto.ID != -1)
                    Seleccionar(producto.ID);
                else
                {
                    encontrados = Producto.Buscar(Producto.GetList(EmpresaID), buscar);
                    encontradosSatClaves = EmpresaSatClave.GetListByEmpresaID(EmpresaID, EmpresaSatClave.TipoCatalogo.ProductoServicio)
                        .Where(prod => prod.Descripcion.ToLower().Contains(buscar.ToLower())).ToList();
                }
            }

            MostrarResultados(encontrados?.OrderBy(p => p.Nombre).ToList(), encontradosSatClaves?.OrderBy(p => p.Descripcion).ToList());
        }
        #endregion
    }
}