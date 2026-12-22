using AntaresSoft.ASWebFrameworkLib;
using System;
using System.Collections.Generic;

namespace ASWebFramework
{
    public partial class _default : System.Web.UI.Page
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!UserInfo.IsUserSysAdmin)
                EmpresaInfo.GetEmpresaSeleccionadaID(false);

            if (!IsPostBack)
            {
                Helper.SetMenuNotificaciones(AppMenuControl);
                ShowMessages();
            }
        }
        #endregion

        #region Private Methods
        private void ShowMessages()
        {
            string showMsg;
            List<string> cuentaRegistroMsg;

            // Obtener y mostrar mensajes de la cuenta
            cuentaRegistroMsg = Helper.Facturacion.ValidarTimbrado();
            if (cuentaRegistroMsg.Count > 0)
            {
                showMsg = null;
                foreach (string msg in cuentaRegistroMsg)
                    showMsg += string.Format("<p>{0}</p>", msg);

                SystemMessageControlAvisos.ShowCustomMessage("ATENCION", showMsg);
            }
        }
        #endregion
    }
}