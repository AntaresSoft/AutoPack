using AntaresSoft.ASWebFrameworkLib;
using System;

namespace ASWebFramework
{
    public partial class GenericErrorPage : System.Web.UI.Page
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            Exception globalError = Session[Constants.SessionValues.GlobalError] as Exception;

            if (!IsPostBack && globalError != null)
            {
                lblErrorMessage.Text = FrameworkUtilities.HandleExceptionMessage(globalError);
                divShowMessage.Visible = !string.IsNullOrEmpty(lblErrorMessage.Text.Trim());
            }
        }
        #endregion
    }
}