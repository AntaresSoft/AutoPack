using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.catalogos
{
    public partial class vendedores : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int VendedorID
        {
            get => (int)(ViewState["VendedorID"] ?? -1);
            set => ViewState.Add("VendedorID", value);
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
                ReadVendedores();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            ClearFieldsVendedor();
            pnlVendedor.Visible = true;
            txbVendedorNombre.Focus();
        }

        protected void btnSaveVendedor_Click(object sender, EventArgs e)
        {
            if (SaveVendedor())
                ReadVendedores();
            else
                pnlVendedor.Visible = true;
        }

        protected void btnDeleteVendedor_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("DeleteVendedor", "¿Deseas borrar el vendedor seleccionado?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
            pnlVendedor.Visible = true;
        }

        protected void dlstVendedores_ItemCommand(object source, DataListCommandEventArgs e)
        {
            int id;

            id = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value);
            switch (e.CommandName)
            {
                case "Edit":
                    if (OpenVendedor(id))
                        pnlVendedor.Visible = true;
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
                    case "PanelVendedor":
                        pnlVendedor.Visible = true;
                        break;
                    case "DeleteVendedor":
                        if (DeleteVendedor(VendedorID))
                            ReadVendedores();
                        else
                            pnlVendedor.Visible = true;
                        break;
                }
            else if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Cancel)
                switch (MessageBox.Type)
                {
                    case "DeleteVendedor":
                        pnlVendedor.Visible = true;
                        break;
                }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageVendedor.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlVendedor.Visible = false;
            }
        }

        private void ReadDataSources()
        {
            try
            {
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private List<Vendedor> ReadVendedores(bool refresh = true)
        {
            List<Vendedor> vendedores;

            vendedores = new List<Vendedor>();
            try
            {
                vendedores = Vendedor.GetList(EmpresaID, false).OrderBy(v => v.Nombre).ToList();

                dlstVendedores.DataSource = vendedores;
                dlstVendedores.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer listado de vendedores"));
            }

            return vendedores;
        }

        private void ClearFieldsVendedor()
        {
            VendedorID = -1;
            txbVendedorNombre.Text = "";

            btnSaveVendedor.Text = "Agregar";
            btnDeleteVendedor.Visible = false;
        }

        private bool OpenVendedor(int id)
        {
            Vendedor vendedor;

            try
            {
                vendedor = new Vendedor(id);
                if (vendedor == null || vendedor.NotSet)
                    throw new ASSafeMessageException("Vendedor no encontrado");

                VendedorID = vendedor.ID;
                txbVendedorNombre.Text = vendedor.Nombre;

                btnSaveVendedor.Text = "Guardar";
                btnDeleteVendedor.Visible = true;

                return true;
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar abrir el vendedor"));
            }

            return false;
        }

        private bool SaveVendedor()
        {
            Vendedor vendedor;

            try
            {
                if (VendedorID == -1)
                    vendedor = new Vendedor { EempresaID = EmpresaID };
                else
                    vendedor = new Vendedor(VendedorID);
                vendedor.Nombre = txbVendedorNombre.Text;

                vendedor.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog("PanelVendedor", e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                lblErrorMessageVendedor.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos del vendedor");
            }

            return false;
        }

        private bool DeleteVendedor(int id)
        {
            try
            {
                Vendedor.Delete(id);
                return true;
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog("PanelVendedor", e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                lblErrorMessageVendedor.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar el vendedor");
            }

            return false;
        }
        #endregion
    }
}