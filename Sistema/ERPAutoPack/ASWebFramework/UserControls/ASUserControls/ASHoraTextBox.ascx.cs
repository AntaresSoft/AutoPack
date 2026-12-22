using System;

namespace ASWebFramework.UserControls.ASUserControls
{
    public partial class ASHoraTextBox : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler HoraSeleccionada;
        #endregion

        #region Public Properties
        public int Hora
        {
            get => ddlHoras.SelectedValue == "-1" ? 0 : Convert.ToInt32(ddlHoras.SelectedValue);
            set => ddlHoras.SelectedValue = value < -1 || value > 23 ? "0" : value.ToString();
        }
        public int Minuto
        {
            get => ddlMinutos.SelectedValue == "-1" ? 0 : Convert.ToInt32(ddlMinutos.SelectedValue);
            set => ddlMinutos.SelectedValue = value < -1 || value > 59 ? "0" : value.ToString();
        }
        public int Segundo
        {
            get => ddlSegundos.SelectedValue == "-1" ? 0 : Convert.ToInt32(ddlSegundos.SelectedValue);
            set => ddlSegundos.SelectedValue = value < -1 || value > 59 ? "0" : value.ToString();
        }
        public DateTime? AsDateTimeNow => GetAsDateTime(DateTime.Now);
        public DateTime? AsDateTime(DateTime? fecha) => fecha == null ? AsDateTimeNow : GetAsDateTime(fecha.Value);
        public bool MostrarSegundos
        {
            get => divSegundos.Visible;
            set => divSegundos.Visible = value;
        }
        public bool Enabled
        {
            get => ddlHoras.Enabled;
            set
            {
                ddlHoras.Enabled = value;
                ddlMinutos.Enabled = value;
                ddlSegundos.Enabled = value;
            }
        }
        public bool AutoPostBack
        {
            get => ddlHoras.AutoPostBack;
            set
            {
                ddlHoras.AutoPostBack = value;
                ddlMinutos.AutoPostBack = value;
                ddlSegundos.AutoPostBack = value;
            }
        }
        public bool IsNull => ddlHoras.SelectedValue == "-1" && ddlMinutos.SelectedValue == "-1" && ddlSegundos.SelectedValue == "-1";
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void SelectedIndexChanged(object sender, EventArgs e)
        {
            HoraSeleccionada?.Invoke(sender, e);
        }
        #endregion

        #region Private Methods
        private DateTime? GetAsDateTime(DateTime fecha) => IsNull ? null : (DateTime?)new DateTime(fecha.Year, fecha.Month, fecha.Day, Hora, Minuto, Segundo);
        #endregion

        #region Public Methods
        public void Inicializar(bool setNull = true, bool hoy = false)
        {
            if (setNull)
            {
                Hora = -1;
                Minuto = -1;
                Segundo = -1;
            }
            else if (!hoy)
            {
                Hora = 0;
                Minuto = 0;
                Segundo = 0;
            }
            else
                Inicializar(DateTime.Now);
        }
        public void Inicializar(DateTime? dateTime)
        {
            if (dateTime == null)
                Inicializar();
            else
            {
                Hora = dateTime.Value.Hour;
                Minuto = dateTime.Value.Minute;
                Segundo = dateTime.Value.Second;
            }
        }
        #endregion
    }
}