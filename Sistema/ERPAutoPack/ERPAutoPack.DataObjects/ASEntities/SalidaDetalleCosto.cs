using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class SalidaDetalleCosto : ASEObject
    {
        #region Private Fields
        private int _salida_detalle_id;
        private int _existencia_costo_id;
        private DateTime _fecha;
        private double _cantidad;

        private SalidaDetalle _salidaDetalle;
        private ExistenciaCosto _existenciaCosto;
        #endregion

        #region Public Properties
        public int SalidaDetalleID
        {
            get => _salida_detalle_id;
            set => _salida_detalle_id = value;
        }
        public int ExistenciaCostoID
        {
            get => _existencia_costo_id;
            set => _existencia_costo_id = value;
        }
        public DateTime Fecha
        {
            get => _fecha;
            set => _fecha = value;
        }
        public double Cantidad
        {
            get => _cantidad;
            set => _cantidad = value;
        }

        public SalidaDetalle SalidaDetalle
        {
            get
            {
                if (_salidaDetalle == null)
                    _salidaDetalle = new SalidaDetalle();
                if (_salida_detalle_id != -1 && _salidaDetalle.NotSet)
                    _salidaDetalle.Read(_salida_detalle_id);
                return _salidaDetalle;
            }
        }
        public ExistenciaCosto ExistenciaCosto
        {
            get
            {
                if (_existenciaCosto == null)
                    _existenciaCosto = new ExistenciaCosto();
                if (_existencia_costo_id != -1 && _existenciaCosto.NotSet)
                    _existenciaCosto.Read(_existencia_costo_id);
                return _existenciaCosto;
            }
        }
        #endregion

        #region Constructors
        public SalidaDetalleCosto() : base() { }
        public SalidaDetalleCosto(int id) : base(id) { }
        public SalidaDetalleCosto(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_salida_detalle_costos";
            objName = "SalidaDetalleCosto";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(salida_detalle_id, existencia_costo_id, fecha, cantidad) VALUES (@salida_detalle_id, @existencia_costo_id, @fecha, @cantidad)";
            sqlUpdate = "";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _salida_detalle_id = -1;
            _existencia_costo_id = -1;
            _fecha = DateTime.Now;
            _cantidad = 0;

            _salidaDetalle = null;
            _existenciaCosto = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("salida_detalle_id", _salida_detalle_id);
            record.AddColumn("existencia_costo_id", _existencia_costo_id);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("cantidad", _cantidad);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "salida_detalle_id": _salida_detalle_id = field.ValueInt32(); break;
                    case "existencia_costo_id": _existencia_costo_id = field.ValueInt32(); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "cantidad": _cantidad = field.ValueDouble(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            SalidaDetalleCosto obj = new SalidaDetalleCosto();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<SalidaDetalleCosto> GetListBySalidaDetalleID(int salidaDetalleId)
        {
            string sql;
            SalidaDetalleCosto item;
            List<SalidaDetalleCosto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<SalidaDetalleCosto>();
            sql = @"SELECT * FROM " + new SalidaDetalleCosto().tblName + " WHERE salida_detalle_id=@salida_detalle_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("salida_detalle_id", salidaDetalleId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new SalidaDetalleCosto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new SalidaDetalleCosto().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
