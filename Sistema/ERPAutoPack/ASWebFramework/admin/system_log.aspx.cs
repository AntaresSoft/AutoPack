using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.PublicDataObjects;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.admin
{
    public partial class system_log : System.Web.UI.Page
    {
        #region Private Properties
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

        protected void btnClearLog_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("ClearLog", "Do you want to clear all system messages?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void btnClearLogError_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("ClearLogError", "Do you want to clear all error messages?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            ExportLog();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            SearchLog();
        }

        protected void btnClearSelected_Click(object sender, EventArgs e)
        {
            MessageBox.Value = ASTabs.SelectedID == 0 ? "Log" : "LogError";
            MessageBox.ShowDialog("ClearSelectedLog", "Do you want to clear filtered messages?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void ASTabs_Selected(object sender, EventArgs e)
        {
            SelectPanel();
        }

        protected void ASPageControl_PageChanged(object sender, EventArgs e)
        {
            SearchLog();
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
            {
                switch (MessageBox.Type)
                {
                    case "ClearLog":
                        ClearLog();
                        SearchLog();
                        break;
                    case "ClearLogError":
                        ClearLogError();
                        SearchLog();
                        break;
                    case "ClearSelectedLog":
                        ClearSelectedLog(MessageBox.Value == "LogError");
                        SearchLog();
                        break;
                }
            }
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

        private void SelectPanel()
        {
            btnClearSelected.Visible = false;
            divLog.Visible = false;
            divLogError.Visible = false;
            divErrorType.Visible = false;

            if (ASTabs.SelectedID == 0)
                divLog.Visible = true;
            else if (ASTabs.SelectedID == 1)
            {
                divLogError.Visible = true;
                divErrorType.Visible = true;
            }
        }

        private void ReadDataSources()
        {
            try
            {
                ASTabs.AddTabs("System messages", "Error messages");
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void SearchLog()
        {
            try
            {
                if (ASTabs.SelectedID == 0)
                {
                    ASPageControl.SetDataSource(GetLog());
                    dlstSysLog.DataSource = ASPageControl.DataSource;
                    dlstSysLog.DataBind();
                }
                else if (ASTabs.SelectedID == 1)
                {
                    ASPageControl.SetDataSource(GetLogError());
                    dlstSysLogError.DataSource = ASPageControl.DataSource;
                    dlstSysLogError.DataBind();
                }

                btnClearSelected.Visible = true;
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to get the log"));
            }
        }
        private void SetSearchFilters(out DateTime sDate, out DateTime eDate, out string search)
        {
            DateTime tmpDate;

            search = string.IsNullOrWhiteSpace(txbSearch.Text) ? null : txbSearch.Text;
            if (string.IsNullOrWhiteSpace(txbSDate.Text))
                txbSDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            if (string.IsNullOrWhiteSpace(txbEDate.Text))
                txbEDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

            sDate = Convert.ToDateTime(txbSDate.Text);
            eDate = Convert.ToDateTime(txbEDate.Text);

            if (sDate > eDate)
            {
                tmpDate = sDate;
                sDate = eDate;
                eDate = tmpDate;
            }
        }
        private List<SysLog> GetLog()
        {
            string search;
            DateTime sDate, eDate;
            List<SysLog> sysLog;

            SetSearchFilters(out sDate, out eDate, out search);
            sysLog = SysLog.GetList(sDate, eDate, search).OrderBy(log => log.Date).ToList();

            return sysLog;
        }
        private List<SysLogError> GetLogError()
        {
            string search;
            DateTime sDate, eDate;
            List<SysLogError> sysLog;

            SetSearchFilters(out sDate, out eDate, out search);
            sysLog = SysLogError.GetList(sDate, eDate, search).OrderBy(log => log.Date).ToList();
            if (rbtnlErrorType.SelectedValue == "1")
                sysLog = sysLog.Where(log => !log.Unhandled).ToList();
            if (rbtnlErrorType.SelectedValue == "2")
                sysLog = sysLog.Where(log => log.Unhandled).ToList();

            return sysLog;
        }

        private void ClearLog()
        {
            try
            {
                SysLog.ClearLog();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to clear log"));
            }
        }

        private void ClearLogError()
        {
            try
            {
                SysLogError.ClearLog();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to clear log"));
            }
        }

        private void ClearSelectedLog(bool errorLog = false)
        {
            string search;
            DateTime sDate, eDate, fechaTmp;

            try
            {
                search = string.IsNullOrWhiteSpace(txbSearch.Text) ? null : txbSearch.Text;
                if (string.IsNullOrWhiteSpace(txbSDate.Text))
                    txbSDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                if (string.IsNullOrWhiteSpace(txbEDate.Text))
                    txbEDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

                sDate = Convert.ToDateTime(txbSDate.Text);
                eDate = Convert.ToDateTime(txbEDate.Text);

                if (sDate > eDate)
                {
                    fechaTmp = sDate;
                    sDate = eDate;
                    eDate = fechaTmp;
                }

                if (!errorLog)
                    SysLog.ClearLog(sDate, eDate, search);
                else
                    SysLogError.ClearLog(sDate, eDate, search);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to clear log"));
            }
        }

        private void ExportLog()
        {
            string fileName;
            List<string> logMessages;

            try
            {
                fileName = null;
                logMessages = new List<string>();
                if (ASTabs.SelectedID == 0)
                {
                    fileName = "SysLog";
                    foreach (SysLog log in GetLog())
                        logMessages.Add(string.Format("[{0}] {1}", log.Date.ToString("yyyy-MM-dd HH:mm:ss"), log.Message));
                }
                else if (ASTabs.SelectedID == 1)
                {
                    fileName = "SysLogError";
                    foreach (SysLogError log in GetLogError())
                        logMessages.Add(string.Format("[{0}] {1}{2}", log.Date.ToString("yyyy-MM-dd HH:mm:ss"), log.Unhandled ? "(Unhandled Error) " : "", log.Message));
                }
                else
                    return;

                fileName += "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
                using (var ms = new MemoryStream())
                {
                    using (TextWriter tw = new StreamWriter(ms))
                    {
                        foreach (string msg in logMessages)
                            tw.WriteLine(msg);
                        tw.Flush();
                        ms.Position = 0;
                    }

                    OpenFile(ms, fileName, "text/plan");
                }
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to export log to file"));
            }
        }

        private void OpenFile(MemoryStream stream, string fileName, string fileType)
        {
            Response.ClearContent();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName);
            Response.ContentType = fileType;
            Response.BinaryWrite(stream.ToArray());

            stream.Close();
            Response.End();
        }

        protected string FixPaths(string path) => path?.Replace("\\", "\\ ").Replace(".", ". ");
        #endregion
    }
}