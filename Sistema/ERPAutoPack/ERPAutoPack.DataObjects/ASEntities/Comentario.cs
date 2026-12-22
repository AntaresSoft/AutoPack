using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Comentario : ASEObject
    {
        #region Private Fields
        private int _user_id;
        private DateTime _fecha;
        private string _comentario;

        private AppUser _user;
        #endregion

        #region Public Properties
        public int UserID
        {
            get => _user_id;
        }
        public DateTime Fecha
        {
            get => _fecha;
            set => _fecha = value;
        }
        public string ComentarioText
        {
            get => _comentario;
            set => _comentario = value.Trim().Trim('\n');
        }
        public bool Link => (ComentarioText ?? "").ToLower().Contains("http") || (ComentarioText ?? "").ToLower().Contains("www");

        public AppUser User
        {
            get
            {
                if (_user == null)
                    _user = new AppUser();
                if (_user_id != -1 && _user.NotSet)
                    _user.Read(_user_id);
                return _user;
            }
        }
        #endregion

        #region Constructors
        public Comentario() : base() { }
        public Comentario(int id) : base(id) { }
        public Comentario(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_comentarios";
            objName = "Comentario";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(user_id, fecha, comentario) VALUES (@user_id, @fecha, @comentario)";
            sqlUpdate = "UPDATE " + tblName + " SET comentario=@comentario WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _user_id = -1;
            _fecha = DateTime.Now;
            _comentario = null;

            _user = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            if (NotSet)
                _user_id = WebAppUtilities.CurrentUserID;

            record.AddColumn("user_id", _user_id);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("comentario", _comentario);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "user_id": _user_id = field.ValueInt32(); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "comentario": _comentario = field.ValueString(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            Comentario obj = new Comentario();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        internal string TblName => tblName;
        #endregion

        #region Public Methods
        public static List<Comentario> GetListByUserID(int userId)
        {
            string sql;
            Comentario item;
            List<Comentario> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Comentario>();
            sql = @"SELECT * FROM " + new Comentario().tblName + " WHERE user_id=@user_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("user_id", userId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Comentario();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Comentario().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}