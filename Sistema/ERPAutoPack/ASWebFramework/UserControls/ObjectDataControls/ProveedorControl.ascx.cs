using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.CatalogosSAT;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;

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
            Page.Validate();
            if (Page.IsValid)
                CambiarSeccion(Tabs.SelectedID);
            else
                Tabs.SelectID(Tabs.PrevID);
            Show();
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
                        BorrarContacto();
                        Show();
                        break;
                    default:
                        Show();
                        break;
                }
            else
                Show();
        }

        #region Contactos
        protected void lbxContactos_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReadContacto(Convert.ToInt32(lbxContactos.SelectedValue));
            Show();
            lbxContactos.SelectedIndex = -1;
            txbContacto.Focus();
        }

        protected void ibtnGuardarContacto_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            GuardarContacto();
            Show();
        }

        protected void ibtnBorrarContacto_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            MessageBox.ShowDialog("DeleteContacto", "¿Deseas borrar este contacto?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            Show();
        }

        protected void ibtnCancelarContacto_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ClearFieldsContacto();
            Show();
        }
        #endregion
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
                Tabs.AddTabs("General", "Direccion", "Otros");

                ddlPais.DataSource = CatPais.GetCatalogo(true).OrderBy(p => p.Descripcion);
                ddlPais.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
                Show();
            }
        }

        private void CambiarSeccion(int seccion)
        {
            divGeneral.Visible = false;
            divDirecciones.Visible = false;
            divOtros.Visible = false;

            switch (seccion)
            {
                case 0: divGeneral.Visible = true; break;
                case 1: divDirecciones.Visible = true; break;
                case 2: divOtros.Visible = true; break;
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
            lbxContactos.Items.Clear();
            pnlContactos.Visible = false;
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

            AjusteExtranjero(false);

            ClearFieldsContacto();

            divActivo.Visible = false;

            btnSave.Text = "Agregar";
            btnDelete.Visible = false;

            Tabs.SelectID(0, true);
        }
        private void ClearFieldsContacto()
        {
            hfldContactoID.Value = "-1";
            txbContacto.Text = "";

            ibtnGuardarContacto.ImageUrl = "~/resources/images/add-icon.png";
            ibtnBorrarContacto.Visible = false;
            ibtnCancelarContacto.Visible = false;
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

                lbxContactos.DataSource = proveedor.Contactos.OrderBy(c => c.Contacto);
                lbxContactos.DataBind();
                pnlContactos.Visible = true;
                pnlContactos.DefaultButton = "ibtnGuardarContacto";

                divActivo.Visible = true;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to read object");
                Show();
            }
        }
        private void ReadContactos(Proveedor proveedor = null)
        {
            if (proveedor == null)
                proveedor = new Proveedor(ProveedorID);

            lbxContactos.DataSource = proveedor.Contactos;
            lbxContactos.DataBind();
        }

        private void SaveObject()
        {
            Proveedor proveedor;

            try
            {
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
        private void ReadContacto(int contactoId)
        {
            ProveedorContacto contacto;

            try
            {
                contacto = new ProveedorContacto(contactoId);
                if (contacto != null && !contacto.NotSet)
                {
                    hfldContactoID.Value = contacto.ID.ToString();
                    txbContacto.Text = contacto.Contacto;

                    ibtnGuardarContacto.ImageUrl = "~/resources/images/ok-icon.png";
                    ibtnBorrarContacto.Visible = true;
                    ibtnCancelarContacto.Visible = true;
                }
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los contactos");
            }
        }

        private void GuardarContacto()
        {
            Proveedor proveedor;
            ProveedorContacto contacto;

            if (string.IsNullOrWhiteSpace(txbContacto.Text))
                return;

            try
            {
                proveedor = new Proveedor(ProveedorID);
                if (hfldContactoID.Value == "-1")
                    proveedor.AgregarContacto(txbContacto.Text);
                else
                {
                    contacto = new ProveedorContacto(Convert.ToInt32(hfldContactoID.Value));
                    contacto.Contacto = txbContacto.Text;
                    contacto.Save();
                }

                ClearFieldsContacto();
                ReadContactos(proveedor);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar el contacto");
                Show();
            }
        }

        private void BorrarContacto()
        {
            try
            {
                ProveedorContacto.Delete(Convert.ToInt32(hfldContactoID.Value));

                ClearFieldsContacto();
                ReadContactos();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar contacto");
                Show();
            }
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