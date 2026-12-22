using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class OrdenCompraDetalle : ASEObject
    {
        #region Private Fields
        private int _orden_compra_id;
        private int _sort;
        private int _producto_id;
        private string _concepto;
        private string _codigo_proveedor;
        private double _cantidad;
        private int _unidad_medida_id;
        private string _unidad_medida;
        private double _precio_unitario;
        private double _total;
        private bool _es_nota;
        private bool _aplicar_inventario;
        private double _cantidad_recibida;
        private bool _recibido;

        private OrdenCompra _ordenCompra;
        private Producto _producto;
        private UnidadMedida _unidadMedida;
        #endregion

        #region Public Properties
        public int OrdenCompraID
        {
            get => _orden_compra_id;
            set => _orden_compra_id = value;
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
        public string CodigoProveedor
        {
            get => _codigo_proveedor;
            set => _codigo_proveedor = value;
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
        public double Total
        {
            get => _total;
        }
        public bool EsNota
        {
            get => _es_nota;
            set => _es_nota = value;
        }
        public bool AplicarInventario
        {
            get => _aplicar_inventario;
            set => _aplicar_inventario = value;
        }
        public double CantidadRecibida
        {
            get => _cantidad_recibida;
            private set => _cantidad_recibida = value;
        }
        public double CantidadPorRecibir => Cantidad - CantidadRecibida;
        public bool Recibido
        {
            get => _recibido;
            private set => _recibido = value;
        }
        public bool RecibidoParcial => !Recibido && CantidadRecibida > 0;

        public OrdenCompra OrdenCompra
        {
            get
            {
                if (_ordenCompra == null)
                    _ordenCompra = new OrdenCompra();
                if (_orden_compra_id != -1 && _ordenCompra.NotSet)
                    _ordenCompra.Read(_orden_compra_id);
                return _ordenCompra;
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
        public OrdenCompraDetalle() : base() { }
        public OrdenCompraDetalle(int id) : base(id) { }
        public OrdenCompraDetalle(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_orden_compra_detalle";
            objName = "OrdenCompraDetalle";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(orden_compra_id, sort, producto_id, concepto, codigo_proveedor, cantidad, unidad_medida_id, unidad_medida,
                    precio_unitario, es_nota, aplicar_inventario)
                VALUES (@orden_compra_id, @sort, @producto_id, @concepto, @codigo_proveedor, @cantidad, @unidad_medida_id, @unidad_medida,
                    @precio_unitario, @es_nota, @aplicar_inventario)";
            sqlUpdate = "UPDATE " + tblName + @"
                SET sort=@sort, producto_id=@producto_id, concepto=@concepto, codigo_proveedor=@codigo_proveedor, cantidad=@cantidad, unidad_medida_id=@unidad_medida_id, unidad_medida=@unidad_medida,
                    precio_unitario=@precio_unitario, aplicar_inventario=@aplicar_inventario, cantidad_recibida=@cantidad_recibida, recibido=@recibido
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _orden_compra_id = -1;
            _sort = 0;
            _producto_id = -1;
            _concepto = null;
            _codigo_proveedor = null;
            _cantidad = 0;
            _unidad_medida_id = -1;
            _unidad_medida = null;
            _precio_unitario = 0;
            _total = 0;
            _es_nota = false;
            _aplicar_inventario = false;
            _cantidad_recibida = 0;
            _recibido = false;

            _ordenCompra = null;
            _producto = null;
            _unidadMedida = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            if (IsNew)
                _sort = OrdenCompra.GetSigSortDetalle(_orden_compra_id);

            record.AddColumn("orden_compra_id", _orden_compra_id);
            record.AddColumn("sort", _sort);
            record.AddColumn("producto_id", _producto_id, -1);
            record.AddColumn("concepto", _concepto);
            record.AddColumn("codigo_proveedor", _codigo_proveedor);
            record.AddColumn("cantidad", _cantidad);
            record.AddColumn("unidad_medida_id", _unidad_medida_id, -1);
            record.AddColumn("unidad_medida", _unidad_medida);
            record.AddColumn("precio_unitario", _precio_unitario);
            record.AddColumn("es_nota", _es_nota);
            record.AddColumn("aplicar_inventario", _aplicar_inventario);
            record.AddColumn("cantidad_recibida", _cantidad_recibida);
            record.AddColumn("recibido", _recibido);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "orden_compra_id": _orden_compra_id = field.ValueInt32(); break;
                    case "sort": _sort = field.ValueInt32(); break;
                    case "producto_id": _producto_id = field.ValueInt32(-1); break;
                    case "concepto": _concepto = field.ValueString(); break;
                    case "codigo_proveedor": _codigo_proveedor = field.ValueString(); break;
                    case "cantidad": _cantidad = field.ValueDouble(); break;
                    case "unidad_medida_id": _unidad_medida_id = field.ValueInt32(-1); break;
                    case "unidad_medida": _unidad_medida = field.ValueString(); break;
                    case "precio_unitario": _precio_unitario = field.ValueDouble(); break;
                    case "total": _total = field.ValueDouble(); break;
                    case "es_nota": _es_nota = field.ValueBoolean(); break;
                    case "aplicar_inventario": _aplicar_inventario = field.ValueBoolean(); break;
                    case "cantidad_recibida": _cantidad_recibida = field.ValueDouble(); break;
                    case "recibido": _recibido = field.ValueBoolean(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            if (AplicarInventario &&
                UnidadMedidaID != Producto.UnidadMedidaEntradaID && UnidadMedidaID != Producto.UnidadMedidaSalidaID &&
                !Producto.UnidadesMedida.Any(pum => pum.UnidadMedidaID == UnidadMedidaID))
                throw new ASSafeMessageException("Unidad de medida seleccionada no válida para el producto seleccionado");


            return base.BeforeSave();
        }

        protected override void AfterSave()
        {
            OrdenCompra.CalcularTotales();
        }

        public static void Delete(int id)
        {
            OrdenCompraDetalle obj = new OrdenCompraDetalle(id);
            Delete(id, obj.sqlDelete, obj.objName);
            obj.OrdenCompra.CalcularTotales();
        }
        #endregion

        #region Private Methods
        internal string TblName => tblName;
        #endregion

        #region Public Methods
        public static List<OrdenCompraDetalle> GetListByOrdenCompraID(int ordenCompraId)
        {
            string sql;
            OrdenCompraDetalle item;
            List<OrdenCompraDetalle> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<OrdenCompraDetalle>();
            sql = @"SELECT * FROM " + new OrdenCompraDetalle().tblName + " WHERE orden_compra_id=@orden_compra_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("orden_compra_id", ordenCompraId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new OrdenCompraDetalle();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new OrdenCompraDetalle().objName + " list");
            }

            return itemList;
        }

        public void RecibirCantidad(double cantidadRecibida, bool validarRecibido = true)
        {
            CantidadRecibida += cantidadRecibida;
            if (CantidadRecibida > Cantidad)
                CantidadRecibida = Cantidad;
            else if (CantidadRecibida < 0)
                CantidadRecibida = 0;
            Recibido = Cantidad == CantidadRecibida;
            Save();

            if (validarRecibido && Recibido)
                OrdenCompra.ValidarRecibido();
        }

        public void SubirOrden()
        {
            _sort -= 15;
            Save();
            OrdenCompra.SortDetalle(_orden_compra_id);
        }
        public void BajarOrden()
        {
            _sort += 15;
            Save();
            OrdenCompra.SortDetalle(_orden_compra_id);
        }
        public void IntercambiarOrden(OrdenCompraDetalle ordenCompraDetalleDestino)
        {
            int orden_tmp;

            orden_tmp = _sort;
            _sort = ordenCompraDetalleDestino._sort;
            ordenCompraDetalleDestino._sort = orden_tmp;
            Save();
            ordenCompraDetalleDestino.Save();
        }
        #endregion
    }
}
