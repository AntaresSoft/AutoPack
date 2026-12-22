using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.security
{
    public partial class user_log : System.Web.UI.Page
    {
        #region Private Properties
        private int UserID
        {
            get => (int)(ViewState["UserID"] ?? -1);
            set => ViewState.Add("UserID", value);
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
                ReadDataSources();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ReadUserLog(UserID);
        }

        protected void ddlUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReadUserLog(Convert.ToInt32(ddlUsuarios.SelectedValue));
        }

        protected void ASPageControl_PageChanged(object sender, EventArgs e)
        {
            ReadUserLog(UserID);
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
            }
        }

        private void ReadDataSources()
        {
            try
            {
                ddlUsuarios.DataSource = AppUser.GetList(true, false).OrderBy(usr => usr.Name);
                ddlUsuarios.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void ReadUserLog(int userId)
        {
            try
            {
                UserID = userId;

                ASPageControl.SetDataSource(Views.SystemSecurity.GetUserLog(UserID).OrderByDescending(log => log.Fecha).ToList());
                dlstUserLog.DataSource = ASPageControl.DataSource;
                dlstUserLog.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }
        #endregion
    }
}