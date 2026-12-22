using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class RegistryHeaderLog : ASEObject
    {
        #region Private Fields
        private int _registry_header_id;
        private int _user_id;
        private DateTime _fecha;
        private string _descripcion;
        private bool _added;
        private bool _modified;
        private bool _deleted;
        private string _table_name;
        private int _table_id;
        private string _obj_name;
        private string _obj_ref;

        private RegistryHeader _registryHeader;
        #endregion

        #region Public Properties
        public int RegistryHeaderID
        {
            get => _registry_header_id;
            private set => _registry_header_id = value;
        }
        public int UserID
        {
            get => _user_id;
            private set => _user_id = value;
        }
        public DateTime Fecha
        {
            get => _fecha;
            private set => _fecha = value;
        }
        public string Descripcion
        {
            get => _descripcion;
            private set => _descripcion = value;
        }
        public bool Added
        {
            get => _added;
            private set => _added = value;
        }
        public bool Modified
        {
            get => _modified;
            private set => _modified = value;
        }
        public bool Deleted
        {
            get => _deleted;
            private set => _deleted = value;
        }
        public string TableName
        {
            get => _table_name;
            private set => _table_name = value;
        }
        public int TableID
        {
            get => _table_id;
            private set => _table_id = value;
        }
        public string ObjName
        {
            get => _obj_name;
            private set => _obj_name = value;
        }
        public string ObjRef
        {
            get => _obj_ref;
            private set => _obj_ref = value;
        }

        public RegistryHeader RegistryHeader
        {
            get
            {
                if (_registryHeader == null)
                    _registryHeader = new RegistryHeader();
                if (_registry_header_id != -1 && _registryHeader.NotSet)
                    _registryHeader.Read(_registry_header_id);
                return _registryHeader;
            }
        }
        #endregion

        #region Constructors
        public RegistryHeaderLog() : base() { }
        public RegistryHeaderLog(int id) : base(id) { }
        public RegistryHeaderLog(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_registry_header_log";
            objName = "RegistryHeaderLog";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(registry_header_id, user_id, fecha, descripcion, added, modified, deleted, table_name, table_id, obj_name, obj_ref) 
                VALUES (@registry_header_id, @user_id, @fecha, @descripcion, @added, @modified, @deleted, @table_name, @table_id, @obj_name, @obj_ref)";
            sqlUpdate = "";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _registry_header_id = -1;
            _user_id = -1;
            _fecha = DateTime.Now;
            _descripcion = null;
            _added = false;
            _modified = false;
            _deleted = false;
            _table_name = null;
            _table_id = -1;
            _obj_name = null;
            _obj_ref = null;

            _registryHeader = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("registry_header_id", _registry_header_id);
            record.AddColumn("user_id", _user_id);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("descripcion", _descripcion);
            record.AddColumn("added", _added);
            record.AddColumn("modified", _modified);
            record.AddColumn("deleted", _deleted);
            record.AddColumn("table_name", _table_name);
            record.AddColumn("table_id", _table_id);
            record.AddColumn("obj_name", _obj_name);
            record.AddColumn("obj_ref", _obj_ref);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "registry_header_id": _registry_header_id = field.ValueInt32(); break;
                    case "user_id": _user_id = field.ValueInt32(); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "descripcion": _descripcion = field.ValueString(); break;
                    case "added": _added = field.ValueBoolean(); break;
                    case "modified": _modified = field.ValueBoolean(); break;
                    case "deleted": _deleted = field.ValueBoolean(); break;
                    case "table_name": _table_name = field.ValueString(); break;
                    case "table_id": _table_id = field.ValueInt32(); break;
                    case "obj_name": _obj_name = field.ValueString(); break;
                    case "obj_ref": _obj_ref = field.ValueString(); break;
                    default: break;
                }
            }
        }
        #endregion

        #region Private Methods
        internal static void AddLog(int registryHeaderId, int userId, string descripcion, string tableName, int tableId, string objName, string objRef,
            bool added = false, bool modified = false, bool deleted = false)
        {
            RegistryHeaderLog log;

            log = new RegistryHeaderLog();
            log.RegistryHeaderID = registryHeaderId;
            log.UserID = userId;
            log.Descripcion = descripcion;
            log.TableName = tableName;
            log.TableID = tableId;
            log.ObjName = objName;
            log.ObjRef = objRef;
            log.Added = added;
            log.Modified = modified;
            log.Deleted = deleted;

            log.Save();
        }
        internal static List<RegistryHeaderLog> GetListByRegistryHeaderID(int registryHeaderId)
        {
            string sql;
            RegistryHeaderLog item;
            List<RegistryHeaderLog> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<RegistryHeaderLog>();
            sql = @"SELECT * FROM " + new RegistryHeaderLog().tblName + " WHERE registry_header_id=@registry_header_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("registry_header_id", registryHeaderId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new RegistryHeaderLog();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new RegistryHeaderLog().objName + " list");
            }

            return itemList;
        }

        private new void Save() => base.Save();
        #endregion

        #region Public Methods
        public static List<RegistryHeaderLog> GetListByUserID(int userId)
        {
            string sql;
            RegistryHeaderLog item;
            List<RegistryHeaderLog> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<RegistryHeaderLog>();
            sql = @"SELECT * FROM " + new RegistryHeaderLog().tblName + " WHERE user_id=@user_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("user_id", userId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new RegistryHeaderLog();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new RegistryHeaderLog().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
