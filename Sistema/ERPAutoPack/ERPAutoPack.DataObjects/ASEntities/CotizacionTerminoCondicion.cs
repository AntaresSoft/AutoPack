using AntaresSoft;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class CotizacionTerminoCondicion : TerminoCondicion
    {
        #region Private Fields
        private int _cotizacion_id;
        #endregion

        #region Public Properties
        public int CotizacionID
        {
            get => _cotizacion_id;
            set => _cotizacion_id = value;
        }
        #endregion

        #region Private Properties
        private new string Area { get; set; }
        #endregion

        #region Constructors
        public CotizacionTerminoCondicion() : base() { }
        public CotizacionTerminoCondicion(int id) : base(id) { }
        public CotizacionTerminoCondicion(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_cotizacion_terminos_condiciones";
            objName = "CotizaciónTerminoCondición";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(cotizacion_id, sort, descripcion) VALUES (@cotizacion_id, @sort, @descripcion)";
            sqlUpdate = "UPDATE " + tblName + " SET sort=@sort, descripcion=@descripcion WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _cotizacion_id = -1;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);
            record.AddColumn("cotizacion_id", _cotizacion_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "cotizacion_id": _cotizacion_id = field.ValueInt32(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            if (IsNew)
                _sort = GetSigSort(_cotizacion_id);
            return true;
        }
        #endregion

        #region Private Methods
        internal string TblName => tblName;
        private static int GetSigSort(int cotizacionId)
        {
            List<CotizacionTerminoCondicion> terminosCondiciones;

            terminosCondiciones = GetList(cotizacionId);
            if (terminosCondiciones.Count == 0)
                return 10;
            else
                return terminosCondiciones.Max(cm => cm.Sort) + 10;
        }
        private static void SortTerminosCondiciones(int cotizacionId)
        {
            int nvo_orden;
            List<CotizacionTerminoCondicion> terminosCondiciones;

            terminosCondiciones = GetList(cotizacionId).OrderBy(d => d.Sort).ToList();
            nvo_orden = 10;
            foreach (CotizacionTerminoCondicion terminoCondicion in terminosCondiciones)
            {
                terminoCondicion.Sort = nvo_orden;
                terminoCondicion.Save();
                nvo_orden += 10;
            }
        }
        #endregion

        #region Public Methods
        public new static List<CotizacionTerminoCondicion> GetList(int cotizacionId, bool addEmpty = false)
        {
            string sql;
            CotizacionTerminoCondicion item;
            List<CotizacionTerminoCondicion> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<CotizacionTerminoCondicion>();
            sql = @"SELECT * FROM " + new CotizacionTerminoCondicion().tblName + " WHERE cotizacion_id=@cotizacion_id ORDER BY sort";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("cotizacion_id", cotizacionId));
                if (addEmpty)
                    itemList.Add(new CotizacionTerminoCondicion());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new CotizacionTerminoCondicion();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new CotizacionTerminoCondicion().objName + " list");
            }

            return itemList;
        }

        public override void SortTerminosCondiciones() => SortTerminosCondiciones(_cotizacion_id);
        #endregion
    }
}
