using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Linq;

namespace ASWebFramework.UserControls.ASUserControls
{
    public partial class ASMessageBoxSendEmail : System.Web.UI.UserControl
    {
        #region Enumerators
        public enum SendToTypes { Text, DistributionList }
        #endregion

        #region Event Handlers
        public event EventHandler<EmailInfoEventArgs> Send;
        #endregion

        #region Private Properties
        private bool _error { get; set; }
        #endregion

        #region Public Properties
        public string FromName
        {
            get => txbFromName.Text;
            private set => txbFromName.Text = value;
        }
        public string ReplyTo
        {
            get => chbReplyTo.Checked ? null : txbReplyTo.Text;
            private set => hfldReplyTo.Value = value;
        }
        public string To
        {
            get => SendToType == SendToTypes.Text ? txbTo.Text : null; //new ListaDistribucion(ListaDistribucionID).CorreosStr;
            private set => txbTo.Text = value;
        }
        public string Subject
        {
            get => txbSubject.Text;
            private set => txbSubject.Text = value;
        }
        public string Message
        {
            get => txbBodyMessage.Text;
        }
        public int ListaDistribucionID
        {
            get => (int)(ViewState["ListaDistribucionID"] ?? -1);
            set { ViewState.Add("ListaDistribucionID", value); GetListaDistribucion(); }
        }
        public bool SendCopy
        {
            get => divSendCopy.Visible && chbSendCopy.Checked;
        }
        public bool ShowFrom
        {
            get => divShowFrom.Visible;
            set => divShowFrom.Visible = value;
        }
        public bool ShowReplyTo
        {
            get => divShowReplyTo.Visible;
            set => divShowReplyTo.Visible = value;
        }
        public bool ShowSendCopy
        {
            set => divSendCopy.Visible = value;
        }
        public bool ShowSubject
        {
            get => divShowSubject.Visible;
            set => divShowSubject.Visible = value;
        }
        public bool ShowBodyMessage
        {
            get => divShowBodyMessage.Visible;
            set => divShowBodyMessage.Visible = value;
        }
        public SendToTypes SendToType
        {
            get => (SendToTypes)(ViewState["SendToTypes"] ?? SendToTypes.Text);
            set
            {
                ViewState.Add("SendToTypes", value);
                divParaCorreos.Visible = value == SendToTypes.Text;
                divParaListaDistribucion.Visible = value == SendToTypes.DistributionList;
                rbtnlSendToType.SelectedValue = value.ToString();
            }
        }
        public string Type
        {
            get => hfldType.Value;
            set => hfldType.Value = value;
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
            divControl.Visible = false;
            if (!IsPostBack)
                ReadDataSources();
        }

        protected void chbReplyTo_CheckedChanged(object sender, EventArgs e)
        {
            txbReplyTo.Enabled = chbReplyTo.Checked;
            txbReplyTo.Text = chbReplyTo.Checked ? hfldReplyTo.Value : "";
        }

        protected void rbtnlSendToType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SendToType = (SendToTypes)Enum.Parse(typeof(SendToTypes), rbtnlSendToType.SelectedValue);
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            SendEmail();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            Close();
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblMessageError.Text = "";
        }

        private void ReadDataSources()
        {
            try
            {
                //ddlListaDistribucion.DataSource = ListaDistribucion.GetList(true).OrderBy(ld => ld.Nombre);
                //ddlListaDistribucion.DataBind();
            }
            catch (Exception e)
            {
                ShowError(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void GetUserInfo()
        {
            AppUser user;

            user = new AppUser(UserInfo.UserID);
            FromName = user.Name;
            ReplyTo = user.Email;

            chbReplyTo.Checked = false;
            txbReplyTo.Enabled = false;
            txbReplyTo.Text = "";
        }

        private void GetListaDistribucion()
        {
            if (ddlListaDistribucion.Items.FindByValue(ListaDistribucionID.ToString()) != null)
                ddlListaDistribucion.SelectedValue = ListaDistribucionID.ToString();
            else
                ddlListaDistribucion.SelectedIndex = 0;
        }

        private void SendEmail()
        {
            EmailInfoEventArgs emailInfo;

            // Validate email addresses
            try
            {
                if (String.IsNullOrEmpty(To))
                    throw new ASSafeMessageException("Ingrese la dirección de correo electrónico");
                ASEmail.ValidateEmailAddresses(To);
            }
            catch (Exception ex)
            {
                ShowError(AppUtilities.HandleExceptionMessage(ex));
            }

            emailInfo = new EmailInfoEventArgs()
            {
                FromName = FromName,
                ReplyTo = ReplyTo,
                To = To,
                Subject = Subject,
                EmailMessage = Message
            };

            if (!_error && Send != null)
                Send?.Invoke(this, emailInfo);

            if (emailInfo.Error)
                ShowError(emailInfo.Message);

            if (!_error)
            {
                pnlSendEmail.Visible = false;
                divEmailSentMessage.Visible = true;
            }
            else
                _error = false;
        }
        #endregion

        #region Public Methods
        public void Open(string to = null, string subject = null, string type = null, bool getUserInfo = true)
        {
            divDisable.Visible = true;
            pnlSendEmail.Visible = true;
            divEmailSentMessage.Visible = false;

            if (getUserInfo)
                GetUserInfo();
            SendToType = SendToTypes.Text;
            To = to;
            ListaDistribucionID = -1;
            Subject = subject;
            txbBodyMessage.Text = "";
            Type = type;
        }
        public void Open(int toDistributionListId, string subject = null, string type = null, bool getUserInfo = true)
        {
            divDisable.Visible = true;
            pnlSendEmail.Visible = true;
            divEmailSentMessage.Visible = false;

            if (getUserInfo)
                GetUserInfo();
            SendToType = SendToTypes.DistributionList;
            To = "";
            ListaDistribucionID = toDistributionListId;
            Subject = subject;
            txbBodyMessage.Text = "";
            Type = type;
        }

        public void Close()
        {
            divDisable.Visible = false;
            pnlSendEmail.Visible = false;
            divEmailSentMessage.Visible = false;
        }

        public void ShowError(string message)
        {
            _error = true;
            lblMessageError.Text = message;
        }
        #endregion
    }
}