using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.CatalogosSAT;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class DireccionControl : System.Web.UI.UserControl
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
        #endregion

        #region Public Properties
        public int DireccionID
        {
            get => Convert.ToInt32(ViewState["DireccionID"] ?? -1);
            set => ViewState.Add("DireccionID", value);
        }
        public bool NuevaDireccion
        {
            get => (bool)(ViewState["NuevaDireccion"] ?? false);
            set => ViewState.Add("NuevaDireccion", value);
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveDireccion();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Delete", "¿Deseas borrar esta dirección?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            Show();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "Delete":
                        DeleteDireccion();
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

        private void ClearFields(string pais = null)
        {
            DireccionID = -1;
            txbDireccion.Text = "";
            txbDireccion2.Text = "";
            txbCiudad.Text = "";
            txbEstado.Text = "";
            if (string.IsNullOrEmpty(pais))
                pais = LocalConstants.PaisesClaves.Mexico;
            if (ddlPais.Items.FindByValue(pais) != null)
                ddlPais.SelectedValue = pais;
            else
                ddlPais.SelectedIndex = 0;
            txbCP.Text = "";
            txbTelefono.Text = "";
            txbCorreo.Text = "";
            txbNombreEmpresa.Text = "";
            txbContacto.Text = "";

            btnSave.Text = "Agregar";
            btnDelete.Visible = false;
        }

        private void ReadDireccion(int id)
        {
            Direccion direccion;
            try
            {
                direccion = new Direccion(id);
                DireccionID = direccion.ID;
                txbDireccion.Text = direccion.Direcciones;
                txbDireccion2.Text = direccion.Direcciones2;
                txbCiudad.Text = direccion.Ciudad;
                txbEstado.Text = direccion.Estado;
                if (ddlPais.Items.FindByValue(direccion.ClavePais) != null)
                    ddlPais.SelectedValue = direccion.ClavePais;
                txbCP.Text = direccion.CP;
                txbTelefono.Text = direccion.Telefono;
                txbCorreo.Text = direccion.Correo;
                txbNombreEmpresa.Text = direccion.NombreEmpresa;
                txbContacto.Text = direccion.Contacto;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer dirección");
                Show();
            }
        }

        private void SaveDireccion()
        {
            Direccion direccion;

            try
            {
                NuevaDireccion = false;
                if (DireccionID == -1)
                {
                    NuevaDireccion = true;
                    direccion = new Direccion();
                }
                else
                    direccion = new Direccion(DireccionID);

                direccion.Direcciones = txbDireccion.Text;
                direccion.Direcciones2 = txbDireccion2.Text;
                direccion.Ciudad = txbCiudad.Text;
                direccion.Estado = txbEstado.Text;
                direccion.ClavePais = ddlPais.SelectedValue;
                direccion.Pais = ddlPais.SelectedItem.Text;
                direccion.CP = txbCP.Text;
                direccion.Telefono = txbTelefono.Text;
                direccion.Correo = txbCorreo.Text;
                direccion.NombreEmpresa = txbNombreEmpresa.Text;
                direccion.Contacto = txbContacto.Text;
                direccion.Save();
                DireccionID = direccion.ID;

                Saved?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar dirección");
                Show();
            }
        }

        private void DeleteDireccion()
        {
            try
            {
                Deleted?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar dirección");
                Show();
            }
        }
        #endregion

        #region Public Methods

        public void Close()
        {
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Add(string pais = null)
        {
            ClearFields(pais);
            Open();
            txbDireccion.Focus();
        }

        public void Edit(int id)
        {
            ClearFields();
            ReadDireccion(id);

            btnSave.Text = "Guardar";
            btnDelete.Visible = true;
            Open();
            txbDireccion.Focus();
        }
        #endregion
    }
}