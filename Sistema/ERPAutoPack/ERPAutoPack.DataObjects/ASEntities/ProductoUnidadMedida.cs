using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ProductoUnidadMedida : ASEObject
    {
        #region Private Fields
        private int _producto_id;
        private int _unidad_medida_id;
        private double _factor;
        private string _display_name;
        private bool _invertido;

        private Producto _producto;
        private UnidadMedida _unidadMedida;
        #endregion

        #region Public Properties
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
        public double Factor
        {
            get => _factor;
            set => _factor = value;
        }
        public string DisplayName
        {
            get => _display_name;
            set => _display_name = value;
        }
        public string DisplayNameAllways => string.IsNullOrEmpty(DisplayName) ? UnidadMedida.Abreviacion : DisplayName;
        public bool Invertido
        {
            get => _invertido;
            set => _invertido = value;
        }
        public string Descripcion =>
            !Invertido ? 
            string.Format("1 {0} = {1} {2}", Producto.UnidadMedidaSalida.Abreviacion, Factor, UnidadMedida.Abreviacion) :
            string.Format("1 {0} = {1} {2}", UnidadMedida.Abreviacion, Factor, Producto.UnidadMedidaSalida.Abreviacion);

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
        #endregion

        #region Constructors
        public ProductoUnidadMedida() : base() { }
        public ProductoUnidadMedida(int id) : base(id) { }
        public ProductoUnidadMedida(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_producto_unidades_medida";
            objName = "ProductoUnidadMedida";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(producto_id, unidad_medida_id, factor, display_name, invertido) 
                VALUES (@producto_id, @unidad_medida_id, @factor, @display_name, @invertido)";
            sqlUpdate = "UPDATE " + tblName + @" SET unidad_medida_id=@unidad_medida_id, factor=@factor, display_name=@display_name, invertido=@invertido
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _producto_id = -1;
            _unidad_medida_id = -1;
            _factor = 1;
            _display_name = null;
            _invertido = false;

            _producto = null;
            _unidadMedida = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("producto_id", _producto_id);
            record.AddColumn("unidad_medida_id", _unidad_medida_id);
            record.AddColumn("factor", _factor);
            record.AddColumn("display_name", _display_name);
            record.AddColumn("invertido", _invertido);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "producto_id": _producto_id = field.ValueInt32(); break;
                    case "unidad_medida_id": _unidad_medida_id = field.ValueInt32(); break;
                    case "factor": _factor = field.ValueDouble(); break;
                    case "display_name": _display_name = field.ValueString(); break;
                    case "invertido": _invertido = field.ValueBoolean(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ProductoUnidadMedida obj = new ProductoUnidadMedida();
            Delete(id, obj.sqlDelete, obj.objName);
        }

        protected override bool BeforeSave()
        {
            if (Producto.UnidadMedidaEntradaID == UnidadMedidaID || Producto.UnidadMedidaSalidaID == UnidadMedidaID ||
                Producto.UnidadesMedida.Any(pum => pum.ID != ID && pum.UnidadMedidaID == UnidadMedidaID))
                throw new ASSafeMessageException("Unidad de medida ya existe. No puede ser agregada");

            return base.BeforeSave();
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<ProductoUnidadMedida> GetListByProductoID(int productoId, bool addEmpty = false)
        {
            string sql;
            ProductoUnidadMedida item;
            List<ProductoUnidadMedida> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ProductoUnidadMedida>();
            sql = @"SELECT * FROM " + new ProductoUnidadMedida().tblName + " WHERE producto_id=@producto_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("producto_id", productoId));
                if (addEmpty)
                    itemList.Add(new ProductoUnidadMedida());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ProductoUnidadMedida();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ProductoUnidadMedida().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
