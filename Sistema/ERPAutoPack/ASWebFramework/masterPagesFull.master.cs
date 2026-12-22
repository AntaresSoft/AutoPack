using AntaresSoft.ASWebFrameworkLib.Interfaces;
using System;

namespace ASWebFramework
{
    public partial class masterPagesFull : System.Web.UI.MasterPage, IPageErrorMessage
    {
        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        #endregion

        #region Methods
        public void SetPageErrorMessage(string message)
        {
            ((IPageErrorMessage)this.Master).SetPageErrorMessage(message);

        }
        #endregion
    }
}