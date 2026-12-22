using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class FacturaDetalle : ASEObject
    {
        #region Private Fields
        private int _factura_id;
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
        private string _claveprodserv;
        private string _claveunidad;
        private double _iva_porc;
        private double _isr_porc;
        private double _ieps_porc;
        private double _iva;
        private double _ieps;
        private double _ret_iva;
        private double _ret_isr;
        private double _ret_ieps;
        private double _impuestos_trasladados;
        private double _impuestos_retenidos;
        private string _objeto_imp;
        private bool _es_nota;
        private string _orden_compra;
        private double _gasto;

        private bool _aplicar_inventario;
        private bool _inventario_procesado;
        private int _salida_detalle_id;
        private bool _costos_generados;

        private Factura _factura;
        private Producto _producto;
        private ProductoConfigCFDI _productoConfigCfdi;

        private SalidaDetalle _salidaDetalle;
        #endregion

        #region Public Properties
        public int FacturaID
        {
            get => _factura_id;
            set => _factura_id = value;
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
        public string ClaveProdServ
        {
            get => _claveprodserv;
            set => _claveprodserv = value;
        }
        public string ClaveUnidad
        {
            get => _claveunidad;
            set => _claveunidad = value;
        }
        public double IVAPorc
        {
            get => _iva_porc;
            private set => _iva_porc = value;
        }
        public double ISRPorc
        {
            get => _isr_porc;
            private set => _isr_porc = value;
        }
        public double IEPSPorc
        {
            get => _ieps_porc;
            private set => _ieps_porc = value;
        }
        public double RetIVAPorc
        {
            get => Math.Round(RetIVA / Total, 6);
        }
        public double IVA
        {
            get => _iva;
            private set => _iva = value;
        }
        public double IEPS
        {
            get => _ieps;
            private set => _ieps = value;
        }
        public double RetIVA
        {
            get => _ret_iva;
            private set => _ret_iva = value;
        }
        public double RetISR
        {
            get => _ret_isr;
            private set => _ret_isr = value;
        }
        public double RetIEPS
        {
            get => _ret_ieps;
            private set => _ret_ieps = value;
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
        public bool IEPSAplicar
        {
            get => (ProductoConfigCFDI?.IEPSAplicar).GetValueOrDefault();
        }
        public bool IEPSExento
        {
            get => (ProductoConfigCFDI?.IEPSExento).GetValueOrDefault();
        }
        public bool IEPSCuota
        {
            get => (ProductoConfigCFDI?.IEPSCuota).GetValueOrDefault();
        }
        public bool IEPSDesglosado
        {
            get => (ProductoConfigCFDI?.IEPSDesglosado).GetValueOrDefault();
        }
        public double ImpuestosTrasladados
        {
            get => _impuestos_trasladados;
            private set => _impuestos_trasladados = value;
        }
        public double ImpuestosRetenidos
        {
            get => _impuestos_retenidos;
            private set => _impuestos_retenidos = value;
        }
        public string ObjetoImp
        {
            get => _objeto_imp;
            set => _objeto_imp = value;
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
            internal set => _inventario_procesado = value;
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

        public Factura Factura
        {
            get
            {
                if (_factura == null)
                    _factura = new Factura(ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.None);
                if (_factura_id != -1 && _factura.NotSet)
                    _factura.Read(_factura_id);
                return _factura;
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
        public FacturaDetalle() : base() { }
        public FacturaDetalle(int id) : base(id) { }
        public FacturaDetalle(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_factura_detalle";
            objName = "FacturaDetalle";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(factura_id, producto_id, codigo, concepto, cantidad, precio_unitario, descuento, unidad_medida_id, unidad_medida, claveprodserv, claveunidad,
                    iva_porc, isr_porc, ieps_porc, iva, ieps, ret_iva, ret_isr, ret_ieps, objeto_imp, es_nota, orden_compra,
                    aplicar_inventario, inventario_procesado, salida_detalle_id, gasto, costos_generados)
                VALUES(@factura_id, @producto_id, @codigo, @concepto, @cantidad, @precio_unitario, @descuento, @unidad_medida_id, @unidad_medida, @claveprodserv, @claveunidad,
                    @iva_porc, @isr_porc, @ieps_porc, @iva, @ieps, @ret_iva, @ret_isr, @ret_ieps, @objeto_imp, @es_nota, @orden_compra,
                    @aplicar_inventario, @inventario_procesado, @salida_detalle_id, @gasto, @costos_generados)";
            sqlUpdate = "UPDATE " + tblName + @" 
                SET producto_id=@producto_id, codigo=@codigo, concepto=@concepto, cantidad=@cantidad, precio_unitario=@precio_unitario, descuento=@descuento, unidad_medida_id=@unidad_medida_id, unidad_medida=@unidad_medida, claveprodserv=@claveprodserv, claveunidad=@claveunidad,
                    iva_porc=@iva_porc, isr_porc=@isr_porc, ieps_porc=@ieps_porc, iva=@iva, ieps=@ieps, ret_iva=@ret_iva, ret_isr=@ret_isr, ret_ieps=@ret_ieps, objeto_imp=@objeto_imp, orden_compra=@orden_compra,
                    aplicar_inventario=@aplicar_inventario, inventario_procesado=@inventario_procesado, salida_detalle_id=@salida_detalle_id, gasto=@gasto, costos_generados=@costos_generados
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _factura_id = -1;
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
            _claveprodserv = null;
            _claveunidad = null;
            _iva_porc = 0;
            _isr_porc = 0;
            _ieps_porc = 0;
            _iva = 0;
            _ieps = 0;
            _ret_iva = 0;
            _ret_isr = 0;
            _ret_ieps = 0;
            _impuestos_trasladados = 0;
            _impuestos_retenidos = 0;
            _objeto_imp = null;
            _es_nota = false;
            _orden_compra = null;
            _gasto = 0;

            _aplicar_inventario = false;
            _inventario_procesado = false;
            _salida_detalle_id = -1;
            _costos_generados = false;

            _factura = new Factura(ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.None);
            _producto = new Producto();
            _productoConfigCfdi = null;

            _salidaDetalle = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("factura_id", _factura_id);
            record.AddColumn("producto_id", _producto_id, -1);
            record.AddColumn("codigo", _codigo);
            record.AddColumn("concepto", _concepto);
            record.AddColumn("cantidad", _cantidad);
            record.AddColumn("precio_unitario", _precio_unitario);
            record.AddColumn("descuento", _descuento);
            record.AddColumn("unidad_medida_id", _unidad_medida_id, -1);
            record.AddColumn("unidad_medida", _unidad_medida);
            record.AddColumn("claveprodserv", _claveprodserv);
            record.AddColumn("claveunidad", _claveunidad);
            record.AddColumn("iva_porc", _iva_porc);
            record.AddColumn("isr_porc", _isr_porc);
            record.AddColumn("ieps_porc", _ieps_porc);
            record.AddColumn("iva", _iva);
            record.AddColumn("ieps", _ieps);
            record.AddColumn("ret_iva", _ret_iva);
            record.AddColumn("ret_isr", _ret_isr);
            record.AddColumn("ret_ieps", _ret_ieps);
            record.AddColumn("objeto_imp", _objeto_imp);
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
                    case "factura_id": _factura_id = field.ValueInt32(); break;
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
                    case "claveprodserv": _claveprodserv = field.ValueString(); break;
                    case "claveunidad": _claveunidad = field.ValueString(); break;
                    case "iva_porc": _iva_porc = field.ValueDouble(); break;
                    case "isr_porc": _isr_porc = field.ValueDouble(); break;
                    case "ieps_porc": _ieps_porc = field.ValueDouble(); break;
                    case "iva": _iva = field.ValueDouble(); break;
                    case "ieps": _ieps = field.ValueDouble(); break;
                    case "ret_iva": _ret_iva = field.ValueDouble(); break;
                    case "ret_isr": _ret_isr = field.ValueDouble(); break;
                    case "ret_ieps": _ret_ieps = field.ValueDouble(); break;
                    case "impuestos_trasladados": _impuestos_trasladados = field.ValueDouble(); break;
                    case "impuestos_retenidos": _impuestos_retenidos = field.ValueDouble(); break;
                    case "objeto_imp": _objeto_imp = field.ValueString(); break;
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
            _factura.Fill(ASDatabase.GetRowsWithPrefix(record, "f_"));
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
            if (!EsNota && Factura.EsEditable)
                Factura.CalcularTotales();
        }

        public static void Delete(int id, bool noEsCfdi = false)
        {
            FacturaDetalle obj = new FacturaDetalle(id);
            Delete(id, obj.sqlDelete, obj.objName);

            if (noEsCfdi)
                obj.Factura.NoEsCFDI = true;
            if (!obj.EsNota)
                obj.Factura.CalcularTotales();
        }
        #endregion

        #region Private Methods
        private void CalcularImpuestos()
        {
            bool IEPSCuota, prodNoAplicarEstimulo;
            double IVARetPorc, ISRRetPorc, IEPSRetPorc;
            EmpresaDatosFiscales datosFiscales;
            CatClaveProdServDB catClaveProdServ;

            if (EsNota)
                return;

            prodNoAplicarEstimulo = false;

            // Obtener porcentajes de impuestos de datos fiscales por empresa
            datosFiscales = Factura.Empresa.DatosFiscales();
            IVAPorc = datosFiscales.IVAPorc;
            ISRPorc = datosFiscales.RetISRPorc;
            IEPSPorc = ProductoID == -1 || !IEPSAplicar || IEPSExento ? 0 : ProductoConfigCFDI.IEPSPorc;
            IEPSCuota = ProductoID != -1 && IEPSAplicar && ProductoConfigCFDI.IEPSCuota;

            // Obtener porcentaje de IVA a aplicar por producto o cliente
            if (!IVAAplicar || IVAGravado || IVAExento ||
                !Factura.Cliente.IVAAplicar || Factura.Cliente.IVAGravado || Factura.Cliente.IVAExento)
                IVAPorc = 0;
            else if (ProductoID != -1 && ProductoConfigCFDI.IVAPorc > 0)
                IVAPorc = ProductoConfigCFDI.IVAPorc;
            // Validar si el producto/servicio aplica o no el estímulo fiscal
            else if (datosFiscales.EstimuloFronterizo && !string.IsNullOrEmpty(ClaveProdServ))
            {
                catClaveProdServ = CatClaveProdServDB.GetList(false).FirstOrDefault(c => c.Clave == ClaveProdServ);
                if (catClaveProdServ != null && !catClaveProdServ.Estimulo)
                {
                    IVAPorc = datosFiscales.IVA;
                    prodNoAplicarEstimulo = true;
                }
            }
            // Validar si TAX exempt
            if (Factura.TaxExempt)
                IVAPorc = 0;

            // Calcular porcentajes de retenciones
            IVARetPorc = datosFiscales.RetIVA && Factura.Cliente.TipoPersona == "M" ? (datosFiscales.RetIVAPorc > 0 && !prodNoAplicarEstimulo ? datosFiscales.RetIVAPorc : IVAPorc * 2 / 3) : 0;
            ISRRetPorc = datosFiscales.RetISR && Factura.Cliente.TipoPersona == "M" ? datosFiscales.RetISRPorc : 0;
            IEPSRetPorc = datosFiscales.RetIEPS && Factura.Cliente.TipoPersona == "M" ? 0 /*datosFiscales.RetIEPSPorc*/ : 0;

            // Obtener porcentaje de retención de IVA a aplicar por producto
            if (ProductoID != -1 && ProductoConfigCFDI.RetIVAPorc > 0)
                IVARetPorc = ProductoConfigCFDI.RetIVAPorc;

            // Calcular impuestos
            IEPS = (!IEPSCuota ? (Cantidad * PrecioUnitario - Descuento) : Cantidad) * IEPSPorc;
            IVA = ((Cantidad * PrecioUnitario - Descuento) + IEPS) * IVAPorc;
            RetIVA = ((Cantidad * PrecioUnitario - Descuento) + IEPS) * IVARetPorc;
            RetISR = (Cantidad * PrecioUnitario - Descuento) * ISRRetPorc;
            RetIEPS = (Cantidad * PrecioUnitario - Descuento) * IEPSRetPorc;

            // Totales de impuestos
            ImpuestosTrasladados = IVA + IEPS;
            ImpuestosRetenidos = RetIVA + RetISR + RetIEPS;

            // Determinar el valor de ObjetoImp
            if (ImpuestosTrasladados + ImpuestosRetenidos == 0 ||
                (!IVAAplicar || !Factura.Cliente.IVAAplicar) &&
                !IEPSAplicar &&
                ISRPorc == 0)
                ObjetoImp = "01";
            else if (IEPSAplicar && !IEPSDesglosado)
                ObjetoImp = "03";
            else
                ObjetoImp = "02";
        }
        #endregion

        #region Public Methods
        public static List<FacturaDetalle> GetListByFacturaID(int facturaId)
        {
            string sql;
            FacturaDetalle item;
            List<FacturaDetalle> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<FacturaDetalle>();
            sql = @"SELECT * FROM " + new FacturaDetalle().tblName + " WHERE factura_id=@factura_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("factura_id", facturaId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new FacturaDetalle();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new FacturaDetalle().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
