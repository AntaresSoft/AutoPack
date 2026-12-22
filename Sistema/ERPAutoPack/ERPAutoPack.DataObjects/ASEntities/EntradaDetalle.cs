using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class EntradaDetalle : ASEObject
    {
        #region Private Fields
        private int _entrada_id;
        private int _almacen_id;
        private int _localidad_id;
        private int _existencia_id;
        private int _producto_id;
        private double _cantidad;
        private int _unidad_medida_id;
        private double _unidad_medida_factor;
        private double _costo;
        private int _moneda_id;
        private double _tipo_cambio;
        private bool _procesado;

        private Entrada _entrada;
        private Almacen _almacen;
        private Localidad _localidad;
        private Existencia _existencia;
        private Producto _producto;
        private UnidadMedida _unidadMedida;
        private Moneda _moneda;
        #endregion

        #region Public Properties
        public int EntradaID
        {
            get => _entrada_id;
            set => _entrada_id = value;
        }
        public int AlmacenID
        {
            get => _almacen_id;
            set => _almacen_id = value;
        }
        public int LocalidadID
        {
            get => _localidad_id;
            set => _localidad_id = value;
        }
        public int ExistenciaID
        {
            get => _existencia_id;
            private set => _existencia_id = value;
        }
        public int ProductoID
        {
            get => _producto_id;
            set => _producto_id = value;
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
        public double UnidadMedidaFactor
        {
            get => _unidad_medida_factor;
            set => _unidad_medida_factor = value;
        }
        public double Costo
        {
            get => _costo;
            set => _costo = value;
        }
        public int MonedaID
        {
            get => _moneda_id;
            set => _moneda_id = value;
        }
        public double TipoCambio
        {
            get => _tipo_cambio;
            set => _tipo_cambio = value;
        }
        public bool Procesado
        {
            get => _procesado;
            private set => _procesado = value;
        }

        public Entrada Entrada
        {
            get
            {
                if (_entrada == null)
                    _entrada = new Entrada();
                if (_entrada_id != -1 && _entrada.NotSet)
                    _entrada.Read(_entrada_id);
                return _entrada;
            }
        }
        public Almacen Almacen
        {
            get
            {
                if (_almacen == null)
                    _almacen = new Almacen();
                if (_almacen_id != -1 && _almacen.NotSet)
                    _almacen.Read(_almacen_id);
                return _almacen;
            }
        }
        public Localidad Localidad
        {
            get
            {
                if (_localidad == null)
                    _localidad = new Localidad();
                if (_localidad_id != -1 && _localidad.NotSet)
                    _localidad.Read(_localidad_id);
                return _localidad;
            }
        }
        public Existencia Existencia
        {
            get
            {
                if (_existencia == null)
                    _existencia = new Existencia();
                if (_existencia_id != -1 && _existencia.NotSet)
                    _existencia.Read(_existencia_id);
                return _existencia;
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
        public UnidadMedida UnidadMedida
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
        public Moneda Moneda
        {
            get
            {
                if (_moneda == null)
                    _moneda = new Moneda();
                if (_moneda_id != -1 && _moneda.NotSet)
                    _moneda.Read(_moneda_id);
                return _moneda;
            }
        }
        #endregion

        #region Constructors
        public EntradaDetalle() : base() { }
        public EntradaDetalle(int id) : base(id) { }
        public EntradaDetalle(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_entrada_detalle";
            objName = "EntradaDetalle";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(entrada_id, almacen_id, localidad_id, existencia_id, producto_id, cantidad, unidad_medida_id, unidad_medida_factor,
                    costo, moneda_id, tipo_cambio, procesado)
                VALUES (@entrada_id, @almacen_id, @localidad_id, @existencia_id, @producto_id, @cantidad, @unidad_medida_id, @unidad_medida_factor,
                    @costo, @moneda_id, @tipo_cambio, @procesado)";
            sqlUpdate = "UPDATE " + tblName + @" 
                SET almacen_id=@almacen_id, localidad_id=@localidad_id, existencia_id=@existencia_id,
                    producto_id=@producto_id, cantidad=@cantidad, unidad_medida_id=@unidad_medida_id, unidad_medida_factor=@unidad_medida_factor,
                    costo=@costo, moneda_id=@moneda_id, tipo_cambio=@tipo_cambio, procesado=@procesado 
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _entrada_id = -1;
            _almacen_id = -1;
            _localidad_id = -1;
            _existencia_id = -1;
            _producto_id = -1;
            _cantidad = 0;
            _unidad_medida_id = -1;
            _unidad_medida_factor = 1;
            _costo = 0;
            _moneda_id = -1;
            _tipo_cambio = 1;
            _procesado = false;

            _entrada = null;
            _almacen = null;
            _localidad = null;
            _existencia = null;
            _producto = null;
            _unidadMedida = null;
            _moneda = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("entrada_id", _entrada_id);
            record.AddColumn("almacen_id", _almacen_id);
            record.AddColumn("localidad_id", _localidad_id, -1);
            record.AddColumn("existencia_id", _existencia_id, -1);
            record.AddColumn("producto_id", _producto_id);
            record.AddColumn("cantidad", _cantidad);
            record.AddColumn("unidad_medida_id", _unidad_medida_id);
            record.AddColumn("unidad_medida_factor", _unidad_medida_factor);
            record.AddColumn("costo", _costo);
            record.AddColumn("moneda_id", _moneda_id, -1);
            record.AddColumn("tipo_cambio", _tipo_cambio);
            record.AddColumn("procesado", _procesado);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "entrada_id": _entrada_id = field.ValueInt32(); break;
                    case "almacen_id": _almacen_id = field.ValueInt32(); break;
                    case "localidad_id": _localidad_id = field.ValueInt32(-1); break;
                    case "existencia_id": _existencia_id = field.ValueInt32(-1); break;
                    case "producto_id": _producto_id = field.ValueInt32(); break;
                    case "cantidad": _cantidad = field.ValueDouble(); break;
                    case "unidad_medida_id": _unidad_medida_id = field.ValueInt32(); break;
                    case "unidad_medida_factor": _unidad_medida_factor = field.ValueDouble(); break;
                    case "costo": _costo = field.ValueDouble(); break;
                    case "moneda_id": _moneda_id = field.ValueInt32(-1); break;
                    case "tipo_cambio": _tipo_cambio = field.ValueDouble(); break;
                    case "procesado": _procesado = field.ValueBoolean(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            if (_unidad_medida_id == -1)
                throw new ASSafeMessageException("No se ha indicado la unidad de medida de entrada");
            if (_unidad_medida_factor <= 0)
                _unidad_medida_factor = 1;

            return true;
        }

        public static void Delete(int id)
        {
            EntradaDetalle obj = new EntradaDetalle(id);

            if (obj.Entrada.Procesado)
                throw new ASSafeMessageException("La entrada ya fue procesada. Ya no puede ser modificada");
            Delete(id, obj.sqlDelete, obj.objName);
            obj.Entrada.ValidateProcesado();
        }
        #endregion

        #region Private Methods
        internal static string TblName => new EntradaDetalle().tblName;
        internal void Procesar(int existenciaId)
        {
            ExistenciaID = existenciaId;
            Procesado = true;
            Save();

            ProcesarCosto();

            // Actualizar ultimo costo de producto
            if (Producto.UnidadMedidaEntradaID == UnidadMedidaID)
            {
                Producto.CostoUnitario = Costo;
                Producto.MonedaCostoID = MonedaID;
                Producto.Save();
            }
        }
        private void ProcesarCosto() => ExistenciaCosto.PushCantidad(ProductoID, AlmacenID, UnidadMedidaID, Costo, MonedaID, TipoCambio, Cantidad);

        internal void SetEntrada(Entrada entrada) => _entrada = entrada;
        #endregion

        #region Public Methods
        public static List<EntradaDetalle> GetListByEntradaID(int entradaId)
        {
            string sql;
            EntradaDetalle item;
            List<EntradaDetalle> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<EntradaDetalle>();
            sql = @"SELECT * FROM " + new EntradaDetalle().tblName + " WHERE entrada_id=@entrada_id ORDER BY id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("entrada_id", entradaId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new EntradaDetalle();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new EntradaDetalle().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
