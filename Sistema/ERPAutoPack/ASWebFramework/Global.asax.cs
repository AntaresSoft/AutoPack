using AntaresSoft.ASWebFrameworkLib;
using System;
using System.Web;

namespace ASWebFramework
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            // Set framework configuration
            FrameworkConfiguration.GlobalConfigs.AppStartConfiguration();
            
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            Session[Constants.SessionValues.GlobalError] = "";
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception globalError;

            globalError = Server?.GetLastError();

            AppLog.LogException(globalError, true);
            if (HttpContext.Current?.Session != null && globalError != null)
                Session?.Add(Constants.SessionValues.GlobalError, globalError);
        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}