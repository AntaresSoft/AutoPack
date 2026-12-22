using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.ObjectDataControls
{
    public partial class OportunidadControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Opened;
        public event EventHandler Saved;
        public event EventHandler Updated;
        public event EventHandler Canceled;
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
        private string MonedaLocal
        {
            get => ViewState["MonedaLocal"] as string;
            set => ViewState.Add("MonedaLocal", value);
        }
        #endregion

        #region Public Properties
        public int OportunidadID
        {
            get => Convert.ToInt32(ViewState["OportunidadID"] ?? -1);
            set => ViewState.Add("OportunidadID", value);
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

        protected void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            Show();
            BuscarCliente.Buscar(EmpresaID, txbBuscarCliente.Text);
        }

        protected void BuscarCliente_Seleccionado(object sender, EventArgs e)
        {
            Show();
            SeleccionarCliente(BuscarCliente.ClienteID);
        }

        protected void BuscarCliente_NuevoCliente(object sender, EventArgs e)
        {
            NuevoCliente();
        }

        protected void BuscarCliente_NoEncontrado(object sender, EventArgs e)
        {
            Show();
            BuscarCliente.MostrarNoEncontrado = false;
            MessageBox.ShowDialog("ClienteNoEncontrado", "Cliente no encontrado.<br /><br />Ingresa sus datos para darlo de alta.");
        }

        protected void BuscarCliente_Cerrado(object sender, EventArgs e)
        {
            Show();
        }

        protected void ClienteControl_Canceled(object sender, EventArgs e)
        {
            Show();
            txbBuscarCliente.Focus();
        }

        protected void ClienteControl_Saved(object sender, EventArgs e)
        {
            Show();
            SeleccionarCliente(ClienteControl.ClienteID);
        }

        protected void ASTabs_Selected(object sender, EventArgs e)
        {
            SeleccionarPanel();
            Show();
        }

        protected void btnTerminarOportunidad_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("TerminarOportunidad", "¿Deseas marcar esta Oportunidad como Concluida?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            Show();
        }

        protected void bprgAvance_Avanzar(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("AvanzarAvance", "¿Deseas avanzar al siguiente estatus de Avance?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            Show();
        }

        protected void bprgOportunidad_Avanzar(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("AvanzarOportunidad", "¿Deseas avanzar al siguiente estatus de Oportunidad?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            Show();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!SaveOportunidad())
                Show();
        }

        protected void btnCambiarCliente_Click(object sender, EventArgs e)
        {
            ClearFields();
            pnlBuscarCliente.Visible = true;
            pnlCrear.Visible = false;
            txbBuscarCliente.Focus();
            Show();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCancelarOportunidad_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("CancelarOportunidad", "¿Deseas cancelar esta Oportunidad?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
            Show();
        }

        #region Archivos
        protected void btnAdjuntarArchivo_Click(object sender, EventArgs e)
        {
            AdjuntarArchivosControl.Abrir(
                LocalConstants.FolderNames.ArchivosOportunidades,
                OportunidadID.ToString(),
                OportunidadID.ToString());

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
            ASTabs.SelectID(2, true);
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

        protected void btnAgregarComentario_Click(object sender, EventArgs e)
        {
            PanelComentariosControl.SaveComentario(-1, txbComentario.Text);
            Show();

            txbComentario.Text = "";
        }

        protected void PanelComentariosControl_Click(object sender, EventArgs e)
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
                    case "ClienteNoEncontrado":
                        NuevoCliente();
                        break;
                    case "AvanzarAvance":
                        if (AvanzarAvance())
                            ReadOportunidad(OportunidadID);
                        Show();
                        break;
                    case "AvanzarOportunidad":
                        if (AvanzarOportunidad())
                            ReadOportunidad(OportunidadID);
                        Show();
                        break;
                    case "TerminarOportunidad":
                        if (TerminarOportunidad())
                        {
                            ReadOportunidad(OportunidadID);
                            MessageBox.ShowDialog("OportunidadTerminada", "Esta Oportunidad ha sido Concluida!");
                        }
                        Show();
                        break;
                    case "CancelarOportunidad":
                        if (!CancelarOportunidad())
                            Show();
                        break;
                    case "OportunidadTerminada":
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
                if (EmpresaID == -1)
                    SetEmpresa(EmpresaInfo.EmpresaID);

                ASTabs.AddTabs("General", "Estatus", "Archivos", "Comentarios");

                ddlMoneda.DataSource = Moneda.GetList(true).OrderBy(m => m.Clave);
                ddlMoneda.DataBind();

                bprgAvance.SetEtapas("Bosquejo", "Cotización Material", "Automatización", "Cotización Final");
                bprgOportunidad.SetEtapas("Lead", "Interés Cliente", "Cotización", "PR", "Orden Emitida");

                chbVendedores.DataSource = Vendedor.GetList(EmpresaID).OrderBy(v => v.Nombre);
                chbVendedores.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources");
                Show();
            }
        }

        private void SeleccionarPanel()
        {
            divGeneral.Visible = false;
            divEstatus.Visible = false;
            divArchivos.Visible = false;
            divComentarios.Visible = false;

            switch (ASTabs.SelectedID)
            {
                case 0: divGeneral.Visible = true; break;
                case 1: divEstatus.Visible = true; break;
                case 2: divArchivos.Visible = true; break;
                case 3: divComentarios.Visible = true; break;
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
            OportunidadID = -1;
            ClienteID = -1;

            divNumero.Visible = false;
            lblNumero.Text = "";

            txbFechaCreacion.Text = DateTime.Today.ToString(AppConstants.StringFormats.GenericDateFormat);
            txbFechaConclusion.Text = "";
            rbtnlTipoProyecto.Enabled = true;
            rbtnlTipoProyecto.SelectedIndex = -1;
            txbPlanta.Text = "";
            lblCliente.Text = "";
            txbProyecto.Text = "";
            txbMonto.Text = "";
            if (ddlMoneda.Items.FindByText(MonedaLocal) != null)
                ddlMoneda.SelectedValue = ddlMoneda.Items.FindByText(MonedaLocal).Value;
            else
                ddlMoneda.SelectedIndex = 0;
            rbtnlPrioridad.SelectedIndex = 0;
            chbVendedores.SelectedIndex = -1;

            divAvance.Visible = false;
            divOportunidad.Visible = false;
            lblEstatus.Text = "No Iniciado";
            btnTerminarOportunidad.Visible = true;
            btnTerminarOportunidad.Enabled = false;
            bprgAvance.SetCurrentEtapa(0);
            bprgOportunidad.SetCurrentEtapa(0);

            txbComentario.Text = "";

            ASTabs.SelectID(0);
            ASTabs.Visible = false;
            divGeneral.Visible = true;
            divEstatus.Visible = false;
            divArchivos.Visible = false;
            divComentarios.Visible = false;

            EnableFields(true);

            btnSave.Visible = true;
            btnSave.Text = "Agregar";
            btnCancel.Text = "Cancelar";
            btnCancelarOportunidad.Visible = false;

            pnlBuscarCliente.Visible = true;
            pnlCrear.Visible = false;
        }

        private void SetEmpresa(int empresaId)
        {
            Empresa empresa;

            if (EmpresaID != empresaId)
            {
                empresa = new Empresa(empresaId);
                EmpresaID = empresa.ID;

                MonedaLocal = !string.IsNullOrEmpty(empresa.MonedaLocal) ? empresa.MonedaLocal : Moneda.MonedaLocalClave;
            }
        }

        private void NuevoCliente()
        {
            ClienteControl.Add(EmpresaID);
            ClienteControl.SetNombre = txbBuscarCliente.Text;
        }

        private void LeerCliente()
        {
            Cliente cliente;

            try
            {
                cliente = new Cliente();
                cliente.Read(ClienteID);

                lblCliente.Text = cliente.Nombre;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                string msg = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos del cliente");
                lblErrorMessageBuscar.Text = msg;
                lblErrorMessage.Text = msg;
            }
        }

        private void EnableFields(bool enable = true)
        {
            txbFechaCreacion.Enabled = enable;
            txbFechaConclusion.Enabled = enable;
            txbPlanta.Enabled = enable;
            txbProyecto.Enabled = enable;
            txbMonto.Enabled = enable;
            rbtnlPrioridad.Enabled = enable;
            chbVendedores.Enabled = enable;
            bprgAvance.Disabled = !enable;
            bprgOportunidad.Disabled = !enable;
        }

        private void ReadOportunidad(int id)
        {
            Oportunidad oportunidad;

            try
            {
                oportunidad = new Oportunidad(id);
                if (oportunidad.ID == -1 || oportunidad.NotSet)
                    return;

                OportunidadID = oportunidad.ID;
                divNumero.Visible = true;
                lblNumero.Text = string.Format("{0}{1}", ControlFolio.GetSerieSingleSerie(EmpresaID, ControlFolio.TipoFolio.Oportunidades), oportunidad.Numero);

                txbFechaCreacion.Text = oportunidad.FechaCreado.ToString(AppConstants.StringFormats.GenericDateFormat);
                txbFechaConclusion.Text = oportunidad.FechaConclusion?.ToString(AppConstants.StringFormats.GenericDateFormat);

                rbtnlTipoProyecto.Enabled = false;
                if (oportunidad.TipoProyecto != Oportunidad.TiposProyecto.None)
                    rbtnlTipoProyecto.SelectedValue = oportunidad.TipoProyecto == Oportunidad.TiposProyecto.Maquinado ? "Q" : "M";
                txbPlanta.Text = oportunidad.Planta;
                lblCliente.Text = oportunidad.Cliente.Nombre;
                txbProyecto.Text = oportunidad.Proyecto;
                txbMonto.Text = oportunidad.Monto == 0 ? "" : oportunidad.Monto.ToString("#,##0.00");
                if (oportunidad.Prioridad > 0)
                    rbtnlPrioridad.SelectedValue = oportunidad.Prioridad.ToString();
                foreach (ListItem vendedor in chbVendedores.Items)
                    vendedor.Selected = oportunidad.VendedoresID.Any(v => v == Convert.ToInt32(vendedor.Value));

                lblEstatus.Text = oportunidad.CurrentEstatus;
                lblEstatus.ForeColor =
                    oportunidad.Cancelado ? System.Drawing.Color.Red :
                    oportunidad.Terminado ? System.Drawing.Color.Green :
                    oportunidad.AvanceEstatus > 0 ? System.Drawing.Color.Gold :
                    System.Drawing.Color.Red;
                btnTerminarOportunidad.Visible = !oportunidad.Cancelado && !oportunidad.Terminado;
                btnTerminarOportunidad.Enabled = oportunidad.AvancePorc >= 1;
                divAvance.Visible = true;
                divOportunidad.Visible = oportunidad.TipoProyecto == Oportunidad.TiposProyecto.MRO;
                bprgAvance.SetCurrentEtapa(oportunidad.AvanceEstatus);
                bprgOportunidad.SetCurrentEtapa(oportunidad.OportunidadEstatus);

                ASTabs.Visible = true;

                // Archivos
                GetArchivos(oportunidad);

                // Leer comentarios
                PanelComentariosControl.LoadComentarios(oportunidad);

                EnableFields(!oportunidad.Cancelado && !oportunidad.Terminado);
                btnSave.Visible = !oportunidad.Cancelado && !oportunidad.Terminado;
                btnCancelarOportunidad.Visible = !oportunidad.Cancelado && !oportunidad.Terminado;
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "An error has occurred when trying to read object");
            }
        }

        private bool SaveOportunidad()
        {
            int moneda_id;
            List<int> selectedVendedores;
            Oportunidad oportunidad;

            try
            {
                moneda_id = Convert.ToInt32(ddlMoneda.SelectedValue);

                if (OportunidadID == -1)
                    oportunidad = new Oportunidad() { EmpresaID = EmpresaID };
                else
                    oportunidad = new Oportunidad(OportunidadID);
                oportunidad.TipoProyecto = rbtnlTipoProyecto.SelectedValue == "Q" ? Oportunidad.TiposProyecto.Maquinado :
                    rbtnlTipoProyecto.SelectedValue == "M" ? Oportunidad.TiposProyecto.MRO : Oportunidad.TiposProyecto.None;
                oportunidad.FechaCreado = Convert.ToDateTime(txbFechaCreacion.Text);
                oportunidad.FechaConclusion = string.IsNullOrEmpty(txbFechaConclusion.Text) ? null : (DateTime?)Convert.ToDateTime(txbFechaConclusion.Text);
                oportunidad.Planta = txbPlanta.Text;
                oportunidad.ClienteID = ClienteID;
                oportunidad.Proyecto = txbProyecto.Text;
                oportunidad.Monto = string.IsNullOrEmpty(txbMonto.Text) ? 0 : Convert.ToDouble(txbMonto.Text);
                oportunidad.MonedaID = moneda_id;
                oportunidad.Prioridad = Convert.ToInt32(rbtnlPrioridad.SelectedValue);
                if (chbVendedores.SelectedIndex >= 0)
                {
                    selectedVendedores = new List<int>();
                    foreach (ListItem vendedor in chbVendedores.Items)
                        if (vendedor.Selected)
                            selectedVendedores.Add(Convert.ToInt32(vendedor.Value));
                    oportunidad.VendedoresID = selectedVendedores;
                }
                oportunidad.Save();

                OportunidadID = oportunidad.ID;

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
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar la oportunidad");
            }

            return false;
        }

        private bool AvanzarAvance()
        {
            Oportunidad oportunidad;

            try
            {
                oportunidad = new Oportunidad(OportunidadID);
                oportunidad.AvanceSiguienteEstatus();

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
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cambiar estatus de Avance");
                Show();
            }

            return false;
        }

        private bool AvanzarOportunidad()
        {
            Oportunidad oportunidad;

            try
            {
                oportunidad = new Oportunidad(OportunidadID);
                oportunidad.OportunidadSiguienteEstatus();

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
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cambiar estatus de Oportunidad");
                Show();
            }

            return false;
        }

        private bool TerminarOportunidad()
        {
            Oportunidad oportunidad;

            try
            {
                oportunidad = new Oportunidad(OportunidadID);
                oportunidad.Terminar();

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
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar terminar Oportunidad");
            }

            return false;
        }

        private bool CancelarOportunidad()
        {
            Oportunidad oportunidad;

            try
            {
                oportunidad = new Oportunidad(OportunidadID);
                oportunidad.Cancelar();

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
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cambiar estatus de Oportunidad");
            }

            return false;
        }

        #region Archivos
        private void GetArchivos(Oportunidad oportunidad = null)
        {
            if (oportunidad == null)
                oportunidad = new Oportunidad(OportunidadID);

            dlstArchivos.DataSource = oportunidad.Folder.Archivos.OrderBy(a => a.Fecha);
            dlstArchivos.DataBind();
        }

        private void AdjuntarArchivo(int oportunidadId, string filePath)
        {
            Oportunidad oportunidad;

            try
            {
                oportunidad = new Oportunidad(oportunidadId);
                oportunidad.AdjuntarArchivo(filePath);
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
            Closed?.Invoke(this, EventArgs.Empty);
        }

        public void Add(int empresaId)
        {
            ClearFields();
            Open();
            txbBuscarCliente.Focus();
        }

        public void Edit(int id)
        {
            ClearFields();
            ReadOportunidad(id);

            btnSave.Text = "Guardar";
            btnCancel.Text = "Cerrar";
            Open();
        }

        public void SeleccionarCliente(int id)
        {
            ClienteID = id;

            txbBuscarCliente.Text = "";
            pnlBuscarCliente.Visible = false;
            pnlCrear.Visible = true;

            LeerCliente();
            rbtnlTipoProyecto.Focus();
        }
        #endregion
    }
}