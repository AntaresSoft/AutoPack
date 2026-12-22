using AntaresSoft;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace ASWebFramework
{
    public partial class Importar
    {
        private class ImportacionInfo
        {
            public TiposImportacion Tipo { get; set; }
            public string Titulo { get; set; }
            public string TemplateName { get; set; }
            public Func<List<ImportacionRegistro>, ImportarResponse, ImportarResponse> Importar = null;
        }
        private class ImportacionRegistro
        {
            public List<object> Valores { get; set; }

            public ImportacionRegistro()
            {
                Valores = new List<object>();
            }
        }

        public struct ImportarMessage
        {
            public string Message { get; set; }
            public int Row { get; set; }
            public bool Error { get; set; }

            public ImportarMessage(string message, int row, bool error = false)
            {
                Message = message;
                Row = row;
                Error = error;
            }
        }
        public struct ImportarResponse
        {
            public bool ContainsErrors { get => Messages.Any(m => m.Error); }
            public bool CriticalError { get; private set; }
            public bool Success { get; internal set; }
            public string Message { get; private set; }
            public List<ImportarMessage> Messages { get; internal set; }

            internal void SetError(string message)
            {
                Success = false;
                CriticalError = true;
                Message = message;
            }
            internal void AddMessage(string message, int row) => Messages.Add(new ImportarMessage(message, row));
            internal void AddErrorMessage(string message, int row) => Messages.Add(new ImportarMessage(message, row, true));
        }

        public static string GetTipoImportacionTitulo(TiposImportacion tipo) => GetImportacionInfo(tipo).Titulo;
        public static string GetTemplateName(TiposImportacion tipo) => GetImportacionInfo(tipo).TemplateName;

        public static ImportarResponse ImportarArchivo(TiposImportacion tipo, HttpPostedFile archivo)
        {
            ImportacionInfo impInfo;
            ImportarResponse response;
            ImportacionRegistro registro;
            List<ImportacionRegistro> registros;
            ExcelPackage excel;
            ExcelWorksheet worksheet;

            response = new ImportarResponse();
            response.Messages = new List<ImportarMessage>();
            registros = new List<ImportacionRegistro>();

            try
            {
                if (!Path.GetExtension(archivo.FileName).ToLower().Contains("xls"))
                    throw new ASSafeMessageException("El archivo seleccionado no es un archivo de Excel");

                // Leer archivo de Excel
                using (excel = new ExcelPackage(archivo.InputStream))
                {
                    if (excel.Workbook.Worksheets.Count == 0)
                        throw new ASSafeMessageException("El archivo seleccionado no contiene una hoja de trabajo");

                    // Leer cada renglon del archivo de excel
                    using (worksheet = excel.Workbook.Worksheets.First())
                    {
                        for (int i = worksheet.Dimension.Start.Row; i <= worksheet.Dimension.End.Row; i++)
                        {
                            registro = new ImportacionRegistro();
                            for (int j = worksheet.Dimension.Start.Column; j <= worksheet.Dimension.End.Column; j++)
                                if (worksheet.Cells[i, j] != null && worksheet.Cells[i, j].Value != null)
                                    registro.Valores.Add(worksheet.Cells[i, j].Value);
                                else if (j <= worksheet.Dimension.End.Column)
                                    registro.Valores.Add(null);
                            if (registro.Valores.Count != registro.Valores.FindAll(v => v == null).Count)
                                registros.Add(registro);
                        }
                    }
                }

                if (registros.Count <= 1)
                    throw new ASSafeMessageException("No se encontraron registros en el archivo para importar");

                // Procesar los datos importados segun el tipo de importación
                response.Success = true;
                impInfo = GetImportacionInfo(tipo);
                if (impInfo.Importar == null)
                    throw new ASSafeMessageException("No se ha implementado proceso importación para esta operación");
                else
                    response = GetImportacionInfo(tipo).Importar(registros, response);
            }
            catch (ASSafeMessageException e)
            {
                response.SetError(e.Message);
            }
            catch (Exception e)
            {
                response.SetError(AppUtilities.HandleExceptionMessage(e, "Occurrió un error al intentar leer archivo"));
            }

            return response;
        }

        #region Utilities
        private static bool GetDateTime(string value, out DateTime date)
        {
            if (DateTimeFromOADate(value, out date))
                return true;
            else if (DateTime.TryParse(value, out date))
                return true;
            else
                return false;
        }
        private static bool DateTimeFromOADate(string value, out DateTime date)
        {
            try
            {
                date = DateTime.FromOADate(double.Parse(value));
                return true;
            }
            catch
            {
                date = DateTime.MinValue;
                return false;
            }
        }
        #endregion
    }
}