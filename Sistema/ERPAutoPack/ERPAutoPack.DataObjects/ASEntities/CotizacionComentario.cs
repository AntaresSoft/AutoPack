using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class CotizacionComentario : ASEObject
    {
        #region Private Fields
        private int _cotizacion_id;
        private int _comentario_id;

        private Cotizacion _cotizacion;
        private Comentario _comentario;
        #endregion

        #region Public Properties
        public int CotizacionID
        {
            get => _cotizacion_id;
            set => _cotizacion_id = value;
        }
        public int ComentarioID
        {
            get => _comentario_id;
            set => _comentario_id = value;
        }

        public Cotizacion Cotizacion
        {
            get
            {
                if (_cotizacion == null)
                    _cotizacion = new Cotizacion();
                if (_cotizacion_id != -1 && _cotizacion.NotSet)
                    _cotizacion.Read(_cotizacion_id);
                return _cotizacion;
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
        public CotizacionComentario() : base() { }
        public CotizacionComentario(int id) : base(id) { }
        public CotizacionComentario(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_cotizacion_comentarios";
            objName = "CotizaciónComentario";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(cotizacion_id, comentario_id) VALUES (@cotizacion_id, @comentario_id)";
            sqlUpdate = "";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _cotizacion_id = -1;
            _comentario_id = -1;

            _cotizacion = null;
            _comentario = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("cotizacion_id", _cotizacion_id);
            record.AddColumn("comentario_id", _comentario_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "cotizacion_id": _cotizacion_id = field.ValueInt32(); break;
                    case "comentario_id": _comentario_id = field.ValueInt32(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            CotizacionComentario obj = new CotizacionComentario(id);
            Comentario.Delete(obj.ComentarioID);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<Comentario> GetListByCotizacionID(int cotizacionId)
        {
            string sql;
            Comentario item;
            List<Comentario> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Comentario>();
            sql = "SELECT cmt.* FROM " + new CotizacionComentario().tblName + " cotcmt INNER JOIN " + new Comentario().TblName + @" cmt ON cotcmt.comentario_id=cmt.id
                WHERE cotcmt.cotizacion_id=@cotizacion_id ORDER BY cmt.fecha";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("cotizacion_id", cotizacionId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Comentario();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new CotizacionComentario().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
