using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ComprobantePagoImpuesto : ASEObject
    {
        #region Private Fields
        private int _comprobante_pago_detalle_id;
        private int _comprobante_pago_factura_id;
        private string _tipo_parent;
        private string _tipo_imp;
        private double _base;
        private string _impuesto;
        private string _tipo_factor;
        private double _tasa_cuota;
        private double _importe;
        private double _importe_sin_tasa;

        private ComprobantePagoDetalle _comprobantePagoDetalle;
        private ComprobantePagoFactura _comprobantePagoFactura;
        #endregion

        #region Public Properties
        public int ComprobantePagoDetalleID
        {
            get => _comprobante_pago_detalle_id;
            set => _comprobante_pago_detalle_id = value;
        }
        public int ComprobantePagoFacturaID
        {
            get => _comprobante_pago_factura_id;
            set => _comprobante_pago_factura_id = value;
        }
        public string TipoImp
        {
            get => _tipo_imp;
        }
        public double Base
        {
            get => _base;
            set => _base = value;
        }
        public string Impuesto
        {
            get => _impuesto;
            set => _impuesto = value;
        }
        public string TipoFactor
        {
            get => _tipo_factor;
            set => _tipo_factor = value;
        }
        public double TasaCuota
        {
            get => _tasa_cuota;
            set => _tasa_cuota = value;
        }
        public double Importe
        {
            get => _importe_sin_tasa == 0 ? _importe : _importe_sin_tasa;
        }
        internal double ImporteSinTasa
        {
            set => _importe_sin_tasa = value;
        }

        public ComprobantePagoDetalle ComprobantePagoDetalle
        {
            get
            {
                if (_comprobantePagoDetalle == null)
                    _comprobantePagoDetalle = new ComprobantePagoDetalle();
                if (_comprobante_pago_detalle_id != -1 && _comprobantePagoDetalle.NotSet)
                    _comprobantePagoDetalle.Read(_comprobante_pago_detalle_id);
                return _comprobantePagoDetalle;
            }
        }
        public ComprobantePagoFactura ComprobantePagoFactura
        {
            get
            {
                if (_comprobantePagoFactura == null)
                    _comprobantePagoFactura = new ComprobantePagoFactura();
                if (_comprobante_pago_factura_id != -1 && _comprobantePagoFactura.NotSet)
                    _comprobantePagoFactura.Read(_comprobante_pago_factura_id);
                return _comprobantePagoFactura;
            }
        }
        #endregion

        #region Constructors
        public ComprobantePagoImpuesto() : base() { }
        public ComprobantePagoImpuesto(int id) : base(id) { }
        public ComprobantePagoImpuesto(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_comprobante_pago_impuestos";
            objName = "ComprobantePagoImpuestos";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(comprobante_pago_detalle_id, comprobante_pago_factura_id, tipo_parent, tipo_imp, base,
                    impuesto, tipo_factor, tasa_cuota, importe_sin_tasa)
                VALUES (@comprobante_pago_detalle_id, @comprobante_pago_factura_id, @tipo_parent, @tipo_imp, @base,
                    @impuesto, @tipo_factor, @tasa_cuota, @importe_sin_tasa)";
            sqlUpdate = "UPDATE " + tblName + @"
                SET base=@base, impuesto=@impuesto, tipo_factor=@tipo_factor, tasa_cuota=@tasa_cuota, importe_sin_tasa=@importe_sin_tasa
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _comprobante_pago_detalle_id = -1;
            _comprobante_pago_factura_id = -1;
            _tipo_parent = null;
            _tipo_imp = null;
            _base = 0;
            _impuesto = null;
            _tipo_factor = null;
            _tasa_cuota = 0;
            _importe = 0;
            _importe_sin_tasa = 0;

            _comprobantePagoDetalle = null;
            _comprobantePagoFactura = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("comprobante_pago_detalle_id", _comprobante_pago_detalle_id, -1);
            record.AddColumn("comprobante_pago_factura_id", _comprobante_pago_factura_id, -1);
            record.AddColumn("tipo_parent", _tipo_parent);
            record.AddColumn("tipo_imp", _tipo_imp);
            record.AddColumn("base", _base);
            record.AddColumn("impuesto", _impuesto);
            record.AddColumn("tipo_factor", _tipo_factor);
            record.AddColumn("tasa_cuota", _tasa_cuota);
            record.AddColumn("importe_sin_tasa", _importe_sin_tasa);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "comprobante_pago_detalle_id": _comprobante_pago_detalle_id = field.ValueInt32(-1); break;
                    case "comprobante_pago_factura_id": _comprobante_pago_factura_id = field.ValueInt32(-1); break;
                    case "tipo_parent": _tipo_parent = field.ValueString(); break;
                    case "tipo_imp": _tipo_imp = field.ValueString(); break;
                    case "base": _base = field.ValueDouble(); break;
                    case "impuesto": _impuesto = field.ValueString(); break;
                    case "tipo_factor": _tipo_factor = field.ValueString(); break;
                    case "tasa_cuota": _tasa_cuota = field.ValueDouble(); break;
                    case "importe": _importe = field.ValueDouble(); break;
                    case "importe_sin_tasa": _importe_sin_tasa = field.ValueDouble(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ComprobantePagoImpuesto obj = new ComprobantePagoImpuesto();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        private static ComprobantePagoImpuesto AddImpuesto(int comprobantePagoFacturaId, string tipoParent, string tipoImp, double impuestoBase, string impuesto, string tipoFactor, double tasaCuota, double importeSinTasa = 0)
        {
            ComprobantePagoImpuesto comprobantePagoImpuesto;

            if (tipoParent == "P")
                if (tipoImp == "T")
                    comprobantePagoImpuesto = GetListByComprobantePagoDetalleID(comprobantePagoFacturaId).Where(i => i.TipoImp == tipoImp && i._impuesto == impuesto && i.TipoFactor == tipoFactor && i.TasaCuota == tasaCuota).FirstOrDefault();
                else
                    comprobantePagoImpuesto = GetListByComprobantePagoDetalleID(comprobantePagoFacturaId).Where(i => i.TipoImp == tipoImp && i._impuesto == impuesto).FirstOrDefault();
            else
                comprobantePagoImpuesto = GetListByComprobantePagoFacturaID(comprobantePagoFacturaId).Where(i => i.TipoImp == tipoImp && i._impuesto == impuesto && i.TipoFactor == tipoFactor && i.TasaCuota == tasaCuota).FirstOrDefault();

            if (comprobantePagoImpuesto == null)
            {
                comprobantePagoImpuesto = new ComprobantePagoImpuesto();
                if (tipoParent == "P")
                    comprobantePagoImpuesto._comprobante_pago_detalle_id = comprobantePagoFacturaId;
                else
                    comprobantePagoImpuesto._comprobante_pago_factura_id = comprobantePagoFacturaId;
                comprobantePagoImpuesto._tipo_parent = tipoParent;
                comprobantePagoImpuesto._tipo_imp = tipoImp;
                comprobantePagoImpuesto.Impuesto = impuesto;
                comprobantePagoImpuesto.TipoFactor = tipoFactor;
                comprobantePagoImpuesto.TasaCuota = tasaCuota;
            }
            comprobantePagoImpuesto.Base = impuestoBase;
            comprobantePagoImpuesto.ImporteSinTasa = importeSinTasa;
            comprobantePagoImpuesto.Save();

            return comprobantePagoImpuesto;
        }
        #endregion

        #region Public Methods
        public static List<ComprobantePagoImpuesto> GetListByComprobantePagoDetalleID(int comprobantePagoDetalleId)
        {
            string sql;
            ComprobantePagoImpuesto item;
            List<ComprobantePagoImpuesto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ComprobantePagoImpuesto>();
            sql = @"SELECT * FROM " + new ComprobantePagoImpuesto().tblName + " WHERE comprobante_pago_detalle_id=@comprobante_pago_detalle_id ORDER BY id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("comprobante_pago_detalle_id", comprobantePagoDetalleId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ComprobantePagoImpuesto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ComprobantePagoImpuesto().objName + " list");
            }

            return itemList;
        }
        public static List<ComprobantePagoImpuesto> GetListByComprobantePagoFacturaID(int comprobantePagoFacturaId)
        {
            string sql;
            ComprobantePagoImpuesto item;
            List<ComprobantePagoImpuesto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ComprobantePagoImpuesto>();
            sql = @"SELECT * FROM " + new ComprobantePagoImpuesto().tblName + " WHERE comprobante_pago_factura_id=@comprobante_pago_factura_id ORDER BY id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("comprobante_pago_factura_id", comprobantePagoFacturaId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ComprobantePagoImpuesto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ComprobantePagoImpuesto().objName + " list");
            }

            return itemList;
        }


        public static ComprobantePagoImpuesto AddImpuestoDetalleTraslado(int comprobantePagoDetalleId, double impuestoBase, string impuesto, string tipoFactor, double tasaCuota)
        {
            return AddImpuesto(comprobantePagoDetalleId, "P", "T", impuestoBase, impuesto, tipoFactor, tasaCuota);
        }
        public static ComprobantePagoImpuesto AddImpuestoDetalleRetencion(int comprobantePagoDetalleId, string impuesto, double importe)
        {
            return AddImpuesto(comprobantePagoDetalleId, "P", "R", 0, impuesto, null, 0, importe);
        }
        public static ComprobantePagoImpuesto AddImpuestoFacturaTraslado(int comprobantePagoFacturaId, double impuestoBase, string impuesto, string tipoFactor, double tasaCuota)
        {
            return AddImpuesto(comprobantePagoFacturaId, "D", "T", impuestoBase, impuesto, tipoFactor, tasaCuota);
        }
        public static ComprobantePagoImpuesto AddImpuestoFacturaRetencion(int comprobantePagoFacturaId, double impuestoBase, string impuesto, string tipoFactor, double tasaCuota)
        {
            return AddImpuesto(comprobantePagoFacturaId, "D", "R", impuestoBase, impuesto, tipoFactor, tasaCuota);
        }
        #endregion
    }
}
