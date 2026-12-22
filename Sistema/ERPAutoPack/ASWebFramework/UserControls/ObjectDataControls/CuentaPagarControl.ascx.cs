using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class CuentaPagarControl : System.Web.UI.UserControl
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
        private int CuentaPorPagarPagoID
        {
            get => Convert.ToInt32(ViewState["CuentaPorPagarPagoID"] ?? -1);
            set => ViewState.Add("CuentaPorPagarPagoID", value);
        }
        protected bool ReadOnly
        {
            get => (bool)(ViewState["ReadOnly"] ?? false);
            set => ViewState.Add("ReadOnly", value);
        }
        #endregion

        #region Public Properties
        public int CuentaPorPagarID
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

        protected void SeleccionarProveedorControl_ProveedorSeleccionado(object sender, EventArgs e)
        {
            SeleccionarProveedor(SeleccionarProveedorControl.ProveedorID);
            GetFechaProgramacionPago();
            Show();
            txbDescripcion.Focus();
        }

        protected void SeleccionarProveedorControl_NuevoProveedor(object sender, EventArgs e)
        {
            ProveedorControl.Add(EmpresaID);
        }

        protected void ProveedorControl_Saved(object sender, EventArgs e)
        {
            SeleccionarProveedor(ProveedorControl.ProveedorID);
            Show();
            txbDescripcion.Focus();
        }

        protected void ProveedorControl_Canceled(object sender, EventArgs e)
        {
            SeleccionarProveedorControl.Abrir(EmpresaID);
        }

        protected void txbFechaEmision_TextChanged(object sender, EventArgs e)
        {
            GetFechaProgramacionPago();
            Show();
        }

        protected void Tabs_Selected(object sender, EventArgs e)
        {
            Show();
            divTabPagos.Visible = Tabs.SelectedID == 0;
            divTabArchivos.Visible = Tabs.SelectedID == 1;

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool adding;

            adding = CuentaPorPagarID == -1;
            SaveObject();
            Click?.Invoke(this, EventArgs.Empty);

            if (!adding)
                Show();
        }

        protected void btnAddPago_Click(object sender, EventArgs e)
        {
            ClearFieldsPago();
            ShowAddPago();
            Show();
            txbFechaPago.Focus();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCancelCuenta_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("CancelarCuenta", "¿Deseas cancelar esta cuenta por pagar?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            Show();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Delete", "¿Deseas borrar esta cuenta por pagar?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            Show();
            Click?.Invoke(this, EventArgs.Empty);
        }

        #region AddPago
        protected void ddlPagoMoneda_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetTipoCambioPago();

            Show();
            ShowAddPago();
        }

        protected void btnSavePago_Click(object sender, EventArgs e)
        {
            if (!SavePago())
                ShowAddPago();
            else
                ReadObject(CuentaPorPagarID);
            Show();
        }

        protected void btnCancelPago_Click(object sender, EventArgs e)
        {
            Show();
        }

        protected void dlstPagos_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            if (ReadOnly)
                Show();
            else
            {
                id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
                switch (e.CommandName)
                {
                    case "Edit":
                        ClearFieldsPago();
                        ReadPago(id);
                        Show();
                        ShowAddPago();
                        break;
                    case "Delete":
                        MessageBox.Value = id.ToString();
                        MessageBox.ShowDialog("DeletePago", "¿Deseas borrar el pago seleccionado?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
                        Show();
                        break;
                }
            }
        }
        #endregion

        #region Archivos
        protected void btnAdjuntarArchivo_Click(object sender, EventArgs e)
        {
            AdjuntarArchivosControl.Abrir(
                LocalConstants.FolderNames.ArchivosCuentasPagar,
                CuentaPorPagarID.ToString(),
                CuentaPorPagarID.ToString());

            Show();
        }

        protected void AdjuntarArchivosControl_ArchivoAdjuntado(object sender, AdjuntarArchivoEventArgs e)
        {
            AdjuntarArchivo(Convert.ToInt32(AdjuntarArchivosControl.Valores[0]), e.FilePath);
            Show();
        }

        protected void AdjuntarArchivosControl_MessageReturned(object sender, ReturnMessageEventArgs e)
        {
            MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            Show();
        }

        protected void AdjuntarArchivosControl_Cerrado(object sender, EventArgs e)
        {
            Edit(Convert.ToInt32(AdjuntarArchivosControl.Valores[0]));
            Tabs.SelectID(1, true);
        }

        protected void dlstArchivos_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    OpenArchivo(id);
                    break;
                case "Delete":
                    MessageBox.Value = id.ToString();
                    MessageBox.ShowDialog("DeleteArchivo", "¿Deseas borrar el archivo seleccionado?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
                    break;
            }
            Show();
        }

        protected void dlstArchivos_ItemCreated(object sender, DataListItemEventArgs e)
        {
            LinkButton button;
            DataListItem item = e.Item;

            if (item.ItemIndex >= 0)
            {
                button = (LinkButton)e.Item.FindControl("lbtnSelect");
                ScriptManager.GetCurrent(this.Page).RegisterPostBackControl(button);
            }
        }
        #endregion

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "CancelarCuenta":
                        if (!CancelarCuenta())
                            Show();
                        break;
                    case "Delete":
                        DeleteObject();
                        Close();
                        break;
                    case "DeletePago":
                        if (DeletePago(Convert.ToInt32(MessageBox.Value)))
                            ReadObject(CuentaPorPagarID);
                        Show();
                        break;
                    case "DeleteArchivo":
                        DeleteArchivo(Convert.ToInt32(MessageBox.Value));
                        GetArchivos();
                        Show();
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
            lblErrorMessageAddPago.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlData.Visible = false;
                pnlAddPago.Visible = false;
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
                Tabs.AddTabs("Pagos", "Archivos");

                ddlMoneda.DataSource = Moneda.GetList();
                ddlMoneda.DataBind();
                ddlPagoMoneda.DataSource = Moneda.GetList();
                ddlPagoMoneda.DataBind();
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
            ReadOnly = false;
            CuentaPorPagarID = -1;
            hfldProveedoID.Value = "-1";
            lblProveedor.Text = "";
            txbDescripcion.Text = "";
            txbFactura.Text = "";
            lblEstatus.Text = "Nuevo";
            lblEstatus.ForeColor = lblProveedor.ForeColor;
            txbFechaEmision.Text = DateTime.Now.ToString(AppConstants.StringFormats.GenericDateFormat);
            txbTotal.Text = "";
            if (ddlMoneda.Items.FindByText(Moneda.MonedaLocalClave) != null)
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(Moneda.MonedaLocalClave).Value;
            else
                ddlMoneda.SelectedIndex = 0;
            txbFechaProgramadaPago.Text = "";
            lblFechaPagado.Text = "-";
            lblPago.Text = "0.00";
            lblSaldo.Text = "0.00";

            txbDescripcion.Enabled = true;
            txbFactura.Enabled = true;
            txbFechaEmision.Enabled = true;
            txbTotal.Enabled = true;
            ddlMoneda.Enabled = true;
            txbFechaProgramadaPago.Enabled = true;

            divPagos.Visible = false;
            dlstPagos.DataSource = null;

            Tabs.SelectID(0);
            Tabs.Visible = false;
            divTabPagos.Visible = true;
            divTabArchivos.Visible = false;

            btnSave.Text = "Agregar";
            btnCancel.Text = "Cancelar";
            btnSave.Visible = true;
            btnAddPago.Visible = false;
            btnCancelCuenta.Visible = false;
            btnDelete.Visible = false;
        }

        private void ReadObject(int id)
        {
            bool tienePagos;
            CuentaPorPagar cuentaPorPagar;

            try
            {
                cuentaPorPagar = new CuentaPorPagar(id);
                if (cuentaPorPagar == null || cuentaPorPagar.NotSet)
                    return;

                ReadOnly = cuentaPorPagar.Cancelado;
                EmpresaID = cuentaPorPagar.EmpresaID;
                CuentaPorPagarID = cuentaPorPagar.ID;
                hfldProveedoID.Value = cuentaPorPagar.ProveedorID.ToString();
                lblProveedor.Text = cuentaPorPagar.Proveedor.Nombre;
                txbDescripcion.Text = cuentaPorPagar.Descripcion;
                txbFactura.Text = cuentaPorPagar.Factura;
                lblEstatus.Text = cuentaPorPagar.Estatus;
                lblEstatus.ForeColor = cuentaPorPagar.Cancelado ? Color.Red : cuentaPorPagar.Pagado ? Color.Green : Color.FromArgb(203, 203, 9);
                txbFechaEmision.Text = cuentaPorPagar.FechaEmision.ToString(AppConstants.StringFormats.GenericDateFormat);
                txbTotal.Text = cuentaPorPagar.Total.ToString("#,##0.00");
                if (ddlMoneda.Items.FindByValue(cuentaPorPagar.MonedaID.ToString()) != null)
                    ddlMoneda.SelectedValue = cuentaPorPagar.MonedaID.ToString();
                txbFechaProgramadaPago.Text = cuentaPorPagar.FechaProgramadaPago?.ToString(AppConstants.StringFormats.GenericDateFormat);
                lblFechaPagado.Text = cuentaPorPagar.FechaPagado == null ? "-" : AppUtilities.GetFechaEspanol(cuentaPorPagar.FechaPagado.Value);
                lblPago.Text = cuentaPorPagar.Pago.ToString("#,##0.00");
                lblSaldo.Text = cuentaPorPagar.Saldo.ToString("#,##0.00");

                tienePagos = cuentaPorPagar.Pagado || cuentaPorPagar.Pago > 0;
                txbDescripcion.Enabled = !cuentaPorPagar.Pagado && !cuentaPorPagar.Cancelado;
                txbFactura.Enabled = !tienePagos;
                txbFechaEmision.Enabled = !tienePagos;
                txbTotal.Enabled = !tienePagos;
                ddlMoneda.Enabled = !tienePagos;
                txbFechaProgramadaPago.Enabled = !cuentaPorPagar.Pagado && !cuentaPorPagar.Cancelado;

                // Ventana AddPago
                lblPagoTotal.Text = cuentaPorPagar.Total.ToString("#,##0.00");
                lblPagoSaldo.Text = cuentaPorPagar.Saldo.ToString("#,##0.00");
                lblPagoMoneda.Text = cuentaPorPagar.Moneda.Clave;

                divPagos.Visible = true;
                dlstPagos.DataSource = cuentaPorPagar.Pagos.OrderBy(p => p.FechaPago);
                dlstPagos.DataBind();

                GetArchivos(cuentaPorPagar);

                Tabs.Visible = true;

                btnSave.Visible = !cuentaPorPagar.Cancelado;
                btnAddPago.Visible = !cuentaPorPagar.Pagado && !cuentaPorPagar.Cancelado;
                btnCancelCuenta.Visible = !cuentaPorPagar.Cancelado;
                btnDelete.Visible = cuentaPorPagar.Cancelado;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to read object");
                Show();
            }
        }

        private bool SaveObject()
        {
            CuentaPorPagar cuentaPorPagar;

            try
            {
                if (CuentaPorPagarID == -1)
                    cuentaPorPagar = new CuentaPorPagar { EmpresaID = EmpresaID };
                else
                    cuentaPorPagar = new CuentaPorPagar(CuentaPorPagarID);
                cuentaPorPagar.ProveedorID = Convert.ToInt32(hfldProveedoID.Value);
                cuentaPorPagar.Descripcion = txbDescripcion.Text;
                cuentaPorPagar.Factura = txbFactura.Text;
                cuentaPorPagar.FechaEmision = Convert.ToDateTime(txbFechaEmision.Text);
                cuentaPorPagar.Total = Convert.ToDouble(txbTotal.Text);
                cuentaPorPagar.MonedaID = Convert.ToInt32(ddlMoneda.SelectedValue);
                cuentaPorPagar.FechaProgramadaPago = string.IsNullOrWhiteSpace(txbFechaProgramadaPago.Text) ? null : (DateTime?)Convert.ToDateTime(txbFechaProgramadaPago.Text);
                cuentaPorPagar.Save();

                CuentaPorPagarID = cuentaPorPagar.ID;

                Saved?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);

                return true;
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

            return false;
        }

        private void DeleteObject()
        {
            CuentaPorPagar cuentaPorPagar;

            try
            {
                cuentaPorPagar = new CuentaPorPagar(CuentaPorPagarID);
                if (cuentaPorPagar == null || cuentaPorPagar.NotSet)
                    return;

                cuentaPorPagar.Delete();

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

        private bool CancelarCuenta()
        {
            CuentaPorPagar cuentaPorPagar;

            try
            {
                cuentaPorPagar = new CuentaPorPagar(CuentaPorPagarID);
                if (cuentaPorPagar == null || cuentaPorPagar.NotSet)
                    return false;

                cuentaPorPagar.Cancelar();

                Updated?.Invoke(this, EventArgs.Empty);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cancelar la cuenta por pagar");
            }

            return true;
        }

        private void GetFechaProgramacionPago()
        {
            txbFechaProgramadaPago.Text = CuentaPorPagar.GetFechaProgramacionPago(
                Convert.ToInt32(hfldProveedoID.Value),
                Convert.ToDateTime(txbFechaEmision.Text))?.ToString(AppConstants.StringFormats.GenericDateFormat);
        }

        #region AddPago
        private void ShowAddPago()
        {
            pnlAddPago.Visible = true;
        }

        private void ClearFieldsPago()
        {
            CuentaPorPagarPagoID = -1;
            txbFechaPago.Text = DateTime.Today.ToString(AppConstants.StringFormats.GenericDateFormat);
            txbPago.Text = "";
            if (ddlPagoMoneda.Items.FindByText(Moneda.MonedaLocalClave) != null)
                ddlPagoMoneda.SelectedValue = ddlPagoMoneda.Items.FindByText(Moneda.MonedaLocalClave).Value;
            else
                ddlPagoMoneda.SelectedIndex = 0;
            SetTipoCambioPago();
            txbPagoReferencia.Text = "";

            btnSavePago.Text = "Agregar";
        }

        private void ReadPago(int id)
        {
            CuentaPorPagarPago pago;

            try
            {
                pago = new CuentaPorPagarPago(id);
                if (pago == null || pago.NotSet)
                    return;

                CuentaPorPagarPagoID = pago.ID;
                txbFechaPago.Text = pago.FechaPago.ToString(AppConstants.StringFormats.GenericDateFormat);
                txbPago.Text = pago.Importe.ToString("#,##0.00");
                if (ddlPagoMoneda.Items.FindByValue(pago.MonedaID.ToString()) != null)
                    ddlPagoMoneda.SelectedValue = pago.MonedaID.ToString();
                SetTipoCambioPago();
                txbPagoTipoCambio.Text = pago.TipoCambio.ToString("0.00####");
                txbPagoReferencia.Text = pago.Referencia;

                btnSavePago.Text = "Guardar";
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to read object");
                Show();
            }
        }

        private bool SavePago()
        {
            double tipoCambio;
            CuentaPorPagar cuentaPorPagar;
            CuentaPorPagarPago pago;

            try
            {
                if (!double.TryParse(txbPagoTipoCambio.Text, out tipoCambio) || tipoCambio <= 0)
                    tipoCambio = 1;

                if (CuentaPorPagarPagoID == -1)
                {
                    cuentaPorPagar = new CuentaPorPagar(CuentaPorPagarID);
                    cuentaPorPagar.AddPago(
                        Convert.ToDateTime(txbFechaPago.Text),
                        Convert.ToDouble(txbPago.Text),
                        Convert.ToInt32(ddlPagoMoneda.SelectedValue),
                        tipoCambio,
                        txbPagoReferencia.Text);
                }
                else
                {
                    pago = new CuentaPorPagarPago(CuentaPorPagarPagoID);
                    pago.FechaPago = Convert.ToDateTime(txbFechaPago.Text);
                    pago.Importe = Convert.ToDouble(txbPago.Text);
                    pago.MonedaID = Convert.ToInt32(ddlPagoMoneda.SelectedValue);
                    pago.TipoCambio = tipoCambio;
                    pago.Referencia = txbPagoReferencia.Text;
                    pago.Save();
                }

                Updated?.Invoke(this, EventArgs.Empty);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessageAddPago.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar el pago");
            }

            return false;
        }

        private bool DeletePago(int cuentaPorPagarId)
        {
            try
            {
                CuentaPorPagarPago.Delete(cuentaPorPagarId);

                Updated?.Invoke(this, EventArgs.Empty);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el pago");
            }

            return false;
        }

        private void SetTipoCambioPago()
        {
            bool enableTipoCambio;
            double tipoCambio;

            tipoCambio = 1;
            enableTipoCambio = false;

            if (ddlPagoMoneda.SelectedItem.Text != Moneda.MonedaLocalClave ||
                lblPagoMoneda.Text != Moneda.MonedaLocalClave)
            {
                tipoCambio = TipoCambio.GetTipoCambio().Tipocambio;
                enableTipoCambio = true;
            }

            txbPagoTipoCambio.Text = tipoCambio.ToString("0.00####");
            txbPagoTipoCambio.Enabled = enableTipoCambio;
        }
        #endregion

        #region Archivos
        private void GetArchivos(CuentaPorPagar cuentaPorPagar = null)
        {
            if (cuentaPorPagar == null)
                cuentaPorPagar = new CuentaPorPagar(CuentaPorPagarID);

            dlstArchivos.DataSource = cuentaPorPagar.Folder.Archivos.OrderBy(a => a.Fecha);
            dlstArchivos.DataBind();
        }

        private void AdjuntarArchivo(int cuentaPorPagarId, string filePath)
        {
            CuentaPorPagar cuentaPorPagar;

            try
            {
                cuentaPorPagar = new CuentaPorPagar(cuentaPorPagarId);
                cuentaPorPagar.AdjuntarArchivo(filePath);
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar adjuntar archivo");
            }
        }

        private void OpenArchivo(int id)
        {
            Helper.AbrirArchivoPopup(Context, id);
        }

        private void DeleteArchivo(int id)
        {
            try
            {
                Archivo.Delete(id);
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el archivo seleccionado");
            }
        }
        #endregion
        #endregion

        #region Public Methods

        public void Close()
        {
            Hide();
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Add(int empresaId)
        {
            EmpresaID = empresaId;
            ClearFields();
            Open();

            SeleccionarProveedorControl.Abrir(EmpresaID);
            Hide();
        }

        public void Edit(int id)
        {
            ClearFields();
            ReadObject(id);

            btnSave.Text = "Guardar";
            btnCancel.Text = "Cerrar";
            Open();
        }

        public void SeleccionarProveedor(int proveedorId)
        {
            Proveedor proveedor;

            try
            {
                proveedor = new Proveedor(proveedorId);
                if (proveedor == null || proveedor.NotSet)
                    Close();
                else
                {
                    hfldProveedoID.Value = proveedor.ID.ToString();
                    lblProveedor.Text = proveedor.Nombre;
                }
            }
            catch (Exception e)
            {

            }
        }
        #endregion
    }
}