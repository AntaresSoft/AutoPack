using System;
using System.Collections.Generic;
using System.Linq;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class BarraProgresoControl : System.Web.UI.UserControl
    {
        #region Private Classes
        private struct ProgressState
        {
            public string Label { get; set; }
            public EtapaTypes Type { get; set; }
        }
        #endregion

        #region Private Enumeratos
        private enum EtapaTypes { StartEmpty, StartFilled, MiddleEmpty, Middle1Filled, Middel2Filled, EndEmpty, EndFilled, LineEmpty, LineFilled };
        #endregion

        #region Event Handlers
        public event EventHandler Regresar;
        public event EventHandler Avanzar;
        #endregion

        #region Private Fields

        #endregion

        #region Private Properties
        private List<string> Etapas
        {
            get => (List<string>)(ViewState["Etapas"] ?? new List<string>());
            set => ViewState.Add("Etapas", value);
        }
        private int CurrentEtapa
        {
            get => (int)(ViewState["CurrentEtapa"] ?? 0);
            set => ViewState.Add("CurrentEtapa", value);
        }
        #endregion

        #region Public Properties
        public bool Completed
        {
            get => (bool)(ViewState["Completed"] ?? false);
            set => ViewState.Add("Completed", value);
        }
        public bool Disabled
        {
            get => (bool)(ViewState["Disabled"] ?? false);
            set
            {
                ViewState.Add("Disabled", value);
                if (Disabled)
                {
                    btnRegresar.Visible = false;
                    btnAvanzar.Visible = false;
                }
                else
                {
                    btnRegresar.Visible = CurrentEtapa > 0;
                    btnAvanzar.Visible = !Completed;
                }
            }
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegresar_Click(object sender, EventArgs e)
        {
            Regresar?.Invoke(this, EventArgs.Empty);
        }

        protected void btnAvanzar_Click(object sender, EventArgs e)
        {
            Avanzar?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region Private Methods
        protected string GetImage(string tipo)
        {
            string imagePath;
            EtapaTypes etapaType;

            etapaType = (EtapaTypes)Enum.Parse(typeof(EtapaTypes), tipo);
            switch (etapaType)
            {
                case EtapaTypes.StartEmpty:
                    imagePath = "progress-bar-points-start-empty";
                    break;
                case EtapaTypes.StartFilled:
                    imagePath = "progress-bar-points-start-filled";
                    break;
                case EtapaTypes.MiddleEmpty:
                    imagePath = "progress-bar-points-middle-empty";
                    break;
                case EtapaTypes.Middle1Filled:
                    imagePath = "progress-bar-points-middle1-filled";
                    break;
                case EtapaTypes.Middel2Filled:
                    imagePath = "progress-bar-points-middle2-filled";
                    break;
                case EtapaTypes.EndEmpty:
                    imagePath = "progress-bar-points-end-empty";
                    break;
                case EtapaTypes.EndFilled:
                    imagePath = "progress-bar-points-end-filled";
                    break;
                case EtapaTypes.LineEmpty:
                    imagePath = "progress-bar-line-empty";
                    break;
                case EtapaTypes.LineFilled:
                    imagePath = "progress-bar-line-filled";
                    break;
                default:
                    imagePath = "";
                    break;
            }
            imagePath = string.Format("../../resources/images/progress-bar-control/{0}.png", imagePath);

            return imagePath;
        }

        private void BuilBarraProgreso()
        {
            int valueMax, pos;
            ProgressState progressState;
            List<ProgressState> progressBar;

            valueMax = Etapas.Count();

            progressBar = new List<ProgressState>();
            pos = 1;
            foreach (string etapa in Etapas)
            {
                progressState = new ProgressState();
                progressState.Label = etapa;
                progressState.Type = 
                    pos == 1 && CurrentEtapa == 0 ? EtapaTypes.StartEmpty
                    : pos == 1 && CurrentEtapa >= pos ? EtapaTypes.StartFilled
                    : pos == valueMax && CurrentEtapa < valueMax ? EtapaTypes.EndEmpty
                    : pos == valueMax && CurrentEtapa == valueMax ? EtapaTypes.EndFilled
                    : CurrentEtapa < pos ? EtapaTypes.MiddleEmpty
                    : CurrentEtapa == pos ? EtapaTypes.Middle1Filled
                    : EtapaTypes.Middel2Filled;

                progressBar.Add(progressState);

                if (pos < valueMax)
                {
                    progressState = new ProgressState();
                    progressState.Type =
                        CurrentEtapa <= pos ? EtapaTypes.LineEmpty
                        : EtapaTypes.LineFilled;

                    progressBar.Add(progressState);
                }

                pos++;
            }
            Completed = CurrentEtapa >= valueMax;

            repBarraProgreso.DataSource = progressBar;
            repBarraProgreso.DataBind();

            if (!Disabled)
            {
                btnRegresar.Visible = CurrentEtapa > 0;
                btnAvanzar.Visible = !Completed;
            }
        }
        #endregion

        #region Public Methods
        public void SetEtapas(params string[] etapasList)
        {
            List<string> etapas;

            etapas = new List<string>();
            foreach (string etapa in etapasList)
            {
                etapas.Add(etapa);
            }
            Etapas = etapas;
        }

        public void SetCurrentEtapa(int currentEtapa)
        {
            if (currentEtapa < 0)
                currentEtapa = 0;
            if (currentEtapa > Etapas.Count)
                currentEtapa = Etapas.Count;

            CurrentEtapa = currentEtapa;
            BuilBarraProgreso();
        }

        public void RefreshBarraProgreso()
        {
            BuilBarraProgreso();
        }
        #endregion
    }
}