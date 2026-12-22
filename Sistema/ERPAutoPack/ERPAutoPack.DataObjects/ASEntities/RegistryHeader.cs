using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class RegistryHeader : ASEObject
    {
        #region Private Fields
        private DateTime _fecha_creado;
        private DateTime? _fecha_modificado;
        private DateTime? _fecha_borrado;
        private int _creado_por_id;
        private int _modificado_por_id;
        private int _borrado_por_id;

        private AppUser _creadoPor;
        private AppUser _modificadoPor;
        private AppUser _borradoPor;

        private List<RegistryHeaderLog> _log;
        private bool _logLoaded;
        #endregion

        #region Public Properties
        public DateTime FechaCreado => _fecha_creado;
        public DateTime? FechaModificado => _fecha_modificado;
        public DateTime? FechaBorrado => _fecha_borrado;
        public int CreadoPorID => _creado_por_id;
        public int ModificadoPorID => _modificado_por_id;
        public int BorradoPorID => _borrado_por_id;

        public AppUser CreadoPor
        {
            get
            {
                if (_creadoPor == null)
                    _creadoPor = new AppUser();
                if (_creado_por_id != -1 && _creadoPor.ID == -1)
                    _creadoPor.Read(_creado_por_id);
                return _creadoPor;
            }
        }
        public AppUser ModificadoPor
        {
            get
            {
                if (_modificadoPor == null)
                    _modificadoPor = new AppUser();
                if (_modificado_por_id != -1 && _modificadoPor.ID == -1)
                    _modificadoPor.Read(_modificado_por_id);
                return _modificadoPor;
            }
        }
        public AppUser BorradoPor
        {
            get
            {
                if (_borradoPor == null)
                    _borradoPor = new AppUser();
                if (_borrado_por_id != -1 && _borradoPor.ID == -1)
                    _borradoPor.Read(_borrado_por_id);
                return _borradoPor;
            }
        }

        public List<RegistryHeaderLog> Log
        {
            get
            {
                GetLog();
                return _log;
            }
        }
        #endregion

        #region Constructors
        public RegistryHeader() : base() { }
        public RegistryHeader(int id) : base(id) { }
        public RegistryHeader(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_registry_header";
            objName = "RegistryHeader";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(fecha_creado, creado_por_id) VALUES (@fecha_creado, @creado_por_id)";
            sqlUpdate = "UPDATE " + tblName + " SET fecha_modificado=@fecha_modificado, modificado_por_id=@modificado_por_id WHERE id=@id";
            sqlDelete = "UPDATE " + tblName + " SET fecha_borrado=@fecha_borrado, borrado_por_id=@borrado_por_id WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _fecha_creado = DateTime.Now;
            _fecha_modificado = null;
            _fecha_borrado = null;
            _creado_por_id = -1;
            _modificado_por_id = -1;
            _borrado_por_id = -1;

            _creadoPor = null;
            _modificadoPor = null;
            _borradoPor = null;

            _log = new List<RegistryHeaderLog>();
            _logLoaded = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("fecha_creado", _fecha_creado);
            record.AddColumn("fecha_modificado", _fecha_modificado);
            record.AddColumn("creado_por_id", _creado_por_id);
            record.AddColumn("modificado_por_id", _modificado_por_id, -1);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "fecha_creado": _fecha_creado = field.ValueDateTime(); break;
                    case "fecha_modificado": _fecha_modificado = field.ValueDateTime(true); break;
                    case "fecha_borrado": _fecha_borrado = field.ValueDateTime(true); break;
                    case "creado_por_id": _creado_por_id = field.ValueInt32(); break;
                    case "modificado_por_id": _modificado_por_id = field.ValueInt32(-1); break;
                    case "borrado_por_id": _borrado_por_id = field.ValueInt32(-1); break;
                    default: break;
                }
            }
        }
        #endregion

        #region Private Methods
        internal string TblName => tblName;
        internal static string GetSelectQuery(string prefix)
        {
            string sql;

            sql = string.Format(@"{0}.id AS {0}_id, {0}.fecha_creado AS {0}_fecha_creado, {0}.fecha_modificado AS {0}_fecha_modificado, {0}.fecha_borrado AS {0}_fecha_borrado,
                    {0}.creado_por_id AS {0}_creado_por_id, {0}.modificado_por_id AS {0}_modificado_por_id, {0}.borrado_por_id AS {0}_borrado_por_id", prefix);

            return sql;
        }

        internal static RegistryHeader CreateNew()
        {
            RegistryHeader registryHeader;

            registryHeader = new RegistryHeader();
            registryHeader._creado_por_id = WebAppUtilities.CurrentUserID;
            registryHeader.Save();

            return registryHeader;
        }
        internal void Added(string table, int tableId, string obj, string objRef)
        {
            LogAdded(table, tableId, obj, objRef);
        }
        internal void Modified(string table, int tableId, string obj, string objRef)
        {
            _fecha_modificado = DateTime.Now;
            _modificado_por_id = WebAppUtilities.CurrentUserID;
            Save();

            LogModifed(table, tableId, obj, objRef);
        }
        internal void Deleted(string table, int tableId, string obj, string objRef)
        {
            BeforeDelete();

            _fecha_borrado = DateTime.Now;
            _borrado_por_id = WebAppUtilities.CurrentUserID;

            Delete(ID, sqlDelete, objName,
                ASDatabase.ASDBParameter.CreateParameter("fecha_borrado", _fecha_borrado),
                ASDatabase.ASDBParameter.CreateParameter("borrado_por_id", _borrado_por_id));

            LogDeleted(table, tableId, obj, objRef);

            AfterDelete();
        }
        internal void LogMessage(string descripcion, string table, int tableId, string obj, string objRef) => 
            RegistryHeaderLog.AddLog(ID, WebAppUtilities.CurrentUserID, descripcion, table, tableId, obj, objRef);

        private void GetLog()
        {
            if (!_logLoaded)
                _log = RegistryHeaderLog.GetListByRegistryHeaderID(ID);

            _logLoaded = true;
        }
        private void LogAdded(string table, int tableId, string obj, string objRef) => RegistryHeaderLog.AddLog(ID, CreadoPorID, "Crear registro", table, tableId, obj, objRef, added: true);
        private void LogModifed(string table, int tableId, string obj, string objRef) => RegistryHeaderLog.AddLog(ID, ModificadoPorID, "Modificar registro", table, tableId, obj, objRef, modified: true);
        private void LogDeleted(string table, int tableId, string obj, string objRef) => RegistryHeaderLog.AddLog(ID, BorradoPorID, "Borrar registro", table, tableId, obj, objRef, deleted: true);

        private new void Save() => base.Save();
        #endregion

        #region Public Methods
        #endregion

        #region Virtual Methods
        protected virtual void BeforeDelete() { }
        protected virtual void AfterDelete() { }
        #endregion
    }
}
