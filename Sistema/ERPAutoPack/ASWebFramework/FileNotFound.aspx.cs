using System;

namespace ASWebFramework
{
    public partial class FileNotFound : System.Web.UI.Page
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            string page;

            if (!IsPostBack)
            {
                page = Request.QueryString["aspxerrorpath"];
                lblPage.Text = page;
            }
        }
        #endregion
    }
}