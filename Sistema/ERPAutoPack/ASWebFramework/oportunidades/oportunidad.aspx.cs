using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.oportunidades
{
    public partial class oportunidad : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int OportunidadID
        {
            get => (int)(ViewState["OportunidadID"] ?? -1);
            set => ViewState.Add("OportunidadID", value);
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

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            Security.GetPermission();

            ClearMessages();
            HidePanels();
            if (!IsPostBack)
            {
                SetEmpresa(EmpresaInfo.GetEmpresaSeleccionadaID());

                ReadDataSources();
                ReadOportunidad();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            ReturnPage();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (SaveOportunidad())
            {
                ReadOportunidad();
                MessageBox.ShowDialog("Los datos han sido guardados");
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("CancelarOportunidad", "¿Deseas cancelar esta Oportunidad?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void lbtnCambiarCliente_Click(object sender, EventArgs e)
        {
            SeleccionarClienteControl.Abrir(EmpresaID);
        }

        protected void SeleccionarClienteControl_ClienteSeleccionado(object sender, EventArgs e)
        {
            CambiarCliente(SeleccionarClienteControl.ClienteID);
        }

        protected void SeleccionarClienteControl_NuevoCliente(object sender, EventArgs e)
        {
            ClienteControl.Add(EmpresaID);
        }

        protected void ClienteControl_Saved(object sender, EventArgs e)
        {
            CambiarCliente(ClienteControl.ClienteID);
        }

        protected void ClienteControl_Canceled(object sender, EventArgs e)
        {
            SeleccionarClienteControl.Abrir(EmpresaID);
        }

        protected void bprgAvance_Avanzar(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("AvanzarAvance", "¿Deseas avanzar al siguiente estatus de Avance?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void bprgAvance_Regresar(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("RegresarAvance", "¿Deseas regresar al estatus anterior de Avance?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void bprgOportunidad_Avanzar(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("AvanzarOportunidad", "¿Deseas avanzar al siguiente estatus de Oportunidad?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void bprgOportunidad_Regresar(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("RegresarOportunidad", "¿Deseas regresar al estatus anterior de Oportunidad?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        #region Archivos
        protected void btnAdjuntarArchivo_Click(object sender, EventArgs e)
        {
            AdjuntarArchivosControl.Abrir(
                LocalConstants.FolderNames.ArchivosOportunidades,
                OportunidadID.ToString(),
                OportunidadID.ToString());
        }

        protected void AdjuntarArchivosControl_ArchivoAdjuntado(object sender, AdjuntarArchivoEventArgs e)
        {
            AdjuntarArchivo(Convert.ToInt32(AdjuntarArchivosControl.Valores[0]), e.FilePath);
        }

        protected void AdjuntarArchivosControl_MessageReturned(object sender, ReturnMessageEventArgs e)
        {
            MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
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
                    case "AvanzarAvance":
                        if (AvanzarAvance())
                            ReadOportunidad();
                        break;
                    case "RegresarAvance":
                        if (AvanzarAvance(true))
                            ReadOportunidad();
                        break;
                    case "AvanzarOportunidad":
                        if (AvanzarOportunidad())
                            ReadOportunidad();
                        break;
                    case "RegresarOportunidad":
                        if (AvanzarOportunidad(true))
                            ReadOportunidad();
                        break;
                    case "CancelarOportunidad":
                        if (CancelarOportunidad())
                            ReturnPage();
                        break;
                    case "DeleteArchivo":
                        DeleteArchivo(Convert.ToInt32(MessageBox.Value));
                        GetArchivos();
                        break;
                }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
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

        private void ReturnPage()
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        private void ReadDataSources()
        {
            try
            {
                ddlMoneda.DataSource = Moneda.GetList(true).OrderBy(m => m.Clave);
                ddlMoneda.DataBind();

                bprgAvance.SetEtapas("Bosquejo", "Cotización Material", "Automatización", "Cotización Final");
                bprgOportunidad.SetEtapas("Lead", "Interés Cliente", "Cotización", "PR", "Orden Emitida");

                chbVendedores.DataSource = Vendedor.GetList(EmpresaID).OrderBy(v => v.Nombre);
                chbVendedores.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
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

        private void EnableFields(bool enable = true)
        {
            divCambiarCliente.Visible = enable;
            rbtnlTipoProyecto.Enabled = enable;
            txbFechaCreacion.Enabled = enable;
            txbFechaConclusion.Enabled = enable;
            txbPlanta.Enabled = enable;
            txbProyecto.Enabled = enable;
            txbMonto.Enabled = enable;
            ddlMoneda.Enabled = enable;
            rbtnlPrioridad.Enabled = enable;
            chbVendedores.Enabled = enable;
            rbtnlEstatus.Enabled = enable;
            bprgAvance.Disabled = !enable;
            bprgOportunidad.Disabled = !enable;
        }

        private void ReadOportunidad()
        {
            Oportunidad oportunidad;

            try
            {
                if (!IsPostBack)
                {
                    OportunidadID = string.IsNullOrWhiteSpace(Request.QueryString["id"]) ? -1 : Convert.ToInt32(Request.QueryString["id"]);
                    if (OportunidadID == -1)
                        ReturnPage();
                }

                oportunidad = new Oportunidad(OportunidadID);

                if (oportunidad == null || oportunidad.NotSet)
                    ReturnPage();

                // Leer datos del objeto
                lblTituloOportunidadNumero.Text = string.Format("{0}{1}", ControlFolio.GetSerieSingleSerie(EmpresaID, ControlFolio.TipoFolio.Oportunidades), oportunidad.Numero);

                ClienteID = oportunidad.ClienteID;

                txbFechaCreacion.Text = oportunidad.FechaCreado.ToString(AppConstants.StringFormats.GenericDateFormat);
                txbFechaConclusion.Text = oportunidad.FechaConclusion?.ToString(AppConstants.StringFormats.GenericDateFormat);

                if (oportunidad.TipoProyecto != Oportunidad.TiposProyecto.None)
                    rbtnlTipoProyecto.SelectedValue = oportunidad.TipoProyecto == Oportunidad.TiposProyecto.Maquinado ? "Q" : "M";
                txbPlanta.Text = oportunidad.Planta;
                lblCliente.Text = oportunidad.Cliente.Nombre;
                txbProyecto.Text = oportunidad.Proyecto;
                txbMonto.Text = oportunidad.Monto == 0 ? "" : oportunidad.Monto.ToString("#,##0.00");
                if (ddlMoneda.Items.FindByValue(oportunidad.MonedaID.ToString()) != null)
                    ddlMoneda.SelectedValue = oportunidad.MonedaID.ToString();
                if (oportunidad.Prioridad > 0)
                    rbtnlPrioridad.SelectedValue = oportunidad.Prioridad.ToString();
                foreach (ListItem vendedor in chbVendedores.Items)
                    vendedor.Selected = oportunidad.VendedoresID.Any(v => v == Convert.ToInt32(vendedor.Value));

                lblEstatus.Text = oportunidad.CurrentEstatus;
                lblEstatus.ForeColor =
                    oportunidad.Cancelado || oportunidad.Estatus == Oportunidad.TiposEstatus.Perdida ? System.Drawing.Color.Red :
                    oportunidad.Estatus == Oportunidad.TiposEstatus.Ganada ? System.Drawing.Color.Green :
                    oportunidad.Estatus == Oportunidad.TiposEstatus.EnProceso ? System.Drawing.Color.Gold :
                    new System.Drawing.Color();
                if (oportunidad.Estatus == Oportunidad.TiposEstatus.None)
                    rbtnlEstatus.SelectedIndex = -1;
                else
                    rbtnlEstatus.SelectedValue = oportunidad.Estatus.ToString();
                lblEstatus.Visible = oportunidad.Cancelado || oportunidad.Terminado;
                rbtnlEstatus.Visible = !oportunidad.Cancelado && !oportunidad.Terminado;
                divAvance.Visible = true;
                bprgAvance.SetCurrentEtapa(oportunidad.AvanceEstatus);
                bprgOportunidad.SetCurrentEtapa(oportunidad.OportunidadEstatus);

                // Archivos
                GetArchivos(oportunidad);

                // Leer comentarios
                PanelComentariosControl.LoadComentarios(oportunidad);

                EnableFields(!oportunidad.Cancelado && !oportunidad.Terminado);
                btnGuardar.Visible = !oportunidad.Cancelado && !oportunidad.Terminado;
                btnCancelar.Visible = !oportunidad.Cancelado && !oportunidad.Terminado;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos de la oportunidad"));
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

                oportunidad = new Oportunidad(OportunidadID);

                if (oportunidad.ClienteID != ClienteID)
                    oportunidad.ClienteID = ClienteID;
                oportunidad.TipoProyecto = rbtnlTipoProyecto.SelectedValue == "Q" ? Oportunidad.TiposProyecto.Maquinado :
                    rbtnlTipoProyecto.SelectedValue == "M" ? Oportunidad.TiposProyecto.MRO : Oportunidad.TiposProyecto.None;
                oportunidad.FechaCreado = Convert.ToDateTime(txbFechaCreacion.Text);
                oportunidad.FechaConclusion = string.IsNullOrEmpty(txbFechaConclusion.Text) ? null : (DateTime?)Convert.ToDateTime(txbFechaConclusion.Text);
                oportunidad.Planta = txbPlanta.Text;
                oportunidad.Proyecto = txbProyecto.Text;
                oportunidad.Monto = string.IsNullOrEmpty(txbMonto.Text) ? 0 : Convert.ToDouble(txbMonto.Text);
                oportunidad.MonedaID = moneda_id;
                oportunidad.Prioridad = Convert.ToInt32(rbtnlPrioridad.SelectedValue);
                
                oportunidad.Estatus = rbtnlEstatus.SelectedIndex == -1 ? Oportunidad.TiposEstatus.None :
                    (Oportunidad.TiposEstatus)Enum.Parse(typeof(Oportunidad.TiposEstatus), rbtnlEstatus.SelectedValue);
                if (chbVendedores.SelectedIndex >= 0)
                {
                    selectedVendedores = new List<int>();
                    foreach (ListItem vendedor in chbVendedores.Items)
                        if (vendedor.Selected)
                            selectedVendedores.Add(Convert.ToInt32(vendedor.Value));
                    oportunidad.VendedoresID = selectedVendedores;
                }
                oportunidad.Save();

                if (!oportunidad.Terminado && (oportunidad.Estatus == Oportunidad.TiposEstatus.Ganada || oportunidad.Estatus == Oportunidad.TiposEstatus.Perdida))
                    TerminarOportunidad();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos de la oportunidad"));
            }

            return false;
        }

        private bool AvanzarAvance(bool regresar = false)
        {
            Oportunidad oportunidad;

            try
            {
                oportunidad = new Oportunidad(OportunidadID);
                if (!regresar)
                    oportunidad.AvanceSiguienteEstatus();
                else
                    oportunidad.AvanceRegresarEstatus();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cambiar estatus de Avance"));
            }

            return false;
        }

        private bool AvanzarOportunidad(bool regresar = false)
        {
            Oportunidad oportunidad;

            try
            {
                oportunidad = new Oportunidad(OportunidadID);
                if (!regresar)
                    oportunidad.OportunidadSiguienteEstatus();
                else
                    oportunidad.OportunidadRegresarEstatus();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cambiar estatus de Oportunidad"));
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

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar terminar Oportunidad"));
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

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cambiar estatus de Oportunidad"));
            }

            return false;
        }

        private void CambiarCliente(int clienteId)
        {
            Cliente cliente;

            try
            {
                cliente = new Cliente(clienteId);
                if (cliente != null && !cliente.NotSet)
                {
                    ClienteID = cliente.ID;
                    lblCliente.Text = cliente.Nombre;
                }
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cambiar el cliente"));
            }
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
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el archivo seleccionado"));
            }
        }
        #endregion

        #endregion
    }
}