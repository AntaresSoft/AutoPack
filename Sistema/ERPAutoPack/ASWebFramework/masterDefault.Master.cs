using AntaresSoft.ASWebFrameworkLib;
using System;

namespace ASWebFramework
{
    public partial class masterDefault : System.Web.UI.MasterPage
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            Navigation.InitialApplicationValidation();

            if (!IsPostBack)
                ReadEmpresaSeleccionada();
        }

        protected void lbtnCambiarEmpresa_Click(object sender, EventArgs e)
        {
            Response.Redirect(FrameworkUtilities.SetReturnUrl(LocalConstants.LocationsAndPaths.PageSeleccionarEmpresa));
        }
        #endregion

        #region Private Methods
        private void ReadEmpresaSeleccionada()
        {
            if (EmpresaInfo.EmpresaID != -1)
            {
                lblEmpresaSeleccionada.Text = EmpresaInfo.EmpresaNombre;
                hEmpresaSeleccionada.Visible = true;
            }
        }
        #endregion
    }
}