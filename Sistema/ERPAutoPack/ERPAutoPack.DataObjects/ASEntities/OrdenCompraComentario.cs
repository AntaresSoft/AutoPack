using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class OrdenCompraComentario : ASEObject
    {
        #region Private Fields
        private int _orden_compra_id;
        private int _comentario_id;

        private OrdenCompra _ordenCompra;
        private Comentario _comentario;
        #endregion

        #region Public Properties
        public int OrdenCompraID
        {
            get => _orden_compra_id;
            set => _orden_compra_id = value;
        }
        public int ComentarioID
        {
            get => _comentario_id;
            set => _comentario_id = value;
        }

        public OrdenCompra OrdenCompra
        {
            get
            {
                if (_ordenCompra == null)
                    _ordenCompra = new OrdenCompra();
                if (_orden_compra_id != -1 && _ordenCompra.NotSet)
                    _ordenCompra.Read(_orden_compra_id);
                return _ordenCompra;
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
        public OrdenCompraComentario() : base() { }
        public OrdenCompraComentario(int id) : base(id) { }
        public OrdenCompraComentario(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_orden_compra_comentarios";
            objName = "OrdenCompraComentario";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(orden_compra_id, comentario_id) VALUES (@orden_compra_id, @comentario_id)";
            sqlUpdate = "";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _orden_compra_id = -1;
            _comentario_id = -1;

            _ordenCompra = null;
            _comentario = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("orden_compra_id", _orden_compra_id);
            record.AddColumn("comentario_id", _comentario_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "orden_compra_id": _orden_compra_id = field.ValueInt32(); break;
                    case "comentario_id": _comentario_id = field.ValueInt32(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            OrdenCompraComentario obj = new OrdenCompraComentario(id);
            Comentario.Delete(obj.ComentarioID);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<Comentario> GetListByOrdenCompraID(int ordenCompraId)
        {
            string sql;
            Comentario item;
            List<Comentario> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Comentario>();
            sql = "SELECT cmt.* FROM " + new OrdenCompraComentario().tblName + " occmt INNER JOIN " + new Comentario().TblName + @" cmt ON occmt.comentario_id=cmt.id
                WHERE occmt.orden_compra_id=@orden_compra_id ORDER BY cmt.fecha";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("orden_compra_id", ordenCompraId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Comentario();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new OrdenCompraComentario().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
