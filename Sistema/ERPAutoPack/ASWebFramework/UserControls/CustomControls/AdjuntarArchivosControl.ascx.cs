using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using System;
using System.IO;
using System.Web;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class AdjuntarArchivosControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler<ReturnMessageEventArgs> MessageReturned;
        public event EventHandler<AdjuntarArchivoEventArgs> ArchivoAdjuntado;
        public event EventHandler Abierto;
        public event EventHandler Cerrado;
        #endregion

        #region Private Constants
        private const string Session_Abrir = "AdjuntarArchivosControl_Abrir";
        private const string Session_DirectorioDestino = "AdjuntarArchivosControl_DirectorioDestino";
        private const string Session_Subdirectorio = "AdjuntarArchivosControl_Subdirectorio";
        private const string Session_Valores = "AdjuntarArchivosControl_Valores";
        #endregion

        #region Private Properties
        #endregion

        #region Public Properties
        public bool CustomName
        {
            get => divFilename.Visible;
            set => divFilename.Visible = value;
        }
        public string DirectorioDestino
        {
            get => ViewState["DirectorioDestino"] as string;
            private set => ViewState.Add("DirectorioDestino", value);
        }
        public string Subdirectorio
        {
            get => ViewState["Subdirectorio"] as string;
            private set => ViewState.Add("Subdirectorio", value);
        }
        public string[] Valores
        {
            get => ViewState["Valores"] == null ? null : ViewState["Valores"] as string[];
            private set => ViewState.Add("Valores", value);
        }
        public string Accept { set => fupArchivos.Attributes.Add("Accept", value); }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            bool abrir;

            ClearMessages();
            if (!IsPostBack)
            {
                if (!string.IsNullOrWhiteSpace(Convert.ToString(Session[Session_Abrir])))
                {
                    abrir = Convert.ToBoolean(Session[Session_Abrir]);

                    DirectorioDestino = Session[Session_DirectorioDestino] as string;
                    Subdirectorio = Session[Session_Subdirectorio] as string;
                    Valores = Session[Session_Valores] as string[];

                    Session.Remove(Session_Abrir);
                    Session.Remove(Session_DirectorioDestino);
                    Session.Remove(Session_Subdirectorio);
                    Session.Remove(Session_Valores);

                    if (abrir)
                        Show();
                    else
                        Hide();
                }
            }
        }

        protected void btnArchivoGuardar_Click(object sender, EventArgs e)
        {
            if (AdjuntarArchivos())
                Cerrar();
        }

        protected void btnArchivoCancelar_Click(object sender, EventArgs e)
        {
            Cerrar();
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblMessageError.Text = "";
        }

        private void Show()
        {
            pnlAdjuntarArchivos.Visible = true;
            Abierto?.Invoke(this, EventArgs.Empty);
        }

        private void Hide()
        {
            pnlAdjuntarArchivos.Visible = false;
            Cerrado?.Invoke(this, EventArgs.Empty);
        }

        private bool AdjuntarArchivos()
        {
            string fileName, path;

            try
            {
                if (fupArchivos.HasFiles)
                    foreach (HttpPostedFile archivo in fupArchivos.PostedFiles)
                    {
                        fileName = string.Format("{0}", Path.GetFileName(archivo.FileName).Replace(" ", "_").ToLower());
                        archivo.SaveAs(FrameworkUtilities.GetSaveFilePath(
                            string.Format("{0}/{1}", DirectorioDestino, Subdirectorio),
                            fileName,
                            out path,
                            true));

                        if (!CustomName || string.IsNullOrWhiteSpace(txbNombre.Text))
                            ArchivoAdjuntado?.Invoke(this, new AdjuntarArchivoEventArgs(path));
                        else
                            ArchivoAdjuntado?.Invoke(this, new AdjuntarArchivoEventArgs(path, txbNombre.Text));
                    }
                return true;
            }
            catch (ASSafeMessageException e)
            {
                ReturnMessage(e.Message);
            }
            catch (Exception e)
            {
                lblMessageError.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los archivos seleccinados.");
            }

            return false;
        }

        private void ReturnMessage(string message)
        {
            MessageReturned?.Invoke(this, new ReturnMessageEventArgs(message));
        }
        #endregion

        #region Public Methods
        public void Abrir(string directorioDestino, string subdirectorio, params string[] valores)
        {
            if (string.IsNullOrWhiteSpace(directorioDestino.Trim()))
                return;

            Session.Add(Session_Abrir, true);
            Session.Add(Session_DirectorioDestino, directorioDestino.Trim());
            Session.Add(Session_Subdirectorio, subdirectorio);
            Session.Add(Session_Valores, valores);

            Response.Redirect(Request.RawUrl);
        }

        public void Cerrar()
        {
            Session.Add(Session_Abrir, false);
            Session.Add(Session_DirectorioDestino, DirectorioDestino);
            Session.Add(Session_Subdirectorio, Subdirectorio);
            Session.Add(Session_Valores, Valores);

            Response.Redirect(Request.RawUrl);
        }
        #endregion
    }
}