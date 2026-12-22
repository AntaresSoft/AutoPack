using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using ERPAutoPack.DataObjects.ASEntities;

namespace ASWebFramework.FrameworkConfiguration
{
    public static class GlobalConfigs
    {
        /// <summary>
        /// Framework configurations for when application is started
        /// </summary>
        public static void AppStartConfiguration()
        {
            // Add here all configurations needed when application starts

            // Set delegated methods
            // Menu Utilities
            ASMenuUtilities.GetActiveModulesByUser += MenuConfigs.GetActiveModulesByUser;
            ASMenuUtilities.RemoveMenuSections += MenuConfigs.RemoveMenuSections;
            ASMenuUtilities.RemoveMenuOptions += MenuConfigs.RemoveMenuOptions;

            // Load environment values
            FrameworkUtilities.LoadFrameworkEnvironmentValues(out _);

            // Add other initial configurations here
            Helper.Facturacion.SetFacturacionMetodos();
        }

        /// <summary>
        /// Configurations after new user has been added
        /// </summary>
        public static void NewUserConfiguration(SysUser user)
        {
            // Add here all configurations needed when a new user has been created
            AppUser.AddUser(user.ID);
        }
    }
}