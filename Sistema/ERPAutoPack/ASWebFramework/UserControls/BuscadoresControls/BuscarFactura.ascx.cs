using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.BuscadoresControls
{
    public partial class BuscarFactura : System.Web.UI.UserControl
    {
        #region Enumerators
        public enum TiposBusqueda { Todas, PUE, PPD, };
        #endregion

        #region Event Handlers
        public event EventHandler Cerrado;
        public event EventHandler Seleccionado;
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
        public int FacturaID
        {
            get => (int)(ViewState["FacturaID"] ?? -1);
            set => ViewState.Add("FacturaID", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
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
        private void Iniciar(int empresa_id, int cliente_id)
        {
            EmpresaID = empresa_id;
            ClienteID = cliente_id;
            FacturaID = -1;

            divBusqueda.Visible = false;
            divResultados.Visible = true;
            divNoResultados.Visible = false;
        }

        private void Buscar(string metodoPago, bool? guardada, bool? timbradas, bool conSaldoPendiente, bool incluirCanceladas)
        {
            // Buscar facturas
            List<Factura> encontrados;

            encontrados = BuscarTodos(metodoPago, guardada, timbradas, conSaldoPendiente, incluirCanceladas);

            if (encontrados != null)
                MostrarResultados(encontrados);
        }

        private List<Factura> BuscarTodos(string metodoPago, bool? guardada, bool? timbradas, bool conSaldoPendiente, bool incluirCanceladas)
        {
            // Regresar lista de todos los objetos;

            return Factura.GetFacturasEmitidas(EmpresaID).FindAll(f => f.ClienteID == ClienteID &&
                (metodoPago == null || metodoPago != null && f.MetodoPago == metodoPago) &&
                (guardada == null || f.Guardado == guardada.Value) &&
                (timbradas == null || f.Timbrado == timbradas) &&
                (!conSaldoPendiente || conSaldoPendiente && (int)(f.Total - f.Pago - f.PagoPendiente) > 0) &&
                (incluirCanceladas || !incluirCanceladas && !f.Cancelado)).OrderBy(f => f.Fecha.Date).ToList();
        }

        private void MostrarResultados(List<Factura> encontrados)
        {
            if (encontrados.Count == 0)
            {
                divResultados.Visible = false;
                divNoResultados.Visible = true;

                NoEncontrado?.Invoke(this, EventArgs.Empty);
            }

            repResultados.DataSource = encontrados;
            repResultados.DataBind();

            divBusqueda.Visible = true;
        }

        private void Seleccionar(int id)
        {
            FacturaID = id;
            Cerrar(true);
        }
        #endregion

        #region Public Methods
        public void Abrir(int empresa_id, int cliente_id, string metodoPago = null, bool? guardada = null, bool? timbradas = null, bool conSaldoPendiente = false, bool incluirCanceladas = false)
        {
            Iniciar(empresa_id, cliente_id);
            Buscar(metodoPago, guardada, timbradas, conSaldoPendiente, incluirCanceladas);
        }

        public void Cerrar(bool seleccionado = false)
        {
            // Cerrar buscador, indicar si se selecciono un objeto

            divBusqueda.Visible = false;

            if (seleccionado)
                Seleccionado?.Invoke(this, EventArgs.Empty);

            Cerrado?.Invoke(this, EventArgs.Empty);
        }
        #endregion
    }
}