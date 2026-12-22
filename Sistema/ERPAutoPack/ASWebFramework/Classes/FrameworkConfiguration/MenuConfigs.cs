using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;

namespace ASWebFramework.FrameworkConfiguration
{
    public static class MenuConfigs
    {
        #region Private Properties
        private static HttpContext CurrentContext => HttpContext.Current;
        private static Page CurrentPage => (Page)CurrentContext.Handler;
        #endregion

        #region Public Properties
        public static string GlobalApplicationMenu
        {
            get { return CurrentPage.Session[Constants.SessionValues.ApplicationMenu] as string; }
            set { CurrentPage.Session.Add(Constants.SessionValues.ApplicationMenu, value); }
        }
        #endregion

        #region Public Methods
        public static List<SysMenuSection> GetActiveModulesByUser(SysUser user)
        {
            // Implement to enable menu modules by user
            List<SysMenuSection> activeModules;

            activeModules = new List<SysMenuSection>();

            return activeModules;
        }

        public static List<SysMenuSection> RemoveMenuSections()
        {
            // Implement as needed to remove sections from menu
            List<SysMenuSection> removeSections;

            removeSections = new List<SysMenuSection>();

            return removeSections;
        }

        public static List<SysMenuOption> RemoveMenuOptions()
        {
            // Implement as needed to remove options from menu
            List<SysMenuOption> removeOptions;

            removeOptions = new List<SysMenuOption>();

            return removeOptions;
        }

        public static void SetGlobalApplicationMenu(bool reload = false)
        {
            if (reload || string.IsNullOrEmpty(GlobalApplicationMenu))
                GlobalApplicationMenu = ASMenu.GetMenu(HttpContext.Current.User.Identity.Name);
        }
        #endregion
    }
}