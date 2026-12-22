using System;

namespace AntaresSoft.ASUserControls
{
    public partial class ASMessageBox : System.Web.UI.UserControl
    {
        #region Enumerators
        public enum DialogBoxType { Ok, OkCancel, DeleteCancel, YesNo, YesNoCancel }
        public enum ButtonResponses { Ok, Cancel, Delete, Yes, No }
        public enum IconDialogBox { None, Information, Question, Warning, Error }
        #endregion

        #region Event Handlers
        public event EventHandler ButtonClick;
        #endregion

        #region Private Properties
        private bool _dontClose { get; set; }
        #endregion

        #region Public Properties
        public string Value
        {
            get { return hfldValue.Value; }
            set { hfldValue.Value = value; }
        }
        public string Type
        {
            get { return hfldType.Value; }
            set { hfldType.Value = value; }
        }
        public string Message
        {
            get { return lblMessage.Text; }
            private set { lblMessage.Text = value; }
        }
        public ButtonResponses ButtonResponse;
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            divControl.Visible = false;
            ButtonResponse = ButtonResponses.Cancel;
        }

        protected void btnOk_Click(object sender, EventArgs e)
        {
            ClickButton(ButtonResponses.Ok);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ClickButton(ButtonResponses.Delete);
        }

        protected void btnYes_Click(object sender, EventArgs e)
        {
            ClickButton(ButtonResponses.Yes);
        }

        protected void btnNo_Click(object sender, EventArgs e)
        {
            ClickButton(ButtonResponses.No);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClickButton(ButtonResponses.Cancel);
        }
        #endregion

        #region Private Methods
        private void ClickButton(ButtonResponses response)
        {
            _dontClose = false;
            ButtonResponse = response;
            ButtonClick?.Invoke(this, EventArgs.Empty);

            if (!_dontClose)
                CloseDialog();
        }
        #endregion

        #region Public Methods
        public void ShowDialog(string type, string text, DialogBoxType typeDialogBox = DialogBoxType.Ok, IconDialogBox icon = IconDialogBox.None)
        {
            Type = type;
            Message = text;

            divDisable.Visible = true;
            divMessageBox.Visible = true;

            btnOk.Visible = false;
            btnDelete.Visible = false;
            btnYes.Visible = false;
            btnNo.Visible = false;
            btnCancel.Visible = false;

            switch (typeDialogBox)
            {
                case DialogBoxType.Ok:
                    btnOk.Visible = true;
                    if (icon == IconDialogBox.None)
                        icon = IconDialogBox.Information;
                    break;
                case DialogBoxType.OkCancel:
                    btnOk.Visible = true;
                    btnCancel.Visible = true;
                    if (icon == IconDialogBox.None)
                        icon = IconDialogBox.Question;
                    break;
                case DialogBoxType.DeleteCancel:
                    btnDelete.Visible = true;
                    btnCancel.Visible = true;
                    if (icon == IconDialogBox.None)
                        icon = IconDialogBox.Question;
                    break;
                case DialogBoxType.YesNo:
                    btnYes.Visible = true;
                    btnNo.Visible = true;
                    if (icon == IconDialogBox.None)
                        icon = IconDialogBox.Question;
                    break;
                case DialogBoxType.YesNoCancel:
                    btnYes.Visible = true;
                    btnNo.Visible = true;
                    btnCancel.Visible = true;
                    if (icon == IconDialogBox.None)
                        icon = IconDialogBox.Question;
                    break;
            }

            divIcon.Visible = icon != IconDialogBox.None;
            imgInformation.Visible = false;
            imgQuestion.Visible = false;
            imgWarning.Visible = false;
            imgError.Visible = false;
            switch (icon)
            {
                case IconDialogBox.Information:
                    imgInformation.Visible = true;
                    break;
                case IconDialogBox.Question:
                    imgQuestion.Visible = true;
                    break;
                case IconDialogBox.Warning:
                    imgWarning.Visible = true;
                    break;
                case IconDialogBox.Error:
                    imgError.Visible = true;
                    break;
            }

            _dontClose = true;
        }

        public void ShowDialog(string text, DialogBoxType typeDialogBox = DialogBoxType.Ok, IconDialogBox icon = IconDialogBox.None)
        {
            ShowDialog(null, text, typeDialogBox, icon);
        }

        public void CloseDialog()
        {
            hfldValue.Value = "";
            hfldType.Value = "";
            lblMessage.Text = "";
            divDisable.Visible = false;
            divMessageBox.Visible = false;
        }
        #endregion
    }
}