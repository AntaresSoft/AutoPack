using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using ERPAutoPack.DataObjects.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class TerminosCondicionesControl : System.Web.UI.UserControl
    {
        #region Public Enumerators
        public enum TiposTerminosCondiciones { None, Cotizacion, OrdenCompra, Factura };
        #endregion

        #region Event Handlers
        public event EventHandler Updated;
        public event EventHandler Closed;
        public event EventHandler Click;
        #endregion

        #region Private Properties
        private int RefObjID
        {
            get => Convert.ToInt32(ViewState["RefObjID"] ?? -1);
            set => ViewState.Add("RefObjID", value);
        }
        #endregion

        #region Public Properties
        public int TerminoCondicionID
        {
            get => Convert.ToInt32(ViewState["TerminoCondicionID"] ?? -1);
            set => ViewState.Add("TerminoCondicionID", value);
        }
        public TiposTerminosCondiciones TipoTerminoCondicion
        {
            get => string.IsNullOrEmpty(ViewState["TipoTerminoCondicion"] as string) ? TiposTerminosCondiciones.None :
                (TiposTerminosCondiciones)Enum.Parse(typeof(TiposTerminosCondiciones), ViewState["TipoTerminoCondicion"] as string);
            set => ViewState.Add("TipoTerminoCondicion", value.ToString());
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
            if (SaveObject())
            {
                ClearFields();
                GetTerminosCondicionesList();
                txbTerminoCondicionDescripcion.Focus();
            }
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
            txbTerminoCondicionDescripcion.Focus();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void dlstTerminosCondiciones_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;
            CotizacionTerminoCondicion detalle;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    ReadObject(id);
                    txbTerminoCondicionDescripcion.Focus();
                    break;
                case "Delete":
                    MessageBox.Value = id.ToString();
                    MessageBox.ShowDialog("Delete", "¿Deseas borrar esta descripción?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
                    break;
                case "Subir":
                    detalle = new CotizacionTerminoCondicion(id);
                    detalle.SubirOrden();
                    GetTerminosCondicionesList();
                    break;
                case "Bajar":
                    detalle = new CotizacionTerminoCondicion(id);
                    detalle.BajarOrden();
                    GetTerminosCondicionesList();
                    break;
            }
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "Delete":
                        if (DeleteObject(Convert.ToInt32(MessageBox.Value)))
                            GetTerminosCondicionesList();
                        break;
                }
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            if (ResetTerminosCondiciones())
            {
                GetTerminosCondicionesList();
                ClearFields();
                txbTerminoCondicionDescripcion.Focus();
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            Close();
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
            }
        }

        private void ShowErrorMessageBox(string message, string messageType = null)
        {
            MessageBox.ShowDialog(messageType, message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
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
            TerminoCondicionID = -1;
            txbTerminoCondicionDescripcion.Text = "";

            btnSave.Text = "Agregar";
            btnCancel.Visible = false;
        }

        private void ReadObject(int id)
        {
            TerminoCondicion terminoCondicion;

            try
            {
                terminoCondicion = GetTerminoCondicionInstance(id, true);
                if (terminoCondicion == null || terminoCondicion.NotSet)
                    return;

                TerminoCondicionID = terminoCondicion.ID;
                txbTerminoCondicionDescripcion.Text = terminoCondicion.Descripcion;

                btnSave.Text = "Guardar";
                btnCancel.Visible = true;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to read object");
                Show();
            }
        }

        private bool SaveObject()
        {
            TerminoCondicion terminoCondicion;

            try
            {
                if (TerminoCondicionID == -1)
                    terminoCondicion = GetTerminoCondicionInstance(RefObjID, false);
                else
                    terminoCondicion = GetTerminoCondicionInstance(TerminoCondicionID, true);
                terminoCondicion.Descripcion = txbTerminoCondicionDescripcion.Text;
                terminoCondicion.Save();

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

        private bool DeleteObject(int id)
        {
            try
            {
                GetTerminoCondicionInstance(id, true)?.Delete();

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
                Show();
            }

            return false;
        }

        private void GetTerminosCondicionesList()
        {
            try
            {
                dlstTerminosCondiciones.DataSource = GetList()?.OrderBy(tc => tc.Sort);
                dlstTerminosCondiciones.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer la lista de términos y condiciones");
                Show();
            }
        }

        private bool ResetTerminosCondiciones()
        {
            ITerminosCondiciones cotizacion;

            try
            {
                cotizacion = GetRefObjInstance();
                cotizacion?.IniciarTerminosCondiciones();

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar reiniciar los términos y condiciones");
                Show();
            }

            return false;
        }

        private ITerminosCondiciones GetRefObjInstance()
        {
            switch (TipoTerminoCondicion)
            {
                case TiposTerminosCondiciones.Cotizacion:
                    return new Cotizacion(RefObjID);
                case TiposTerminosCondiciones.OrdenCompra:
                    return new OrdenCompra(RefObjID);
                case TiposTerminosCondiciones.Factura:
                    return new Factura(RefObjID);
            }

            return null;
        }
        private TerminoCondicion GetTerminoCondicionInstance(int id, bool read)
        {
            switch (TipoTerminoCondicion)
            {
                case TiposTerminosCondiciones.Cotizacion:
                    if (read)
                        return new CotizacionTerminoCondicion(id);
                    else
                        return new CotizacionTerminoCondicion { CotizacionID = id };
                case TiposTerminosCondiciones.OrdenCompra:
                    if (read)
                        return new OrdenCompraTerminoCondicion(id);
                    else
                        return new OrdenCompraTerminoCondicion { OrdenCompraID = id };
                case TiposTerminosCondiciones.Factura:
                    if (read)
                        return new FacturaTerminoCondicion(id);
                    else
                        return new FacturaTerminoCondicion { FacturaID = id };
            }

            return null;
        }
        private List<TerminoCondicion> GetList()
        {
            switch (TipoTerminoCondicion)
            {
                case TiposTerminosCondiciones.Cotizacion:
                    return CotizacionTerminoCondicion.GetList(RefObjID).Select(tc => (TerminoCondicion)tc).ToList();
                case TiposTerminosCondiciones.OrdenCompra:
                    return OrdenCompraTerminoCondicion.GetList(RefObjID).Select(tc => (TerminoCondicion)tc).ToList();
                case TiposTerminosCondiciones.Factura:
                    return FacturaTerminoCondicion.GetList(RefObjID).Select(tc => (TerminoCondicion)tc).ToList();
            }

            return null;
        }
        #endregion

        #region Public Methods
        public void Open(int objRefId)
        {
            RefObjID = objRefId;
            GetTerminosCondicionesList();
            ClearFields();
            Show();
            txbTerminoCondicionDescripcion.Focus();
        }

        public void Close()
        {
            Hide();
            Closed?.Invoke(this, EventArgs.Empty);
        }
        #endregion
    }
}