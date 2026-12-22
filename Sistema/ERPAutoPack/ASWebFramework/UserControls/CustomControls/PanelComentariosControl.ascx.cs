using AntaresSoft;
using ERPAutoPack.DataObjects.ASEntities;
using ERPAutoPack.DataObjects.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class PanelComentariosControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler Click;
        #endregion

        #region Private Properties
        private int RefObjectID
        {
            get => (int)(ViewState["RefObjectID"] ?? -1);
            set => ViewState.Add("RefObjectID", value);
        }
        private string RefObjectType
        {
            get => ViewState["RefObjectType"] as string;
            set => ViewState.Add("RefObjectType", value);
        }
        private int ComentarioID
        {
            get => (int)(ViewState["ComentarioID"] ?? -1);
            set => ViewState.Add("ComentarioID", value);
        }
        #endregion

        #region Public Properties
        public bool ShowTitleBar
        {
            get => divTitle.Visible;
            set => divTitle.Visible = value;
        }
        public bool ShowPanel
        {
            get => pnlComentarios.Visible;
            set => pnlComentarios.Visible = value;
        }
        public bool ShowDate
        {
            get => (bool)(ViewState["ShowDate"] ?? false);
            set => ViewState.Add("ShowDate", value);
        }
        public bool Multiline
        {
            get => (bool)(ViewState["Multiline"] ?? false);
            set => ViewState.Add("Multiline", value);
        }
        public bool MostRecentOnTop
        {
            get => (bool)(ViewState["MostRecentOnTop"] ?? false);
            set => ViewState.Add("MostRecentOnTop", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            txbComentario.Visible = !Multiline;
            txbComentarioMultiline.Visible = Multiline;
            divAdd.Visible = true;

            if (!Multiline)
                txbComentario.Focus();
            else
                txbComentarioMultiline.Focus();

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveComentario())
            {
                ClearFields();
                GetComentarios();
            }

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearFields();

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void repComentarios_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "Delete":
                    MessageBox.Value = e.CommandArgument.ToString();
                    MessageBox.ShowDialog("Delete", "¿Deseas borrar este comentario?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
                    break;
            }

            Click?.Invoke(this, EventArgs.Empty);
        }

        protected void MessageBox_ButtonClick(object source, EventArgs e)
        {
            int id;

            id = Convert.ToInt32(MessageBox.Value);
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete &&
                MessageBox.Type == "Delete" &&
                DeleteComentario(id))
                GetComentarios();


            Click?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessage.Text = "";
        }

        private void ClearFields()
        {
            ComentarioID = -1;
            txbComentario.Text = "";
            txbComentarioMultiline.Text = "";

            divAdd.Visible = false;
        }

        private void Inicializar(IComentable comentable)
        {
            RefObjectID = comentable.RefObjectID;
            RefObjectType = Helper.GetObjectTypeName(comentable);
        }

        private void GetComentarios()
        {
            IComentable comentableObj;

            try
            {
                comentableObj = Helper.GetInstanceOfObjectByTypeName<IComentable>(RefObjectType);
                comentableObj.ReadRefObjectByID(RefObjectID);

                if (!MostRecentOnTop)
                    repComentarios.DataSource = comentableObj.Comentarios.OrderBy(com => com.Fecha);
                else
                    repComentarios.DataSource = comentableObj.Comentarios.OrderByDescending(com => com.Fecha);
                repComentarios.DataBind();
            }
            catch (Exception e)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los comentarios");
            }
        }

        private bool SaveComentario()
        {
            string newComentario;
            IComentable comentableObj;
            Comentario comentario;

            newComentario = !Multiline ? txbComentario.Text : txbComentarioMultiline.Text;
            if (string.IsNullOrWhiteSpace(newComentario))
                return true;
            try
            {
                if (ComentarioID == -1)
                {
                    comentableObj = Helper.GetInstanceOfObjectByTypeName<IComentable>(RefObjectType);
                    comentableObj.ReadRefObjectByID(RefObjectID);
                    comentableObj.AgregarComentario(newComentario);
                }
                else
                {
                    comentario = new Comentario(ComentarioID);
                    comentario.ComentarioText = newComentario;
                    comentario.Save();
                }

                return true;
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(ex, "Ocurrió un error al intentar guardar el comentario");
            }

            return false;
        }

        private void ReadComentario(int id)
        {
            Comentario comentario;

            try
            {
                comentario = new Comentario(id);
                if (comentario == null || comentario.NotSet)
                    return;
                ComentarioID = comentario.ID;
                txbComentario.Text = comentario.ComentarioText;
                txbComentarioMultiline.Text = comentario.ComentarioText;
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(ex, "Ocurrió un error al intentar leer el comentario");
            }
        }

        private bool DeleteComentario(int id)
        {
            try
            {
                Comentario.Delete(id);
                return true;
            }
            catch (Exception ex)
            {
                lblErrorMessage.Text = AppUtilities.HandleExceptionMessage(ex, "Ocurrió un error al intentar borrar el comentario");
            }

            return false;
        }
        #endregion

        #region Public Methods
        public void LoadComentarios(IComentable comentable)
        {
            Inicializar(comentable);
            GetComentarios();
            ClearFields();
        }

        public void SaveComentario(int comentarioId, string comentario)
        {
            ComentarioID = comentarioId;
            txbComentario.Text = comentario;
            txbComentarioMultiline.Text = comentario;

            if (SaveComentario())
            {
                ClearFields();
                GetComentarios();
            }
        }
        #endregion
    }
}