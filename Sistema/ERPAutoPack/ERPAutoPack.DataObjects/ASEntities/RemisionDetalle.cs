using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class RemisionDetalle : ASEObject
    {
        #region Private Fields
        private int _remision_id;
        private int _producto_id;
        private string _codigo;
        private string _concepto;
        private double _cantidad;
        private double _precio_unitario;
        private double _importe;
        private double _descuento;
        private double _total;
        private int _unidad_medida_id;
        private string _unidad_medida;
        private double _impuesto_porc;
        private double _impuesto;
        private bool _es_nota;
        private string _orden_compra;
        private double _gasto;

        private bool _aplicar_inventario;
        private bool _inventario_procesado;
        private int _salida_detalle_id;
        private bool _costos_generados;

        private Remision _remision;
        private Producto _producto;
        private ProductoConfigCFDI _productoConfigCfdi;
        private UnidadMedida _unidadMedida;

        private SalidaDetalle _salidaDetalle;
        #endregion

        #region Public Properties
        public int RemisionID
        {
            get => _remision_id;
            set => _remision_id = value;
        }
        public int ProductoID
        {
            get => _producto_id;
            set => _producto_id = value;
        }
        public string Codigo
        {
            get => _codigo;
            set => _codigo = value;
        }
        public string Concepto
        {
            get => _concepto;
            set => _concepto = value;
        }
        public double Cantidad
        {
            get => _cantidad;
            set => _cantidad = value;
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
        public double Descuento
        {
            get => _descuento;
            set => _descuento = value;
        }
        public double Total
        {
            get => _total;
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
        public double ImpuestoPorc
        {
            get => _impuesto_porc;
            private set => _impuesto_porc = value;
        }
        public double Impuesto
        {
            get => _impuesto;
            private set => _impuesto = value;
        }
        public bool IVAAplicar
        {
            get => (ProductoConfigCFDI?.IVAAplicar).GetValueOrDefault(true);
        }
        public bool IVAGravado
        {
            get => (ProductoConfigCFDI?.IVAGravado).GetValueOrDefault();
        }
        public bool IVAExento
        {
            get => (ProductoConfigCFDI?.IVAExento).GetValueOrDefault();
        }
        public bool EsNota
        {
            get => _es_nota;
            set => _es_nota = value;
        }
        public string OrdenCompra
        {
            get => _orden_compra;
            set => _orden_compra = value;
        }
        public bool TieneOrdenCompra => !string.IsNullOrWhiteSpace(_orden_compra);
        public double Gasto
        {
            get => _gasto;
            set => _gasto = value;
        }

        public bool AplicarInventario
        {
            get => _aplicar_inventario;
            set => _aplicar_inventario = value;
        }
        public bool InventarioProcesado
        {
            get => _inventario_procesado;
            set => _inventario_procesado = value;
        }
        public int SalidaDetalleID
        {
            get => _salida_detalle_id;
            set => _salida_detalle_id = value;
        }
        public bool CostosGenerados
        {
            get => _costos_generados;
            internal set => _costos_generados = value;
        }

        public Remision Remision
        {
            get
            {
                if (_remision == null)
                    _remision = new Remision();
                if (_remision_id != -1 && _remision.NotSet)
                    _remision.Read(_remision_id);
                return _remision;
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
        public ProductoConfigCFDI ProductoConfigCFDI
        {
            get
            {
                if (_productoConfigCfdi == null && _producto_id != -1)
                    _productoConfigCfdi = Producto.ConfigCFDI();
                return _productoConfigCfdi;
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
        public RemisionDetalle() : base() { }
        public RemisionDetalle(int id) : base(id) { }
        public RemisionDetalle(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_remision_detalle";
            objName = "RemisionDetalle";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(remision_id, producto_id, codigo, concepto, cantidad, precio_unitario, descuento, unidad_medida_id, unidad_medida, 
                    impuesto_porc, impuesto, es_nota, orden_compra, gasto, aplicar_inventario)
                VALUES(@remision_id, @producto_id, @codigo, @concepto, @cantidad, @precio_unitario, @descuento, @unidad_medida_id, @unidad_medida, 
                    @impuesto_porc, @impuesto, @es_nota, @orden_compra, @gasto, @aplicar_inventario)";
            sqlUpdate = "UPDATE " + tblName + @" 
                SET producto_id=@producto_id, codigo=@codigo, concepto=@concepto, cantidad=@cantidad, precio_unitario=@precio_unitario, descuento=@descuento,
                    unidad_medida_id=@unidad_medida_id, unidad_medida=@unidad_medida,
                    impuesto_porc=@impuesto_porc, impuesto=@impuesto, orden_compra=@orden_compra,
                    gasto=@gasto, aplicar_inventario=@aplicar_inventario, inventario_procesado=@inventario_procesado, salida_detalle_id=@salida_detalle_id, costos_generados=@costos_generados
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _remision_id = -1;
            _producto_id = -1;
            _codigo = null;
            _concepto = null;
            _cantidad = 0;
            _precio_unitario = 0;
            _importe = 0;
            _descuento = 0;
            _total = 0;
            _unidad_medida_id = -1;
            _unidad_medida = null;
            _impuesto_porc = 0;
            _impuesto = 0;
            _es_nota = false;
            _orden_compra = null;
            _gasto = 0;

            _aplicar_inventario = false;
            _inventario_procesado = false;
            _salida_detalle_id = -1;
            _costos_generados = false;

            _remision = new Remision();
            _producto = new Producto();
            _productoConfigCfdi = null;
            _unidadMedida = null;

            _salidaDetalle = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("remision_id", _remision_id);
            record.AddColumn("producto_id", _producto_id, -1);
            record.AddColumn("codigo", _codigo);
            record.AddColumn("concepto", _concepto);
            record.AddColumn("cantidad", _cantidad);
            record.AddColumn("precio_unitario", _precio_unitario);
            record.AddColumn("descuento", _descuento);
            record.AddColumn("unidad_medida_id", _unidad_medida_id, -1);
            record.AddColumn("unidad_medida", _unidad_medida);
            record.AddColumn("impuesto_porc", _impuesto_porc);
            record.AddColumn("impuesto", _impuesto);
            record.AddColumn("es_nota", _es_nota);
            record.AddColumn("orden_compra", _orden_compra);
            record.AddColumn("gasto", _gasto);

            record.AddColumn("aplicar_inventario", _aplicar_inventario);
            record.AddColumn("inventario_procesado", _inventario_procesado);
            record.AddColumn("salida_detalle_id", _salida_detalle_id, -1);
            record.AddColumn("costos_generados", _costos_generados);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "remision_id": _remision_id = field.ValueInt32(); break;
                    case "producto_id": _producto_id = field.ValueInt32(-1); break;
                    case "codigo": _codigo = field.ValueString(); break;
                    case "concepto": _concepto = field.ValueString(); break;
                    case "cantidad": _cantidad = field.ValueDouble(); break;
                    case "precio_unitario": _precio_unitario = field.ValueDouble(); break;
                    case "importe": _importe = field.ValueDouble(); break;
                    case "descuento": _descuento = field.ValueDouble(); break;
                    case "total": _total = field.ValueDouble(); break;
                    case "unidad_medida_id": _unidad_medida_id = field.ValueInt32(-1); break;
                    case "unidad_medida": _unidad_medida = field.ValueString(); break;
                    case "impuesto_porc": _impuesto_porc = field.ValueDouble(); break;
                    case "impuesto": _impuesto = field.ValueDouble(); break;
                    case "es_nota": _es_nota = field.ValueBoolean(); break;
                    case "orden_compra": _orden_compra = field.ValueString(); break;
                    case "gasto": _gasto = field.ValueDouble(); break;

                    case "aplicar_inventario": _aplicar_inventario = field.ValueBoolean(); break;
                    case "inventario_procesado": _inventario_procesado = field.ValueBoolean(); break;
                    case "salida_detalle_id": _salida_detalle_id = field.ValueInt32(-1); break;
                    case "costos_generados": _costos_generados = field.ValueBoolean(); break;
                    default: break;
                }
            }
            _remision.Fill(ASDatabase.GetRowsWithPrefix(record, "f_"));
            _producto.Fill(ASDatabase.GetRowsWithPrefix(record, "p_"));
        }

        protected override bool BeforeSave()
        {
            if (AplicarInventario &&
                UnidadMedidaID != Producto.UnidadMedidaEntradaID && UnidadMedidaID != Producto.UnidadMedidaSalidaID &&
                !Producto.UnidadesMedida.Any(pum => pum.UnidadMedidaID == UnidadMedidaID))
                throw new ASSafeMessageException("Unidad de medida seleccionada no válida para el producto seleccionado");

            if (!EsNota)
                CalcularImpuestos();

            return base.BeforeSave();
        }

        protected override void AfterSave()
        {
            if (!EsNota && !Remision.Guardado && !Remision.Cancelado)
                Remision.CalcularTotales();
        }

        public static void Delete(int id)
        {
            RemisionDetalle obj = new RemisionDetalle(id);
            Delete(id, obj.sqlDelete, obj.objName);

            if (!obj.EsNota)
                obj.Remision.CalcularTotales();
        }
        #endregion

        #region Private Methods
        private void CalcularImpuestos()
        {
            double IVARetPorc;
            EmpresaDatosFiscales datosFiscales;

            if (EsNota)
                return;

            // Obtener porcentajes de impuestos de datos fiscales por empresa
            datosFiscales = Remision.Empresa.DatosFiscales();
            ImpuestoPorc = datosFiscales.IVAPorc;

            // Obtener porcentaje de IVA a aplicar por producto o cliente
            if (!IVAAplicar || IVAGravado || IVAExento ||
                !Remision.Cliente.IVAAplicar || Remision.Cliente.IVAGravado || Remision.Cliente.IVAExento)
                ImpuestoPorc = 0;
            else if (ProductoID != -1 && ProductoConfigCFDI.IVAPorc > 0)
                ImpuestoPorc = ProductoConfigCFDI.IVAPorc;

            // Calcular porcentajes de retenciones
            IVARetPorc = datosFiscales.RetIVA && Remision.Cliente.TipoPersona == "M" ? (datosFiscales.RetIVAPorc > 0 ? datosFiscales.RetIVAPorc : ImpuestoPorc * 2 / 3) : 0;

            // Obtener porcentaje de retención de IVA a aplicar por producto
            if (ProductoID != -1 && ProductoConfigCFDI.RetIVAPorc > 0)
                IVARetPorc = ProductoConfigCFDI.RetIVAPorc;

            // Calcular impuestos
            Impuesto = (Cantidad * PrecioUnitario - Descuento) * ImpuestoPorc;
        }
        #endregion

        #region Public Methods
        public static List<RemisionDetalle> GetListByRemisionID(int remisionId)
        {
            string sql;
            RemisionDetalle item;
            List<RemisionDetalle> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<RemisionDetalle>();
            sql = @"SELECT * FROM " + new RemisionDetalle().tblName + " WHERE remision_id=@remision_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("remision_id", remisionId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new RemisionDetalle();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new RemisionDetalle().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
