using AntaresSoft;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.ASUserControls
{
    public partial class ASTabs : System.Web.UI.UserControl
    {
        public struct Tab
        {
            public int Index { get; set; }
            public string Value { get; set; }
            public string Label { get; set; }
        }

        #region Event Handlers
        public event EventHandler Selected;
        public event EventHandler AddPressed;
        public event EventHandler OptionsPressed;
        #endregion

        #region Public Properties
        public Dictionary<int, string> DataSource { get; set; }
        //public List<Tab> DataSource2 { get; set; }     // Enable in the future
        public int SelectedID
        {
            get => Convert.ToInt32(ViewState["SelectedID"] ?? "-1");
            internal set { PrevID = SelectedID; ViewState.Add("SelectedID", value); }
        }
        public string SelectedLabel
        {
            get => Convert.ToString(ViewState["SelectedLabel"]);
            internal set => ViewState.Add("SelectedLabel", value);
        }
        public int PrevID
        {
            get => Convert.ToInt32(ViewState["PrevID"] ?? "-1");
            internal set => ViewState.Add("PrevID", value);
        }
        public bool AddButton { get { return divAddButton.Visible; } set { divAddButton.Visible = value; } }
        public bool OptionsButton { get { return divOptionsButton.Visible; } set { divOptionsButton.Visible = value; } }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void repTabs_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            SelectedID = Convert.ToInt32(((HiddenField)e.Item.FindControl("hfldTabID")).Value);
            SelectedLabel = ((HiddenField)e.Item.FindControl("hfldTabLabel")).Value;

            foreach (RepeaterItem item in repTabs.Items)
            {
                item.FindControl("divTab").Visible = true;
                item.FindControl("divTabSelect").Visible = false;
            }
            e.Item.FindControl("divTab").Visible = false;
            e.Item.FindControl("divTabSelect").Visible = true;

            Selected?.Invoke(this, EventArgs.Empty);
        }

        protected void lbtnAdd_Click(object sender, EventArgs e)
        {
            AddPressed?.Invoke(this, EventArgs.Empty);
        }

        protected void lbtnOptions_Click(object sender, EventArgs e)
        {
            OptionsPressed?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region Private Methods
        private void UpdateTabs()
        {
            repTabs.DataSource = DataSource;
            if (DataSource.Count > 0)
            {
                SelectedID = Convert.ToInt32(DataSource.First().Key);
                SelectedLabel = Convert.ToString(DataSource.First().Value.ToString());
            }
            repTabs.DataBind();
        }
        #endregion

        #region Public Methods
        public void AddTab(string label, bool updateTabs = false)
        {
            if (DataSource == null)
                DataSource = new Dictionary<int, string>();

            DataSource.Add(DataSource.Count, label);

            if (updateTabs)
                UpdateTabs();
        }
        public void AddTabs(params string[] labels)
        {
            foreach (string label in labels)
                AddTab(label);
            UpdateTabs();
        }

        public void Clear()
        {
            if (DataSource != null)
                DataSource.Clear();
        }

        public override void DataBind()
        {
            UpdateTabs();
        }

        public void HideTab(string label)
        {
            foreach (RepeaterItem item in repTabs.Items)
                if (((HiddenField)item.FindControl("hfldTabLabel")).Value == label)
                    ((System.Web.UI.HtmlControls.HtmlGenericControl)item.FindControl("divButton")).Visible = false;
        }

        public void ShowTab(string label)
        {
            foreach (RepeaterItem item in repTabs.Items)
                if (((HiddenField)item.FindControl("hfldTabLabel")).Value == label)
                    ((System.Web.UI.HtmlControls.HtmlGenericControl)item.FindControl("divButton")).Visible = true;
        }

        public void ShowAllTabs()
        {
            foreach (RepeaterItem item in repTabs.Items)
                ((System.Web.UI.HtmlControls.HtmlGenericControl)item.FindControl("divButton")).Visible = true;
        }

        public void SelectID(int tab_id, bool update = false)
        {
            foreach (RepeaterItem item in repTabs.Items)
            {
                if (Convert.ToInt32(((HiddenField)item.FindControl("hfldTabID")).Value) == tab_id)
                {
                    SelectedID = Convert.ToInt32(((HiddenField)item.FindControl("hfldTabID")).Value);
                    SelectedLabel = ((HiddenField)item.FindControl("hfldTabLabel")).Value;

                    item.FindControl("divTab").Visible = false;
                    item.FindControl("divTabSelect").Visible = true;
                }
                else
                {
                    item.FindControl("divTab").Visible = true;
                    item.FindControl("divTabSelect").Visible = false;
                }
            }
            if (update)
                Selected?.Invoke(this, EventArgs.Empty);
        }

        public void SelectLabel(string label, bool update = false)
        {
            foreach (RepeaterItem item in repTabs.Items)
                if (((HiddenField)item.FindControl("hfldTabLabel")).Value == label)
                {
                    SelectID(Convert.ToInt32(((HiddenField)item.FindControl("hfldTabID")).Value), update);
                    return;
                }

            throw new ASSafeMessageException(string.Format("Tab label not found ({0}). Could not be selected", label));
        }

        public void AddNotificationsCountToTab(int tab_id, int notificationsCount)
        {
            foreach (RepeaterItem item in repTabs.Items)
                if (((HiddenField)item.FindControl("hfldTabID")).Value == tab_id.ToString() && notificationsCount > 0)
                {
                    ((Label)item.FindControl("lblNotifications")).Text = notificationsCount.ToString();
                    item.FindControl("divNotifications").Visible = true;
                }
                else if (((HiddenField)item.FindControl("hfldTabID")).Value == tab_id.ToString() && notificationsCount == 0)
                    item.FindControl("divNotifications").Visible = false;
        }
        #endregion
    }
}