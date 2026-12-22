using AntaresSoft;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class OrdenCompraTerminoCondicion : TerminoCondicion
    {
        #region Private Fields
        private int _orden_compra_id;
        #endregion

        #region Public Properties
        public int OrdenCompraID
        {
            get => _orden_compra_id;
            set => _orden_compra_id = value;
        }
        #endregion

        #region Private Properties
        private new string Area { get; set; }
        #endregion

        #region Constructors
        public OrdenCompraTerminoCondicion() : base() { }
        public OrdenCompraTerminoCondicion(int id) : base(id) { }
        public OrdenCompraTerminoCondicion(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_orden_compra_terminos_condiciones";
            objName = "OrdenCompraTerminoCondición";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(orden_compra_id, sort, descripcion) VALUES (@orden_compra_id, @sort, @descripcion)";
            sqlUpdate = "UPDATE " + tblName + " SET sort=@sort, descripcion=@descripcion WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _orden_compra_id = -1;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);
            record.AddColumn("orden_compra_id", _orden_compra_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "orden_compra_id": _orden_compra_id = field.ValueInt32(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            if (IsNew)
                _sort = GetSigSort(_orden_compra_id);
            return true;
        }
        #endregion

        #region Private Methods
        internal string TblName => tblName;
        private static int GetSigSort(int ordenCompraId)
        {
            List<OrdenCompraTerminoCondicion> terminosCondiciones;

            terminosCondiciones = GetList(ordenCompraId);
            if (terminosCondiciones.Count == 0)
                return 10;
            else
                return terminosCondiciones.Max(cm => cm.Sort) + 10;
        }
        private static void SortTerminosCondiciones(int ordenCompraId)
        {
            int nvo_orden;
            List<OrdenCompraTerminoCondicion> terminosCondiciones;

            terminosCondiciones = GetList(ordenCompraId).OrderBy(d => d.Sort).ToList();
            nvo_orden = 10;
            foreach (OrdenCompraTerminoCondicion terminoCondicion in terminosCondiciones)
            {
                terminoCondicion.Sort = nvo_orden;
                terminoCondicion.Save();
                nvo_orden += 10;
            }
        }
        #endregion

        #region Public Methods
        public new static List<OrdenCompraTerminoCondicion> GetList(int ordenCompraId, bool addEmpty = false)
        {
            string sql;
            OrdenCompraTerminoCondicion item;
            List<OrdenCompraTerminoCondicion> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<OrdenCompraTerminoCondicion>();
            sql = @"SELECT * FROM " + new OrdenCompraTerminoCondicion().tblName + " WHERE orden_compra_id=@orden_compra_id ORDER BY sort";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("orden_compra_id", ordenCompraId));
                if (addEmpty)
                    itemList.Add(new OrdenCompraTerminoCondicion());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new OrdenCompraTerminoCondicion();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new OrdenCompraTerminoCondicion().objName + " list");
            }

            return itemList;
        }

        public override void SortTerminosCondiciones() => SortTerminosCondiciones(_orden_compra_id);
        #endregion
    }
}
