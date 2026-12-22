using AntaresSoft;
using System;
using System.Web.UI;

namespace ASWebFramework.UserControls.ASUserControls
{
    public partial class ASFiltroFechas : UserControl
    {
        #region Enumerators
        public enum ModosFiltro { NotSet, Dia, Mes, Año, Rango };
        private enum MoverFechaTipoAvanzar { Avanzar, Retroceder };
        private enum MoverFechaTipo { Dia, Mes, Año };
        #endregion

        #region Event Handlers
        public event EventHandler FechaSeleccionada;
        #endregion

        #region Private Properties
        private bool _inicializado = false;
        private bool _noTriggerEventOnSetModo = false;
        #endregion

        #region Public Properties
        public ModosFiltro Modo
        {
            get
            {
                if (ViewState["ModoFiltro"] == null)
                    ViewState.Add("ModoFiltro", ModosFiltro.NotSet);

                return (ModosFiltro)ViewState["ModoFiltro"];
            }
            set => SetModo(value, !_noTriggerEventOnSetModo);
        }
        public DateTime FechaInicial
        {
            get
            {
                if (!IsPostBack && !_inicializado)
                    Inicializar();
                return hfldFechaI.SelectedDate.Date;
            }
            private set => hfldFechaI.SelectedDate = value.Date;
        }
        public DateTime FechaFinal
        {
            get
            {
                if (!IsPostBack && !_inicializado)
                    Inicializar();
                return hfldFechaF.SelectedDate.Date;
            }
            private set => hfldFechaF.SelectedDate = value.Date;
        }
        public bool EnableDia
        {
            get => hfldEnableDia.Value == "1";
            set
            {
                hfldEnableDia.Value = value ? "1" : "0";
                lbtnDia.Visible = lbtnDia2.Visible = lbtnDia3.Visible = value;
                lblSeparadorMesDiaMes.Visible = EnableDia;
                lblSeparadorAñoDiaMes.Visible = EnableDia;
                lblSeparadorRangoDiaMes.Visible = EnableDia;
            }
        }
        public bool EnableAño
        {
            get => lbtnAño.Visible;
            set
            {
                lbtnAño.Visible = lbtnAño2.Visible = value;
                lblSeparadorMesAñoRango.Visible = EnableAño && EnableRangoFechas;
                lblSeparadorRangoMesAño.Visible = EnableAño;
            }
        }
        public bool EnableRangoFechas
        {
            get => lbtnRangoFechas.Visible;
            set
            {
                lbtnRangoFechas.Visible = lbtnRangoFechas2.Visible = value;
                lblSeparadorMesAñoRango.Visible = EnableRangoFechas;
            }
        }
        public bool EnableMes
        {
            get => lbtnMes.Visible;
            set
            {
                lbtnMes.Visible = lbtnPorMes.Visible = lbtnPorMes2.Visible = value;
            }
        }
        public bool EnableChangeMode
        {
            get => divButtonsPanel1.Visible;
            set => divButtonsPanel1.Visible = divButtonsPanel2.Visible = divButtonsPanel3.Visible = value;
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                Inicializar();
        }

        #region ModoDia
        #endregion

        #region ModoMes
        protected void ibtnAntMes_Click(object sender, ImageClickEventArgs e)
        {
            if (Modo == ModosFiltro.Mes)
                MoverDiaMesAno(MoverFechaTipoAvanzar.Retroceder, MoverFechaTipo.Mes);
            else
                MoverDiaMesAno(MoverFechaTipoAvanzar.Retroceder, MoverFechaTipo.Dia);
        }

        protected void ibtnSigMes_Click(object sender, ImageClickEventArgs e)
        {
            if (Modo == ModosFiltro.Mes)
                MoverDiaMesAno(MoverFechaTipoAvanzar.Avanzar, MoverFechaTipo.Mes);
            else
                MoverDiaMesAno(MoverFechaTipoAvanzar.Avanzar, MoverFechaTipo.Dia);
        }

        protected void ibtnAntAno_Click(object sender, ImageClickEventArgs e)
        {
            MoverDiaMesAno(MoverFechaTipoAvanzar.Retroceder, MoverFechaTipo.Año);
        }

        protected void ibtnSigAno_Click(object sender, ImageClickEventArgs e)
        {
            MoverDiaMesAno(MoverFechaTipoAvanzar.Avanzar, MoverFechaTipo.Año);
        }

        protected void lbtnDia_Click(object sender, EventArgs e)
        {
            Modo = ModosFiltro.Dia;
        }

        protected void lbtnAño_Click(object sender, EventArgs e)
        {
            Modo = ModosFiltro.Año;
        }

        protected void lbtnRangoFechas_Click(object sender, EventArgs e)
        {
            Modo = ModosFiltro.Rango;
        }

        protected void ibtnMesAbrirCalendario_Click(object sender, ImageClickEventArgs e)
        {
            calMesFecha.SelectedDate = FechaInicial;
            divCalMesFecha.Visible = !divCalMesFecha.Visible;
        }

        protected void calMesFecha_SelectionChanged(object sender, EventArgs e)
        {
            if (Modo == ModosFiltro.Dia)
                SetFechaDia(calMesFecha.SelectedDate, true);
            else
                SetFechaMes(calMesFecha.SelectedDate, true);

            divCalMesFecha.Visible = false;
        }
        #endregion

        #region ModoRango
        protected void ibtnFechaI_Click(object sender, ImageClickEventArgs e)
        {
            divCalFechaF.Visible = false;
            divCalFechaI.Visible = !divCalFechaI.Visible;
        }

        protected void ibtnFechaF_Click(object sender, ImageClickEventArgs e)
        {
            divCalFechaI.Visible = false;
            divCalFechaF.Visible = !divCalFechaF.Visible;
        }

        protected void calFechaI_SelectionChanged(object sender, EventArgs e)
        {
            FechaInicial = calFechaI.SelectedDate.Date;
            Actualizar();
            divCalFechaI.Visible = false;
        }

        protected void calFechaF_SelectionChanged(object sender, EventArgs e)
        {
            FechaFinal = calFechaF.SelectedDate.Date.AddDays(1);
            Actualizar();
            divCalFechaF.Visible = false;
        }

        protected void lbtnBuscar_Click(object sender, EventArgs e)
        {
            Actualizar();
        }

        protected void lbtnPorMes_Click(object sender, EventArgs e)
        {
            Modo = ModosFiltro.Mes;
        }
        #endregion
        #endregion

        #region Private Methods
        private void Actualizar(bool triggerEvent = true)
        {
            // Modo Mes
            lblMes.Text = Modo == ModosFiltro.Dia ? string.Format("{0} - {1}", FechaInicial.Day, AppUtilities.GetFechaMes(FechaInicial)) : AppUtilities.GetFechaMes(FechaInicial);
            lblAno.Text = FechaInicial.Year.ToString();
            // Modo Año
            lblAño.Text = FechaInicial.Year.ToString();
            // Modo Rango
            calFechaI.SelectedDate = FechaInicial;
            calFechaF.SelectedDate = FechaFinal.AddDays(-1);
            lblFechaI.Text = AppUtilities.GetFechaEspanol(calFechaI.SelectedDate);
            lblFechaF.Text = AppUtilities.GetFechaEspanol(calFechaF.SelectedDate);

            if (triggerEvent)
                FechaSeleccionada?.Invoke(this, EventArgs.Empty);
        }

        private void MoverDiaMesAno(MoverFechaTipoAvanzar tipoAvanzar, MoverFechaTipo tipo)
        {
            DateTime fecha;

            switch (tipo)
            {
                case MoverFechaTipo.Dia:
                    fecha = FechaInicial.AddDays(tipoAvanzar == MoverFechaTipoAvanzar.Avanzar ? 1 : -1);
                    break;
                case MoverFechaTipo.Mes:
                    fecha = FechaInicial.AddMonths(tipoAvanzar == MoverFechaTipoAvanzar.Avanzar ? 1 : -1);
                    break;
                case MoverFechaTipo.Año:
                    fecha = FechaInicial.AddYears(tipoAvanzar == MoverFechaTipoAvanzar.Avanzar ? 1 : -1);
                    break;
                default:
                    return;
            }

            switch(Modo)
            {
                case ModosFiltro.Dia:
                    SetFechaDia(fecha, true);
                    break;
                case ModosFiltro.Mes:
                    SetFechaMes(fecha, true);
                    break;
                case ModosFiltro.Año:
                    SetFechaAño(fecha.Year, true);
                    break;
            }
        }
        #endregion

        #region Public Methods
        public void Inicializar()
        {
            if (!_inicializado)
            {
                _inicializado = true;
                _noTriggerEventOnSetModo = true;

                switch (Modo)
                {
                    case ModosFiltro.NotSet:
                        SetFechaMes(DateTime.Now);
                        Modo = ModosFiltro.Mes;
                        break;
                    case ModosFiltro.Dia:
                        SetFechaDia(DateTime.Now);
                        break;
                    case ModosFiltro.Mes:
                        SetFechaMes(DateTime.Now);
                        break;
                    case ModosFiltro.Año:
                        SetFechaAño(DateTime.Now.Year);
                        break;
                }

                _noTriggerEventOnSetModo = false;
            }
        }

        public void SetFechaDia(DateTime fecha, bool triggerEvent = false)
        {
            DateTime fechaI, fechaF;

            fechaI = fecha.Date;
            fechaF = fechaI.AddDays(1);

            SetFecha(fechaI, fechaF, triggerEvent);
        }

        public void SetFechaMes(DateTime fecha, bool triggerEvent = false)
        {
            DateTime fechaI, fechaF;

            fechaI = fecha.Date.AddDays(1 - fecha.Day);
            fechaF = fechaI.AddMonths(1);

            SetFecha(fechaI, fechaF, triggerEvent);
        }

        public void SetFechaAño(int año, bool triggerEvent = false)
        {
            DateTime fechaI, fechaF;

            fechaI = new DateTime(año, 1, 1).Date;
            fechaF = fechaI.AddYears(1);

            SetFecha(fechaI, fechaF, triggerEvent);
        }

        public void SetFecha(DateTime fechaI, DateTime fechaF, bool triggerEvent = false)
        {
            DateTime fechaTemp;

            if (fechaF < fechaI)
            {
                fechaTemp = fechaI;
                fechaI = fechaF;
                fechaF = fechaTemp;
            }

            FechaInicial = fechaI.Date;
            FechaFinal = fechaF.Date;

            Actualizar(triggerEvent);
        }

        public void SetModo(ModosFiltro modo, bool triggerEvent = false)
        {
            ViewState.Add("ModoFiltro", modo);

            if (!IsPostBack && !_inicializado)
                Inicializar();

            switch (Modo)
            {
                case ModosFiltro.Dia:
                    divSelMes.Visible = true;
                    divAño.Visible = false;
                    divSelFechas.Visible = false;

                    if (EnableDia)
                    {
                        lbtnDia.Visible = false;
                        lblSeparadorMesDiaMes.Visible = false;
                    }
                    lbtnMes.Visible = true;
                    lblSeparadorMesMesAño.Visible = true;

                    SetFechaDia(FechaInicial, triggerEvent);
                    break;
                case ModosFiltro.Mes:
                    divSelMes.Visible = true;
                    divAño.Visible = false;
                    divSelFechas.Visible = false;

                    if (EnableDia)
                    {
                        lbtnDia.Visible = true;
                        lblSeparadorMesDiaMes.Visible = true;
                    }
                    lbtnMes.Visible = false;
                    lblSeparadorMesMesAño.Visible = false;

                    SetFechaMes(FechaInicial, triggerEvent);
                    break;
                case ModosFiltro.Año:
                    divSelMes.Visible = false;
                    divAño.Visible = true;
                    divSelFechas.Visible = false;

                    SetFechaAño(FechaInicial.Year, triggerEvent);
                    break;
                case ModosFiltro.Rango:
                    divSelMes.Visible = false;
                    divAño.Visible = false;
                    divSelFechas.Visible = true;
                    break;
            }
        }
        #endregion
    }
}