using AntaresSoft;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Gasto : ASRegistryHeaderObject
    {
        #region Private Fields
        private int _empresa_id;
        private DateTime _fecha;
        private int _numero;
        private string _concepto;
        private double _subtotal;
        private double _iva;
        private double _total;
        private int _moneda_id;
        private double _tipo_cambio;
        private double _costo_unitario;
        private double _cantidad;
        private int _cliente_id;
        private int _factura_id;
        private int _factura_detalle_id;
        private int _remision_id;
        private int _remision_detalle_id;
        private int _producto_id;
        private int _orden_compra_id;
        private int _existencia_costo_id;
        private string _factura_folio;
        private string _remision_folio;
        private string _producto_codigo;
        private string _orden_compra_folio;
        private bool _pagado;
        private bool _cancelado;
        private DateTime? _fecha_pagado;
        private DateTime? _fecha_cancelado;
        private int _cancelado_por_id;
        private int _folder_id;

        private Empresa _empresa;
        private Moneda _moneda;
        private Cliente _cliente;
        private Factura _factura;
        private FacturaDetalle _facturaDetalle;
        private Remision _remision;
        private RemisionDetalle _remisionDetalle;
        private Producto _producto;
        private OrdenCompra _ordenCompra;
        private Folder _folder;

        private int _prev_factura_id;
        private int _prev_factura_detalle_id;
        private int _prev_remision_id;
        private int _prev_remision_detalle_id;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public DateTime Fecha
        {
            get => _fecha.Date;
            set => _fecha = value.Date;
        }
        public int Numero
        {
            get => _numero;
            set => _numero = value;
        }
        public string Concepto
        {
            get => _concepto;
            set => _concepto = value;
        }
        public double Subtotal
        {
            get => _subtotal;
            set => _subtotal = value;
        }
        public double IVA
        {
            get => _iva;
            set => _iva = value;
        }
        public double Total
        {
            get => Math.Round(_total, 4);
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
        public double CostoUnitario
        {
            get => _costo_unitario;
            set => _costo_unitario = value;
        }
        public double Cantidad
        {
            get => _cantidad;
            set => _cantidad = value;
        }
        public int ClienteID
        {
            get => _cliente_id;
            set => _cliente_id = value;
        }
        public int FacturaID
        {
            get => _factura_id;
            set => _factura_id = value;
        }
        public int FacturaDetalleID
        {
            get => _factura_detalle_id;
            set => _factura_detalle_id = value;
        }
        public int RemisionID
        {
            get => _remision_id;
            set => _remision_id = value;
        }
        public int RemisionDetalleID
        {
            get => _remision_detalle_id;
            set => _remision_detalle_id = value;
        }
        public int ProductoID
        {
            get => _producto_id;
            set => _producto_id = value;
        }
        public int OrdenCompraID
        {
            get => _orden_compra_id;
            set => _orden_compra_id = value;
        }
        public int ExistenciaCostoID
        {
            get => _existencia_costo_id;
            set => _existencia_costo_id = value;
        }
        public string FacturaFolio
        {
            get => _factura_folio;
            set => _factura_folio = value;
        }
        public string RemisionFolio
        {
            get => _remision_folio;
            set => _remision_folio = value;
        }
        public string ProductoCodigo
        {
            get => _producto_codigo;
            set => _producto_codigo = value;
        }
        public string OrdenCompraFolio
        {
            get => _orden_compra_folio;
            set => _orden_compra_folio = value;
        }
        public bool Pagado
        {
            get => _pagado;
            private set => _pagado = value;
        }
        public bool Cancelado
        {
            get => _cancelado;
        }
        public DateTime? FechaPagado
        {
            get => _fecha_pagado?.Date;
            set => _fecha_pagado = value?.Date;
        }
        public DateTime? FechaCancelado
        {
            get => _fecha_cancelado;
        }
        public int CanceladoPorID
        {
            get => _cancelado_por_id;
        }
        public int FolderID
        {
            get => _folder_id;
            set => _folder_id = value;
        }

        public Empresa Empresa
        {
            get
            {
                if (_empresa == null)
                    _empresa = new Empresa();
                if (_empresa_id != -1 && _empresa.NotSet)
                    _empresa.Read(_empresa_id);
                return _empresa;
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
        public Cliente Cliente
        {
            get
            {
                if (_cliente == null)
                    _cliente = new Cliente();
                if (_cliente_id != -1 && _cliente.NotSet)
                    _cliente.Read(_cliente_id);
                return _cliente;
            }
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
        public FacturaDetalle FacturaDetalle
        {
            get
            {
                if (_facturaDetalle == null)
                    _facturaDetalle = new FacturaDetalle();
                if (_factura_detalle_id != -1 && _facturaDetalle.NotSet)
                    _facturaDetalle.Read(_factura_detalle_id);
                return _facturaDetalle;
            }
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
        public RemisionDetalle RemisionDetalle
        {
            get
            {
                if (_remisionDetalle == null)
                    _remisionDetalle = new RemisionDetalle();
                if (_remision_detalle_id != -1 && _remisionDetalle.NotSet)
                    _remisionDetalle.Read(_remision_detalle_id);
                return _remisionDetalle;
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
        public Folder Folder
        {
            get
            {
                if (_folder == null)
                    _folder = new Folder();
                if (_folder_id != -1 && _folder.ID == -1)
                    _folder.Read(_folder_id);
                return _folder;
            }
        }

        // Implement from ASRegistryHeaderObject
        public override string RegistryHeaderObjRef => Numero.ToString();
        #endregion

        #region Constructors
        public Gasto() : base() { }
        public Gasto(int id) : base(id) { }
        public Gasto(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_gastos";
            objName = "Gasto";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(registry_header_id, 
                    empresa_id, fecha, numero, concepto, subtotal, iva, moneda_id, tipo_cambio, costo_unitario, cantidad,
                    cliente_id, factura_id, factura_detalle_id, remision_id, remision_detalle_id, producto_id, orden_compra_id, existencia_costo_id,
                    factura_folio, remision_folio, producto_codigo, orden_compra_folio, folder_id)
                VALUES (@registry_header_id, 
                    @empresa_id, @fecha, @numero, @concepto, @subtotal, @iva, @moneda_id, @tipo_cambio, @costo_unitario, @cantidad,
                    @cliente_id, @factura_id, @factura_detalle_id, @remision_id, @remision_detalle_id, @producto_id, @orden_compra_id, @existencia_costo_id,
                    @factura_folio, @remision_folio, @producto_codigo, @orden_compra_folio, @folder_id)";
            sqlUpdate = "UPDATE " + tblName + @" SET 
                    fecha=@fecha, concepto=@concepto, subtotal=@subtotal, iva=@iva, moneda_id=@moneda_id, tipo_cambio=@tipo_cambio, costo_unitario=@costo_unitario, cantidad=@cantidad,
                    cliente_id=@cliente_id, factura_id=@factura_id, factura_detalle_id=@factura_detalle_id, remision_id=@remision_id, remision_detalle_id=@remision_detalle_id,
                    producto_id=@producto_id, orden_compra_id=@orden_compra_id,
                    factura_folio=@factura_folio, remision_folio=@remision_folio, producto_codigo=@producto_codigo, orden_compra_folio=@orden_compra_folio, 
                    pagado=@pagado, cancelado=@cancelado, fecha_pagado=@fecha_pagado, fecha_cancelado=@fecha_cancelado, cancelado_por_id=@cancelado_por_id, folder_id=@folder_id
                WHERE id=@id";
            base.Init();
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _fecha = DateTime.Today;
            _numero = 0;
            _concepto = null;
            _subtotal = 0;
            _iva = 0;
            _total = 0;
            _moneda_id = -1;
            _tipo_cambio = 1;
            _costo_unitario = 0;
            _cantidad = 0;
            _cliente_id = -1;
            _factura_id = -1;
            _factura_detalle_id = -1;
            _remision_id = -1;
            _remision_detalle_id = -1;
            _producto_id = -1;
            _orden_compra_id = -1;
            _existencia_costo_id = -1;
            _factura_folio = null;
            _remision_folio = null;
            _producto_codigo = null;
            _orden_compra_folio = null;
            _pagado = false;
            _cancelado = false;
            _fecha_pagado = null;
            _fecha_cancelado = null;
            _cancelado_por_id = -1;
            _folder_id = -1;

            _empresa = null;
            _moneda = null;
            _cliente = null;
            _factura = null;
            _facturaDetalle = null;
            _remision = null;
            _remisionDetalle = null;
            _producto = null;
            _ordenCompra = null;

            _prev_factura_id = -1;
            _prev_factura_detalle_id = -1;
            _prev_remision_id = -1;
            _prev_remision_detalle_id = -1;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            if (IsNew)
                _numero = GetSigFolio(EmpresaID);

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("numero", _numero);
            record.AddColumn("concepto", _concepto);
            record.AddColumn("subtotal", _subtotal);
            record.AddColumn("iva", _iva);
            record.AddColumn("moneda_id", _moneda_id);
            record.AddColumn("tipo_cambio", _tipo_cambio);
            record.AddColumn("costo_unitario", _costo_unitario);
            record.AddColumn("cantidad", _cantidad);
            record.AddColumn("cliente_id", _cliente_id, -1);
            record.AddColumn("factura_id", _factura_id, -1);
            record.AddColumn("factura_detalle_id", _factura_detalle_id, -1);
            record.AddColumn("remision_id", _remision_id, -1);
            record.AddColumn("remision_detalle_id", _remision_detalle_id, -1);
            record.AddColumn("producto_id", _producto_id, -1);
            record.AddColumn("orden_compra_id", _orden_compra_id, -1);
            record.AddColumn("existencia_costo_id", _existencia_costo_id, -1);
            record.AddColumn("factura_folio", _factura_folio);
            record.AddColumn("remision_folio", _remision_folio);
            record.AddColumn("producto_codigo", _producto_codigo);
            record.AddColumn("orden_compra_folio", _orden_compra_folio);
            record.AddColumn("pagado", _pagado);
            record.AddColumn("cancelado", _cancelado);
            record.AddColumn("fecha_pagado", _fecha_pagado);
            record.AddColumn("fecha_cancelado", _fecha_cancelado);
            record.AddColumn("cancelado_por_id", _cancelado_por_id, -1);
            record.AddColumn("folder_id", _folder_id, -1);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);

            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "numero": _numero = field.ValueInt32(); break;
                    case "concepto": _concepto = field.ValueString(); break;
                    case "subtotal": _subtotal = field.ValueDouble(); break;
                    case "iva": _iva = field.ValueDouble(); break;
                    case "total": _total = field.ValueDouble(); break;
                    case "moneda_id": _moneda_id = field.ValueInt32(); break;
                    case "tipo_cambio": _tipo_cambio = field.ValueDouble(); break;
                    case "costo_unitario": _costo_unitario = field.ValueDouble(); break;
                    case "cantidad": _cantidad = field.ValueDouble(); break;
                    case "cliente_id": _cliente_id = field.ValueInt32(-1); break;
                    case "factura_id": _factura_id = field.ValueInt32(-1); break;
                    case "factura_detalle_id": _factura_detalle_id = field.ValueInt32(-1); break;
                    case "remision_id": _remision_id = field.ValueInt32(-1); break;
                    case "remision_detalle_id": _remision_detalle_id = field.ValueInt32(-1); break;
                    case "producto_id": _producto_id = field.ValueInt32(-1); break;
                    case "orden_compra_id": _orden_compra_id = field.ValueInt32(-1); break;
                    case "existencia_costo_id": _existencia_costo_id = field.ValueInt32(-1); break;
                    case "factura_folio": _factura_folio = field.ValueString(); break;
                    case "remision_folio": _remision_folio = field.ValueString(); break;
                    case "producto_codigo": _producto_codigo = field.ValueString(); break;
                    case "orden_compra_folio": _orden_compra_folio = field.ValueString(); break;
                    case "pagado": _pagado = field.ValueBoolean(); break;
                    case "cancelado": _cancelado = field.ValueBoolean(); break;
                    case "fecha_pagado": _fecha_pagado = field.ValueDateTime(true); break;
                    case "fecha_cancelado": _fecha_cancelado = field.ValueDateTime(true); break;
                    case "cancelado_por_id": _cancelado_por_id = field.ValueInt32(-1); break;
                    case "folder_id": _folder_id = field.ValueInt32(-1); break;
                    default: break;
                }
            }

            _prev_factura_id = _factura_id;
            _prev_factura_detalle_id = _factura_detalle_id;
            _prev_remision_id = _remision_id;
            _prev_remision_detalle_id = _remision_detalle_id;
        }

        protected override bool BeforeSave()
        {
            // Validar que no se repita el código
            ValidateNotDuplicated(_empresa_id, _numero, id);

            return base.BeforeSave();
        }

        protected override void AfterSave()
        {
            CalcularTotales();

            base.AfterSave();
        }
        #endregion

        #region Private Methods
        private static void ValidateNotDuplicated(int empresaId, int numero, int? id)
        {
            Gasto gasto;

            gasto = Gasto.GetByNumero(empresaId, numero);
            if (gasto.ID != -1 && gasto.ID != id)
                throw new ASSafeMessageException(string.Format("Número de gasto ({0}) ya existe. Cambia la configuración del siguiente número de folio", numero));
        }
        private static int GetSigFolio(int empresaId) => ControlFolio.GetSigFolio(empresaId, ControlFolio.TipoFolio.Gastos, singleSerie: true);

        private void CalcularTotales()
        {
            Factura factura;
            FacturaDetalle facturaDetalle;
            Remision remision;
            RemisionDetalle remisionDetalle;

            // Actualizar costos en factura relacionada
            if (FacturaID != -1)
            {
                factura = new Factura(FacturaID);
                factura.Costo = GetFacturaGastos(FacturaID).Sum(gst => GetImporteMismaMoneda(gst, factura));
                factura.Save();
            }
            if (_prev_factura_id != -1 && _prev_factura_id != FacturaID)
            {
                {
                    factura = new Factura(_prev_factura_id);
                    factura.Costo = GetFacturaGastos(_prev_factura_id).Sum(gst => GetImporteMismaMoneda(gst, factura));
                    factura.Save();
                }
            }

            if (FacturaDetalleID != -1)
            {
                facturaDetalle = new FacturaDetalle(FacturaDetalleID);
                facturaDetalle.Gasto = GetFacturaDetalleGastos(FacturaDetalleID).Sum(gst => GetImporteMismaMoneda(gst, facturaDetalle.Factura));
                facturaDetalle.Save();
            }
            if (_prev_factura_detalle_id != -1 && _prev_factura_detalle_id != FacturaDetalleID)
            {
                {
                    facturaDetalle = new FacturaDetalle(_prev_factura_detalle_id);
                    facturaDetalle.Gasto = GetFacturaDetalleGastos(_prev_factura_detalle_id).Sum(gst => GetImporteMismaMoneda(gst, facturaDetalle.Factura));
                    facturaDetalle.Save();
                }
            }

            // Actualizar costos en remision relacionada
            if (RemisionID != -1)
            {
                remision = new Remision(RemisionID);
                remision.Costo = GetRemisionGastos(RemisionID).Sum(gst => GetImporteMismaMoneda(gst, remision));
                remision.Save();
            }
            if (_prev_remision_id != -1 && _prev_remision_id != RemisionID)
            {
                {
                    remision = new Remision(_prev_remision_id);
                    remision.Costo = GetRemisionGastos(_prev_remision_id).Sum(gst => GetImporteMismaMoneda(gst, remision));
                    remision.Save();
                }
            }

            if (RemisionDetalleID != -1)
            {
                remisionDetalle = new RemisionDetalle(RemisionDetalleID);
                remisionDetalle.Gasto = GetRemisionDetalleGastos(RemisionDetalleID).Sum(gst => GetImporteMismaMoneda(gst, remisionDetalle.Remision));
                remisionDetalle.Save();
            }
            if (_prev_remision_detalle_id != -1 && _prev_remision_detalle_id != RemisionDetalleID)
            {
                {
                    remisionDetalle = new RemisionDetalle(_prev_remision_detalle_id);
                    remisionDetalle.Gasto = GetRemisionDetalleGastos(_prev_remision_detalle_id).Sum(gst => GetImporteMismaMoneda(gst, remisionDetalle.Remision));
                    remisionDetalle.Save();
                }
            }
        }
        private static double GetImporteMismaMoneda(Gasto gasto, Factura factura) =>
            gasto.MonedaID == factura.MonedaID ? gasto.Subtotal : gasto.Subtotal * gasto.TipoCambio / factura.TipoCambio;
        private static double GetImporteMismaMoneda(Gasto gasto, Remision remision) =>
            gasto.MonedaID == remision.MonedaID ? gasto.Subtotal : gasto.Subtotal * gasto.TipoCambio / remision.TipoCambio;
        #endregion

        #region Public Methods
        public static List<Gasto> GetList(int empresaId, bool incluirCancelados = false, bool addEmpty = false)
        {
            string sql;
            Gasto item;
            List<Gasto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Gasto>();
            sql = @"SELECT * FROM " + new Gasto().tblName + " WHERE empresa_id=@empresa_id AND borrado=0" +
                (!incluirCancelados ? " AND cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new Gasto());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Gasto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Gasto().objName + " list");
            }

            return itemList;
        }
        public static List<Gasto> GetFacturaGastos(int facturaId, bool incluirCancelados = false)
        {
            string sql;
            Gasto item;
            List<Gasto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Gasto>();
            sql = @"SELECT * FROM " + new Gasto().tblName + " WHERE factura_id=@factura_id AND borrado=0" +
                (!incluirCancelados ? " AND cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("factura_id", facturaId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Gasto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar obtener los gastos de la factura");
            }

            return itemList;
        }
        public static List<Gasto> GetFacturaDetalleGastos(int facturaDetalleId, bool incluirCancelados = false)
        {
            string sql;
            Gasto item;
            List<Gasto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Gasto>();
            sql = @"SELECT * FROM " + new Gasto().tblName + " WHERE factura_detalle_id=@factura_detalle_id AND borrado=0" +
                (!incluirCancelados ? " AND cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("factura_detalle_id", facturaDetalleId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Gasto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar obtener los gastos de la factura");
            }

            return itemList;
        }
        public static List<Gasto> GetRemisionGastos(int remisionId, bool incluirCancelados = false)
        {
            string sql;
            Gasto item;
            List<Gasto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Gasto>();
            sql = @"SELECT * FROM " + new Gasto().tblName + " WHERE remision_id=@remision_id AND borrado=0" +
                (!incluirCancelados ? " AND cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("remision_id", remisionId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Gasto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar obtener los gastos de la remisión");
            }

            return itemList;
        }
        public static List<Gasto> GetRemisionDetalleGastos(int remisionDetalleId, bool incluirCancelados = false)
        {
            string sql;
            Gasto item;
            List<Gasto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Gasto>();
            sql = @"SELECT * FROM " + new Gasto().tblName + " WHERE remision_detalle_id=@remision_detalle_id AND borrado=0" +
                (!incluirCancelados ? " AND cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("remision_detalle_id", remisionDetalleId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Gasto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar obtener los gastos de la remisión");
            }

            return itemList;
        }
        public static Gasto GetByNumero(int empresaId, int numero)
        {
            Gasto gasto;
            ASDatabase.ASDBRecord record;

            gasto = new Gasto();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Gasto().tblName + " WHERE empresa_id=@empresa_id AND numero=@numero AND borrado=0",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("numero", numero));

                if (record != null)
                    gasto.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar gasto por número", e);
            }

            return gasto;
        }

        public void Cancelar()
        {
            try
            {
                _cancelado = true;
                _fecha_cancelado = DateTime.Today;
                _cancelado_por_id = WebAppUtilities.CurrentUserID;

                IgnoreLogRegistryHeader = true;
                Save();

                CalcularTotales();

                AddRegistryHeaderLog("Cancelado");
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar cancelar cuenta por pagar.");
            }
        }
        public Archivo AdjuntarArchivo(string path)
        {
            if (_folder_id == -1)
            {
                Folder.Nombre = string.Format("Gasto-{0}", id);
                Folder.Save();

                FolderID = Folder.ID;

                IgnoreLogRegistryHeader = true;
                Save();
            }

            return Folder.AgregarArchivo(path);
        }

        public static List<Gasto> Buscar(List<Gasto> lista, string textoBuscar)
        {
            textoBuscar = textoBuscar.ToLower().Trim();
            if (!string.IsNullOrEmpty(textoBuscar))
                lista = lista.FindAll(g =>
                    g.Numero.ToString() == textoBuscar ||
                    (g.Concepto ?? "").ToLower().Contains(textoBuscar) ||
                    (g.FacturaFolio ?? "").ToString() == textoBuscar ||
                    (g.OrdenCompraFolio ?? "").ToString() == textoBuscar ||
                    (g.Cliente?.Nombre ?? "").ToLower().Contains(textoBuscar));

            return lista;
        }
        #endregion
    }
}
