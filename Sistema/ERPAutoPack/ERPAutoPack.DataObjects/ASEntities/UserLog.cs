using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class UserLog : ASEObject
    {
        #region Private Fields
        private int _user_id;
        private DateTime _fecha;
        private string _descripcion;
        private string _tipo;
        #endregion

        #region Public Properties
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
        public string Tipo
        {
            get => _tipo;
            private set => _tipo = value;
        }
        #endregion

        #region Constructors
        public UserLog() : base() { }
        public UserLog(int id) : base(id) { }
        public UserLog(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_user_log";
            objName = "UserLog";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(user_id, fecha, descripcion, tipo) VALUES (@user_id, @fecha, @descripcion, @tipo)";
            sqlUpdate = "";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _user_id = -1;
            _fecha = DateTime.Now;
            _descripcion = null;
            _tipo = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("user_id", _user_id);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("descripcion", _descripcion);
            record.AddColumn("tipo", _tipo);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "user_id": _user_id = field.ValueInt32(); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "descripcion": _descripcion = field.ValueString(); break;
                    case "tipo": _tipo = field.ValueString(); break;
                    default: break;
                }
            }
        }
        #endregion

        #region Private Methods
        private new void Save() => base.Save();
        #endregion

        #region Public Methods
        public static List<UserLog> GetListByUserID(int userId)
        {
            string sql;
            UserLog item;
            List<UserLog> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<UserLog>();
            sql = @"SELECT * FROM " + new UserLog().tblName + " WHERE user_id=@user_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("user_id", userId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new UserLog();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new UserLog().objName + " list");
            }

            return itemList;
        }
        public static void AddLog(int userId, string descripcion, string tipo)
        {
            UserLog log;

            log = new UserLog();
            log.UserID = userId;
            log.Descripcion = descripcion;
            log.Tipo = tipo;
            log.Save();
        }
        public static void AddLog(string descripcion, string tipo) => AddLog(WebAppUtilities.CurrentUserID, descripcion, tipo);
        #endregion
    }
}
