using AntaresSoft;
using AntaresSoft.ASEntities;
using AntaresSoft.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Existencia : ASEObject, IExistencia
    {
        #region Private Fields
        private int _producto_id;
        private int _almacen_id;
        private int _localidad_id;
        private DateTime _fecha_creado;
        private double _cantidad;
        private int _unidad_medida_id;

        private Producto _producto;
        private Almacen _almacen;
        private Localidad _localidad;
        private UnidadMedida _unidadMedida;

        private bool _nuevo;
        #endregion

        #region Public Properties
        public int ProductoID
        {
            get => _producto_id;
            set => _producto_id = value;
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
        public DateTime FechaCreado
        {
            get => _fecha_creado;
            set => _fecha_creado = value;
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
        #endregion

        #region Constructors
        public Existencia() : base() { }
        public Existencia(int id) : base(id) { }
        public Existencia(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_existencias";
            objName = "Existencia";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(producto_id, almacen_id, localidad_id, fecha_creado, cantidad, unidad_medida_id) 
                VALUES (@producto_id, @almacen_id, @localidad_id, @fecha_creado, @cantidad, @unidad_medida_id)";
            sqlUpdate = "UPDATE " + tblName + " SET cantidad=@cantidad WHERE id=@id";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _producto_id = -1;
            _almacen_id = -1;
            _localidad_id = -1;
            _fecha_creado = DateTime.Now;
            _cantidad = 0;
            _unidad_medida_id = -1;

            _producto = null;
            _almacen = null;
            _localidad = null;
            _unidadMedida = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            _nuevo = NotSet;

            record.AddColumn("producto_id", _producto_id);
            record.AddColumn("almacen_id", _almacen_id);
            record.AddColumn("localidad_id", _localidad_id, -1);
            record.AddColumn("fecha_creado", _fecha_creado);
            record.AddColumn("cantidad", _cantidad);
            record.AddColumn("unidad_medida_id", _unidad_medida_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "producto_id": _producto_id = field.ValueInt32(); break;
                    case "almacen_id": _almacen_id = field.ValueInt32(); break;
                    case "localidad_id": _localidad_id = field.ValueInt32(-1); break;
                    case "fecha_creado": _fecha_creado = field.ValueDateTime(); break;
                    case "cantidad": _cantidad = field.ValueDouble(); break;
                    case "unidad_medida_id": _unidad_medida_id = field.ValueInt32(); break;
                    default: break;
                }
            }
        }
        #endregion

        #region Private Methods
        internal string TblName => tblName;
        #endregion

        #region Public Methods
        public static List<Existencia> GetExistencias()
        {
            string sql;
            Existencia item;
            List<Existencia> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Existencia>();
            sql = @"SELECT * FROM " + new Existencia().tblName;
            try
            {
                asTable = ASDatabase.FillTable(sql);
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Existencia();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Existencia().objName + " list");
            }

            return itemList;
        }
        public static List<Existencia> GetExistenciaProducto(int producto_id) => GetExistencias().Where(e => e.ProductoID == producto_id).ToList();
        public static List<Existencia> GetExistenciaProducto(int producto_id, int almacen_id, int localidad_id = -1) =>
            GetExistenciaProducto(producto_id).Where(e => (almacen_id == -1 || e.AlmacenID == almacen_id) && (localidad_id == -1 || e.LocalidadID == localidad_id)).ToList();
        public static List<Existencia> GetExistenciaAlmacen(int almacen_id) =>
            GetExistencias().Where(e => e.AlmacenID == almacen_id).ToList();
        public static List<Existencia> GetExistenciaLocalidad(int localidad_id) =>
            GetExistencias().Where(e => e.LocalidadID == localidad_id).ToList();
        #endregion

        #region Implement IExistencia
        public void AddMovimiento(ASInventarios.TipoMovimientoExistencia tipo, string origen, string origenReferencia, double cantidad, string username)
        {
            ExistenciaMovimiento.AddMovimiento(
                ID,
                tipo,
                origen,
                origenReferencia,
                cantidad,
                Cantidad,
                username);
        }
        #endregion
    }
}
