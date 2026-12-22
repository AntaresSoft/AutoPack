using AntaresSoft;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class CuentaPorPagar : ASRegistryHeaderObject
    {
        #region Private Fields
        private int _empresa_id;
        private int _proveedor_id;
        private DateTime _fecha_emision;
        private string _descripcion;
        private string _factura;
        private int _moneda_id;
        private DateTime? _fecha_programada_pago;
        private double _total;
        private double _pago;
        private double _saldo;
        private bool _pagado;
        private bool _cancelado;
        private DateTime? _fecha_pagado;
        private DateTime? _fecha_cancelado;
        private int _cancelado_por_id;
        private int _folder_id;

        private Empresa _empresa;
        private Proveedor _proveedor;
        private Moneda _moneda;
        private AppUser _canceladoPor;
        private Folder _folder;

        private List<CuentaPorPagarPago> _pagos;
        private bool _pagosLoaded;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public int ProveedorID
        {
            get => _proveedor_id;
            set => _proveedor_id = value;
        }
        public DateTime FechaEmision
        {
            get => _fecha_emision.Date;
            set => _fecha_emision = value.Date;
        }
        public string Descripcion
        {
            get => _descripcion?.Trim();
            set => _descripcion = value?.Trim();
        }
        public string Factura
        {
            get => _factura;
            set => _factura = value;
        }
        public int MonedaID
        {
            get => _moneda_id;
            set => _moneda_id = value;
        }
        public DateTime? FechaProgramadaPago
        {
            get => _fecha_programada_pago?.Date;
            set => _fecha_programada_pago = value?.Date;
        }
        public double Total
        {
            get => _total;
            set => _total = value;
        }
        public double Pago
        {
            get => _pago;
            private set => _pago = value;
        }
        public double Saldo
        {
            get => _saldo;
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
        public string Estatus => Cancelado ? "Cancelado" : Pagado ? "Pagado" : Pago > 0 ? "Pago parcial" : "Pendiente";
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
        public Proveedor Proveedor
        {
            get
            {
                if (_proveedor == null)
                    _proveedor = new Proveedor();
                if (_proveedor_id != -1 && _proveedor.NotSet)
                    _proveedor.Read(_proveedor_id);
                return _proveedor;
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
        public AppUser CanceladoPor
        {
            get
            {
                if (_canceladoPor == null)
                    _canceladoPor = new AppUser();
                if (_cancelado_por_id != -1 && _canceladoPor.NotSet)
                    _canceladoPor.Read(_cancelado_por_id);
                return _canceladoPor;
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

        public List<CuentaPorPagarPago> Pagos
        {
            get
            {
                GetPagos();
                return _pagos;
            }
        }

        // Implement from ASRegistryHeaderObject
        public override string RegistryHeaderObjRef => Factura;
        #endregion

        #region Constructors
        public CuentaPorPagar() : base() { }
        public CuentaPorPagar(int id) : base(id) { }
        public CuentaPorPagar(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_cuentas_por_pagar";
            objName = "CuentaPorPagar";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(registry_header_id, 
                    empresa_id, proveedor_id, fecha_emision, factura, moneda_id, fecha_programada_pago, total, descripcion, folder_id)
                VALUES (@registry_header_id, 
                    @empresa_id, @proveedor_id, @fecha_emision, @factura, @moneda_id, @fecha_programada_pago, @total, @descripcion, @folder_id)";
            sqlUpdate = "UPDATE " + tblName + @" SET proveedor_id=@proveedor_id, fecha_emision=@fecha_emision, factura=@factura,
                    moneda_id=@moneda_id, fecha_programada_pago=@fecha_programada_pago, total=@total, pago=@pago, pagado=@pagado, cancelado=@cancelado,
                    fecha_pagado=@fecha_pagado, fecha_cancelado=@fecha_cancelado, cancelado_por_id=@cancelado_por_id, descripcion=@descripcion, folder_id=@folder_id
                WHERE id=@id";
            base.Init();
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _proveedor_id = -1;
            _fecha_emision = DateTime.Today;
            _descripcion = null;
            _factura = null;
            _moneda_id = -1;
            _fecha_programada_pago = null;
            _total = 0;
            _pago = 0;
            _saldo = 0;
            _pagado = false;
            _cancelado = false;
            _fecha_pagado = null;
            _fecha_cancelado = null;
            _cancelado_por_id = -1;
            _folder_id = -1;

            _empresa = null;
            _proveedor = null;
            _moneda = null;
            _canceladoPor = null;

            _pagos = new List<CuentaPorPagarPago>();
            _pagosLoaded = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("proveedor_id", _proveedor_id);
            record.AddColumn("fecha_emision", _fecha_emision);
            record.AddColumn("descripcion", _descripcion);
            record.AddColumn("factura", _factura);
            record.AddColumn("moneda_id", _moneda_id);
            record.AddColumn("fecha_programada_pago", _fecha_programada_pago);
            record.AddColumn("total", _total);
            record.AddColumn("pago", _pago);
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
                    case "proveedor_id": _proveedor_id = field.ValueInt32(); break;
                    case "fecha_emision": _fecha_emision = field.ValueDateTime(); break;
                    case "descripcion": _descripcion = field.ValueString(); break;
                    case "factura": _factura = field.ValueString(); break;
                    case "moneda_id": _moneda_id = field.ValueInt32(); break;
                    case "fecha_programada_pago": _fecha_programada_pago = field.ValueDateTime(true); break;
                    case "total": _total = field.ValueDouble(); break;
                    case "pago": _pago = field.ValueDouble(); break;
                    case "saldo": _saldo = field.ValueDouble(); break;
                    case "pagado": _pagado = field.ValueBoolean(); break;
                    case "cancelado": _cancelado = field.ValueBoolean(); break;
                    case "fecha_pagado": _fecha_pagado = field.ValueDateTime(true); break;
                    case "fecha_cancelado": _fecha_cancelado = field.ValueDateTime(true); break;
                    case "cancelado_por_id": _cancelado_por_id = field.ValueInt32(-1); break;
                    case "folder_id": _folder_id = field.ValueInt32(-1); break;
                    default: break;
                }
            }
        }
        #endregion

        #region Private Methods
        private void GetPagos()
        {
            if (!_pagosLoaded)
                _pagos = CuentaPorPagarPago.GetListByCuentaPorPagarID(ID);

            _pagosLoaded = true;
        }

        internal void CalcularTotales()
        {
            _pago = Pagos.Sum(p => p.Importe * (MonedaID == p.MonedaID ? 1 : p.TipoCambioReal));
            _pagado = Pago + .1 >= Total;
            _fecha_pagado = _pagado ? DateTime.Today : (DateTime?)null;

            IgnoreLogRegistryHeader = true;
            Save();
        }
        #endregion

        #region Public Methods
        public static List<CuentaPorPagar> GetList(int empresaId, bool incluirCancelados = false, bool addEmpty = false)
        {
            string sql;
            CuentaPorPagar item;
            List<CuentaPorPagar> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<CuentaPorPagar>();
            sql = @"SELECT * FROM " + new CuentaPorPagar().tblName + " WHERE empresa_id=@empresa_id AND borrado=0" +
                (!incluirCancelados ? " AND cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new CuentaPorPagar());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new CuentaPorPagar();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new CuentaPorPagar().objName + " list");
            }

            return itemList;
        }
        public static DateTime? GetFechaProgramacionPago(int proveedorId, DateTime fechaEmision)
        {
            DateTime fechaPago;
            Proveedor proveedor;

            proveedor = new Proveedor(proveedorId);
            if (proveedor == null || proveedor.NotSet || proveedor.PeriodoDePago == null || proveedor.DiaDePago == null)
                return null;
            else
            {
                fechaPago = fechaEmision.Date.AddDays((double)proveedor.PeriodoDePago);

                if (proveedor.DiaDePago > fechaPago.DayOfWeek)
                    fechaPago = fechaPago.AddDays((double)(proveedor.DiaDePago - fechaPago.DayOfWeek));
                else
                    fechaPago = fechaPago.AddDays((double)(7 + proveedor.DiaDePago - fechaPago.DayOfWeek));

                return fechaPago;
            }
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

                AddRegistryHeaderLog(string.Format("Cancelada. Proveedor: {0}, Factura: {1}", Proveedor.Nombre, Factura));
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar cancelar cuenta por pagar.");
            }
        }

        public CuentaPorPagarPago AddPago(DateTime fechaPago, double importe, int monedaId, double tipoCambio, string referencia)
        {
            CuentaPorPagarPago pago;

            pago = new CuentaPorPagarPago();
            pago.CuentaPorPagarID = ID;
            pago.FechaPago = fechaPago;
            pago.Importe = importe;
            pago.MonedaID = monedaId;
            pago.TipoCambio = tipoCambio;
            pago.Referencia = referencia;

            pago.Save();

            return pago;
        }
        public Archivo AdjuntarArchivo(string path)
        {
            if (_folder_id == -1)
            {
                Folder.Nombre = string.Format("CuentaPorPagar-{0}", id);
                Folder.Save();

                FolderID = Folder.ID;

                IgnoreLogRegistryHeader = true;
                Save();
            }

            return Folder.AgregarArchivo(path);
        }
        #endregion
    }
}
