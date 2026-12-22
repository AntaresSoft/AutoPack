using System.Web;
using System.Web.UI;

namespace ASWebFramework.Processors
{
    public class SecurityProcessor
    {
        #region Private Properties
        private static HttpContext CurrentContext => HttpContext.Current;
        private static Page CurrentPage => (Page)CurrentContext.Handler;
        #endregion
    }
}