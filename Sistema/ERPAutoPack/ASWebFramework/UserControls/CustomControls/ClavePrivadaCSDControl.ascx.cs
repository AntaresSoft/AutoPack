using AntaresSoft;
using ERPAutoPack.DataObjects.ASEntities;
using System;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class ClavePrivadaCSDControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler ClaveCorrecta;
        public event EventHandler ClaveCorrectaPrueba;
        #endregion

        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private bool ValidarParaSellar
        {
            get => (bool)(ViewState["ValidarParaSellar"] ?? false);
            set => ViewState.Add("ValidarParaSellar", value);
        }
        private bool EsPrueba
        {
            get => (bool)(ViewState["EsPrueba"] ?? false);
            set => ViewState.Add("EsPrueba", value);
        }

        private bool error;
        #endregion

        #region Public Properties
        public string ClavePrivada
        {
            get => ViewState["ClavePrivada"] as string;
            private set => ViewState.Add("ClavePrivada", value);
        }
        public string KeyFilePath
        {
            get => ViewState["KeyFilePath"] as string;
            private set => ViewState.Add("KeyFilePath", value);
        }
        public string CertFilePath
        {
            get => ViewState["CertFilePath"] as string;
            private set => ViewState.Add("CertFilePath", value);
        }
        public bool BotonPrueba
        {
            get => (bool)(ViewState["BotonPrueba"] ?? false);
            set => ViewState.Add("BotonPrueba", value);
        }
        public string Valor
        {
            get => ViewState["Valor"] as string;
            private set => ViewState.Add("Valor", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            divControl.Visible = false;
            lblMensajeError.Text = "";
        }

        protected void btnSellar_Click(object sender, EventArgs e)
        {
            SellarStart();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected void btnSellarPrueba_Click(object sender, EventArgs e)
        {
            EsPrueba = true;
            ClavePrivada = txbClavePrivada.Text;
            Bloquear();
            Sellar();
        }

        protected void tmrClavePrivadaCSD_Tick(object sender, EventArgs e)
        {
            tmrClavePrivadaCSD.Enabled = false;
            Sellar();
        }
        #endregion

        #region Private Methods

        private void SellarStart()
        {
            EsPrueba = false;
            ClavePrivada = txbClavePrivada.Text;
            Bloquear();
            tmrClavePrivadaCSD.Enabled = true;
        }

        private void Sellar()
        {
            if (ValidarClavePrivada())
            {
                if (!EsPrueba && ClaveCorrecta != null)
                    ClaveCorrecta(this, EventArgs.Empty);
                if (EsPrueba && ClaveCorrectaPrueba != null)
                    ClaveCorrectaPrueba(this, EventArgs.Empty);
                if (!error)
                    Close();
                else
                    error = false;
            }
            else
                ClavePrivada = "";

            Bloquear(false);
        }

        private bool ValidarClavePrivada()
        {
            CSD csd;

            try
            {
                // Validaciones antes de sellar comprobante
                if (ValidarParaSellar)
                    EmpresaConfigCFDI.ValidarEmpresaCSD(EmpresaID);

                KeyFilePath = EmpresaConfigCFDI.GetCSDKeyFilePath(EmpresaID);
                CertFilePath = EmpresaConfigCFDI.GetCSDCertFilePath(EmpresaID);

                // Abrir CSD y validar
                csd = new CSD(CertFilePath, KeyFilePath);

                try
                {
                    if (csd.ValidarCSD(ClavePrivada))
                        return true;
                }
                catch (Exception e)
                {
                    throw new ASSafeMessageException(e.Message);
                }
            }
            catch (Exception e)
            {
                lblMensajeError.Text = AppUtilities.HandleExceptionMessage(e);
                txbClavePrivada.Focus();
            }

            return false;
        }

        private void Bloquear(bool bloquear = true)
        {
            txbClavePrivada.Enabled = !bloquear;
            btnSellar.Enabled = !bloquear;
        }

        private void Prueba()
        {
            bool isAdmin;

            if (!BotonPrueba)
                btnSellarPrueba.Visible = false;
            else
            {
                isAdmin = Convert.ToBoolean(Session["IsAdmin"]);
                btnSellarPrueba.Visible = isAdmin;
            }
        }
        #endregion

        #region Public Methods
        public void Open(int empresaId, bool validarParaSellar = false, string valor = null, bool verBotonPrueba = false)
        {
            divDisable.Visible = true;
            pnlClavePrivada.Visible = true;
            EmpresaID = empresaId;
            ValidarParaSellar = validarParaSellar;
            Valor = valor;
            BotonPrueba = verBotonPrueba;
            ClavePrivada = "";
            KeyFilePath = "";
            CertFilePath = "";
            txbClavePrivada.Focus();
            Bloquear(false);
            Prueba();
        }

        public void Close()
        {
            tmrClavePrivadaCSD.Enabled = false;
            divDisable.Visible = false;
            pnlClavePrivada.Visible = false;
            ValidarParaSellar = false;
        }

        public void ShowError(string mensaje)
        {
            error = true;
            if (mensaje.ToLower().Contains("pac error 33: the request channel timed out while waiting for a reply after"))
                mensaje = "Estamos presentando problemas en la comuniación con nuestro proveedor del servicio de timbrado.<br /><br />Intenta volver a sellar más tarde. Si el problema continua contacta al administrador del sistema.";
            lblMensajeError.Text = mensaje;
        }
        #endregion
    }
}