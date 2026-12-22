using System;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.ASUserControls
{
    public partial class ASLoading : System.Web.UI.UserControl
    {
        #region Event Handlers
        #endregion

        #region Private Properties
        #endregion

        #region Public Properties
        public string AssociatedUpdatePanelID { set => uppLoading.AssociatedUpdatePanelID = value; }
        public bool Disable
        {
            get => uppLoading.FindControl("divDisable").Visible;
            set => uppLoading.FindControl("divDisable").Visible = value;
        }
        public string Message
        {
            get => ((Label)uppLoading.FindControl("lblMessage")).Text;
            set => ((Label)uppLoading.FindControl("lblMessage")).Text = value; 
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Message == "")
                Message = "Loading...";
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        #endregion
    }
}