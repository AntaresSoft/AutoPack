using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class CotizacionDetalle : ASEObject
    {
        #region Private Fields
        private int _cotizacion_id;
        private int _sort;
        private int _producto_id;
        private string _concepto;
        private double _cantidad;
        private int _unidad_medida_id;
        private string _unidad_medida;
        private double _precio_unitario;
        private double _importe;
        private double _descuento_porc;
        private double _descuento;
        private bool _descuento_general;
        private double _total;
        private bool _es_nota;

        private Cotizacion _cotizacion;
        private Producto _producto;
        private UnidadMedida _unidadMedida;
        #endregion

        #region Public Properties
        public int CotizacionID
        {
            get => _cotizacion_id;
            set => _cotizacion_id = value;
        }
        public int Sort
        {
            get => _sort;
            set => _sort = value;
        }
        public int ProductoID
        {
            get => _producto_id;
            set => _producto_id = value;
        }
        public string Concepto
        {
            get => _concepto;
            set => _concepto = value.Trim().Trim('\n');
        }
        public double Cantidad
        {
            get => _cantidad;
            set => _cantidad = value;
        }
        public int UnidadMedidaID
        {
            get => _unidad_medida_id;
            set => _unidad_medida_id = value;
        }
        public string UnidadMedida
        {
            get => _unidad_medida;
            set => _unidad_medida = value;
        }
        public double PrecioUnitario
        {
            get => _precio_unitario;
            set => _precio_unitario = value;
        }
        public double Importe
        {
            get => _importe;
        }
        public double DescuentoPorc
        {
            get => _descuento_porc;
            set
            {
                _descuento_porc = value;
                if (_descuento_porc > 0)
                    _descuento = _precio_unitario * _cantidad * _descuento_porc;
            }
        }
        public double Descuento
        {
            get => !_descuento_general ? _descuento : 0;
            set
            {
                if (_descuento_porc == 0)
                    _descuento = value;
            }
        }
        public bool DescuentoGeneral
        {
            get => _descuento_general;
        }
        public double Total
        {
            get => _total;
        }
        public bool EsNota
        {
            get => _es_nota;
            set => _es_nota = value;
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
        public Producto Producto
        {
            get
            {
                if (_producto == null)
                    _producto = new Producto();
                if (_producto_id != -1 && _producto.NotSet)
                    _producto.Read(_producto_id);
                return _producto;
            }
        }
        public UnidadMedida UnidadMedidaObj
        {
            get
            {
                if (_unidadMedida == null)
                    _unidadMedida = new UnidadMedida();
                if (_unidad_medida_id != -1 && _unidadMedida.NotSet)
                    _unidadMedida.Read(_unidad_medida_id);
                return _unidadMedida;
            }
        }
        #endregion

        #region Constructors
        public CotizacionDetalle() : base() { }
        public CotizacionDetalle(int id) : base(id) { }
        public CotizacionDetalle(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_cotizacion_detalle";
            objName = "CotizaciónDetalle";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(cotizacion_id, sort, producto_id, concepto, cantidad, unidad_medida_id, unidad_medida,
                    precio_unitario, descuento_porc, descuento, descuento_general, es_nota)
                VALUES (@cotizacion_id, @sort, @producto_id, @concepto, @cantidad, @unidad_medida_id, @unidad_medida,
                    @precio_unitario, @descuento_porc, @descuento, @descuento_general, @es_nota)";
            sqlUpdate = "UPDATE " + tblName + @"
                SET sort=@sort, producto_id=@producto_id, concepto=@concepto, cantidad=@cantidad, unidad_medida_id=@unidad_medida_id, unidad_medida=@unidad_medida,
                    precio_unitario=@precio_unitario, descuento_porc=@descuento_porc, descuento=@descuento, descuento_general=@descuento_general
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _cotizacion_id = -1;
            _sort = 0;
            _producto_id = -1;
            _concepto = null;
            _cantidad = 0;
            _unidad_medida_id = -1;
            _unidad_medida = null;
            _precio_unitario = 0;
            _importe = 0;
            _descuento_porc = 0;
            _descuento = 0;
            _descuento_general = false;
            _total = 0;
            _es_nota = false;

            _cotizacion = null;
            _producto = null;
            _unidadMedida = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            if (IsNew)
                _sort = Cotizacion.GetSigSortDetalle(_cotizacion_id);

            record.AddColumn("cotizacion_id", _cotizacion_id);
            record.AddColumn("sort", _sort);
            record.AddColumn("producto_id", _producto_id, -1);
            record.AddColumn("concepto", _concepto);
            record.AddColumn("cantidad", _cantidad);
            record.AddColumn("unidad_medida_id", _unidad_medida_id, -1);
            record.AddColumn("unidad_medida", _unidad_medida);
            record.AddColumn("precio_unitario", _precio_unitario);
            record.AddColumn("descuento_porc", _descuento_porc);
            record.AddColumn("descuento", _descuento);
            record.AddColumn("descuento_general", _descuento_general);
            record.AddColumn("es_nota", _es_nota);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "cotizacion_id": _cotizacion_id = field.ValueInt32(); break;
                    case "sort": _sort = field.ValueInt32(); break;
                    case "producto_id": _producto_id = field.ValueInt32(-1); break;
                    case "concepto": _concepto = field.ValueString(); break;
                    case "cantidad": _cantidad = field.ValueDouble(); break;
                    case "unidad_medida_id": _unidad_medida_id = field.ValueInt32(-1); break;
                    case "unidad_medida": _unidad_medida = field.ValueString(); break;
                    case "precio_unitario": _precio_unitario = field.ValueDouble(); break;
                    case "importe": _importe = field.ValueDouble(); break;
                    case "descuento_porc": _descuento_porc = field.ValueDouble(); break;
                    case "descuento": _descuento = field.ValueDouble(); break;
                    case "descuento_general": _descuento_general = field.ValueBoolean(); break;
                    case "total": _total = field.ValueDouble(); break;
                    case "es_nota": _es_nota = field.ValueBoolean(); break;
                    default: break;
                }
            }
        }

        protected override void AfterSave()
        {
            Cotizacion.CalcularTotales();
        }

        public static void Delete(int id)
        {
            CotizacionDetalle obj = new CotizacionDetalle(id);
            Delete(id, obj.sqlDelete, obj.objName);
            obj.Cotizacion.CalcularTotales();
        }
        #endregion

        #region Private Methods
        internal void SetDescuentoGeneral(bool descuentoGeneral)
        {
            _descuento_general = descuentoGeneral;
            Save();
        }
        #endregion

        #region Public Methods
        public static List<CotizacionDetalle> GetListByCotizacionID(int cotizacionId)
        {
            string sql;
            CotizacionDetalle item;
            List<CotizacionDetalle> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<CotizacionDetalle>();
            sql = @"SELECT * FROM " + new CotizacionDetalle().tblName + " WHERE cotizacion_id=@cotizacion_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("cotizacion_id", cotizacionId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new CotizacionDetalle();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new CotizacionDetalle().objName + " list");
            }

            return itemList;
        }

        public void SubirOrden()
        {
            _sort -= 15;
            Save();
            Cotizacion.SortDetalle(_cotizacion_id);
        }
        public void BajarOrden()
        {
            _sort += 15;
            Save();
            Cotizacion.SortDetalle(_cotizacion_id);
        }
        public void IntercambiarOrden(CotizacionDetalle cotizacionDetalleDestino)
        {
            int orden_tmp;

            orden_tmp = _sort;
            _sort = cotizacionDetalleDestino._sort;
            cotizacionDetalleDestino._sort = orden_tmp;
            Save();
            cotizacionDetalleDestino.Save();
        }
        #endregion
    }
}
