using System;
using System.Collections.Generic;
using System.Web.UI;

namespace ASWebFramework.UserControls.ASUserControls
{
    public partial class ASPanelBotonFiltros : System.Web.UI.UserControl
    {
        #region Event Handlers
        #endregion

        #region Private Properties
        #endregion

        #region Public Properties
        public int TamañoPanel
        {
            get => (int)(ViewState["TamañoPanel"] ?? 100);
            set => ViewState.Add("TamañoPanel", value);
        }
        public string BotonTexto
        {
            get => (ViewState["BotonTexto"] ?? "Filtros") as string;
            set => ViewState.Add("BotonTexto", value);
        }
        public List<String> FiltrosTags
        {
            set
            {
                repFiltrosTags.DataSource = value;
                repFiltrosTags.DataBind();
            }
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
                ScriptManager.RegisterStartupScript(this, typeof(Page), "VerFiltros", string.Format("verFiltros('{0}px')", TamañoPanel), true);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public void SetAbrirFiltrosOnLoad()
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "AbrirFiltros", string.Format("abrirFiltrosOnLoad='{0}px';", TamañoPanel), true);
        }
        #endregion
    }
}