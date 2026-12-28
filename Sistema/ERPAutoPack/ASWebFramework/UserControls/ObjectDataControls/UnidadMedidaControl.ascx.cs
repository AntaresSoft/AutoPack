using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class UnidadMedidaControl : System.Web.UI.UserControl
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
        #endregion

        #region Public Properties
        public int UnidadMedidaID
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

        protected void btnBuscarClaveUnidad_Click(object sender, EventArgs e)
        {
            BuscarUnidadMedidaSAT.Abrir(EmpresaID);
            Show();

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void BuscarUnidadMedidaSAT_Seleccionado(object o, EventArgs e)
        {
            txbCatClaveUnidad.Text = BuscarUnidadMedidaSAT.ClaveUnidad;
            Show();

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void BuscarUnidadMedidaSAT_Click(object o, EventArgs e)
        {
            Show();

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveObject();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Delete", "¿Deseas borrar esta unidad de medida?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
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
                        DeleteObject();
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
            UnidadMedidaID = -1;
            txbNombre.Text = "";
            txbAbreviacion.Text = "";
            txbCatClaveUnidad.Text = "";

            btnSave.Text = "Agregar";
            btnDelete.Visible = false;

            txbNombre.Enabled = true;
            txbAbreviacion.Enabled = true;
            btnBuscarClaveUnidad.Visible = true;
            btnSave.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void ReadObject(int id)
        {
            UnidadMedida unidadMedida;

            try
            {
                unidadMedida = new UnidadMedida(id);
                if (unidadMedida == null || unidadMedida.NotSet)
                    return;

                UnidadMedidaID = unidadMedida.ID;
                txbNombre.Text = unidadMedida.Nombre;
                txbAbreviacion.Text = unidadMedida.Abreviacion;
                txbCatClaveUnidad.Text = unidadMedida.CatClaveUnidad;

                if (unidadMedida.CatClaveUnidad == "ACT")
                {
                    txbNombre.Enabled = false;
                    txbAbreviacion.Enabled = false;
                    btnBuscarClaveUnidad.Visible = false;
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar abrir unidad de medida");
                Show();
            }
        }

        private void SaveObject()
        {
            UnidadMedida unidadMedida;

            try
            {
                if (UnidadMedidaID == -1)
                    unidadMedida = new UnidadMedida() { EmpresaID = EmpresaID };
                else
                    unidadMedida = new UnidadMedida(UnidadMedidaID);
                unidadMedida.Nombre = txbNombre.Text;
                unidadMedida.Abreviacion = txbAbreviacion.Text;
                unidadMedida.CatClaveUnidad = txbCatClaveUnidad.Text;
                unidadMedida.Save();

                Saved?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar unidad de medida");
                Show();
            }
        }

        private void DeleteObject()
        {
            try
            {
                UnidadMedida.Delete(UnidadMedidaID);

                Deleted?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar unidad de medida");
                Show();
            }
        }
        #endregion

        #region Public Methods

        public void Close()
        {
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Add(int empresaId)
        {
            EmpresaID = empresaId;

            ClearFields();
            Open();
            txbNombre.Focus();
        }

        public void Edit(int id)
        {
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