using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class ProductoUnidadesMedidaControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Opened;
        public event EventHandler Saved;
        public event EventHandler Deleted;
        public event EventHandler Updated;
        public event EventHandler Closed;
        public event EventHandler Click;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => Convert.ToInt32(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int ProductoID
        {
            get => Convert.ToInt32(ViewState["ProductoID"] ?? -1);
            set => ViewState.Add("ProductoID", value);
        }
        private bool Invertido
        {
            get => (bool)(ViewState["Invertido"] ?? false);
            set => ViewState.Add("Invertido", value);
        }
        #endregion

        #region Public Properties
        public int ProductoUnidadMedidaID
        {
            get => Convert.ToInt32(ViewState["ProductoUnidadMedidaID"] ?? -1);
            set => ViewState.Add("ProductoUnidadMedidaID", value);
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
            }
        }

        protected void btnInvertir_Click(object sender, EventArgs e)
        {
            Invertido = !Invertido;
            SetInvertido();

            Show();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveProductoUnidadMedida())
            {
                ClearFields();
                ReadProducto(ProductoID);
            }
            Show();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
            Show();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("Delete", "¿Deseas borrar esta unidad de medida?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            Show();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void dlstProductoUnidadesMedida_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    OpenProductoUnidadMedida(id);
                    break;
            }

            Show();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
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
                        if (DeleteObject())
                        {
                            ClearFields();
                            ReadProducto(ProductoID);
                        }
                        break;
                }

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
                ddlUnidadMedida1.DataSource = UnidadMedida.GetList(EmpresaID, true);
                ddlUnidadMedida1.DataBind();
                ddlUnidadMedida2.DataSource = UnidadMedida.GetList(EmpresaID, true);
                ddlUnidadMedida2.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
                Show();
            }
        }

        private void Show()
        {
            pnlData.Visible = true;
        }

        private void ClearFields()
        {
            Invertido = false;

            ProductoUnidadMedidaID = -1;
            ddlUnidadMedida1.SelectedIndex = 0;
            ddlUnidadMedida2.SelectedIndex = 0;
            txbFactor.Text = "1";

            lblUnidadMedida1.Visible = true;
            ddlUnidadMedida1.Visible = false;
            lblUnidadMedida2.Visible = false;
            ddlUnidadMedida2.Visible = true;

            btnSave.Text = "Agregar";
            btnCancel.Visible = false;
            btnDelete.Visible = false;
        }

        private void ReadProducto(int id)
        {
            Producto producto;

            try
            {
                producto = new Producto(id);
                ProductoID = producto.ID;
                lblUnidadMedida1.Text = producto.UnidadMedidaSalida.Abreviacion;
                lblUnidadMedida2.Text = producto.UnidadMedidaSalida.Abreviacion;

                dlstProductoUnidadesMedida.DataSource = producto.UnidadesMedida;
                dlstProductoUnidadesMedida.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer las unidades de medida del producto");
                Show();
            }
        }

        private void OpenProductoUnidadMedida(int id)
        {
            ProductoUnidadMedida productoUnidadMedida;

            ClearFields();
            try
            {
                productoUnidadMedida = new ProductoUnidadMedida(id);
                ProductoUnidadMedidaID = productoUnidadMedida.ID;
                if (ddlUnidadMedida1.Items.FindByValue(productoUnidadMedida.UnidadMedidaID.ToString()) != null)
                    ddlUnidadMedida1.SelectedValue = productoUnidadMedida.UnidadMedidaID.ToString();
                if (ddlUnidadMedida2.Items.FindByValue(productoUnidadMedida.UnidadMedidaID.ToString()) != null)
                    ddlUnidadMedida2.SelectedValue = productoUnidadMedida.UnidadMedidaID.ToString();
                txbFactor.Text = productoUnidadMedida.Factor.ToString("#,##0.####");
                Invertido = productoUnidadMedida.Invertido;
                SetInvertido();

                btnSave.Text = "Guardar";
                btnCancel.Visible = true;
                btnDelete.Visible = true;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar editar la unidades de medida");
            }
        }

        private bool SaveProductoUnidadMedida()
        {
            ProductoUnidadMedida productoUnidadMedida;

            try
            {
                if (ProductoUnidadMedidaID == -1)
                    productoUnidadMedida = new ProductoUnidadMedida { ProductoID = ProductoID };
                else
                    productoUnidadMedida = new ProductoUnidadMedida(ProductoUnidadMedidaID);
                productoUnidadMedida.UnidadMedidaID = Convert.ToInt32(!Invertido ? ddlUnidadMedida2.SelectedValue : ddlUnidadMedida1.SelectedValue);
                productoUnidadMedida.Factor = string.IsNullOrEmpty(txbFactor.Text) ? 1 : Convert.ToDouble(txbFactor.Text);
                productoUnidadMedida.Invertido = Invertido;

                productoUnidadMedida.Save();
                ProductoUnidadMedidaID = productoUnidadMedida.ID;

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

        private bool DeleteObject()
        {
            try
            {
                ProductoUnidadMedida.Delete(ProductoUnidadMedidaID);

                Deleted?.Invoke(this, EventArgs.Empty);
                Updated?.Invoke(this, EventArgs.Empty);

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to delete object");
            }

            return false;
        }

        private void SetInvertido()
        {
            lblUnidadMedida1.Visible = !Invertido;
            ddlUnidadMedida1.Visible = Invertido;
            lblUnidadMedida2.Visible = Invertido;
            ddlUnidadMedida2.Visible = !Invertido;
        }
        #endregion

        #region Public Methods

        public void Close()
        {
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Open(int productoId)
        {
            ReadProducto(productoId);
            ClearFields();

            Show();
            Opened?.Invoke(this, EventArgs.Empty);
        }
        #endregion
    }
}