using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ConteoCiclicoRegistro : ASEObject
    {
        #region Private Fields
        private int _conteo_ciclico_id;
        private int _almacen_id;
        private int _localidad_id;
        private int _producto_id;
        private int _unidad_medida_id;
        private double _cantidad_actual;
        private double _cantidad_nueva;
        private bool _capturado;
        private bool _procesado;
        private int _entrada_detalle_id;
        private int _salida_detalle_id;

        private ConteoCiclico _conteoCiclico;
        private Almacen _almacen;
        private Localidad _localidad;
        private Producto _producto;
        private UnidadMedida _unidadMedida;
        private EntradaDetalle _entradaDetalle;
        private SalidaDetalle _salidaDetalle;
        #endregion

        #region Public Properties
        public int ConteoCiclicoID
        {
            get => _conteo_ciclico_id;
            set => _conteo_ciclico_id = value;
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
        public int ProductoID
        {
            get => _producto_id;
            set => _producto_id = value;
        }
        public int UnidadMedidaID
        {
            get => _unidad_medida_id;
            set => _unidad_medida_id = value;
        }
        public double CantidadActual
        {
            get => _cantidad_actual;
            set => _cantidad_actual = value;
        }
        public double CantidadNueva
        {
            get => _cantidad_nueva;
            set => _cantidad_nueva = value;
        }
        public bool Capturado
        {
            get => _capturado;
            set => _capturado = value;
        }
        public bool Procesado
        {
            get => _procesado;
            set => _procesado = value;
        }
        public int EntradaDetalleID
        {
            get => _entrada_detalle_id;
            set => _entrada_detalle_id = value;
        }
        public int SalidaDetalleID
        {
            get => _salida_detalle_id;
            set => _salida_detalle_id = value;
        }

        public ConteoCiclico ConteoCiclico
        {
            get
            {
                if (_conteoCiclico == null)
                    _conteoCiclico = new ConteoCiclico();
                if (_conteo_ciclico_id != -1 && _conteoCiclico.NotSet)
                    _conteoCiclico.Read(_conteo_ciclico_id);
                return _conteoCiclico;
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
        public EntradaDetalle EntradaDetalle
        {
            get
            {
                if (_entradaDetalle == null)
                    _entradaDetalle = new EntradaDetalle();
                if (_entrada_detalle_id != -1 && _entradaDetalle.NotSet)
                    _entradaDetalle.Read(_entrada_detalle_id);
                return _entradaDetalle;
            }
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
        #endregion

        #region Constructors
        public ConteoCiclicoRegistro() : base() { }
        public ConteoCiclicoRegistro(int id) : base(id) { }
        public ConteoCiclicoRegistro(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_conteo_ciclico_registros";
            objName = "ConteoCiclicoRegistro";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(conteo_ciclico_id, almacen_id, localidad_id, producto_id, unidad_medida_id, cantidad_actual, cantidad_nueva) 
                VALUES (@conteo_ciclico_id, @almacen_id, @localidad_id, @producto_id, @unidad_medida_id, @cantidad_actual, @cantidad_nueva)";
            sqlUpdate = "UPDATE " + tblName + @" SET cantidad_nueva=@cantidad_nueva, capturado=@capturado, procesado=@procesado,
                    entrada_detalle_id=@entrada_detalle_id, salida_detalle_id=@salida_detalle_id 
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _conteo_ciclico_id = -1;
            _almacen_id = -1;
            _localidad_id = -1;
            _producto_id = -1;
            _unidad_medida_id = -1;
            _cantidad_actual = 0;
            _cantidad_nueva = 0;
            _capturado = false;
            _procesado = false;
            _entrada_detalle_id = -1;
            _salida_detalle_id = -1;

            _conteoCiclico = null;
            _almacen = null;
            _localidad = null;
            _producto = null;
            _unidadMedida = null;
            _entradaDetalle = null;
            _salidaDetalle = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("conteo_ciclico_id", _conteo_ciclico_id);
            record.AddColumn("almacen_id", _almacen_id);
            record.AddColumn("localidad_id", _localidad_id, -1);
            record.AddColumn("producto_id", _producto_id);
            record.AddColumn("unidad_medida_id", _unidad_medida_id);
            record.AddColumn("cantidad_actual", _cantidad_actual);
            record.AddColumn("cantidad_nueva", _cantidad_nueva);
            record.AddColumn("capturado", _capturado);
            record.AddColumn("procesado", _procesado);
            record.AddColumn("entrada_detalle_id", _entrada_detalle_id, -1);
            record.AddColumn("salida_detalle_id", _salida_detalle_id, -1);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "conteo_ciclico_id": _conteo_ciclico_id = field.ValueInt32(); break;
                    case "almacen_id": _almacen_id = field.ValueInt32(); break;
                    case "localidad_id": _localidad_id = field.ValueInt32(-1); break;
                    case "producto_id": _producto_id = field.ValueInt32(); break;
                    case "unidad_medida_id": _unidad_medida_id = field.ValueInt32(); break;
                    case "cantidad_actual": _cantidad_actual = field.ValueDouble(); break;
                    case "cantidad_nueva": _cantidad_nueva = field.ValueDouble(); break;
                    case "capturado": _capturado = field.ValueBoolean(); break;
                    case "procesado": _procesado = field.ValueBoolean(); break;
                    case "entrada_detalle_id": _entrada_detalle_id = field.ValueInt32(-1); break;
                    case "salida_detalle_id": _salida_detalle_id = field.ValueInt32(-1); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ConteoCiclicoRegistro obj = new ConteoCiclicoRegistro();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<ConteoCiclicoRegistro> GetListByConteoCiclicoID(int conteoCiclicoId)
        {
            string sql;
            ConteoCiclicoRegistro item;
            List<ConteoCiclicoRegistro> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ConteoCiclicoRegistro>();
            sql = @"SELECT * FROM " + new ConteoCiclicoRegistro().tblName + " WHERE conteo_ciclico_id=@conteo_ciclico_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("conteo_ciclico_id", conteoCiclicoId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ConteoCiclicoRegistro();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ConteoCiclicoRegistro().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
