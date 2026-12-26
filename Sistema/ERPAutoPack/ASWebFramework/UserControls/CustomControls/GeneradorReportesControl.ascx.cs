using AntaresSoft;
using AntaresSoft.AppEventArgs;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASWebFramework.UserControls.CustomControls
{
    public partial class GeneradorReportesControl : System.Web.UI.UserControl
    {
        #region Event Handlers
        public event EventHandler<GenerateReportEventArgs> GenerarReporte;
        public event EventHandler CorreoEnviado;
        #endregion

        #region Private Properties
        private int ReporteDefinidoID
        {
            get => Convert.ToInt32(ViewState["ReporteDefinidoID"] ?? -1);
            set => ViewState.Add("ReporteDefinidoID", value);
        }
        private int CorreoDefinidoID
        {
            get => Convert.ToInt32(ViewState["CorreoDefinidoID"] ?? -1);
            set => ViewState.Add("CorreoDefinidoID", value);
        }
        private string CorreoDefinidoNombre
        {
            get => ViewState["CorreoDefinidoNombre"] as string;
            set => ViewState.Add("CorreoDefinidoNombre", value);
        }
        #endregion

        #region Public Properties
        public string NombreReporte
        {
            get => ViewState["NombreReporte"] as string;
            set => ViewState.Add("NombreReporte", value);
        }
        public string TituloReporte
        {
            get => ViewState["TituloReporte"] as string;
            set => ViewState.Add("TituloReporte", value);
        }
        public bool ShowButtonEnvar
        {
            get => btnEnviar.Visible;
            set => btnEnviar.Visible = value;
        }
        public bool ShowExcel
        {
            set
            {
                if (!value && rbtnlTipoDocumento.Items.FindByValue("Excel") != null)
                    rbtnlTipoDocumento.Items.Remove("Excel");
                else if (value && rbtnlTipoDocumento.Items.FindByValue("Excel") == null)
                    rbtnlTipoDocumento.Items.Add("Excel");
            }
        }
        public bool ShowPDF
        {
            set
            {
                if (!value && rbtnlTipoDocumento.Items.FindByValue("PDF") != null)
                    rbtnlTipoDocumento.Items.Remove("PDF");
                else if (value && rbtnlTipoDocumento.Items.FindByValue("PDF") == null)
                    rbtnlTipoDocumento.Items.Add("PDF");
            }
        }
        public bool ShowCVS
        {
            set
            {
                if (!value && rbtnlTipoDocumento.Items.FindByValue("CVS") != null)
                    rbtnlTipoDocumento.Items.Remove("CVS");
                else if (value && rbtnlTipoDocumento.Items.FindByValue("CVS") == null)
                    rbtnlTipoDocumento.Items.Add("CVS");
            }
        }
        public bool SeleccionarColumnas
        {
            get => Convert.ToBoolean(ViewState["SeleccionarColumnas"] ?? false);
            set => ViewState.Add("SeleccionarColumnas", value);
        }
        public List<string> ColumnasReporte
        {
            get
            {
                if (ViewState["ColumnasReporte"] == null)
                    ColumnasReporte = new List<string>();
                return (List<string>)ViewState["ColumnasReporte"];
            }
            set => ViewState.Add("ColumnasReporte", value);
        }
        public ASReportes.TiposDocumento TipoDocumento { get; private set; }
        public List<string> ColumnasSeleccionadas { get; private set; }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            ClearMessages();
        }

        protected void ddlReportesDefinidos_SelectedIndexChanged(object sender, EventArgs e)
        {
            LeerReporteDefinido(ddlReportesDefinidos.SelectedValue);
            SetModoReporteDefinido(false);
        }

        protected void ibtnAgregarReporteDefinido_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ReporteDefinidoID = -1;
            txbNombreReporteDefinido.Text = "";
            SetModoReporteDefinido(true);
            txbNombreReporteDefinido.Focus();
        }

        protected void ibtnGuardarReporteDefinido_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            string nombre;

            nombre = txbNombreReporteDefinido.Text;
            if (!string.IsNullOrWhiteSpace(nombre) && GuardarReporteDefinido(nombre))
            {
                ReadReportesDefinidos();
                ddlReportesDefinidos.SelectedValue = txbNombreReporteDefinido.Text;
                LeerReporteDefinido(nombre);
                SetModoReporteDefinido(false);
            }
        }

        protected void ibtnCancelarReporteDefinido_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            ReporteDefinidoID = -1;
            SetModoReporteDefinido(false);
        }

        protected void ibtnBorrarReporteDefinido_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            MessageBox.ShowDialog("BorrarReporteDefonido", "¿Deseas borrar el reporte definido seleccionado?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
        }

        protected void ibtnEditarReporteDefinido_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            txbNombreReporteDefinido.Text = ddlReportesDefinidos.SelectedValue;
            SetModoReporteDefinido(true);
        }

        protected void btnColumnasTodos_Click(object sender, EventArgs e)
        {
            SeleccionarTodasColumnas(true);
        }

        protected void btnColumnasQuitar_Click(object sender, EventArgs e)
        {
            SeleccionarTodasColumnas(false);
        }

        protected void btnGenerar_Click(object sender, EventArgs e)
        {
            GenerateReportEventArgs generateReport;

            if (GenerarReporte == null)
                lblMessageError.Text = "No se ha implementado el proceso para la generacion del reporte";
            else if (PrepararParaGenerarReporte())
            {
                generateReport = new GenerateReportEventArgs();
                GenerarReporte?.Invoke(this, generateReport);

                if (generateReport.Error)
                    lblMessageError.Text = generateReport.Message;
                else if (generateReport.Reporte == null)
                    lblMessageError.Text = "El archivo del reporte generado está vacio";
                else
                {
                    Reports.AbrirReporte(generateReport.Reporte, TipoDocumento, TituloReporte, NombreReporte);
                    Cerrar();
                }
            }
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            ShowEnviarCorreo();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Cerrar();
        }

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
            {
                switch (MessageBox.Type)
                {
                    case "BorrarReporteDefonido":
                        if (BorrarReporteDefinido())
                        {
                            ReporteDefinidoID = -1;
                            ReadReportesDefinidos();
                            SeleccionarTodasColumnas(true);
                            SetModoReporteDefinido(false);
                        }
                        break;
                }
            }
        }

        protected void ASMessageBoxSendEmail_Send(object sender, EmailInfoEventArgs emailInfo)
        {
            SendMail(emailInfo);
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblMessageError.Text = "";
        }

        private void ClearFields()
        {
            NombreReporte = null;
            TituloReporte = null;
            rbtnlTipoDocumento.SelectedValue = "Excel";
            ddlReportesDefinidos.Items.Clear();
            txbNombreReporteDefinido.Text = "";
            chblColumnasReporte.SelectedIndex = -1;

            ReporteDefinidoID = -1;
            CorreoDefinidoID = -1;
            CorreoDefinidoNombre = null;
            SetModoReporteDefinido(false);
            pnlReportesDefinidos.Visible = false;
        }

        private void ReadReportesDefinidos()
        {
            try
            {
                //ddlReportesDefinidos.DataSource = ReporteDefinido.GetList(NombreReporte, true).OrderBy(rd => rd.NombreDefinido);
                //ddlReportesDefinidos.DataBind();
            }
            catch (Exception e)
            {
                lblMessageError.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar obtener lista de reportes definidos");
            }
        }

        private void Show()
        {
            pnlGeneradorReportes.Visible = true;
        }

        private void Hide()
        {
            pnlGeneradorReportes.Visible = false;
        }

        private void SeleccionarTodasColumnas(bool seleccionar)
        {
            foreach (ListItem item in chblColumnasReporte.Items)
                item.Selected = seleccionar;
        }

        private bool PrepararParaGenerarReporte()
        {
            try
            {
                TipoDocumento =
                    rbtnlTipoDocumento.SelectedValue == "Excel" ? ASReportes.TiposDocumento.Excel :
                    rbtnlTipoDocumento.SelectedValue == "PDF" ? ASReportes.TiposDocumento.PDF :
                    ASReportes.TiposDocumento.CVS;

                ObtenerColumnasSeleccionadas();

                return true;
            }
            catch (Exception e)
            {
                lblMessageError.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar generar el reporte");
            }

            return false;
        }

        private void ObtenerColumnasSeleccionadas()
        {
            ColumnasSeleccionadas = new List<string>();
            if (SeleccionarColumnas)
                if (chblColumnasReporte.SelectedIndex == -1)
                    throw new ASSafeMessageException("Seleccione las columnas que se mostrarán en el reporte");
                else
                    foreach (ListItem columna in chblColumnasReporte.Items)
                        if (columna.Selected)
                            ColumnasSeleccionadas.Add(columna.Value);
        }

        private void SetModoReporteDefinido(bool editar)
        {
            ddlReportesDefinidos.Visible = !editar;
            txbNombreReporteDefinido.Visible = editar;

            ibtnAgregarReporteDefinido.Visible = !editar;
            ibtnGuardarReporteDefinido.Visible = editar;
            ibtnCancelarReporteDefinido.Visible = editar;
            ibtnBorrarReporteDefinido.Visible = !editar && ddlReportesDefinidos.SelectedIndex > 0;
            ibtnEditarReporteDefinido.Visible = !editar && ddlReportesDefinidos.SelectedIndex > 0;
        }

        private void LeerReporteDefinido(string nombre)
        {
            //CorreoDefinido correo;
            //ReporteDefinido reporte;
            //List<string> columnasSeleccionadas;

            //try
            //{
            //    if (string.IsNullOrWhiteSpace(nombre))
            //    {
            //        ReporteDefinidoID = -1;
            //        SeleccionarTodasColumnas(true);

            //        if (!string.IsNullOrWhiteSpace(CorreoDefinidoNombre))
            //        {
            //            correo = CorreoDefinido.GetByNombre(CorreoDefinidoNombre);
            //            if (correo != null && !correo.NotSet)
            //                CorreoDefinidoID = correo.ID;
            //        }
            //    }
            //    else
            //    {
            //        reporte = ReporteDefinido.GetByNombre(NombreReporte, nombre);
            //        ReporteDefinidoID = reporte.ID;
            //        columnasSeleccionadas = reporte.Columnas.Split('|').ToList();

            //        chblColumnasReporte.SelectedIndex = -1;
            //        foreach (ListItem columna in chblColumnasReporte.Items)
            //            if (columnasSeleccionadas.Contains(columna.Value))
            //                columna.Selected = true;

            //        if (!string.IsNullOrWhiteSpace(CorreoDefinidoNombre))
            //        {
            //            correo = CorreoDefinido.GetBySubcategoria(CorreoDefinidoNombre, nombre);
            //            if (correo != null && !correo.NotSet)
            //                CorreoDefinidoID = correo.ID;
            //        }
            //    }
            //}
            //catch (Exception e)
            //{
            //    lblMessageError.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer el reporte definido");
            //}
        }

        private bool GuardarReporteDefinido(string nombre)
        {
            //ReporteDefinido reporte;
            //try
            //{
            //    ObtenerColumnasSeleccionadas();
            //    if (ReporteDefinidoID == -1)
            //        reporte = ReporteDefinido.Add(NombreReporte, nombre, string.Join("|", ColumnasSeleccionadas));
            //    else
            //    {
            //        reporte = new ReporteDefinido(ReporteDefinidoID);
            //        reporte.NombreDefinido = nombre;
            //        reporte.Columnas = string.Join("|", ColumnasSeleccionadas);
            //        reporte.Save();
            //    }
            //    txbNombreReporteDefinido.Text = reporte.NombreDefinido;
            //    return true;
            //}
            //catch (Exception e)
            //{
            //    lblMessageError.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar reporte definido");
            //    return false;
            //}
            return false;
        }

        private bool BorrarReporteDefinido()
        {
            //try
            //{
            //    ReporteDefinido.Delete(ReporteDefinidoID);
            //    return true;
            //}
            //catch (Exception e)
            //{
            //    lblMessageError.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar reporte definido");
            //    return false;
            //}
            return false;
        }

        //private CorreoDefinido GetCorreoDefinido()
        //{
        //    if (CorreoDefinidoID == -1)
        //        return null;
        //    else
        //        return new CorreoDefinido(CorreoDefinidoID);
        //}

        private void SendMail(EmailInfoEventArgs emailInfo)
        {
            //GenerateReportEventArgs generateReport;
            //CorreoDefinido correo;

            //try
            //{
            //    if (GenerarReporte == null)
            //        throw new ASSafeMessageException("No se ha implementado el proceso para la generacion del reporte");
            //    else if (PrepararParaGenerarReporte())
            //    {
            //        generateReport = new GenerateReportEventArgs();
            //        GenerarReporte?.Invoke(this, generateReport);

            //        if (generateReport.Error)
            //            throw new ASSafeMessageException(generateReport.Message);
            //        else if (generateReport.Reporte == null)
            //            throw new ASSafeMessageException("El archivo del reporte solicitado no ha sido especificado");
            //        else
            //        {
            //            correo = GetCorreoDefinido();
            //            Emails.SendReporte(
            //                emailInfo.To,
            //                emailInfo.Subject,
            //                emailInfo.EmailMessage,
            //                correo?.Mensaje,
            //                TituloReporte,
            //                string.Format("{0}-{1}", NombreReporte, DateTime.Now.ToString("yyyyMMdd")),
            //                TipoDocumento,
            //                Reports.GetReporteStream(generateReport.Reporte, TipoDocumento, TituloReporte));

            //            CorreoEnviado?.Invoke(this, EventArgs.Empty);
            //        }
            //    }
            //}
            //catch (Exception e)
            //{
            //    emailInfo.ReturnError(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar enviar reporte por correo"));
            //}
        }
        #endregion

        #region Public Methods
        public void Abrir(string nombreReporte, string tituloReporte, bool showReportesDefinidos = false, string correoDefinido = null)
        {
            //CorreoDefinido correo;

            ClearFields();
            divColumnas.Visible = SeleccionarColumnas;
            if (SeleccionarColumnas)
            {
                chblColumnasReporte.DataSource = ColumnasReporte;
                chblColumnasReporte.DataBind();
                SeleccionarTodasColumnas(true);
            }

            NombreReporte = nombreReporte;
            TituloReporte = tituloReporte;
            if (showReportesDefinidos)
            {
                pnlReportesDefinidos.Visible = true;
                ReadReportesDefinidos();
            }

            //if (!string.IsNullOrWhiteSpace(correoDefinido))
            //{
            //    correo = CorreoDefinido.GetByNombre(correoDefinido);
            //    if (correo != null && !correo.NotSet)
            //    {
            //        CorreoDefinidoID = correo.ID;
            //        CorreoDefinidoNombre = correo.Nombre;
            //    }
            //}

            Show();
        }

        public void Cerrar()
        {
            Hide();
        }

        public void AgregarColumnasReporte(params string[] columnas) => ColumnasReporte.AddRange(columnas);

        public void ShowEnviarCorreo()
        {
            //CorreoDefinido correo;

            //correo = GetCorreoDefinido();
            //if (correo == null || correo.NotSet)
            //    ASMessageBoxSendEmail.Open(getUserInfo: false);
            //else
            //    ASMessageBoxSendEmail.Open(correo.ListaDistribucionID, correo.Subject, getUserInfo: false);
        }
        #endregion
    }
}