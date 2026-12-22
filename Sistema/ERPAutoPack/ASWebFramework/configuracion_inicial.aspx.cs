using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using ERPAutoPack.DataObjects.ASEntities;
using ASWebFramework;
using System;
using System.Linq;

namespace ASWebFramework
{
    public partial class configuracion_inicial : System.Web.UI.Page
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            Security.GetPermission();

            ClearMessages();

            if (!IsPostBack)
                ValidarConfiguracionInicial();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        protected void btnIniciar_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.Home);
        }

        protected void btnConfiguracion_Click(object sender, EventArgs e)
        {
            Response.Redirect(LocalConstants.LocationsAndPaths.PageConfiguracionEmpresa);
        }

        protected void ASMessageBox_ButtonClick(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.Home);
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageEmpresa.Text = "";
        }

        private void ValidarConfiguracionInicial()
        {
            try
            {
                if (Empresa.GetList().Any())
                {
                    if (EmpresaInfo.EmpresaPrincipalID == -1)
                        SetEmpresaPrincipal(Empresa.GetList().OrderBy(e => e.FechaAlta).First().ID);
                    Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.Home);
                }
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar validar la configuración inicial"));
            }
        }

        private void Guardar()
        {
            Empresa empresa;
            
            try
            {
                empresa = new Empresa();
                empresa.Nombre = txbNombre.Text;
                empresa.RFC = txbRFC.Text;
                empresa.NombreFiscal = txbNombreFiscal.Text;
                empresa.Save();

                empresa.CrearDireccion();
                empresa.Direccion.Direcciones = txbDireccion.Text;
                empresa.Direccion.Direcciones2 = txbDireccion2.Text;
                empresa.Direccion.Ciudad = txbCiudad.Text;
                empresa.Direccion.Estado = txbEstado.Text;
                empresa.Direccion.Pais = txbPais.Text;
                empresa.Direccion.CP = txbCP.Text;
                empresa.Direccion.Telefono = txbTelefono.Text;
                empresa.Direccion.Correo = txbCorreo.Text;
                empresa.Direccion.Save();

                SetEmpresaPrincipal(empresa.ID);

                pnlEmpresa.Visible = false;
                pnlFin.Visible = true;
            }
            catch (Exception e)
            {
                lblErrorMessageEmpresa.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar crear datos de la empresa inicial");
            }
        }

        private void SetEmpresaPrincipal(int empresaId)
        {
            SysSetting settings;

            try
            {
                settings = new SysSetting();
                settings.SetSettingValueByKey(LocalConstants.SettingsKeys.EmpresaPrincipalID, empresaId.ToString());
                settings.Save();
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar crear datos de la empresa inicial", e);
            }
        }
        #endregion
    }
}