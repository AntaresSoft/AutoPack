using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;

namespace ASWebFramework
{
    public class Emails
    {
        #region Enumerators
        private enum TipoTemplate { PruebaEmail, PruebaEnvio, Reportes }
        #endregion

        #region Private Classes
        private struct EmailContainer
        {
            public string To { get; set; }
            public string From { get; set; }
            public string FromName { get; set; }
            public string Subject { get; set; }
            public string BodyText { get; set; }
            public string BodyHTML { get; set; }
            public string ReplyTo { get; set; }
            public bool CopyFrom { get; set; }
            public ASEmail.EmailAttachment[] Files { get; set; }
        }
        #endregion

        #region Utilities
        private static void SendEmail(EmailContainer correo, bool sendAsync = false, bool throwErrors = true)
        {
            if (string.IsNullOrEmpty(correo.To))
                return;
            try
            {
                AppUtilities.SendEmail(
                    correo.From,
                    correo.To,
                    correo.Subject,
                    correo.FromName,
                    correo.BodyText,
                    correo.BodyHTML,
                    correo.Files,
                    replyTo: correo.ReplyTo,
                    sendAsync: sendAsync,
                    throwErrors: throwErrors);
            }
            catch (Exception e)
            {
                if (throwErrors)
                    throw ASUtilities.ThrowASException(e, "Ocurrio un error al intentar enviar correo");
                else
                    AppLog.LogException(e);
            }
        }
        public static ASEmail.EmailAttachment CreateEmailAttachmentFromMemoryStream(MemoryStream stream, string fileName, string fileExtension, string contentId = null)
        {
            ASEmail.EmailAttachment attachment;

            if (stream != null && stream.Length > 0)
            {
                if (string.IsNullOrWhiteSpace(fileName))
                    fileName = "Unknown-filename";
                fileName = fileName.Trim();

                if (!string.IsNullOrWhiteSpace(fileExtension) && !fileExtension.StartsWith("."))
                    fileExtension = "." + fileExtension;
                fileExtension = fileExtension?.Trim();

                if (!fileName.EndsWith(fileExtension))
                    fileName += fileExtension;

                attachment = new ASEmail.EmailAttachment()
                {
                    fileName = fileName,
                    fileStream = stream,
                    contentId = contentId
                };
            }

            return attachment;
        }
        #endregion

        #region Definición de los correos
        public static void SendPruebaEmail(string to, string texto_prueba)
        {
            SysSetting settings = new SysSetting();

            EmailContainer correo = new EmailContainer();
            EmailTemplates.ListTemplateParam parametros = new EmailTemplates.ListTemplateParam();
            List<EmailTemplates.ListTemplateParam> seccionRepetir = new List<EmailTemplates.ListTemplateParam>();
            EmailTemplates.ListTemplateParam parametrosSeccionRepetir;

            parametros.Add("TextoPrueba", texto_prueba);

            // Parametros repetir
            for (int i = 0; i < 10; i++)
            {
                parametrosSeccionRepetir = new EmailTemplates.ListTemplateParam();
                parametrosSeccionRepetir.Add("TextoPruebaRepetir", i + 1);
                seccionRepetir.Add(parametrosSeccionRepetir);
            }
            parametros.Add("Repetir", seccionRepetir);

            correo.To = to;
            correo.From = !settings.GetSettingValue<bool>(AppConstants.SettingsKeys.Email.EmailEnvioConNoReply) ? settings.GetSettingValue(AppConstants.SettingsKeys.Email.EmailEnvio) : null;
            correo.FromName = !settings.GetSettingValue<bool>(AppConstants.SettingsKeys.Email.EmailEnvioConNoReply) ? settings.GetSettingValue(AppConstants.SettingsKeys.Email.EmailEnvioNombre) : null;
            correo.Subject = "Correo de prueba";
            correo.BodyText = EmailTemplates.LoadTemplate(TipoTemplate.PruebaEmail.ToString(), EmailTemplates.FormatoTemplate.Text, parametros);
            correo.BodyHTML = EmailTemplates.LoadTemplate(TipoTemplate.PruebaEmail.ToString(), EmailTemplates.FormatoTemplate.HTML, parametros);

            SendEmail(correo);
        }

        public static void SendPruebaEnvio(string to)
        {
            TipoTemplate template = TipoTemplate.PruebaEnvio;
            SysSetting settings = new SysSetting();

            EmailContainer correo = new EmailContainer();
            EmailTemplates.ListTemplateParam parametros = new EmailTemplates.ListTemplateParam();

            parametros.Add("EmailUser", settings.GetSettingValue(AppConstants.SettingsKeys.Email.EmailUser));
            parametros.Add("EmailHost", settings.GetSettingValue(AppConstants.SettingsKeys.Email.EmailHost));
            parametros.Add("EmailSmtpPort", settings.GetSettingValue(AppConstants.SettingsKeys.Email.EmailPort));
            parametros.Add("EmailEnableSsl", settings.GetSettingValue(AppConstants.SettingsKeys.Email.EmailEnableSsl));
            parametros.Add("IPAddress", HttpContext.Current.Request.UserHostAddress);

            correo.To = to;
            correo.From = !settings.GetSettingValue<bool>(AppConstants.SettingsKeys.Email.EmailEnvioConNoReply) ? settings.GetSettingValue(AppConstants.SettingsKeys.Email.EmailEnvio) : null;
            correo.FromName = !settings.GetSettingValue<bool>(AppConstants.SettingsKeys.Email.EmailEnvioConNoReply) ? settings.GetSettingValue(AppConstants.SettingsKeys.Email.EmailEnvioNombre) : null;
            correo.Subject = "Correo de prueba";
            correo.BodyText = EmailTemplates.LoadTemplate(template.ToString(), EmailTemplates.FormatoTemplate.Text, parametros);
            correo.BodyHTML = EmailTemplates.LoadTemplate(template.ToString(), EmailTemplates.FormatoTemplate.HTML, parametros);

            SendEmail(correo);
        }

        public static void SendReporte(string to, string subject, string message, string reporteBody, string nombreReporte, string fileName,
            ASReportes.TiposDocumento tipoDocumento, MemoryStream streamReporte)
        {
            TipoTemplate template;
            ASEmail.EmailAttachment attachment;
            EmailContainer correo;
            EmailTemplates.ListTemplateParam parametros;

            // Configurar el tipo del template
            template = TipoTemplate.Reportes;

            // Adjuntar reporte
            switch (tipoDocumento)
            {
                case ASReportes.TiposDocumento.Excel:
                    attachment = CreateEmailAttachmentFromMemoryStream(streamReporte, fileName, "xlsx", LocalConstants.MIMETypes.Excel);
                    break;
                case ASReportes.TiposDocumento.PDF:
                    attachment = CreateEmailAttachmentFromMemoryStream(streamReporte, fileName, "pdf", LocalConstants.MIMETypes.Pdf);
                    break;
                case ASReportes.TiposDocumento.CVS:
                    attachment = CreateEmailAttachmentFromMemoryStream(streamReporte, fileName, "csv", LocalConstants.MIMETypes.Csv);
                    break;
            }


            // Agregar parámetros
            parametros = new EmailTemplates.ListTemplateParam();
            parametros.Add("FechaEnvio", DateTime.Now.ToString(AppConstants.StringFormats.GenericDateFormat));
            parametros.Add("NombreReporte", nombreReporte);
            parametros.Add("Message", message);
            parametros.Add("ReporteBody", reporteBody);

            // Crear y enviar el correo
            correo = new EmailContainer();
            correo.To = to;
            correo.Subject = subject;
            correo.BodyText = EmailTemplates.LoadTemplate(template.ToString(), EmailTemplates.FormatoTemplate.Text, parametros);
            correo.BodyHTML = EmailTemplates.LoadTemplate(template.ToString(), EmailTemplates.FormatoTemplate.HTML, parametros);
            correo.Files = new ASEmail.EmailAttachment[] { attachment };

            SendEmail(correo);
        }
        #endregion
    }
}