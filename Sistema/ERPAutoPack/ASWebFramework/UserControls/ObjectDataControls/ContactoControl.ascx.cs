using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ASWebFramework.UserControls.BuscadoresControls;
using ERPAutoPack.DataObjects.ASEntities;
using System;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class ContactoControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Opened;
        public event EventHandler Saved;
        public event EventHandler Canceled;
        public event EventHandler Deleted;
        public event EventHandler Updated;
        public event EventHandler Closed;
        public event EventHandler Click;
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
        private int ProveedorID
        {
            get => (int)(ViewState["ProveedorID"] ?? -1);
            set => ViewState.Add("ProveedorID", value);
        }
        #endregion

        #region Public Properties
        public int ContactoID
        {
            get => Convert.ToInt32(ViewState["ContactoID"] ?? -1);
            set => ViewState.Add("ContactoID", value);
        }
        public int ClienteContactoID
        {
            get => Convert.ToInt32(ViewState["ClienteContactoID"] ?? -1);
            set => ViewState.Add("ClienteContactoID", value);
        }
        public int ProveedorContactoID
        {
            get => Convert.ToInt32(ViewState["ProveedorContactoID"] ?? -1);
            set => ViewState.Add("ProveedorContactoID", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            HidePanels();
            if (!IsPostBack)
            {
                EmpresaID = EmpresaInfo.EmpresaID;
                ReadDataSources();
                BuscarClienteInline.Inicializar(EmpresaID);
                BuscarProveedorInline.Inicializar(EmpresaID);
            }
        }

        protected void rbtnlTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            txbEmpresa.Visible = false;
            BuscarClienteInline.Visible = false;
            BuscarProveedorInline.Visible = false;

            switch (rbtnlTipo.SelectedValue)
            {
                case "Cliente":
                    BuscarClienteInline.Seleccionar(-1, false);
                    BuscarClienteInline.Visible = true;
                    break;
                case "Proveedor":
                    BuscarProveedorInline.Seleccionar(-1, false);
                    BuscarProveedorInline.Visible = true;
                    break;
                default:
                    txbEmpresa.Text = "";
                    txbEmpresa.Visible = true;
                    break;
            }

            Show();
        }

        protected void BuscarClienteInline_Click(object sender, EventArgs e)
        {
            Show();
        }

        protected void BuscarClienteInline_Seleccionado(object sender, EventArgs e)
        {
            ClienteID = BuscarClienteInline.ClienteID;
        }

        protected void BuscarClienteInline_NuevoCliente(object sender, EventArgs e)
        {
            ClienteControl.Add(EmpresaID);
        }

        protected void BuscarProveedorInline_Click(object sender, EventArgs e)
        {
            Show();
        }

        protected void BuscarProveedorInline_Seleccionado(object sender, EventArgs e)
        {
            ProveedorID = BuscarProveedorInline.ProveedorID;
        }

        protected void BuscarProveedorInline_NuevoProveedor(object sender, EventArgs e)
        {
            ProveedorControl.Add(EmpresaID);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveContacto();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Delete", "¿Deseas borrar este contacto?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            Show();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void ClienteControl_Saved(object sender, EventArgs e)
        {
            BuscarClienteInline.Inicializar(EmpresaID);
            BuscarClienteInline.Seleccionar(ClienteControl.ClienteID);
            Show();
        }

        protected void ClienteControl_Closed(object sender, EventArgs e)
        {
            Show();
        }

        protected void ProveedorControl_Saved(object sender, EventArgs e)
        {
            BuscarProveedorInline.Inicializar(EmpresaID);
            BuscarProveedorInline.Seleccionar(ProveedorControl.ProveedorID);
            Show();
        }

        protected void ProveedorControl_Closed(object sender, EventArgs e)
        {
            Show();
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "Delete":
                        DeleteContacto();
                        Close();
                        break;
                    default:
                        Show();
                        break;
                }
            else
                Show();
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
                pnlData.Visible = false;
            }
        }

        private void ShowErrorMessageBox(string message, string messageType = null)
        {
            MessageBox.ShowDialog(messageType, message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            Show();
        }

        private void ReadDataSources()
        {
            try
            {

            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
                Show();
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
        }

        private void Cancel()
        {
            Canceled?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void ClearFields()
        {
            ContactoID = -1;
            ClienteID = -1;
            ProveedorID = -1;
            ClienteContactoID = -1;
            ProveedorContactoID = -1;

            lblTipo.Text = "";
            rbtnlTipo.SelectedValue = "Otro";
            txbNombre.Text = "";
            txbTelefono.Text = "";
            txbCorreo.Text = "";
            txbEmpresa.Text = "";
            BuscarClienteInline.Seleccionar(-1, false);
            BuscarProveedorInline.Seleccionar(-1, false);
            txbEmpresa.Enabled = true;
            txbDepartamento.Text = "";
            txbPuesto.Text = "";

            lblTipo.Visible = false;
            rbtnlTipo.Visible = true;
            rbtnlTipo.Enabled = true;
            txbEmpresa.Visible = true;
            BuscarClienteInline.Visible = false;
            BuscarProveedorInline.Visible = false;

            btnSave.Text = "Agregar";
            btnDelete.Visible = false;
        }

        private void ReadContacto(int id)
        {
            Contacto contacto;

            try
            {
                contacto = new Contacto(id);
                ContactoID = contacto.ID;
                lblTipo.Text = contacto.Tipo ?? "Otro";
                lblTipo.Visible = true;
                rbtnlTipo.Visible = false;

                EmpresaID = contacto.EmpresaID;
                txbNombre.Text = contacto.Nombre;
                txbTelefono.Text = contacto.Telefono;
                txbCorreo.Text = contacto.Correo;
                txbEmpresa.Text = contacto.EmpresaNombre;
                txbEmpresa.Enabled = contacto.EditarEmpresa;
                txbDepartamento.Text = contacto.Departamento;
                txbPuesto.Text = contacto.Puesto;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer el contacto");
                Show();
            }
        }

        private void SaveContacto()
        {
            bool adding;
            Contacto contacto;

            try
            {
                adding = ContactoID == -1;

                if (adding)
                {
                    if (rbtnlTipo.SelectedValue == "Cliente" && ClienteID == -1)
                        throw new ASSafeMessageException("Selecciona el cliente");
                    if (rbtnlTipo.SelectedValue == "Proveedor" && ProveedorID == -1)
                        throw new ASSafeMessageException("Selecciona el proveedor");

                    contacto = new Contacto
                    {
                        EmpresaID = EmpresaID,
                        Tipo = rbtnlTipo.SelectedValue
                    };
                }
                else
                    contacto = new Contacto(ContactoID);

                contacto.Nombre = txbNombre.Text;
                contacto.Telefono = txbTelefono.Text;
                contacto.Correo = txbCorreo.Text;
                if (contacto.Tipo == "Otro")
                    contacto.EmpresaNombre = txbEmpresa.Text;
                contacto.Departamento = txbDepartamento.Text;
                contacto.Puesto = txbPuesto.Text;
                contacto.Save();
                ContactoID = contacto.ID;

                if (adding && rbtnlTipo.SelectedValue == "Cliente")
                    AgregarContactoACliente(contacto, ClienteID);
                else if (adding && rbtnlTipo.SelectedValue == "Proveedor")
                    AgregarContactoAProveedor(contacto, ProveedorID);

                Saved?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar el contacto");
                Show();
            }
        }

        private void DeleteContacto()
        {
            Contacto contacto;

            try
            {
                contacto = new Contacto(ContactoID);
                contacto.Delete();

                Deleted?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el contacto");
                Show();
            }
        }

        private void AgregarContactoACliente(Contacto contacto, int clienteId)
        {
            Cliente cliente;
            ClienteContacto clienteContacto;

            cliente = new Cliente(clienteId);
            clienteContacto = cliente.AgregarContacto(contacto);
            ClienteContactoID = clienteContacto.ID;
        }

        private void AgregarContactoAProveedor(Contacto contacto, int proveedorID)
        {
            Proveedor proveedor;
            ProveedorContacto proveedorContacto;

            proveedor = new Proveedor(proveedorID);
            proveedorContacto = proveedor.AgregarContacto(contacto);
            ProveedorContactoID = proveedorContacto.ID;
        }
        #endregion

        #region Public Methods
        public void Close()
        {
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Add()
        {
            ClearFields();
            Open();
            rbtnlTipo.Focus();
        }

        public void Edit(int id)
        {
            ClearFields();
            ReadContacto(id);

            btnSave.Text = "Guardar";
            btnDelete.Visible = true;
            Open();
            txbNombre.Focus();
        }

        public void SetCliente(int clienteId)
        {
            Cliente cliente;

            cliente = new Cliente(clienteId);
            ClienteID = cliente.ID;
            rbtnlTipo.SelectedValue = "Cliente";
            rbtnlTipo.Enabled = false;
            txbEmpresa.Text = cliente.Nombre;
            txbEmpresa.Enabled = false;
            txbEmpresa.Visible = true;
            BuscarClienteInline.Visible = false;
            txbNombre.Focus();
        }

        public void SetProveedor(int proveedorId)
        {
            Proveedor proveedor;

            proveedor = new Proveedor(proveedorId);
            ProveedorID = proveedor.ID;
            rbtnlTipo.SelectedValue = "Proveedor";
            rbtnlTipo.Enabled = false;
            txbEmpresa.Text = proveedor.Nombre;
            txbEmpresa.Enabled = false;
            txbEmpresa.Visible = true;
            BuscarProveedorInline.Visible = false;
            txbNombre.Focus();
        }
        #endregion
    }
}