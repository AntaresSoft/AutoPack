using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class CotizacionControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Opened;
        public event EventHandler Created;
        public event EventHandler Canceled;
        public event EventHandler Closed;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int ClienteID
        {
            get => (int)(ViewState["ClienteID"] ?? -1);
            set => ViewState.Add("ClienteID", value);
        }
        private int ClienteContactoID
        {
            get => Convert.ToInt32(hfldClienteContactoID.Value);
            set => hfldClienteContactoID.Value = value.ToString();
        }
        private string MonedaLocal
        {
            get => ViewState["MonedaLocal"] as string;
            set => ViewState.Add("MonedaLocal", value);
        }
        private bool Copiar
        {
            get => (bool)(ViewState["Copiar"] ?? false);
            set => ViewState.Add("Copiar", value);
        }
        public int CopiarDeCotizacionID
        {
            get => Convert.ToInt32(ViewState["CopiarDeCotizacionID"] ?? -1);
            set => ViewState.Add("CopiarDeCotizacionID", value);
        }
        #endregion

        #region Public Properties
        public int CotizacionID
        {
            get => Convert.ToInt32(ViewState["ObjetoID"] ?? -1);
            set => ViewState.Add("ObjetoID", value);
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

        protected void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            BuscarCliente.Buscar(EmpresaID, txbBuscarCliente.Text);
        }

        protected void BuscarCliente_Seleccionado(object sender, EventArgs e)
        {
            SeleccionarCliente(BuscarCliente.ClienteID);
        }

        protected void BuscarCliente_NuevoCliente(object sender, EventArgs e)
        {
            NuevoCliente();
        }

        protected void BuscarCliente_NoEncontrado(object sender, EventArgs e)
        {
            BuscarCliente.MostrarNoEncontrado = false;
            MessageBox.ShowDialog("ClienteNoEncontrado", "Cliente no encontrado.<br /><br />Ingresa sus datos para darlo de alta.");
        }

        protected void ClienteControl_Canceled(object sender, EventArgs e)
        {
            Show();
            txbBuscarCliente.Focus();
        }

        protected void ClienteControl_Saved(object sender, EventArgs e)
        {
            Show();
            SeleccionarCliente(ClienteControl.ClienteID);
        }

        protected void BuscarClienteContacto_Seleccionado(object sender, EventArgs e)
        {
            SeleccionarClienteContacto(BuscarClienteContacto.ClienteContactoID);
        }

        protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMoneda.SelectedValue == "-1" || ddlMoneda.SelectedItem.Text == MonedaLocal)
            {
                txbTipoCambio.Text = "1";
                txbTipoCambio.Enabled = false;
            }
            else
            {
                if (MonedaLocal == LocalConstants.MonedasClaves.PesosMexicanos || MonedaLocal == LocalConstants.MonedasClaves.DolaresAmericanos)
                    txbTipoCambio.Text = TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00####");
                txbTipoCambio.Enabled = true;
                txbTipoCambio.Focus();
            }
        }

        protected void btnCrearCotizacion_Click(object sender, EventArgs e)
        {
            if (CrearCotizacion())
                Close();
        }

        protected void btnCambiarCliente_Click(object sender, EventArgs e)
        {
            ClearFields();
            pnlBuscarCliente.Visible = true;
            pnlCrear.Visible = false;
            txbBuscarCliente.Focus();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "ClienteNoEncontrado":
                        NuevoCliente();
                        break;
                }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageBuscar.Text = "";
            lblErrorMessageCrear.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
            }
        }

        private void ShowErrorMessageBox(string message, string messageType = null)
        {
            MessageBox.ShowDialog(messageType, message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
        }

        private void ReadDataSources()
        {
            string msg;

            try
            {
                ddlMoneda.DataSource = Moneda.GetList(true).OrderBy(m => m.Clave);
                ddlMoneda.DataBind();

                ddlVendedor.DataSource = Vendedor.GetList(EmpresaInfo.EmpresaID, true).OrderBy(v => v.Nombre);
                ddlVendedor.DataBind();
            }
            catch (Exception e)
            {
                msg = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
                lblErrorMessageBuscar.Text = msg;
                lblErrorMessageCrear.Text = msg;
            }
        }

        private void Open()
        {
            Show();
            Opened?.Invoke(this, EventArgs.Empty);
        }

        private void Show()
        {
            pnlData.Visible = true;
            pnlBuscarCliente.Visible = true;
            pnlCrear.Visible = false;
        }

        private void Hide()
        {
            pnlData.Visible = false;
        }

        private void Cancel()
        {
            Canceled?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void ClearFields()
        {
            CotizacionID = -1;
            ClienteID = -1;
            ClienteContactoID = -1;
            lblNombre.Text = "";
            lblTelefono.Text = "";
            lblCorreo.Text = "";
            lblCreadoPor.Text = new AppUser(UserInfo.UserID).Name;
            txbDescripcion.Text = "";
            if (ddlMoneda.Items.FindByText(MonedaLocal) != null)
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(MonedaLocal).Value;
            else
                ddlMoneda.SelectedIndex = 0;
            txbTipoCambio.Text = "1";
            txbTipoCambio.Enabled = false;
            txbImpuesto.Text = (EmpresaDatosFiscales.GetIVAPorcByEmpresaID(EmpresaID) * 100).ToString("0.##");
            txbVigencia.Text = "";
            txbTiempoEntrega.Text = "";
            txbTerminosPago.Text = "";
            txbCondicionesEntrega.Text = "";
            ddlVendedor.SelectedIndex = 0;
        }

        private void SetEmpresa(int empresaId)
        {
            Empresa empresa;

            if (EmpresaID != empresaId)
            {
                empresa = new Empresa(empresaId);
                EmpresaID = empresa.ID;
                lblImpuestoLabel.Text = empresa.EsEmpresaMexicana() ? "IVA" : "Tax";

                MonedaLocal = !string.IsNullOrEmpty(empresa.MonedaLocal) ? empresa.MonedaLocal : Moneda.MonedaLocalClave;
            }
        }

        private void NuevoCliente()
        {
            ClienteControl.Add(EmpresaID);
            ClienteControl.SetNombre = txbBuscarCliente.Text;
            Hide();
        }

        private void LeerCliente()
        {
            Cliente cliente;

            try
            {
                cliente = new Cliente();
                cliente.Read(ClienteID);

                lblNombre.Text = cliente.Nombre;
                lblTelefono.Text = cliente.Direccion.Telefono;
                lblCorreo.Text = cliente.Direccion.Correo;

                // Contactos
                BuscarClienteContacto.Inicializar(ClienteID);
                ClienteContactoID = -1;
                if (!cliente.Contactos.Any())
                    BuscarClienteContacto.Agregar(true);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                string msg = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos del cliente");
                lblErrorMessageBuscar.Text = msg;
                lblErrorMessageCrear.Text = msg;
            }
        }

        private bool CrearCotizacion()
        {
            // Guardar datos del objeto
            int cliente_contacto_id, moneda_id;
            double tipo_cambio;
            double impuesto;
            Cotizacion cotizacion;
            Cliente cliente;
            ClienteContacto clienteContacto;

            try
            {
                moneda_id = Convert.ToInt32(ddlMoneda.SelectedValue);
                tipo_cambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);
                if (!double.TryParse(txbImpuesto.Text, out impuesto))
                    impuesto = 0;
                else
                    impuesto = impuesto / 100;

                // Crear contacto
                cliente_contacto_id = ClienteContactoID;
                if (BuscarClienteContacto.Nuevo && !string.IsNullOrWhiteSpace(BuscarClienteContacto.NombreSeleccionado))
                {
                    cliente = new Cliente(ClienteID);
                    clienteContacto = cliente.AgregarContacto(BuscarClienteContacto.NombreSeleccionado);
                    cliente_contacto_id = clienteContacto.ID;
                }

                cotizacion = new Cotizacion();
                cotizacion.EmpresaID = EmpresaID;
                cotizacion.ClienteID = ClienteID;
                cotizacion.Descripcion = txbDescripcion.Text;
                cotizacion.ImpuestoPorc = impuesto;
                cotizacion.MonedaID = moneda_id;
                cotizacion.TipoCambio = tipo_cambio;
                cotizacion.ClienteContactoID = cliente_contacto_id;
                cotizacion.Vigencia = txbVigencia.Text;
                cotizacion.TiempoEntrega = txbTiempoEntrega.Text;
                cotizacion.TerminosPago = txbTerminosPago.Text;
                cotizacion.CondicionesEntrega = txbCondicionesEntrega.Text;
                cotizacion.VendedorID = Convert.ToInt32(ddlVendedor.SelectedValue);
                cotizacion.RepresentanteVentas = cotizacion.Vendedor.Nombre;
                cotizacion.Save();

                CotizacionID = cotizacion.ID;

                // Actualizar tipo de cambio
                if (ddlMoneda.SelectedValue != "-1" && ddlMoneda.SelectedItem.Text != MonedaLocal &&
                    (MonedaLocal == LocalConstants.MonedasClaves.PesosMexicanos || MonedaLocal == LocalConstants.MonedasClaves.DolaresAmericanos) &&
                    tipo_cambio != TipoCambio.GetTipoCambio().Tipocambio)
                    TipoCambio.SetTipoCambio(tipo_cambio);

                if (Copiar)
                {
                    cotizacion.Copiar(CopiarDeCotizacionID);
                    CopiarArchivos(cotizacion, CopiarDeCotizacionID);
                }

                Created?.Invoke(this, EventArgs.Empty);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageCrear.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar crear la nueva cotización");
            }

            return false;
        }

        private void BuscarContactos(string buscar)
        {
            try
            {
                BuscarClienteContacto.Buscar(buscar);
            }
            catch (Exception e)
            {
                lblErrorMessageCrear.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar buscar contacto");
                return;
            }
        }

        private void CopiarArchivos(Cotizacion newCotizacion, int copiarDeCotizacionId)
        {
            string savedPath;
            Cotizacion fromCotizacion;

            try
            {
                fromCotizacion = new Cotizacion(copiarDeCotizacionId);
                foreach (Archivo archivo in fromCotizacion.Folder.Archivos)
                {
                    FrameworkUtilities.GetSaveFilePath(
                        string.Format("{0}/{1}", LocalConstants.FolderNames.ArchivosCotizaciones, newCotizacion.ID.ToString()),
                        System.IO.Path.GetFileName(archivo.Path),
                        out savedPath,
                        true);

                    Helper.CopiarArchivo(archivo.Path, savedPath);

                    newCotizacion.AdjuntarArchivo(savedPath);
                }
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar copiar los archivos de la cotización", e);
            }
        }
        #endregion

        #region Public Methods

        public void Close()
        {
            Hide();
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Add(int empresaId)
        {
            Copiar = false;
            SetEmpresa(empresaId);
            ClearFields();
            Open();
            txbBuscarCliente.Focus();
        }

        public void SeleccionarCliente(int id)
        {
            ClienteID = id;

            txbBuscarCliente.Text = "";
            pnlBuscarCliente.Visible = false;
            pnlCrear.Visible = true;

            LeerCliente();
            txbDescripcion.Focus();
        }

        public void SeleccionarClienteContacto(int id)
        {
            ClienteContacto contacto;

            contacto = new ClienteContacto(id);
            ClienteContactoID = contacto.ID;
        }

        public void CopiarCotizacion(int empresaId, int copiarDecotizacionId)
        {
            Add(empresaId);

            Copiar = true;
            CopiarDeCotizacionID = copiarDecotizacionId;
        }
        #endregion
    }
}