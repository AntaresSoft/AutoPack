using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.CatalogosSAT;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class ClienteControl : System.Web.UI.UserControl
    {
        #region Enumerators
        public enum Modos { Agregar, Editar };
        #endregion

        #region Event Handlers
        public event EventHandler Opened;
        public event EventHandler Saved;
        public event EventHandler Canceled;
        public event EventHandler Deleted;
        public event EventHandler Updated;
        public event EventHandler Closed;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private bool EmpresaMexicana
        {
            get => (bool)(ViewState["EmpresaMexicana"] ?? false);
            set => ViewState.Add("EmpresaMexicana", value);
        }
        private string EmpresaPais
        {
            get => ViewState["EmpresaPais"] as string;
            set => ViewState.Add("EmpresaPais", value);
        }

        private int ClienteContactoID
        {
            get => (int)(ViewState["ClienteContactoID"] ?? -1);
            set => ViewState.Add("ClienteContactoID", value);
        }
        #endregion

        #region Public Properties
        public int ClienteID
        {
            get => Convert.ToInt32(ViewState["ObjetoID"] ?? -1);
            set => ViewState.Add("ObjetoID", value);
        }
        public Modos Modo
        {
            get => (Modos)(ViewState["Modo"] ?? Modos.Agregar);
            set => ViewState.Add("Modo", value);
        }
        public string SetNombre
        {
            set => txbNombre.Text = value;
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

        protected void Tabs_Selected(object sender, EventArgs e)
        {
            Show();
            Page.Validate("Data");
            if (Page.IsValid)
                SelectPanel();
            else
                Tabs.SelectID(Tabs.PrevID);
        }

        protected void chbExtranjero_CheckedChanged(object sender, EventArgs e)
        {
            if (chbExtranjero.Checked)
            {
                txbRFC.Text = "XEXX010101000";
                rbtnlTipoPersona.SelectedValue = "F";
            }
            else
                txbRFC.Text = "";
            txbNumRegIdTrib.Text = "";

            LeerCatalogosTipoPersona();
            if (chbExtranjero.Checked)
            {
                txbCP.Text = "";
                ddlPais.SelectedIndex = 0;
                ddlRegimenFiscal.SelectedValue = "616";
            }
            else
                ddlPais.SelectedValue = LocalConstants.PaisesClaves.Mexico;
            AjusteExtranjero(chbExtranjero.Checked);
            Show();
        }

        #region Direcciones
        protected void lbtnVerListaDirecciones_Click(object sender, EventArgs e)
        {
            ViewListaDirecciones();
            Show();
        }

        protected void rbtnlTipoPersona_SelectedIndexChanged(object sender, EventArgs e)
        {
            LeerCatalogosTipoPersona();
            Show();
        }

        protected void lbtnAgregarDireccion_Click(object sender, EventArgs e)
        {
            DireccionControl.Add(ddlPais.SelectedValue);
            Show();
        }

        protected void lbtnVerListaDireccionesRegresar_Click(object sender, EventArgs e)
        {
            divDireccion.Visible = true;
            divListaDirecciones.Visible = false;
            Show();
        }

        protected void dlstListaDirecciones_ItemCommand(object source, System.Web.UI.WebControls.DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    DireccionControl.Edit(id);
                    break;
            }
            Show();
        }
        #endregion

        #region Contactos
        protected void btnAddContacto_Click(object sender, EventArgs e)
        {
            ShowContactoPanel(true);
            ClearFieldsContacto();
            Show();
            txbContactoNombre.Focus();
        }

        protected void btnSaveContacto_Click(object sender, EventArgs e)
        {
            if (SaveContacto())
            {
                ReadContactos();
                ClearFieldsContacto();
                ShowContactoPanel(false);
            }
            Show();
        }

        protected void btnCancelContacto_Click(object sender, EventArgs e)
        {
            ShowContactoPanel(false);
            Show();
        }

        protected void btnDeleteContacto_Click(object sender, EventArgs e)
        {
            MessageBox.Value = ClienteContactoID.ToString();
            MessageBox.ShowDialog("DeleteContacto", "¿Deseas borrar este contacto?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            Show();
        }

        protected void dlstContactos_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    if (ReadContacto(id))
                    {
                        ShowContactoPanel(true);
                        txbContactoNombre.Focus();
                    }
                    break;
            }
            Show();
        }
        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveObject();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Delete", "¿Deseas borrar este cliente?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            Show();
        }

        protected void DireccionControl_Click(object sender, EventArgs e)
        {
            Show();
        }

        protected void DireccionControl_Saved(object sender, EventArgs e)
        {
            if (!DireccionControl.NuevaDireccion || AddDireccion(DireccionControl.DireccionID))
                ReadDireccion();
            Show();
        }

        protected void DireccionControl_Deleted(object sender, EventArgs e)
        {
            if (DeleteDireccion(DireccionControl.DireccionID))
                ReadDireccion();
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
                        DeleteObject();
                        Close();
                        break;
                    case "DeleteContacto":
                        if (DeleteContacto(Convert.ToInt32(MessageBox.Value)))
                        {
                            ReadContactos();
                            ClearFieldsContacto();
                            ShowContactoPanel(false);
                        }
                        Show();
                        break;
                    default:
                        Show();
                        break;
                }
            else
                Show();
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessage.Text = "";
            lblErrorMessageContacto.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlData.Visible = false;
            }
        }

        private void SelectPanel()
        {
            divGeneral.Visible = false;
            divDirecciones.Visible = false;
            divContactos.Visible = false;
            divProgramacionPago.Visible = false;
            divDatosFiscales.Visible = false;

            switch (Tabs.SelectedLabel)
            {
                case "General":
                    divGeneral.Visible = true;
                    break;
                case "Dirección":
                    divDirecciones.Visible = true;
                    break;
                case "Contactos":
                    divContactos.Visible = true;
                    break;
                case "Programación Pago":
                    divProgramacionPago.Visible = true;
                    break;
                case "Datos Fiscales":
                    divDatosFiscales.Visible = true;
                    break;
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
                Tabs.AddTabs("General", "Dirección", "Contactos", "Programación Pago", "Datos Fiscales");

                ddlPais.DataSource = CatPais.GetCatalogo(true).OrderBy(p => p.Descripcion);
                ddlPais.DataBind();

                LeerCatalogosTipoPersona();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
                Show();
            }
        }
        private void LeerCatalogosTipoPersona()
        {
            if (rbtnlTipoPersona.SelectedValue == "F")
            {
                ddlRegimenFiscal.DataSource = CatRegimenFiscal.GetCatalogo(true).Where(r => r.Clave == "" || ((CatRegimenFiscal)r).Fisica);
                ddlUsoCFDI.DataSource = CatUsoCFDI.GetCatalogo(true).Where(u => u.Clave == "" || ((CatUsoCFDI)u).Fisica);
            }
            else if (rbtnlTipoPersona.SelectedValue == "M")
            {
                ddlRegimenFiscal.DataSource = CatRegimenFiscal.GetCatalogo(true).Where(r => r.Clave == "" || ((CatRegimenFiscal)r).Moral);
                ddlUsoCFDI.DataSource = CatUsoCFDI.GetCatalogo(true).Where(u => u.Clave == "" || ((CatUsoCFDI)u).Moral);
            }
            else
            {
                ddlRegimenFiscal.DataSource = null;
                ddlUsoCFDI.DataSource = null;
                ddlRegimenFiscal.Items.Clear();
                ddlUsoCFDI.Items.Clear();
            }
            ddlRegimenFiscal.DataBind();
            ddlUsoCFDI.DataBind();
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
            ClienteID = -1;
            chbActivo.Checked = true;
            divNumero.Visible = false;
            lblNumero.Text = "";
            txbNombre.Text = "";
            txbRFC.Text = "";
            chbExtranjero.Checked = false;
            txbNumRegIdTrib.Text = "";
            txbNombreFiscal.Text = "";
            txbDireccion.Text = "";
            txbDireccion2.Text = "";
            txbCiudad.Text = "";
            txbEstado.Text = "";
            if (ddlPais.Items.FindByValue(EmpresaPais) != null)
                ddlPais.SelectedValue = EmpresaPais;
            else
                ddlPais.SelectedIndex = 0;
            txbCP.Text = "";
            txbTelefono.Text = "";
            txbCorreo.Text = "";
            txbPeriodoPago.Text = "";
            ddlDiaDePago.SelectedValue = "-1";
            rbtnlTipoPersona.SelectedIndex = -1;
            LeerCatalogosTipoPersona();
            if (ddlRegimenFiscal.Items.Count > 0)
                ddlRegimenFiscal.SelectedIndex = 0;
            if (ddlUsoCFDI.Items.Count > 0)
                ddlUsoCFDI.SelectedIndex = 0;
            ddlIVAAplicar.SelectedValue = "0";

            dlstContactos.DataSource = null;
            dlstContactos.DataBind();

            AjusteExtranjero(false);
            ClearFieldsContacto();
            ShowContactoPanel(true);

            Tabs.SelectID(0);
            SelectPanel();

            divActivo.Visible = false;
            divDireccion.Visible = true;
            divListaDirecciones.Visible = false;
            divPanelDirecciones.Visible = false;
            divContactoButtonsPanel.Visible = false;
            btnSave.Text = "Agregar";
            btnDelete.Visible = false;

            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void SetEmpresa(int empresaId)
        {
            Empresa empresa;

            if (EmpresaID != empresaId)
            {
                empresa = new Empresa(empresaId);
                EmpresaID = empresa.ID;
                EmpresaMexicana = empresa.EsEmpresaMexicana();
                EmpresaPais = !string.IsNullOrEmpty(empresa.Direccion.ClavePais) ? empresa.Direccion.ClavePais : LocalConstants.PaisesClaves.Mexico;
                lblRFCLabel.Text = EmpresaMexicana ? "RFC" : "ID Fiscal";
                revRFC.Enabled = EmpresaMexicana;
                lblCPLabel.Text = EmpresaMexicana ? "C.P." : "ZIP";
                divEsExtrangero.Visible = EmpresaMexicana;
                if (EmpresaMexicana)
                    Tabs.ShowTab("Datos Fiscales");
                else
                    Tabs.HideTab("Datos Fiscales");
            }
        }

        private void ReadObject(int id)
        {
            Cliente cliente;
            ClienteConfigCFDI configCfdi;

            try
            {
                cliente = new Cliente(id);
                if (cliente == null || cliente.NotSet)
                    throw new ASSafeMessageException("Cliente no encontrado");

                configCfdi = cliente.ConfigCFDI();
                SetEmpresa(cliente.EmpresaID);
                ClienteID = cliente.ID;
                divNumero.Visible = true;
                lblNumero.Text = cliente.Numero.ToString();
                chbActivo.Checked = cliente.Activo;
                txbNombre.Text = cliente.Nombre;
                txbRFC.Text = cliente.RFC;
                chbExtranjero.Checked = cliente.EsExtranjero;
                txbNumRegIdTrib.Text = cliente.IdFiscal;
                txbNombreFiscal.Text = cliente.NombreFiscal;
                if (!ReadDireccion(cliente))
                    return;
                txbPeriodoPago.Text = cliente.PeriodoDePago.ToString();
                if (cliente.DiaDePago == null) ddlDiaDePago.SelectedValue = "-1";
                else ddlDiaDePago.SelectedValue = ((int)cliente.DiaDePago).ToString();
                if (string.IsNullOrEmpty(cliente.TipoPersona))
                    rbtnlTipoPersona.SelectedIndex = -1;
                else
                    rbtnlTipoPersona.SelectedValue = cliente.TipoPersona;
                LeerCatalogosTipoPersona();
                if (ddlRegimenFiscal.Items.FindByValue(configCfdi.RegimenFiscal) != null)
                    ddlRegimenFiscal.SelectedValue = configCfdi.RegimenFiscal;
                if (ddlUsoCFDI.Items.FindByValue(configCfdi.UsoCFDI) != null)
                    ddlUsoCFDI.SelectedValue = configCfdi.UsoCFDI;
                ddlIVAAplicar.SelectedValue = !cliente.IVAAplicar ? "3" : cliente.IVAGravado ? "1" : cliente.IVAExento ? "2" : "0";

                AjusteExtranjero(cliente.EsExtranjero);
                ShowContactoPanel(false);

                ReadContactos(cliente);

                if (cliente.EsPublicoEnGeneral)
                {
                    btnSave.Enabled = false;
                    btnCancel.Enabled = false;
                    btnDelete.Enabled = false;
                }

                divActivo.Visible = true;
                divPanelDirecciones.Visible = true;
                divContactoButtonsPanel.Visible = !cliente.EsPublicoEnGeneral;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to read object");
                Show();
            }
        }

        private void SaveObject()
        {
            bool addingNew;
            Cliente cliente;
            ClienteConfigCFDI configCfdi;

            try
            {
                addingNew = ClienteID == -1;

                if (ClienteID == -1)
                    cliente = new Cliente() { EmpresaID = EmpresaID };
                else
                    cliente = new Cliente(ClienteID);
                cliente.Activo = chbActivo.Checked;
                cliente.Nombre = txbNombre.Text;
                cliente.RFC = txbRFC.Text;
                cliente.NombreFiscal = txbNombreFiscal.Text;
                cliente.IdFiscal = txbNumRegIdTrib.Text;
                cliente.TipoPersona = rbtnlTipoPersona.SelectedIndex == -1 ? null : rbtnlTipoPersona.SelectedValue;
                cliente.IVAAplicar = ddlIVAAplicar.SelectedValue != "3";
                cliente.IVAGravado = ddlIVAAplicar.SelectedValue == "1";
                cliente.IVAExento = ddlIVAAplicar.SelectedValue == "2";

                if (txbPeriodoPago.Text == "") cliente.PeriodoDePago = null;
                else cliente.PeriodoDePago = Convert.ToInt32(txbPeriodoPago.Text);
                if (ddlDiaDePago.SelectedValue == "-1") cliente.DiaDePago = null;
                else cliente.DiaDePago = (DayOfWeek)Convert.ToInt32(ddlDiaDePago.SelectedValue);
                cliente.Save();
                ClienteID = cliente.ID;

                cliente.Direccion.Direcciones = txbDireccion.Text;
                cliente.Direccion.Direcciones2 = txbDireccion2.Text;
                cliente.Direccion.Ciudad = txbCiudad.Text;
                cliente.Direccion.Estado = txbEstado.Text;
                cliente.Direccion.ClavePais = ddlPais.SelectedValue;
                cliente.Direccion.Pais = ddlPais.SelectedItem.Text;
                cliente.Direccion.CP = txbCP.Text;
                cliente.Direccion.Telefono = txbTelefono.Text;
                cliente.Direccion.Correo = txbCorreo.Text;
                cliente.Direccion.Save();

                if (addingNew && !string.IsNullOrWhiteSpace(txbContactoNombre.Text))
                    SaveContacto();

                configCfdi = cliente.ConfigCFDI();
                configCfdi.NumRegIdTrib = txbNumRegIdTrib.Text;
                configCfdi.RegimenFiscal = ddlRegimenFiscal.SelectedValue;
                configCfdi.UsoCFDI = ddlUsoCFDI.SelectedValue;
                configCfdi.Save();

                Saved?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to save object");
                Show();
            }
        }

        private void DeleteObject()
        {
            Cliente cliente;

            try
            {
                cliente = new Cliente(ClienteID);
                cliente.Delete();
                Deleted?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to delete object");
                Show();
            }
        }

        private void AjusteExtranjero(bool esExtranjero)
        {
            if (EmpresaMexicana)
            {
                txbRFC.Enabled = !esExtranjero;
                divNumRegIdTrib.Visible = esExtranjero;
                ddlPais.Enabled = esExtranjero;
                rbtnlTipoPersona.Enabled = !esExtranjero;
                divTipoPersona.Visible = !esExtranjero;
                ddlRegimenFiscal.Enabled = !esExtranjero;
            }
            else
                ddlPais.Enabled = true;
        }

        #region Direcciones
        private bool ReadDireccion(Cliente cliente = null)
        {
            try
            {
                if (cliente == null)
                    cliente = new Cliente(ClienteID);

                txbDireccion.Text = cliente.Direccion.Direcciones;
                txbDireccion2.Text = cliente.Direccion.Direcciones2;
                txbCiudad.Text = cliente.Direccion.Ciudad;
                txbEstado.Text = cliente.Direccion.Estado;
                if (ddlPais.Items.FindByValue(cliente.Direccion.ClavePais) != null)
                    ddlPais.SelectedValue = cliente.Direccion.ClavePais;
                txbCP.Text = cliente.Direccion.CP;
                txbTelefono.Text = cliente.Direccion.Telefono;
                txbCorreo.Text = cliente.Direccion.Correo;

                dlstListaDirecciones.DataSource = cliente.Direcciones;
                dlstListaDirecciones.DataBind();

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al leer la dirección del cliente");
            }

            return false;
        }

        private bool AddDireccion(int direccionId)
        {
            ClienteDireccion clienteDireccion;

            try
            {
                clienteDireccion = new ClienteDireccion(ClienteID, direccionId);
                clienteDireccion.Save();

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar agregar dirección");
            }

            return false;
        }

        private bool DeleteDireccion(int direccionId)
        {
            Cliente cliente;

            try
            {
                cliente = new Cliente(ClienteID);

                if (cliente.DireccionID == direccionId)
                    throw new ASSafeMessageException("La dirección principal del cliente no puede ser borrada");

                ClienteDireccion.Delete(direccionId);
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar la dirección");
            }

            return false;
        }

        private void ViewListaDirecciones()
        {
            Cliente cliente;

            try
            {
                cliente = new Cliente(ClienteID);
                dlstListaDirecciones.DataSource = cliente.Direcciones;
                dlstListaDirecciones.DataBind();

                divDireccion.Visible = false;
                divListaDirecciones.Visible = true;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer la lista de direcciones");
            }
        }
        #endregion

        #region Contactos
        private void ReadContactos(Cliente cliente = null)
        {
            if (cliente == null)
                cliente = new Cliente(ClienteID);

            dlstContactos.DataSource = cliente.Contactos.OrderBy(c => c.Nombre);
            dlstContactos.DataBind();
        }

        private void ShowContactoPanel(bool visible)
        {
            divDatosContacto.Visible = visible;
            btnAddContacto.Visible = !visible;
            btnSaveContacto.Visible = visible;
            btnCancelContacto.Visible = visible;
            if (visible == false)
                btnDeleteContacto.Visible = false;
        }

        private void ClearFieldsContacto()
        {
            ClienteContactoID = -1;
            txbContactoNombre.Text = "";
            txbContactoTelefono.Text = "";
            txbContactoCorreo.Text = "";
            txbContactoDepartamento.Text = "";
            txbContactoPuesto.Text = "";

            btnSaveContacto.Text = "Agregar";
            btnDeleteContacto.Visible = false;
        }

        private bool ReadContacto(int contactoId)
        {
            ClienteContacto contacto;

            try
            {
                ClearFieldsContacto();
                contacto = new ClienteContacto(contactoId);
                if (contacto == null || contacto.NotSet)
                    throw new ASSafeMessageException("Contacto no encontrado");
                ClienteContactoID = contacto.ID;
                txbContactoNombre.Text = contacto.Nombre;
                txbContactoTelefono.Text = contacto.Telefono;
                txbContactoCorreo.Text = contacto.Correo;
                txbContactoDepartamento.Text = contacto.Departamento;
                txbContactoPuesto.Text = contacto.Puesto;

                btnSaveContacto.Text = "Guardar";
                btnDeleteContacto.Visible = true;

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageContacto.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al leer el contacto");
            }

            return false;
        }

        private bool SaveContacto()
        {
            Cliente cliente;
            ClienteContacto clienteContacto;

            try
            {
                cliente = new Cliente(ClienteID);
                if (ClienteContactoID == -1)
                    cliente.AgregarContacto(
                        txbContactoNombre.Text,
                        txbContactoTelefono.Text,
                        txbContactoCorreo.Text,
                        txbContactoDepartamento.Text,
                        txbContactoPuesto.Text);
                else
                {
                    clienteContacto = new ClienteContacto(ClienteContactoID);
                    clienteContacto.Contacto.Nombre = txbContactoNombre.Text;
                    clienteContacto.Contacto.Telefono = txbContactoTelefono.Text;
                    clienteContacto.Contacto.Correo = txbContactoCorreo.Text;
                    clienteContacto.Contacto.Departamento = txbContactoDepartamento.Text;
                    clienteContacto.Contacto.Puesto = txbContactoPuesto.Text;
                    clienteContacto.Contacto.Save();
                }

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageContacto.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar agregar contacto");
            }

            return false;
        }

        private bool DeleteContacto(int contactoId)
        {
            try
            {
                ClienteContacto.Delete(contactoId);
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageContacto.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar contacto");
            }

            return false;
        }
        #endregion

        #endregion

        #region Public Methods

        public void Close()
        {
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Add(int empresaId)
        {
            Modo = Modos.Agregar;
            SetEmpresa(empresaId);
            ClearFields();
            Open();
            txbNombre.Focus();
        }

        public void Edit(int id)
        {
            Modo = Modos.Editar;
            ClearFields();
            ReadObject(id);

            btnSave.Text = "Guardar";
            btnDelete.Visible = true;
            Open();
            txbNombre.Focus();
        }
        #endregion
    }
}