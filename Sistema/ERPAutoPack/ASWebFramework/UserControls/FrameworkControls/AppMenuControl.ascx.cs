using AntaresSoft.ASWebFrameworkLib;
using System;
using System.Web;

namespace ASWebFramework.UserControls.FrameworkControls
{
    public partial class AppMenuControl : System.Web.UI.UserControl
    {
        #region Private Properties
        private string ApplicationMenu
        {
            get { return GetApplicationMenu(ViewState["ApplicationMenu"] as string); }
            set { ViewState.Add("ApplicationMenu", value); }
        }
        private string SectionMenu
        {
            get { return GetSectionMenu(ViewState["SectionMenu"] as string); }
            set { ViewState.Add("SectionMenu", value); }
        }
        #endregion

        #region Public Properties
        public string MenuSection
        {
            get => ViewState["MenuSection"] as string;
            set => ViewState["MenuSection"] = value;
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                Update();
        }
        #endregion

        #region Private Methods
        private string GetApplicationMenu(string applicationMenu)
        {
            if (string.IsNullOrEmpty(applicationMenu))
            {
                FrameworkConfiguration.MenuConfigs.SetGlobalApplicationMenu();
                applicationMenu = ApplicationMenu = FrameworkConfiguration.MenuConfigs.GlobalApplicationMenu;
            }

            return applicationMenu;
        }
        private string GetSectionMenu(string sectionMenu)
        {
            if (string.IsNullOrEmpty(sectionMenu) && !string.IsNullOrEmpty(MenuSection))
                sectionMenu = SectionMenu = ASMenu.GetMenu(HttpContext.Current.User.Identity.Name, MenuSection);

            return sectionMenu;
        }
        #endregion

        #region Public Methods
        public void Update()
        {
            lblMenu.Text = string.IsNullOrEmpty(MenuSection) ? ApplicationMenu : SectionMenu;
        }

        public void SetNotificationCount(int notificationCount, string optionName)
        {
            if (string.IsNullOrEmpty(MenuSection))
                ApplicationMenu = ASMenu.SetNotificationCount(ApplicationMenu, optionName, notificationCount);
            else
                SectionMenu = ASMenu.SetNotificationCount(SectionMenu, optionName, notificationCount);

            Update();
        }
        #endregion
    }
}