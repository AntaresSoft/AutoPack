using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ReporteDefinido : ASEObject
    {
        #region Private Fields
        private string _nombre_reporte;
        private string _nombre_definido;
        private string _columnas;
        #endregion

        #region Public Properties
        public string NombreReporte
        {
            get => _nombre_reporte;
            set => _nombre_reporte = value;
        }
        public string NombreDefinido
        {
            get => _nombre_definido;
            set => _nombre_definido = value;
        }
        public string Columnas
        {
            get => _columnas;
            set => _columnas = value;
        }
        #endregion

        #region Constructors
        public ReporteDefinido() : base() { }
        public ReporteDefinido(int id) : base(id) { }
        public ReporteDefinido(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_reportes_definidos";
            objName = "ReporteDefinido";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(nombre_reporte, nombre_definido, columnas) VALUES (@nombre_reporte, @nombre_definido, @columnas)";
            sqlUpdate = "UPDATE " + tblName + " SET nombre_definido=@nombre_definido, columnas=@columnas WHERE id=@id";
            sqlDelete = "DELETE " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _nombre_reporte = null;
            _nombre_definido = null;
            _columnas = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("nombre_reporte", _nombre_reporte);
            record.AddColumn("nombre_definido", _nombre_definido);
            record.AddColumn("columnas", _columnas);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "nombre_reporte": _nombre_reporte = field.ValueString(); break;
                    case "nombre_definido": _nombre_definido = field.ValueString(); break;
                    case "columnas": _columnas = field.ValueString(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            // Validar que no se repita el nombre del reporte definido
            ValidateNotDuplicated(_nombre_reporte, _nombre_definido, id);

            return true;
        }

        public static void Delete(int id)
        {
            ReporteDefinido obj = new ReporteDefinido();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        private static void ValidateNotDuplicated(string nombreReporte, string nombreDefinido, int? id = null)
        {
            ReporteDefinido reporte;

            reporte = ReporteDefinido.GetList(nombreReporte).Where(rd => rd.NombreDefinido?.Trim().ToLower() == nombreDefinido?.Trim().ToLower()).FirstOrDefault();
            if (reporte != null && reporte.ID != id)
                throw new ASSafeMessageException("Nombre de reporte definido ya existe");
        }
        #endregion

        #region Public Methods
        public static List<ReporteDefinido> GetList(string nombreReporte, bool addEmpty = false)
        {
            string sql;
            ReporteDefinido item;
            List<ReporteDefinido> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ReporteDefinido>();
            sql = "SELECT * FROM " + new ReporteDefinido().tblName + " WHERE nombre_reporte=@nombre_reporte";

            if (string.IsNullOrWhiteSpace(nombreReporte))
                return itemList;

            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("nombre_reporte", nombreReporte.Trim()));
                if (addEmpty)
                    itemList.Add(new ReporteDefinido());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ReporteDefinido();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ReporteDefinido().objName + " list");
            }

            return itemList;
        }
        public static ReporteDefinido GetByNombre(string nombreReporte, string nombreDefinido) => GetList(nombreReporte).FirstOrDefault(r => r.NombreDefinido.ToLower() == nombreDefinido.ToLower().Trim());
        public static ReporteDefinido Add(string nombreReporte, string nombreDefinido, string columnas)
        {
            ReporteDefinido item;

            if (string.IsNullOrWhiteSpace(nombreReporte) || string.IsNullOrWhiteSpace(nombreDefinido))
                return null;
            try
            {
                nombreReporte = nombreReporte.Trim();
                nombreDefinido = nombreDefinido.Trim();
                item = GetByNombre(nombreReporte, nombreDefinido);
                if (item == null || item.NotSet)
                    item = new ReporteDefinido
                    {
                        NombreReporte = nombreReporte,
                        NombreDefinido = nombreDefinido,
                        Columnas = columnas
                    };
                else
                    item.Columnas = columnas;
                item.Save();

                return item;
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar agregar nuevo reporte definido");
            }
        }
        public static void Delete(string nombreReporte, string nombreDefinido)
        {
            ReporteDefinido item;

            item = GetByNombre(nombreReporte, nombreDefinido);
            if (item != null && !item.NotSet)
                Delete(item.ID);
        }
        #endregion
    }
}
