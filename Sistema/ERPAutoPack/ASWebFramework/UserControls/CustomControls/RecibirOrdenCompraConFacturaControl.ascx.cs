using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class RecibirOrdenCompraConFacturaControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Recibido;
        public event EventHandler Error;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int OrdenCompraID
        {
            get => (int)(ViewState["OrdenCompraID"] ?? -1);
            set => ViewState.Add("OrdenCompraID", value);
        }
        #endregion

        #region Public Properties
        public string ErrorMessage
        {
            get => ViewState["ErrorMessage"] as string;
            set => ViewState.Add("ErrorMessage", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            HidePanels();
        }

        protected void btnRecibir_Click(object sender, EventArgs e)
        {
            if (RecibirOrdenCompra())
                MessageBox.ShowDialog("FacturaRecibida", "La factura ha sido recibida");
            else
                Show();
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "FacturaRecibida":
                        break;
                    default:
                        Show();
                        break;
                }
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

        private void ThrowErrorMessage(string errorMessage)
        {
            ErrorMessage = errorMessage;
            Error?.Invoke(this, EventArgs.Empty);
        }

        private void Show()
        {
            pnlData.Visible = true;
        }

        private void Hide()
        {
            pnlData.Visible = false;
        }

        private void ClearFields()
        {
            OrdenCompraID = -1;
            txbOrdenCompra.Text = "";
            txbFacturaNumero.Text = "";
            txbTotal.Text = "";
            lblMoneda.Text = "";

            txbOrdenCompra.Enabled = true;
        }

        private bool ReadOrdenCompra(int ordenCompraId)
        {
            OrdenCompra ordenCompra;

            try
            {
                ordenCompra = new OrdenCompra(ordenCompraId);
                if (ordenCompra == null || ordenCompra.NotSet)
                    return true;
                else if (ordenCompra.Cancelado)
                    throw new ASSafeMessageException("Orden de compra está cancelada");
                else if (!ordenCompra.Guardado)
                    throw new ASSafeMessageException("Orden de compra no está guardada");

                EmpresaID = ordenCompra.EmpresaID;
                OrdenCompraID = ordenCompra.ID;
                txbOrdenCompra.Text = ordenCompra.Folio;
                txbOrdenCompra.Enabled = false;
                lblMoneda.Text = ordenCompra.Moneda.Clave;

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                ThrowErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer la orden de compra"));
            }

            return false;
        }

        private bool RecibirOrdenCompra()
        {
            OrdenCompra ordenCompra;

            try
            {
                if (OrdenCompraID == -1)
                    ordenCompra = OrdenCompra.GetEmitidoByNumero(EmpresaID, txbOrdenCompra.Text);
                else
                    ordenCompra = new OrdenCompra(OrdenCompraID);
                if (ordenCompra == null)
                    throw new ASSafeMessageException("Orden de compra no encontrada");

                ordenCompra.RecibirConFactura(txbFacturaNumero.Text, string.IsNullOrEmpty(txbTotal.Text) ? 0 : Convert.ToDouble(txbTotal.Text));

                Recibido?.Invoke(this, EventArgs.Empty);
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar recibir orden de compra con factura");
            }

            return false;
        }
        #endregion

        #region Public Methods
        public void Close()
        {
            Hide();
        }

        public void Abrir(int empresaId)
        {
            EmpresaID = empresaId;
            ClearFields();

            Show();
            txbOrdenCompra.Focus();
        }

        public void AbrirConOrdenCompra(int ordenCompraId)
        {
            ClearFields();
            if (ReadOrdenCompra(ordenCompraId))
            {
                Show();
                txbFacturaNumero.Focus();
            }
        }
        #endregion
    }
}