using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class SalidaDetalle : ASEObject
    {
        #region Private Fields
        private int _salida_id;
        private int _almacen_id;
        private int _localidad_id;
        private int _existencia_id;
        private int _producto_id;
        private double _cantidad;
        private int _unidad_medida_id;
        private double _unidad_medida_factor;
        private bool _procesado;

        private Salida _salida;
        private Almacen _almacen;
        private Localidad _localidad;
        private Existencia _existencia;
        private Producto _producto;
        private UnidadMedida _unidadMedida;

        private List<SalidaDetalleCosto> _detalleCostos;
        private bool _detalleCostosLoaded;
        #endregion

        #region Public Properties
        public int SalidaID
        {
            get => _salida_id;
            set => _salida_id = value;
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
        public bool Procesado
        {
            get => _procesado;
            private set => _procesado = value;
        }

        public Salida Salida
        {
            get
            {
                if (_salida == null)
                    _salida = new Salida();
                if (_salida_id != -1 && _salida.NotSet)
                    _salida.Read(_salida_id);
                return _salida;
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

        public List<SalidaDetalleCosto> DetalleCostos
        {
            get
            {
                GetDetalleCostos();
                return _detalleCostos;
            }
        }
        #endregion

        #region Constructors
        public SalidaDetalle() : base() { }
        public SalidaDetalle(int id) : base(id) { }
        public SalidaDetalle(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_salida_detalle";
            objName = "SalidaDetalle";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(salida_id, almacen_id, localidad_id, existencia_id, producto_id, cantidad, unidad_medida_id, unidad_medida_factor, procesado)
                VALUES (@salida_id, @almacen_id, @localidad_id, @existencia_id, @producto_id, @cantidad, @unidad_medida_id, @unidad_medida_factor, @procesado)";
            sqlUpdate = "UPDATE " + tblName + @" 
                SET almacen_id=@almacen_id, localidad_id=@localidad_id, existencia_id=@existencia_id,
                    producto_id=@producto_id, cantidad=@cantidad, unidad_medida_id=@unidad_medida_id, unidad_medida_factor=@unidad_medida_factor, procesado=@procesado 
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _salida_id = -1;
            _almacen_id = -1;
            _localidad_id = -1;
            _existencia_id = -1;
            _producto_id = -1;
            _cantidad = 0;
            _unidad_medida_id = -1;
            _unidad_medida_factor = 1;
            _procesado = false;

            _salida = null;
            _almacen = null;
            _localidad = null;
            _existencia = null;
            _producto = null;
            _unidadMedida = null;

            _detalleCostos = new List<SalidaDetalleCosto>();
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("salida_id", _salida_id);
            record.AddColumn("almacen_id", _almacen_id);
            record.AddColumn("localidad_id", _localidad_id, -1);
            record.AddColumn("existencia_id", _existencia_id, -1);
            record.AddColumn("producto_id", _producto_id);
            record.AddColumn("cantidad", _cantidad);
            record.AddColumn("unidad_medida_id", _unidad_medida_id);
            record.AddColumn("unidad_medida_factor", _unidad_medida_factor);
            record.AddColumn("procesado", _procesado);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "salida_id": _salida_id = field.ValueInt32(); break;
                    case "almacen_id": _almacen_id = field.ValueInt32(); break;
                    case "localidad_id": _localidad_id = field.ValueInt32(-1); break;
                    case "existencia_id": _existencia_id = field.ValueInt32(-1); break;
                    case "producto_id": _producto_id = field.ValueInt32(); break;
                    case "cantidad": _cantidad = field.ValueDouble(); break;
                    case "unidad_medida_id": _unidad_medida_id = field.ValueInt32(); break;
                    case "unidad_medida_factor": _unidad_medida_factor = field.ValueDouble(); break;
                    case "procesado": _procesado = field.ValueBoolean(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            if (_unidad_medida_id == -1)
                throw new ASSafeMessageException("No se ha indicado la unidad de medida de salida");
            if (_unidad_medida_factor <= 0)
                _unidad_medida_factor = 1;

            return true;
        }

        public static void Delete(int id)
        {
            SalidaDetalle obj = new SalidaDetalle(id);

            if (obj.Salida.Procesado)
                throw new ASSafeMessageException("La salida ya fue procesada. Ya no puede ser modificada");
            Delete(id, obj.sqlDelete, obj.objName);
            obj.Salida.ValidateProcesado();
        }
        #endregion

        #region Private Methods
        private void GetDetalleCostos()
        {
            if (!_detalleCostosLoaded)
                _detalleCostos = SalidaDetalleCosto.GetListBySalidaDetalleID(ID);

            _detalleCostosLoaded = true;
        }
        internal void Procesar()
        {
            List<ExistenciaCosto> costosUtilizados;
            SalidaDetalleCosto salidaDetalleCosto;

            if (!Procesado)
            {
                Procesado = true;
                Save();

                // Actualizar existencia en costos y crear detalle de los costos
                if (!Salida.CostosProcesado)
                {
                    costosUtilizados = ExistenciaCosto.PullCantidad(ProductoID, AlmacenID, UnidadMedidaID, Cantidad);
                    foreach (ExistenciaCosto exiCosto in costosUtilizados)
                    {
                        salidaDetalleCosto = new SalidaDetalleCosto();
                        salidaDetalleCosto.SalidaDetalleID = ID;
                        salidaDetalleCosto.ExistenciaCostoID = exiCosto.ID;
                        salidaDetalleCosto.Cantidad = exiCosto.Cantidad;
                        salidaDetalleCosto.Save();
                    }
                }
            }
        }

        internal void CancelarSalidaDetalleCosto()
        {
            try
            {
                foreach (SalidaDetalleCosto detalleCosto in DetalleCostos)
                {
                    detalleCosto.ExistenciaCosto.Cantidad += detalleCosto.Cantidad;
                    detalleCosto.ExistenciaCosto.Save();
                }
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar cancelar el detalle de costos de la salida");
            }
        }
        #endregion

        #region Public Methods
        public static List<SalidaDetalle> GetListBySalidaID(int salidaId)
        {
            string sql;
            SalidaDetalle item;
            List<SalidaDetalle> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<SalidaDetalle>();
            sql = @"SELECT * FROM " + new SalidaDetalle().tblName + " WHERE salida_id=@salida_id ORDER BY id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("salida_id", salidaId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new SalidaDetalle();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new SalidaDetalle().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
