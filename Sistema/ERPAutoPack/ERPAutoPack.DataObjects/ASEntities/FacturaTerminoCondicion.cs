using AntaresSoft;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class FacturaTerminoCondicion : TerminoCondicion
    {
        #region Private Fields
        private int _factura_id;
        #endregion

        #region Public Properties
        public int FacturaID
        {
            get => _factura_id;
            set => _factura_id = value;
        }
        #endregion

        #region Private Properties
        private new string Area { get; set; }
        #endregion

        #region Constructors
        public FacturaTerminoCondicion() : base() { }
        public FacturaTerminoCondicion(int id) : base(id) { }
        public FacturaTerminoCondicion(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_factura_terminos_condiciones";
            objName = "FacturaTerminoCondición";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(factura_id, sort, descripcion) VALUES (@factura_id, @sort, @descripcion)";
            sqlUpdate = "UPDATE " + tblName + " SET sort=@sort, descripcion=@descripcion WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _factura_id = -1;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);
            record.AddColumn("factura_id", _factura_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "factura_id": _factura_id = field.ValueInt32(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            if (IsNew)
                _sort = GetSigSort(_factura_id);
            return true;
        }
        #endregion

        #region Private Methods
        internal string TblName => tblName;
        private static int GetSigSort(int facturaId)
        {
            List<FacturaTerminoCondicion> terminosCondiciones;

            terminosCondiciones = GetList(facturaId);
            if (terminosCondiciones.Count == 0)
                return 10;
            else
                return terminosCondiciones.Max(cm => cm.Sort) + 10;
        }
        private static void SortTerminosCondiciones(int facturaId)
        {
            int nvo_orden;
            List<FacturaTerminoCondicion> terminosCondiciones;

            terminosCondiciones = GetList(facturaId).OrderBy(d => d.Sort).ToList();
            nvo_orden = 10;
            foreach (FacturaTerminoCondicion terminoCondicion in terminosCondiciones)
            {
                terminoCondicion.Sort = nvo_orden;
                terminoCondicion.Save();
                nvo_orden += 10;
            }
        }
        #endregion

        #region Public Methods
        public new static List<FacturaTerminoCondicion> GetList(int facturaId, bool addEmpty = false)
        {
            string sql;
            FacturaTerminoCondicion item;
            List<FacturaTerminoCondicion> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<FacturaTerminoCondicion>();
            sql = @"SELECT * FROM " + new FacturaTerminoCondicion().tblName + " WHERE factura_id=@factura_id ORDER BY sort";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("factura_id", facturaId));
                if (addEmpty)
                    itemList.Add(new FacturaTerminoCondicion());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new FacturaTerminoCondicion();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new FacturaTerminoCondicion().objName + " list");
            }

            return itemList;
        }

        public override void SortTerminosCondiciones() => SortTerminosCondiciones(_factura_id);
        #endregion
    }
}
