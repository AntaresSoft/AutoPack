using System;
using System.Collections;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.ASUserControls
{
    public partial class ASPageControl : System.Web.UI.UserControl
    {
        #region Enumerators
        private enum NavType { First, Last, Prev, Next, Page }
        #endregion

        #region Event Handlers
        public event EventHandler PageChanged;
        #endregion

        #region Private Properties
        private bool _dontInvokePageChangedEvent;
        #endregion

        #region Public Properties
        public int CurrentPage
        {
            get => Convert.ToInt32(ViewState["CurrentPage"] ?? 0);
            private set => ViewState.Add("CurrentPage", value);
        }
        public int LastPage
        {
            get => Convert.ToInt32(ViewState["LastPage"] ?? 0);
            private set => ViewState.Add("LastPage", value);
        }
        public int PageSize
        {
            get => Convert.ToInt32(ViewState["PageSize"] ?? 10);
            set => ViewState.Add("PageSize", value <= 0 ? 1 : value);
        }
        public int InitialPage
        {
            get => Convert.ToInt32(ViewState["InitialPage"] ?? 1);
            set => ViewState.Add("InitialPage", value <= 0 ? 1 : value);
        }
        public PagedDataSource DataSource { get; internal set; }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnFirst_Click(object sender, EventArgs e)
        {
            Navigate(NavType.First);
        }

        protected void btnPrev_Click(object sender, EventArgs e)
        {
            Navigate(NavType.Prev);
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            Navigate(NavType.Next);
        }

        protected void btnLast_Click(object sender, EventArgs e)
        {
            Navigate(NavType.Last);
        }

        protected void btnGoto_Click(object sender, EventArgs e)
        {
            int gotoPage;

            if (Int32.TryParse(txbGoto.Text, out gotoPage))
                if (gotoPage > 0 && gotoPage <= LastPage + 1)
                    Navigate(NavType.Page, gotoPage - 1);
            txbGoto.Text = "";
        }
        #endregion

        #region Private Methods
        private void Navigate(NavType navType, int page = 0)
        {
            // Move page
            switch (navType)
            {
                case NavType.First: CurrentPage = 0; break;
                case NavType.Last: CurrentPage = LastPage; break;
                case NavType.Prev: CurrentPage--; break;
                case NavType.Next: CurrentPage++; break;
                case NavType.Page: CurrentPage = page; break;
            }
            if (CurrentPage < 0) CurrentPage = 0;
            if (CurrentPage > LastPage) CurrentPage = LastPage;

            lblCurrentPage.Text = (CurrentPage + 1).ToString();

            if (!_dontInvokePageChangedEvent)
                PageChanged?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region Public Methods
        public void SetDataSource(IEnumerable dataSource, bool refresh = false)
        {
            DataSource = new PagedDataSource();
            DataSource.DataSource = dataSource;

            if (refresh)
            {
                _dontInvokePageChangedEvent = true;
                Navigate(NavType.First);
            }
            DataSource.PageSize = PageSize;
            DataSource.AllowPaging = true;
            LastPage = DataSource.PageCount - 1;
            lblTotalPages.Text = (LastPage + 1).ToString();
            if (InitialPage > 1)
            {   
                GotoPage(InitialPage - 1, false);
                InitialPage = 1;
            }
            DataSource.CurrentPageIndex = CurrentPage;

            btnFirst.Enabled = btnLast.Enabled = btnPrev.Enabled = btnNext.Enabled = false;
            if (DataSource.PageCount > 1)
            {
                if (CurrentPage > 0)
                    btnFirst.Enabled = btnPrev.Enabled = true;
                if (CurrentPage < LastPage)
                    btnLast.Enabled = btnNext.Enabled = true;
            }
        }

        public void GotoPage(int page, bool refresh = true)
        {
            _dontInvokePageChangedEvent = !refresh;
            page = page <= 0 ? 1 : page > LastPage ? LastPage : page;
            Navigate(NavType.Page, page);
        }
        #endregion
    }
}