using AntaresSoft;
using AntaresSoft.ASEntities;
using AntaresSoft.CatalogosSAT;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ComprobantePagoDetalle : ASEObject
    {
        #region Private Fields
        private int _comprobante_pago_id;
        private DateTime _fecha;
        private string _forma_pago;
        private int _moneda_id;
        protected string _moneda_clave;
        private double _tipo_cambio;
        private double _total;
        private string _referencia;
        private string _rfc_cuenta_ordenante;
        private string _banco_ordenante;
        private string _cuenta_ordenante;
        private string _rfc_cuenta_beneficiario;
        private string _cuenta_beneficiario;
        private string _tipo_cadena_pago;
        private string _certificado_pago;
        private string _cadena_original_pago;
        private string _sello_pago;

        private ComprobantePago _comprobantePago;
        private Moneda _moneda;

        private List<ComprobantePagoFactura> _facturas;
        private bool _facturasLoaded;
        private List<ComprobantePagoImpuesto> _impuestos;
        private bool _impuestosLoaded;
        #endregion

        #region Public Properties
        public int ComprobantePagoID
        {
            get => _comprobante_pago_id;
            set => _comprobante_pago_id = value;
        }
        public DateTime Fecha
        {
            get => _fecha;
            set => _fecha = value;
        }
        public string FormaPago
        {
            get => _forma_pago;
            set => _forma_pago = value;
        }
        public string FormaPagoDesc => CatFormaPago.GetCatalogo().GetDescripcionByClave(_forma_pago);
        public bool FormaPagoBancarizado => ((CatFormaPago)CatFormaPago.GetCatalogo().GetByClave(_forma_pago)).Bancarizado;
        public int MonedaID
        {
            get => _moneda_id;
            set => _moneda_id = value;
        }
        public string MonedaClave
        {
            get => _moneda_clave;
        }
        public double TipoCambio
        {
            get => _tipo_cambio;
            set => _tipo_cambio = value;
        }
        public double Total
        {
            get => _total;
        }
        public string Referencia
        {
            get => _referencia;
            set => _referencia = value;
        }
        public string RFCCuentaOrdenante
        {
            get => _rfc_cuenta_ordenante?.ToUpper().Trim();
            set => _rfc_cuenta_ordenante = value?.ToUpper().Trim();
        }
        public string BancoOrdenante
        {
            get => _banco_ordenante?.Trim();
            set => _banco_ordenante = value?.Trim();
        }
        public string CuentaOrdenante
        {
            get => _cuenta_ordenante?.ToUpper().Trim();
            set => _cuenta_ordenante = value?.ToUpper().Trim();
        }
        public string RFCCuentaBeneficiario
        {
            get => _rfc_cuenta_beneficiario?.ToUpper().Trim();
            set => _rfc_cuenta_beneficiario = value?.ToUpper().Trim();
        }
        public string CuentaBeneficiario
        {
            get => _cuenta_beneficiario?.ToUpper().Trim();
            set => _cuenta_beneficiario = value?.ToUpper().Trim();
        }
        public string TipoCadenaPago
        {
            get => _tipo_cadena_pago;
            set => _tipo_cadena_pago = value;
        }
        public string CertificadoPago
        {
            get => _certificado_pago;
            set => _certificado_pago = value;
        }
        public string CadenaOriginalPago
        {
            get => _cadena_original_pago;
            set => _cadena_original_pago = value;
        }
        public string SelloPago
        {
            get => _sello_pago;
            set => _sello_pago = value;
        }

        public ComprobantePago ComprobantePago
        {
            get
            {
                if (_comprobantePago == null)
                    _comprobantePago = new ComprobantePago(ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.None);
                if (_comprobante_pago_id != -1 && _comprobantePago.NotSet)
                    _comprobantePago.Read(_comprobante_pago_id);
                return _comprobantePago;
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

        public List<ComprobantePagoFactura> Facturas
        {
            get
            {
                GetDetalle();
                return _facturas;
            }
        }
        public List<ComprobantePagoImpuesto> Impuestos
        {
            get
            {
                GetImpuestos();
                return _impuestos;
            }
        }
        #endregion

        #region Constructors
        public ComprobantePagoDetalle() : base() { }
        public ComprobantePagoDetalle(int id) : base(id) { }
        public ComprobantePagoDetalle(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_comprobante_pago_detalle";
            objName = "ComprobantePagoDetalle";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(comprobante_pago_id, fecha, forma_pago, moneda_id, moneda_clave, tipo_cambio, referencia,
                    rfc_cuenta_ordenante, banco_ordenante, cuenta_ordenante,
                    rfc_cuenta_beneficiario, cuenta_beneficiario, tipo_cadena_pago, certificado_pago, cadena_original_pago, sello_pago)
                VALUES (@comprobante_pago_id, @fecha, @forma_pago, @moneda_id, @moneda_clave, @tipo_cambio, @referencia,
                    @rfc_cuenta_ordenante, @banco_ordenante, @cuenta_ordenante,
                    @rfc_cuenta_beneficiario, @cuenta_beneficiario, @tipo_cadena_pago, @certificado_pago, @cadena_original_pago, @sello_pago)";
            sqlUpdate = "UPDATE " + tblName + @" 
                SET fecha=@fecha, forma_pago=@forma_pago, moneda_id=@moneda_id, moneda_clave=@moneda_clave, tipo_cambio=@tipo_cambio, total=@total, referencia=@referencia,
                    rfc_cuenta_ordenante=@rfc_cuenta_ordenante, banco_ordenante=@banco_ordenante, cuenta_ordenante=@cuenta_ordenante,
                    rfc_cuenta_beneficiario=@rfc_cuenta_beneficiario, cuenta_beneficiario=@cuenta_beneficiario, tipo_cadena_pago=@tipo_cadena_pago,
                    certificado_pago=@certificado_pago, cadena_original_pago=@cadena_original_pago, sello_pago=@sello_pago
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _comprobante_pago_id = -1;
            _fecha = DateTime.Now.Date;
            _forma_pago = null;
            _moneda_id = -1;
            _moneda_clave = null;
            _tipo_cambio = 0;
            _total = 0;
            _referencia = null;
            _rfc_cuenta_ordenante = null;
            _banco_ordenante = null;
            _cuenta_ordenante = null;
            _rfc_cuenta_beneficiario = null;
            _cuenta_beneficiario = null;
            _tipo_cadena_pago = null;
            _certificado_pago = null;
            _cadena_original_pago = null;
            _sello_pago = null;

            _comprobantePago = null;
            _moneda = null;

            _facturas = new List<ComprobantePagoFactura>();
            _facturasLoaded = false;
            _impuestos = new List<ComprobantePagoImpuesto>();
            _impuestosLoaded = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("comprobante_pago_id", _comprobante_pago_id);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("forma_pago", _forma_pago);
            record.AddColumn("moneda_id", _moneda_id);
            _moneda_clave = Moneda.Clave;
            record.AddColumn("moneda_clave", _moneda_clave);
            record.AddColumn("tipo_cambio", _tipo_cambio);
            record.AddColumn("total", _total);
            record.AddColumn("referencia", _referencia);
            record.AddColumn("rfc_cuenta_ordenante", _rfc_cuenta_ordenante);
            record.AddColumn("banco_ordenante", _banco_ordenante);
            record.AddColumn("cuenta_ordenante", _cuenta_ordenante);
            record.AddColumn("rfc_cuenta_beneficiario", _rfc_cuenta_beneficiario);
            record.AddColumn("cuenta_beneficiario", _cuenta_beneficiario);
            record.AddColumn("tipo_cadena_pago", _tipo_cadena_pago);
            record.AddColumn("certificado_pago", _certificado_pago);
            record.AddColumn("cadena_original_pago", _cadena_original_pago);
            record.AddColumn("sello_pago", _sello_pago);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "comprobante_pago_id": _comprobante_pago_id = field.ValueInt32(); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "forma_pago": _forma_pago = field.ValueString(); break;
                    case "moneda_id": _moneda_id = field.ValueInt32(); break;
                    case "moneda_clave": _moneda_clave = field.ValueString(); break;
                    case "tipo_cambio": _tipo_cambio = field.ValueDouble(); break;
                    case "total": _total = field.ValueDouble(); break;
                    case "referencia": _referencia = field.ValueString(); break;
                    case "rfc_cuenta_ordenante": _rfc_cuenta_ordenante = field.ValueString(); break;
                    case "banco_ordenante": _banco_ordenante = field.ValueString(); break;
                    case "cuenta_ordenante": _cuenta_ordenante = field.ValueString(); break;
                    case "rfc_cuenta_beneficiario": _rfc_cuenta_beneficiario = field.ValueString(); break;
                    case "cuenta_beneficiario": _cuenta_beneficiario = field.ValueString(); break;
                    case "tipo_cadena_pago": _tipo_cadena_pago = field.ValueString(); break;
                    case "certificado_pago": _certificado_pago = field.ValueString(); break;
                    case "cadena_original_pago": _cadena_original_pago = field.ValueString(); break;
                    case "sello_pago": _sello_pago = field.ValueString(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ComprobantePagoDetalle obj = new ComprobantePagoDetalle(id);

            foreach (ComprobantePagoFactura factura in new List<ComprobantePagoFactura>(obj.Facturas).OrderByDescending(f => f.ID))
                ComprobantePagoFactura.Delete(factura.ID);
            obj.BorrarImpuestos();
            Delete(id, obj.sqlDelete, obj.objName);

            obj.ComprobantePago.CalcularTotales();
        }
        #endregion

        #region Private Methods
        private void GetDetalle()
        {
            if (!_facturasLoaded)
                _facturas = ComprobantePagoFactura.GetListByComprobantePagoDetalleID(ID);

            _facturasLoaded = true;
        }
        internal void ClearDetalle()
        {
            if (_facturasLoaded)
            {
                _facturas?.Clear();
                _facturasLoaded = false;
            }
        }
        private void GetImpuestos()
        {
            if (!_impuestosLoaded)
                _impuestos = ComprobantePagoImpuesto.GetListByComprobantePagoDetalleID(ID);

            _impuestosLoaded = true;
        }

        internal void CalcularTotales()
        {
            if (ComprobantePago.EsEditable)
            {
                _facturasLoaded = false;
                _total = Facturas.Sum(fact => fact.Importe);

                Save();

                ComprobantePago.CalcularTotales();
            }
        }
        internal void CalcularImpuestos()
        {
            List<int> idsAfectados;
            List<ComprobantePagoImpuesto> facturaImpuestosDetalle, facturaImpuestosFacturas;

            idsAfectados = new List<int>();
            _impuestosLoaded = false;
            facturaImpuestosDetalle = Impuestos;

            facturaImpuestosFacturas = new List<ComprobantePagoImpuesto>();
            _facturasLoaded = false;
            foreach (ComprobantePagoFactura factura in Facturas)
                facturaImpuestosFacturas.AddRange(factura.Impuestos);

            // Agregar traslados
            foreach (var impuesto in facturaImpuestosFacturas.Where(i => i.TipoImp == "T").GroupBy(i => new { i.Impuesto, i.TipoFactor, i.TasaCuota }))
                idsAfectados.Add(ComprobantePagoImpuesto.AddImpuestoDetalleTraslado(ID, impuesto.Sum(i => i.Base / i.ComprobantePagoFactura.TipoCambio), impuesto.Key.Impuesto, impuesto.Key.TipoFactor, impuesto.Key.TasaCuota).ID);
            // Agregar retenciones
            foreach (var impuesto in facturaImpuestosFacturas.Where(i => i.TipoImp == "R").GroupBy(i => new { i.Impuesto }))
                idsAfectados.Add(ComprobantePagoImpuesto.AddImpuestoDetalleRetencion(ID, impuesto.Key.Impuesto, impuesto.Sum(i => i.Importe)).ID);

            // Borrar los registros de impuestos que ya fueron eliminados de documentos relacionados
            foreach (ComprobantePagoImpuesto impuesto in facturaImpuestosDetalle)
                if (!idsAfectados.Any(id => id == impuesto.ID))
                    ComprobantePagoImpuesto.Delete(impuesto.ID);

            ComprobantePago.CalcularImpuestos();
        }
        private void BorrarImpuestos()
        {
            foreach (ComprobantePagoImpuesto impuesto in new List<ComprobantePagoImpuesto>(Impuestos).OrderByDescending(i => i.ID))
                ComprobantePagoImpuesto.Delete(impuesto.ID);
            _impuestosLoaded = false;
            Impuestos.Clear();

            ComprobantePago.CalcularImpuestos();
        }
        #endregion

        #region Public Methods
        public static List<ComprobantePagoDetalle> GetListByComprobantePagoID(int comprobantePagoId)
        {
            string sql;
            ComprobantePagoDetalle item;
            List<ComprobantePagoDetalle> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ComprobantePagoDetalle>();
            sql = @"SELECT * FROM " + new ComprobantePagoDetalle().tblName + " WHERE comprobante_pago_id=@comprobante_pago_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("comprobante_pago_id", comprobantePagoId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ComprobantePagoDetalle();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ComprobantePagoDetalle().objName + " list");
            }

            return itemList;
        }

        public void AgregarFactura(ComprobantePagoFactura comprobantePagoFactura)
        {
            _facturas.Add(comprobantePagoFactura);
        }
        public static void UnirCon(int comprobante_pago_detalle_id, int unir_con_id)
        {
            ComprobantePagoDetalle detalle, unirCon;

            if (comprobante_pago_detalle_id == -1 || unir_con_id == -1 || comprobante_pago_detalle_id == unir_con_id)
                return;

            detalle = new ComprobantePagoDetalle(comprobante_pago_detalle_id);
            unirCon = new ComprobantePagoDetalle(unir_con_id);

            if (detalle.ComprobantePagoID != unirCon.ComprobantePagoID)
                throw new ASSafeMessageException("No es posible unir dos pagos pertenecientes a diferentes comprobantes de pago.");
            if (!detalle.ComprobantePago.EsEditable)
                throw new ASSafeMessageException("El comprobante de pago no puede ser modificado, esta operación no se puede ejecutar.");

            foreach (ComprobantePagoFactura pagoFactura in unirCon.Facturas)
            {
                pagoFactura.ComprobantePagoDetalleID = detalle.ID;
                pagoFactura.Save();
            }

            Delete(unirCon.ID);
        }
        #endregion
    }
}
