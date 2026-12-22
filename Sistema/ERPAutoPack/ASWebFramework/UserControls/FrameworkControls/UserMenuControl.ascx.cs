using AntaresSoft.ASWebFrameworkLib;
using System;
using System.Web;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class UserMenuControl : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    divLogin.Visible = false;
                    divUserPhoto.Visible = false;
                }
                else
                {
                    lblUsername.Text = HttpContext.Current.User.Identity.Name;
                    if (!String.IsNullOrEmpty(UserInfo.UserPhoto) && UserInfo.UserPhoto != Constants.UserSession.NoPhoto)
                        ibtnUserPhoto.ImageUrl = UserInfo.UserPhoto;

                    divUserNotifications.Visible = false;
                    lblUserNotifications.Text = "";
                }
            }
        }
    }
}