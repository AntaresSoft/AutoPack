using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using ASWebFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework
{
    public partial class seleccionar_empresa : System.Web.UI.Page
    {
        #region Private Properties
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LeerEmpresas();
        }

        protected void repEmpresas_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            Empresa empresa;

            empresa = new Empresa(Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldID")).Value));
            SeleccionarEmpresa(empresa);
        }
        #endregion

        #region Private Methods
        private void LeerEmpresas()
        {
            List<Empresa> empresas;

            try
            {
                empresas = Empresa.GetList();

                if (!empresas.Any() && !UserInfo.IsUserSysAdmin)
                    Response.Redirect(LocalConstants.LocationsAndPaths.PageConfiguracionInicial);
                else if (empresas.Count == 1)
                    SeleccionarEmpresa(empresas.First());
                else
                {
                    repEmpresas.DataSource = empresas;
                    repEmpresas.DataBind();
                }
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer la lista de empresas"));
            }
        }

        private void SeleccionarEmpresa(Empresa empresa)
        {
            try
            {
                EmpresaInfo.SetEmpresaSessionValues(empresa);
                Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.Home, false, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar seleccionar la empresas"));
            }
        }
        #endregion
    }
}