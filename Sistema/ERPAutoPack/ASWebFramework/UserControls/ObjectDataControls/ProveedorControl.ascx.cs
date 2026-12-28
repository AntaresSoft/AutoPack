using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.CatalogosSAT;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class ProveedorControl : System.Web.UI.UserControl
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
        private double PorcentajeImpuesto
        {
            get => (double)(ViewState["PorcentajeImpuesto"] ?? 0.0);
            set => ViewState.Add("PorcentajeImpuesto", value);
        }

        private int ProveedorContactoID
        {
            get => (int)(ViewState["ProveedorContactoID"] ?? -1);
            set => ViewState.Add("ProveedorContactoID", value);
        }
        #endregion

        #region Public Properties
        public int ProveedorID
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
                txbRFC.Text = "XEXX010101000";
            else
                txbRFC.Text = "";
            txbNumRegIdTrib.Text = "";

            if (chbExtranjero.Checked)
                ddlPais.SelectedIndex = 0;
            else
                ddlPais.SelectedValue = LocalConstants.PaisesClaves.Mexico;
            AjusteExtranjero(chbExtranjero.Checked);
            Show();
        }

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
            MessageBox.Value = ProveedorContactoID.ToString();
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
            MessageBox.ShowDialog("Delete", "¿Deseas borrar este proveedor?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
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
                Tabs.AddTabs("General", "Dirección", "Contactos", "Programación Pago");

                ddlPais.DataSource = CatPais.GetCatalogo(true).OrderBy(p => p.Descripcion);
                ddlPais.DataBind();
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
            ProveedorID = -1;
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
            txbIVA.Text = PorcentajeImpuesto == 0 ? "" : (PorcentajeImpuesto * 100).ToString("0.######");

            dlstContactos.DataSource = null;
            dlstContactos.DataBind();

            AjusteExtranjero(false);
            ClearFieldsContacto();
            ShowContactoPanel(true);

            Tabs.SelectID(0);
            SelectPanel();

            divActivo.Visible = false;
            divContactoButtonsPanel.Visible = false;
            btnSave.Text = "Agregar";
            btnDelete.Visible = false;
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
                PorcentajeImpuesto = empresa.IVAPorc();
                lblRFCLabel.Text = EmpresaMexicana ? "RFC" : "ID Fiscal";
                revRFC.Enabled = EmpresaMexicana;
                lblCPLabel.Text = EmpresaMexicana ? "C.P." : "ZIP";
                divEsExtrangero.Visible = EmpresaMexicana;
                lblImpuestoLabel.Text = EmpresaMexicana ? "IVA" : "Tax";
            }
        }

        private void ReadObject(int id)
        {
            Proveedor proveedor;

            try
            {
                proveedor = new Proveedor(id);
                if (proveedor == null || proveedor.NotSet)
                    throw new ASSafeMessageException("Proveedor no encontrado");

                SetEmpresa(proveedor.EmpresaID);
                ProveedorID = proveedor.ID;
                divNumero.Visible = true;
                lblNumero.Text = proveedor.Numero.ToString();
                chbActivo.Checked = proveedor.Activo;
                txbNombre.Text = proveedor.Nombre;
                txbRFC.Text = proveedor.RFC;
                txbNumRegIdTrib.Text = proveedor.IdFiscal;
                txbNombreFiscal.Text = proveedor.NombreFiscal;
                txbDireccion.Text = proveedor.Direccion.Direcciones;
                txbDireccion2.Text = proveedor.Direccion.Direcciones2;
                txbCiudad.Text = proveedor.Direccion.Ciudad;
                txbEstado.Text = proveedor.Direccion.Estado;
                if (ddlPais.Items.FindByValue(proveedor.Direccion.ClavePais) != null)
                    ddlPais.SelectedValue = proveedor.Direccion.ClavePais;
                txbCP.Text = proveedor.Direccion.CP;
                txbTelefono.Text = proveedor.Direccion.Telefono;
                txbCorreo.Text = proveedor.Direccion.Correo;
                txbPeriodoPago.Text = proveedor.PeriodoDePago.ToString();
                if (proveedor.DiaDePago == null) ddlDiaDePago.SelectedValue = "-1";
                else ddlDiaDePago.SelectedValue = ((int)proveedor.DiaDePago).ToString();
                txbIVA.Text = (proveedor.ImpuestoPorc * 100).ToString("0.######");

                AjusteExtranjero(proveedor.EsExtranjero);
                ShowContactoPanel(false);

                ReadContactos(proveedor);

                divActivo.Visible = true;
                divContactoButtonsPanel.Visible = true;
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
            Proveedor proveedor;

            try
            {
                addingNew = ProveedorID == -1;

                if (ProveedorID == -1)
                    proveedor = new Proveedor() { EmpresaID = EmpresaID };
                else
                    proveedor = new Proveedor(ProveedorID);
                proveedor.Activo = chbActivo.Checked;
                proveedor.Nombre = txbNombre.Text;
                proveedor.RFC = txbRFC.Text;
                proveedor.NombreFiscal = txbNombreFiscal.Text;
                proveedor.IdFiscal = txbNumRegIdTrib.Text;
                proveedor.ImpuestoPorc = txbIVA.Text.Trim() == "" ? 0 : Convert.ToDouble(txbIVA.Text) / 100;

                if (txbPeriodoPago.Text == "") proveedor.PeriodoDePago = null;
                else proveedor.PeriodoDePago = Convert.ToInt32(txbPeriodoPago.Text);
                if (ddlDiaDePago.SelectedValue == "-1") proveedor.DiaDePago = null;
                else proveedor.DiaDePago = (DayOfWeek)Convert.ToInt32(ddlDiaDePago.SelectedValue);
                proveedor.Save();
                ProveedorID = proveedor.ID;

                proveedor.Direccion.Direcciones = txbDireccion.Text;
                proveedor.Direccion.Direcciones2 = txbDireccion2.Text;
                proveedor.Direccion.Ciudad = txbCiudad.Text;
                proveedor.Direccion.Estado = txbEstado.Text;
                proveedor.Direccion.ClavePais = ddlPais.SelectedValue;
                proveedor.Direccion.Pais = ddlPais.SelectedItem.Text;
                proveedor.Direccion.CP = txbCP.Text;
                proveedor.Direccion.Telefono = txbTelefono.Text;
                proveedor.Direccion.Correo = txbCorreo.Text;
                proveedor.Direccion.Save();

                if (addingNew && !string.IsNullOrWhiteSpace(txbContactoNombre.Text))
                    SaveContacto();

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
            Proveedor proveedor;

            try
            {
                proveedor = new Proveedor(ProveedorID);
                proveedor.Delete();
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
            }
            else
                ddlPais.Enabled = true;
        }

        #region Contactos
        private void ReadContactos(Proveedor proveedor = null)
        {
            if (proveedor == null)
                proveedor = new Proveedor(ProveedorID);

            dlstContactos.DataSource = proveedor.Contactos.OrderBy(c => c.Nombre);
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
            ProveedorContactoID = -1;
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
            ProveedorContacto contacto;

            try
            {
                ClearFieldsContacto();
                contacto = new ProveedorContacto(contactoId);
                if (contacto == null || contacto.NotSet)
                    throw new ASSafeMessageException("Contacto no encontrado");
                ProveedorContactoID = contacto.ID;
                txbContactoNombre.Text = contacto.Nombre;
                txbContactoTelefono.Text = contacto.Telefono;
                txbContactoCorreo.Text = contacto.Correo;
                txbContactoDepartamento.Text = contacto.Departamento;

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
            Proveedor proveedor;
            ProveedorContacto proveedorContacto;

            try
            {
                proveedor = new Proveedor(ProveedorID);
                if (ProveedorContactoID == -1)
                    proveedorContacto = proveedor.AgregarContacto(
                        txbContactoNombre.Text,
                        txbContactoTelefono.Text,
                        txbContactoCorreo.Text,
                        txbContactoDepartamento.Text,
                        txbContactoPuesto.Text);
                else
                {
                    proveedorContacto = new ProveedorContacto(ProveedorContactoID);
                    proveedorContacto.Contacto.Nombre = txbContactoNombre.Text;
                    proveedorContacto.Contacto.Telefono = txbContactoTelefono.Text;
                    proveedorContacto.Contacto.Correo = txbContactoCorreo.Text;
                    proveedorContacto.Contacto.Departamento = txbContactoDepartamento.Text;
                    proveedorContacto.Contacto.Puesto = txbContactoPuesto.Text;
                    proveedorContacto.Contacto.Save();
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
                ProveedorContacto.Delete(contactoId);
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