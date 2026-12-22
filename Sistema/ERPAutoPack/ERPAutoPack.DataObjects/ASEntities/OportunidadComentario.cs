using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class OportunidadComentario : ASEObject
    {
        #region Private Fields
        private int _oportunidad_id;
        private int _comentario_id;

        private Oportunidad _oportunidad;
        private Comentario _comentario;
        #endregion

        #region Public Properties
        public int OportunidadID
        {
            get => _oportunidad_id;
            set => _oportunidad_id = value;
        }
        public int ComentarioID
        {
            get => _comentario_id;
            set => _comentario_id = value;
        }

        public Oportunidad Oportunidad
        {
            get
            {
                if (_oportunidad == null)
                    _oportunidad = new Oportunidad();
                if (_oportunidad_id != -1 && _oportunidad.NotSet)
                    _oportunidad.Read(_oportunidad_id);
                return _oportunidad;
            }
        }
        public Comentario Comentario
        {
            get
            {
                if (_comentario == null)
                    _comentario = new Comentario();
                if (_comentario_id != -1 && _comentario.NotSet)
                    _comentario.Read(_comentario_id);
                return _comentario;
            }
        }
        #endregion

        #region Constructors
        public OportunidadComentario() : base() { }
        public OportunidadComentario(int id) : base(id) { }
        public OportunidadComentario(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_oportunidad_comentarios";
            objName = "OportunidadComentario";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(oportunidad_id, comentario_id) VALUES (@oportunidad_id, @comentario_id)";
            sqlUpdate = "";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _oportunidad_id = -1;
            _comentario_id = -1;

            _oportunidad = null;
            _comentario = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("oportunidad_id", _oportunidad_id);
            record.AddColumn("comentario_id", _comentario_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "oportunidad_id": _oportunidad_id = field.ValueInt32(); break;
                    case "comentario_id": _comentario_id = field.ValueInt32(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            OportunidadComentario obj = new OportunidadComentario(id);
            Comentario.Delete(obj.ComentarioID);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<Comentario> GetListByOportunidadID(int oportunidadId)
        {
            string sql;
            Comentario item;
            List<Comentario> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Comentario>();
            sql = "SELECT cmt.* FROM " + new OportunidadComentario().tblName + " opcmt INNER JOIN " + new Comentario().TblName + @" cmt ON opcmt.comentario_id=cmt.id
                WHERE opcmt.oportunidad_id=@oportunidad_id ORDER BY cmt.fecha";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("oportunidad_id", oportunidadId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Comentario();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new OportunidadComentario().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
