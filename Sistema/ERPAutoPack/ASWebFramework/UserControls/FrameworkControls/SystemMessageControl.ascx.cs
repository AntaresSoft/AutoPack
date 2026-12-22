using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using System;

namespace ASWebFramework.UserControls.FrameworkControls
{
    public partial class SystemMessageControl : System.Web.UI.UserControl
    {
        #region Public Properties
        public bool ShowSystemMessage
        {
            get => ViewState["ShowSystemMessage"] == null ? false : Convert.ToBoolean(ViewState["ShowSystemMessage"]);
            set => ViewState.Add("ShowSystemMessage", value);
        }
        public string CustomMessageTitle
        {
            get => lblCustomMessageTitle.Text;
            set => lblCustomMessageTitle.Text = value;
        }
        public string CustomMessage
        {
            get => lblCustomMessage.Text;
            set => lblCustomMessage.Text = value;
        }
        public bool CustomMessageVisible
        {
            get => divCustomMessage.Visible;
            set => divCustomMessage.Visible = value;
        }
        public string CssClass
        {
            get => ViewState["CssClass"] as string;
            set
            {
                ViewState.Add("CssClass", value);
                divCustomMessage.Attributes["class"] = "as-app-message " + value;
            }
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                GetSystemMessage();
        }
        #endregion

        #region Private Methods
        private void GetSystemMessage()
        {
            SysConfig sysConfig;

            try
            {
                sysConfig = new SysConfig();

                // Show system message
                if (ShowSystemMessage && sysConfig.GetConfigValue<bool>(Constants.SysConfigKeys.SystemMsgShow))
                {
                    divSysMessage.Visible = true;
                    lblSysMessageTitle.Text = sysConfig.GetConfigValue<string>(Constants.SysConfigKeys.SystemMsgTitle);
                    lblSysMessage.Text = sysConfig.GetConfigValue<string>(Constants.SysConfigKeys.SystemMsg);

                    if (string.IsNullOrEmpty(lblSysMessageTitle.Text.Trim()))
                        lblSysMessageTitle.Text = "SYSTEM MESSAGE";
                }
            }
            catch { }
        }
        #endregion

        #region Public Methods
        public void ShowCustomMessage(string title, string message)
        {
            CustomMessageTitle = title;
            CustomMessage = message;
            CustomMessageVisible = true;
        }

        public void HideCustomMessage()
        {
            CustomMessageVisible = false;
        }

        public void HideSysMessage()
        {
            divSysMessage.Visible = false;
        }
        #endregion
    }
}