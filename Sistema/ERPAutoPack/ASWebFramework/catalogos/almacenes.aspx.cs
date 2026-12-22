using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.catalogos
{
    public partial class almacenes : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int AlmacenID
        {
            get => (int)(ViewState["AlmacenID"] ?? -1);
            set => ViewState.Add("AlmacenID", value);
        }
        private int LocalidadID
        {
            get => (int)(ViewState["LocalidadID"] ?? -1);
            set => ViewState.Add("LocalidadID", value);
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
                EmpresaID = EmpresaInfo.GetEmpresaSeleccionadaID();
                ReadDataSources();
                ReadAlmacenes();
                ReadConfiguracion();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnAgregarAlmacen_Click(object sender, EventArgs e)
        {
            ClearFieldsAlmacen();
            pnlAlmacen.Visible = true;
            txbNombre.Focus();
        }

        #region Window Almacen
        protected void btnSaveAlmacen_Click(object sender, EventArgs e)
        {
            if (SaveAlmacen())
                ReadAlmacenes();
            else
                pnlAlmacen.Visible = true;
        }

        protected void btnDeleteAlmacen_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("DeleteAlmacen", "¿Deseas borrar este almacen?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            pnlAlmacen.Visible = true;
        }

        protected void btnAlmacenDefaultEntrada_Click(object sender, EventArgs e)
        {
            Almacen.SetAlmacenDefaultEntrada(EmpresaID, AlmacenID);
            imgDefaultEntrada.Visible = true;
            pnlAlmacen.Visible = true;

            ReadAlmacenes();
        }

        protected void btnAlmacenDefaultSalida_Click(object sender, EventArgs e)
        {
            Almacen.SetAlmacenDefaultSalida(EmpresaID, AlmacenID);
            imgDefaultSalida.Visible = true;
            pnlAlmacen.Visible = true;

            ReadAlmacenes();
        }
        #endregion

        #region Window Localidad
        protected void btnSaveLocalidad_Click(object sender, EventArgs e)
        {
            if (SaveLocalidad())
                ReadLocalidades();
            else
                pnlLocalidad.Visible = true;
        }

        protected void btnDeleteLocalidad_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("DeleteLocalidad", "¿Deseas borrar esta localidad?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            pnlLocalidad.Visible = true;
        }
        #endregion

        protected void Tabs_Selected(object sender, EventArgs e)
        {
            SeleccionarPanel();
        }

        protected void dlstAlmacenes_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    ReadAlmacen(id);
                    txbNombre.Focus();
                    break;
            }
        }

        protected void ddlAlmacenes_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReadLocalidades();
        }

        protected void btnAgregarLocalidad_Click(object sender, EventArgs e)
        {
            if (ddlAlmacenes.SelectedIndex > 0)
            {
                ClearFieldsLocalidad();
                pnlLocalidad.Visible = true;
                txbNombreLocalidad.Focus();
            }
            else
                MessageBox.ShowDialog("Seleccione primero el Almacén", icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
        }

        protected void dlstLocalidades_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    ReadLocalidad(id);
                    txbNombreLocalidad.Focus();
                    break;
            }
        }

        protected void btnSaveConfiguracion_Click(object sender, EventArgs e)
        {
            if (SaveConfiguracion())
                MessageBox.ShowDialog("La configuracion ha sido guardada");
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
                switch (MessageBox.Type)
                {
                    case "Almacen":
                        pnlAlmacen.Visible = true;
                        break;
                    case "DeleteAlmacen":
                        if (DeleteAlmacen())
                            ReadAlmacenes();
                        else
                            pnlAlmacen.Visible = true;
                        break;
                    case "Localidad":
                        pnlLocalidad.Visible = true;
                        break;
                    case "DeleteLocalidad":
                        if (DeleteLocalidad())
                            ReadLocalidades();
                        else
                            pnlLocalidad.Visible = true;
                        break;
                }
            else if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Cancel)
                switch (MessageBox.Type)
                {
                    case "DeleteAlmacen":
                        pnlAlmacen.Visible = true;
                        break;
                }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageAlmacen.Text = "";
            lblErrorMessageLocalidad.Text = "";
            lblErrorMessageConfiguracion.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlAlmacen.Visible = false;
                pnlLocalidad.Visible = false;
            }
        }

        private void ShowErrorMessageBox(string message, string messageType = null)
        {
            MessageBox.ShowDialog(messageType, message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
        }

        private void SeleccionarPanel()
        {
            divAlmacenes.Visible = false;
            divLocalidades.Visible = false;
            pnlConfiguracion.Visible = false;

            switch (Tabs.SelectedLabel)
            {
                case "Almacenes": divAlmacenes.Visible = true; break;
                case "Localidades": divLocalidades.Visible = true; break;
                case "Configuración": pnlConfiguracion.Visible = true; break;
            }
        }

        private void ReadDataSources()
        {
            try
            {
                Tabs.AddTabs("Almacenes", "Localidades", "Configuración");
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        #region Almacen
        private void ReadAlmacenes(bool refresh = true)
        {
            try
            {
                dlstAlmacenes.DataSource = Almacen.GetList(EmpresaID, false).OrderByDescending(a => a.DefaultEntrada).ThenBy(a => a.Nombre);
                dlstAlmacenes.DataBind();
                ddlAlmacenes.DataSource = Almacen.GetList(EmpresaID, addEmpty: true).OrderBy(a => a.Nombre);
                ddlAlmacenes.DataBind();
                ddlAlmacenPrincipal.DataSource = Almacen.GetList(EmpresaID, addEmpty: true).OrderBy(a => a.Nombre);
                ddlAlmacenPrincipal.DataBind();

                ReadLocalidades();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer listado de almacenes"));
            }
        }

        private void ClearFieldsAlmacen()
        {
            AlmacenID = -1;
            txbNombre.Text = "";
            chbEstructurado.Checked = false;
            rbtlFifo.SelectedIndex = 0;

            imgDefaultEntrada.Visible = false;
            imgDefaultSalida.Visible = false;
            divDefault.Visible = false;

            btnSaveAlmacen.Text = "Agregar";
            btnDeleteAlmacen.Visible = false;
        }

        private void ReadAlmacen(int almacenId)
        {
            Almacen almacen;

            try
            {
                ClearFieldsAlmacen();

                almacen = new Almacen(almacenId);
                if (almacen == null || almacen.NotSet)
                    return;

                AlmacenID = almacen.ID;
                txbNombre.Text = almacen.Nombre;
                chbEstructurado.Checked = almacen.Estructurado;
                rbtlFifo.SelectedValue = almacen.FIFO ? "1" : "0";
                imgDefaultEntrada.Visible = almacen.DefaultEntrada;
                imgDefaultSalida.Visible = almacen.DefaultSalida;

                btnSaveAlmacen.Text = "Guardar";
                btnDeleteAlmacen.Visible = true;
                divDefault.Visible = true;

                pnlAlmacen.Visible = true;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar abrir almacén"));
            }
        }

        private bool SaveAlmacen()
        {
            Almacen almacen;

            try
            {
                if (AlmacenID == -1)
                    almacen = new Almacen() { EmpresaID = EmpresaID };
                else
                    almacen = new Almacen(AlmacenID);
                almacen.Nombre = txbNombre.Text;
                almacen.Estructurado = chbEstructurado.Checked;
                almacen.FIFO = rbtlFifo.SelectedValue == "1";
                almacen.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message, "Almacen");
            }
            catch (Exception e)
            {
                lblErrorMessageAlmacen.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar el almacén");
            }
            return false;
        }

        private bool DeleteAlmacen()
        {
            Almacen almacen;

            try
            {
                almacen = new Almacen(AlmacenID);
                almacen.Delete();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message, "Almacen");
            }
            catch (Exception e)
            {
                lblErrorMessageAlmacen.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el almacén");
            }
            return false;
        }
        #endregion

        #region Localidad
        private void ReadLocalidades(bool refresh = true)
        {
            try
            {
                dlstLocalidades.DataSource = Localidad.GetListByAlmacen(Convert.ToInt32(ddlAlmacenes.SelectedValue)).OrderBy(a => a.Nombre);
                dlstLocalidades.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer listado de localidades"));
            }
        }

        private void ClearFieldsLocalidad()
        {
            LocalidadID = -1;
            txbNombreLocalidad.Text = "";
            txbCodigoLocalidad.Text = "";

            btnSaveLocalidad.Text = "Agregar";
            btnDeleteLocalidad.Visible = false;
        }

        private void ReadLocalidad(int localidadId)
        {
            Localidad localidad;

            try
            {
                ClearFieldsLocalidad();

                localidad = new Localidad(localidadId);
                if (localidad == null || localidad.NotSet)
                    return;

                LocalidadID = localidad.ID;
                txbNombreLocalidad.Text = localidad.Nombre;
                txbCodigoLocalidad.Text = localidad.Codigo;

                btnSaveLocalidad.Text = "Guardar";
                btnDeleteLocalidad.Visible = true;

                pnlLocalidad.Visible = true;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar abrir localidad"));
            }
        }

        private bool SaveLocalidad()
        {
            Localidad localidad;

            try
            {
                if (LocalidadID == -1)
                    localidad = new Localidad() { AlmacenID = Convert.ToInt32(ddlAlmacenes.SelectedValue) };
                else
                    localidad = new Localidad(LocalidadID);
                localidad.Nombre = txbNombreLocalidad.Text;
                localidad.Codigo = txbCodigoLocalidad.Text;
                localidad.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message, "Localidad");
            }
            catch (Exception e)
            {
                lblErrorMessageLocalidad.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar la localidad");
            }
            return false;
        }

        private bool DeleteLocalidad()
        {
            try
            {
                Localidad.Delete(LocalidadID);
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ShowErrorMessageBox(e.Message, "Localidad");
            }
            catch (Exception e)
            {
                lblErrorMessageLocalidad.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar la localidad");
            }
            return false;
        }
        #endregion

        #region Configuracion
        private void ReadConfiguracion()
        {
            int principal_id;

            try
            {
                principal_id = Helper.AlmacenesIDs.Principal;

                if (ddlAlmacenPrincipal.Items.FindByValue(principal_id.ToString()) != null)
                    ddlAlmacenPrincipal.SelectedValue = principal_id.ToString();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer la configuración de almacenes"));
            }
        }

        private bool SaveConfiguracion()
        {
            try
            {
                Helper.AlmacenesIDs.Principal = Convert.ToInt32(ddlAlmacenPrincipal.SelectedValue);

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageConfiguracion.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar la configuración de los almacenes");
            }

            return false;
        }
        #endregion
        #endregion
    }
}