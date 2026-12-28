using AntaresSoft;
using AntaresSoft.CFDI;
using AntaresSoft.Modulos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ComprobantePago : ComprobanteCFDI
    {
        #region Private Fields
        protected int _comprobante_cfdi_id;
        private string _version_pago;
        private double _total_pago;
        private double _total_ret_iva;
        private double _total_ret_isr;
        private double _total_ret_ieps;
        private double _total_iva16_base;
        private double _total_iva16;
        private double _total_iva8_base;
        private double _total_iva8;
        private double _total_iva0_base;
        private double _total_iva0;
        private double _total_iva_exento_base;
        private int _sustituye_a_comprobante_pago_id;

        private ComprobantePago _sustituyeA;

        private List<ComprobantePagoDetalle> _comprobantePagoDetalle;
        private bool _detalleLoaded;
        #endregion

        #region Public Properties
        new public string MonedaClave
        {
            get => "XXX";
        }
        public string VersionPago
        {
            get => _version_pago;
        }
        public double TotalPago
        {
            get => _total_pago;
        }
        public int SustituyeAComprobantePagoID
        {
            get => _sustituye_a_comprobante_pago_id;
            set => _sustituye_a_comprobante_pago_id = value;
        }
        public double TotalRetIVA
        {
            get => _total_ret_iva;
        }
        public double TotalRetISR
        {
            get => _total_ret_isr;
        }
        public double TotalRetIEPS
        {
            get => _total_ret_ieps;
        }
        public double TotalIVA16Base
        {
            get => _total_iva16_base;
        }
        public double TotalIVA16
        {
            get => _total_iva16;
        }
        public double TotalIVA8Base
        {
            get => _total_iva8_base;
        }
        public double TotalIVA8
        {
            get => _total_iva8;
        }
        public double TotalIVA0Base
        {
            get => _total_iva0_base;
        }
        public double TotalIVA0
        {
            get => _total_iva0;
        }
        public double TotalIVAExentoBase
        {
            get => _total_iva_exento_base;
        }

        new public Moneda Moneda
        {
            get => new Moneda { Clave = "XXX", Descripcion = "XXX" };
        }
        public ComprobantePago SustituyeA
        {
            get
            {
                if (_sustituyeA == null)
                    _sustituyeA = new ComprobantePago(EmitidoRecibido);
                if (_sustituye_a_comprobante_pago_id != -1 && _sustituyeA.NotSet)
                    _sustituyeA.Read(_sustituye_a_comprobante_pago_id);
                return _sustituyeA;
            }
        }
        public List<ComprobantePagoDetalle> ComprobantePagoDetalle
        {
            get
            {
                GetDetalle();
                return _comprobantePagoDetalle;
            }
        }

        public int PagoCancelaID { get; set; }
        #endregion

        #region Constructors
        public ComprobantePago(ComprobanteCFDIEmitidoRecibido emitidoRecibido) : base(emitidoRecibido) { }
        public ComprobantePago(int id) : base(id) { }
        public ComprobantePago(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            base.Init();
            tblName = "tbl_comprobantes_pago";
            objName = "ComprobantePago";
            sqlSelect = "SELECT * FROM tbl_comprobantes_cfdi c INNER JOIN " + tblName + " p ON c.id=p.comprobante_cfdi_id WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(comprobante_cfdi_id, version_pago, sustituye_a_comprobante_pago_id)
                VALUES (@id, @version_pago, @sustituye_a_comprobante_pago_id)";
            sqlUpdate = "UPDATE " + tblName + @" 
                SET total_pago=@total_pago, sustituye_a_comprobante_pago_id=@sustituye_a_comprobante_pago_id,
                    total_ret_iva=@total_ret_iva, total_ret_isr=@total_ret_isr, total_ret_ieps=@total_ret_ieps, total_iva16_base=@total_iva16_base, total_iva16=@total_iva16,
                    total_iva8_base=@total_iva8_base, total_iva8=@total_iva8, total_iva0_base=@total_iva0_base, total_iva0=@total_iva0, total_iva_exento_base=@total_iva_exento_base
                WHERE comprobante_cfdi_id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _comprobante_cfdi_id = -1;
            _tipo_comprobante = "P";
            _moneda_clave = "XXX";
            _usocfdi = "CP01";
            _exportacion = "01";
            _tipo_cambio = 0;
            _version_pago = ASFacturas._VersionPago;
            _total_pago = 0;
            _total_ret_iva = 0;
            _total_ret_isr = 0;
            _total_ret_ieps = 0;
            _total_iva16_base = 0;
            _total_iva16 = 0;
            _total_iva8_base = 0;
            _total_iva8 = 0;
            _total_iva0_base = 0;
            _total_iva0 = 0;
            _total_iva_exento_base = 0;
            _sustituye_a_comprobante_pago_id = -1;

            PagoCancelaID = -1;

            _comprobantePagoDetalle = new List<ComprobantePagoDetalle>();
            _detalleLoaded = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            if (IsNew && EmitidoRecibido == ComprobanteCFDIEmitidoRecibido.Emitido && !Importado)
                _version_pago = Empresa.ConfigCFDI().VersionPago;

            record.AddColumn("version_pago", _version_pago);
            record.AddColumn("total_pago", _total_pago);
            record.AddColumn("sustituye_a_comprobante_pago_id", _sustituye_a_comprobante_pago_id, -1);
            record.AddColumn("total_ret_iva", _total_ret_iva);
            record.AddColumn("total_ret_isr", _total_ret_isr);
            record.AddColumn("total_ret_ieps", _total_ret_ieps);
            record.AddColumn("total_iva16_base", _total_iva16_base);
            record.AddColumn("total_iva16", _total_iva16);
            record.AddColumn("total_iva8_base", _total_iva8_base);
            record.AddColumn("total_iva8", _total_iva8);
            record.AddColumn("total_iva0_base", _total_iva0_base);
            record.AddColumn("total_iva0", _total_iva0);
            record.AddColumn("total_iva_exento_base", _total_iva_exento_base);

            SaveComprobante();
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);

            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "comprobante_cfdi_id": _comprobante_cfdi_id = field.ValueInt32(); break;
                    case "version_pago": _version_pago = field.ValueString(); break;
                    case "total_pago": _total_pago = field.ValueDouble(); break;
                    case "sustituye_a_comprobante_pago_id": _sustituye_a_comprobante_pago_id = field.ValueInt32(-1); break;
                    case "total_ret_iva": _total_ret_iva = field.ValueDouble(); break;
                    case "total_ret_isr": _total_ret_isr = field.ValueDouble(); break;
                    case "total_ret_ieps": _total_ret_ieps = field.ValueDouble(); break;
                    case "total_iva16_base": _total_iva16_base = field.ValueDouble(); break;
                    case "total_iva16": _total_iva16 = field.ValueDouble(); break;
                    case "total_iva8_base": _total_iva8_base = field.ValueDouble(); break;
                    case "total_iva8": _total_iva8 = field.ValueDouble(); break;
                    case "total_iva0_base": _total_iva0_base = field.ValueDouble(); break;
                    case "total_iva0": _total_iva0 = field.ValueDouble(); break;
                    case "total_iva_exento_base": _total_iva_exento_base = field.ValueDouble(); break;
                    default: break;
                }
            }
            SetVersionPago();
        }

        protected override bool ValidarParaGuardar(out string msg)
        {
            msg = null;

            if (!EsEditable)
                msg = "Este comprobante de pago no puede ser editado.";
            if (ComprobantePagoDetalle.Count == 0)
                msg = "El comprobante de pago está vacío.";

            return msg == null;
        }
        protected override bool ValidarParaCrearCFDI()
        {
            SetVersionPago();
            if (EmpresaID == -1) throw new ASSafeMessageException("No se ha indicado el emisor del comprobante de pago.");
            if (ClienteID == -1) throw new ASSafeMessageException("No se ha indicado el receptor del comprobante de pago.");
            if (String.IsNullOrEmpty(MonedaClave)) throw new ASSafeMessageException("No se ha indicado la moneda clave del comprobante de pago.");
            if (MonedaClave != "XXX") throw new ASSafeMessageException("La moneda debe de ser 'XXX' para los comprobantes de pago.");
            if (String.IsNullOrEmpty(UsoCFDI)) throw new ASSafeMessageException("No se ha indicado el uso del CFDI del comprobante de pago.");
            if (VersionPago == "1.0" && UsoCFDI != "P01") throw new ASSafeMessageException("El Uso de CFDI debe de ser 'P01' para los comprobantes de pago.");
            if (VersionPago == "2.0" && UsoCFDI != "CP01") throw new ASSafeMessageException("El Uso de CFDI debe de ser 'CP01' para los comprobantes de pago.");
            if (String.IsNullOrEmpty(LugarExpedicion)) throw new ASSafeMessageException("No se ha indicado el lugar de expedición del comprobante de pago.");

            return true;
        }
        protected override void LlenarCFDIConceptos(CFD cfd)
        {
            // Llenar el detalle del comprobante
            try
            {
                // Datos de los conceptos
                cfd.AddConcepto(
                    "84111506",
                    null,
                    "ACT",
                    null,
                    "Pago",
                    1,
                    objetoImp: "01"
                    );

                // Complemento de Recepción de Pagos
                cfd.SetComplementoPago(VersionPago);


                foreach (ComprobantePagoDetalle detalle in ComprobantePagoDetalle)
                {
                    var addPago = cfd.AddPago(
                        detalle.Fecha,
                        detalle.Total,
                        detalle.FormaPago,
                        detalle.Moneda.Clave,
                        detalle.TipoCambio,
                        detalle.Referencia,
                        detalle.RFCCuentaOrdenante,
                        detalle.BancoOrdenante,
                        detalle.CuentaOrdenante,
                        detalle.RFCCuentaBeneficiario,
                        detalle.CuentaBeneficiario,
                        detalle.TipoCadenaPago,
                        detalle.CertificadoPago,
                        detalle.CadenaOriginalPago,
                        detalle.SelloPago
                        );

                    // Facturas
                    foreach (ComprobantePagoFactura factura in detalle.Facturas)
                    {
                        var doctoRelacionado = cfd.AddPagoDoctoRelacionado(addPago,
                            factura.Factura.UUID,
                            factura.Factura.Moneda.Clave,
                            factura.Factura.MetodoPago,
                            factura.Factura.Serie,
                            factura.Factura.Numero,
                            factura.TipoCambio,
                            factura.Parcialidad,
                            factura.SaldoAnterior,
                            factura.Importe * factura.TipoCambio,
                            factura.ObjetoImp
                            );

                        // Ajustar tipo de cambio
                        if (_version_pago == "1.0")
                        {
                            if (detalle.Moneda.Clave == factura.Factura.Moneda.Clave)
                                doctoRelacionado.TipoCambioDR = 0;
                            else if (factura.Factura.Moneda.Clave == "MXN")
                                doctoRelacionado.TipoCambioDR = 1;

                            if (detalle.TipoCambio > 1 && (detalle.Moneda.Clave != factura.Factura.Moneda.Clave))
                            {
                                addPago.MonedaP = factura.Factura.Moneda.Clave;
                                addPago.TipoCambioP = factura.Factura.TipoCambio;
                                addPago.Monto *= detalle.TipoCambio;
                                doctoRelacionado.TipoCambioDR = 0;
                            }
                        }
                        else
                        {
                            // Impuestos
                            foreach (ComprobantePagoImpuesto impuesto in factura.Impuestos)
                                if (impuesto.TipoImp == "T")
                                    cfd.AddPagoDoctoRelacionadoTraslado(doctoRelacionado, addPago, impuesto.Base, impuesto.Impuesto, impuesto.TipoFactor, impuesto.TasaCuota);
                                else
                                    cfd.AddPagoDoctoRelacionadoRetencion(doctoRelacionado, addPago, impuesto.Base, impuesto.Impuesto, impuesto.TipoFactor, impuesto.TasaCuota);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrio un error al intentar leer el detalle del comprobante de pago.", e);
            }
        }
        public override void ValidarParaSellar()
        {
            if (!ComprobantePago.ValidarParcialidades(this))
                throw new ASSafeMessageException("Existen parcialidades pendientes de sellar para una o más de las facturas seleccionadas. El comprobante no puede ser sellado.");
        }

        internal override void AfterSellado()
        {
            double pago;
            Factura factura;
            List<ComprobantePagoFactura> facturas;

            pago = 0;
            facturas = new List<ComprobantePagoFactura>();
            foreach (ComprobantePagoDetalle detalle in ComprobantePagoDetalle)
                facturas.AddRange(detalle.Facturas);

            foreach (var comprobantePagoFactura in facturas.GroupBy(f => f.FacturaID))
            {
                pago = comprobantePagoFactura.Sum(f => f.Importe * f.TipoCambio);
                factura = new Factura(comprobantePagoFactura.Key);
                factura.AgregarPago(pago);
            }
        }
        internal override void AfterCancelado()
        {
            double pago;
            Factura factura;
            List<ComprobantePagoFactura> facturas;

            pago = 0;
            facturas = new List<ComprobantePagoFactura>();
            foreach (ComprobantePagoDetalle detalle in ComprobantePagoDetalle)
                facturas.AddRange(detalle.Facturas);

            foreach (var comprobantePagoFactura in facturas.GroupBy(f => f.FacturaID))
            {
                pago = comprobantePagoFactura.Sum(f => f.Importe * f.TipoCambio);
                factura = new Factura(comprobantePagoFactura.Key);
                factura.CancelarPago(pago, comprobantePagoFactura.Min(f => f.Parcialidad));
            }
        }
        #endregion

        #region Private Methods
        private void GetDetalle()
        {
            if (!_detalleLoaded)
                _comprobantePagoDetalle = ASEntities.ComprobantePagoDetalle.GetListByComprobantePagoID(ID);

            _detalleLoaded = true;
        }
        private void SetVersionPago()
        {
            if (_version_pago == "1.0")
                _usocfdi = "P01";
        }

        internal void CalcularTotales()
        {
            if (EsEditable)
            {
                _detalleLoaded = false;
                _total_pago = ComprobantePagoDetalle.Sum(det => det.Total * det.TipoCambio);

                IgnoreLogRegistryHeader = true;
                Save();
            }
        }
        internal void CalcularImpuestos()
        {
            List<ComprobantePagoDetalle> detalle;

            if (EsEditable)
            {
                _detalleLoaded = false;
                detalle = ComprobantePagoDetalle;

                _total_ret_iva = detalle.Sum(cpd => cpd.Impuestos.Where(i => i.TipoImp == "R" && i.Impuesto == ASFacturas.Constants.ClavesImpuesto.IVA).Sum(i => i.Importe) * cpd.TipoCambio);
                _total_ret_isr = detalle.Sum(cpd => cpd.Impuestos.Where(i => i.TipoImp == "R" && i.Impuesto == ASFacturas.Constants.ClavesImpuesto.ISR).Sum(i => i.Importe) * cpd.TipoCambio);
                _total_ret_ieps = detalle.Sum(cpd => cpd.Impuestos.Where(i => i.TipoImp == "R" && i.Impuesto == ASFacturas.Constants.ClavesImpuesto.IEPS).Sum(i => i.Importe) * cpd.TipoCambio);
                _total_iva16_base = detalle.Sum(cpd => cpd.Impuestos.Where(i => i.TipoImp == "T" && i.Impuesto == ASFacturas.Constants.ClavesImpuesto.IVA && i.TipoFactor == ASFacturas.Constants.TiposFactor.Tasa && i.TasaCuota == 0.16).Sum(i => i.Base) * cpd.TipoCambio);
                _total_iva16 = detalle.Sum(cpd => cpd.Impuestos.Where(i => i.TipoImp == "T" && i.Impuesto == ASFacturas.Constants.ClavesImpuesto.IVA && i.TipoFactor == ASFacturas.Constants.TiposFactor.Tasa && i.TasaCuota == 0.16).Sum(i => i.Importe) * cpd.TipoCambio);
                _total_iva8_base = detalle.Sum(cpd => cpd.Impuestos.Where(i => i.TipoImp == "T" && i.Impuesto == ASFacturas.Constants.ClavesImpuesto.IVA && i.TipoFactor == ASFacturas.Constants.TiposFactor.Tasa && i.TasaCuota == 0.08).Sum(i => i.Base) * cpd.TipoCambio);
                _total_iva8 = detalle.Sum(cpd => cpd.Impuestos.Where(i => i.TipoImp == "T" && i.Impuesto == ASFacturas.Constants.ClavesImpuesto.IVA && i.TipoFactor == ASFacturas.Constants.TiposFactor.Tasa && i.TasaCuota == 0.08).Sum(i => i.Importe) * cpd.TipoCambio);
                _total_iva0_base = detalle.Sum(cpd => cpd.Impuestos.Where(i => i.TipoImp == "T" && i.Impuesto == ASFacturas.Constants.ClavesImpuesto.IVA && i.TipoFactor == ASFacturas.Constants.TiposFactor.Tasa && i.TasaCuota == 0).Sum(i => i.Base) * cpd.TipoCambio);
                _total_iva0 = detalle.Sum(cpd => cpd.Impuestos.Where(i => i.TipoImp == "T" && i.Impuesto == ASFacturas.Constants.ClavesImpuesto.IVA && i.TipoFactor == ASFacturas.Constants.TiposFactor.Tasa && i.TasaCuota == 0).Sum(i => i.Importe) * cpd.TipoCambio);
                _total_iva_exento_base = detalle.Sum(cpd => cpd.Impuestos.Where(i => i.TipoImp == "T" && i.Impuesto == ASFacturas.Constants.ClavesImpuesto.IVA && i.TipoFactor == ASFacturas.Constants.TiposFactor.Exento).Sum(i => i.Base) * cpd.TipoCambio);

                IgnoreLogRegistryHeader = true;
                Save();
            }
        }
        #endregion

        #region Public Methods
        public static List<ComprobantePago> GetComprobantesPagoEmitidos(int empresaId, bool addEmpty = false, bool incluir_cancelados = false)
        {
            string sql;
            ComprobantePago item;
            List<ComprobantePago> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ComprobantePago>();
            sql = @"SELECT
                        cfdi.*, p.*,
	                c.id AS c_id, c.borrado AS c_borrado, c.nombre AS c_nombre, c.rfc AS c_rfc, c.nombre_fiscal AS c_nombre_fiscal
                FROM tbl_comprobantes_cfdi cfdi INNER JOIN " + new ComprobantePago(ComprobanteCFDIEmitidoRecibido.Emitido).tblName + @" p ON cfdi.id=p.comprobante_cfdi_id
	                INNER JOIN tbl_clientes c ON cfdi.cliente_id=c.id
                WHERE cfdi.empresa_id=@empresa_id AND cfdi.emitido_recibido='E' AND cfdi.borrado=0" + (!incluir_cancelados ? " AND cfdi.cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new ComprobantePago(ComprobanteCFDIEmitidoRecibido.Emitido));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ComprobantePago(ComprobanteCFDIEmitidoRecibido.Emitido);
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ComprobantePago(ComprobanteCFDIEmitidoRecibido.Emitido).objName + " list");
            }

            return itemList;
        }
        public static List<ComprobantePago> GetComprobantesPagoRecibidos(int empresaId, bool addEmpty = false, bool incluir_cancelados = false)
        {
            string sql;
            ComprobantePago item;
            List<ComprobantePago> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ComprobantePago>();
            sql = @"SELECT
                        cfdi.*, p.*,
	                p.id AS p_id, p.borrado AS p_borrado, p.nombre AS p_nombre, p.rfc AS p_rfc, p.nombre_fiscal AS p_nombre_fiscal
                FROM tbl_comprobantes_cfdi cfdi INNER JOIN " + new ComprobantePago(ComprobanteCFDIEmitidoRecibido.Recibido).tblName + @" p ON cfdi.id=p.comprobante_cfdi_id
	                INNER JOIN tbl_proveedores p ON cfdi.proveedor_id=p.id
                WHERE cfdi.empresa_id=@empresa_id AND cfdi.emitido_recibido='R' AND cfdi.borrado=0" + (!incluir_cancelados ? " AND cfdi.cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new ComprobantePago(ComprobanteCFDIEmitidoRecibido.Emitido));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ComprobantePago(ComprobanteCFDIEmitidoRecibido.Emitido);
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ComprobantePago(ComprobanteCFDIEmitidoRecibido.Recibido).objName + " list");
            }

            return itemList;
        }
        public static List<ComprobantePago> GetComprobantesPagoByFactura(int facturaId)
        {
            string sql;
            ComprobantePago item;
            List<ComprobantePago> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ComprobantePago>();
            sql = @"SELECT DISTINCT cfdi.id, cfdi.fecha, cfdi.serie, cfdi.numero, cfdi.uuid, CAST (cfdi.sello AS varchar(10)) AS sello, cfdi.cancelado, cfdi.cancelacion_pendiente
                FROM tbl_comprobante_pago_facturas cpf
                    INNER JOIN tbl_comprobante_pago_detalle cpd ON cpf.comprobante_pago_detalle_id=cpd.id
                    INNER JOIN " + new ComprobantePago(ComprobanteCFDIEmitidoRecibido.Emitido).tblName + @" cp ON cpd.comprobante_pago_id=cp.comprobante_cfdi_id
                    INNER JOIN tbl_comprobantes_cfdi cfdi ON cp.comprobante_cfdi_id=cfdi.id
                WHERE factura_id=@factura_id AND cfdi.cancelado=0";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("factura_id", facturaId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ComprobantePago(ComprobanteCFDIEmitidoRecibido.Emitido);
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ComprobantePago(ComprobanteCFDIEmitidoRecibido.Emitido).objName + " list");
            }

            return itemList;
        }

        public int AgregarPago(DateTime fechaPago, string formaPago, int monedaId, double tipoCambio, string referencia,
            string cuentaOrdenante, string bancoOrdenante, string rfcCuentaOrdenante, string cuentaBeneficiario, string rfcCuentaBeneficiario,
            Factura factura, int parcialidad, double importePago, double tipoCambioFactura, int comprobante_pago_detalle_id = -1)
        {
            ComprobantePagoDetalle detalle;
            ComprobantePagoFactura pagoFactura;

            if (ID == -1)
                throw new ASSafeMessageException("No se ha abierto ningún comprobante de pago");

            // Ajustar tipo cambio de factura
            if (monedaId == factura.MonedaID || factura.Moneda.Clave == "MXN")
                tipoCambioFactura = factura.TipoCambio;
            if (importePago * (monedaId == factura.MonedaID ? 1 : tipoCambio / tipoCambioFactura) > (factura.Saldo - factura.PagoPendiente))
                if (monedaId == factura.MonedaID ||
                    (monedaId != factura.MonedaID && importePago * tipoCambio / tipoCambioFactura > (factura.Saldo - factura.PagoPendiente) + 0.99))
                    throw new ASSafeMessageException("El importe del pago no puede ser mayor al saldo de la factura.");

            // Buscar si ya existe un pago creado para agegarle el nuevo importe
            //detalle = this.ComprobantePagoDetalle.Find(pm => pm.Fecha == fechaPago && pm.FormaPago == formaPago && pm.MonedaID == monedaId &&
            //    pm.TipoCambio == tipoCambio && pm.Referencia == referencia);

            detalle = new ComprobantePagoDetalle();
            if (comprobante_pago_detalle_id != -1)
                detalle.Read(comprobante_pago_detalle_id);

            if (detalle == null || detalle.ID == -1 || detalle.ComprobantePagoID != ID)
            {
                detalle = new ComprobantePagoDetalle();
                detalle.ComprobantePagoID = ID;
                detalle.Fecha = fechaPago;
                detalle.FormaPago = formaPago;
                detalle.MonedaID = monedaId;
                detalle.TipoCambio = tipoCambio;
                detalle.Referencia = referencia;
                detalle.CuentaOrdenante = cuentaOrdenante;
                detalle.BancoOrdenante = bancoOrdenante;
                detalle.RFCCuentaOrdenante = rfcCuentaOrdenante;
                detalle.CuentaBeneficiario = cuentaBeneficiario;
                detalle.RFCCuentaBeneficiario = rfcCuentaBeneficiario;

                detalle.Save();
                _comprobantePagoDetalle.Add(detalle);
            }

            // Crear nuevo ComprobantePagoFactura y llenarlo
            pagoFactura = new ComprobantePagoFactura();
            pagoFactura.ComprobantePagoDetalleID = detalle.ID;
            pagoFactura.FacturaID = factura.ID;
            pagoFactura.Parcialidad = parcialidad;
            pagoFactura.SaldoAnterior = factura.Saldo - factura.PagoPendiente;
            pagoFactura.Importe = importePago;
            if (detalle.MonedaID == factura.MonedaID)
                pagoFactura.TipoCambio = 1;
            else
                pagoFactura.TipoCambio = detalle.TipoCambio / tipoCambioFactura;
            pagoFactura.ObjetoImp = factura.FacturaDetalle.Any(d => d.ObjetoImp == "03") ? "03" : factura.FacturaDetalle.Any(d => d.ObjetoImp == "02" || String.IsNullOrEmpty(d.ObjetoImp)) ? "02" : "01";

            pagoFactura.Save();
            pagoFactura.SetImpuestos();
            detalle.AgregarFactura(pagoFactura);

            // Actualizar parcialidad y pago pendiente en factura
            pagoFactura.Factura.AgregarPagoPendiente(pagoFactura.Importe * pagoFactura.TipoCambio);

            // Guardar datos de cuenta ordenante y beneficiaria
            EmpresaConfigCFDI empresaConfigCfdi;
            ClienteConfigCFDI clienteConfigCfdi;
            empresaConfigCfdi = Empresa.ConfigCFDI();
            clienteConfigCfdi = Cliente.ConfigCFDI();
            empresaConfigCfdi.CuentaBeneficiario = String.IsNullOrEmpty(cuentaBeneficiario) ? empresaConfigCfdi.CuentaBeneficiario : cuentaBeneficiario;
            empresaConfigCfdi.RFCCuentaBeneficiario = String.IsNullOrEmpty(rfcCuentaBeneficiario) ? empresaConfigCfdi.RFCCuentaBeneficiario : rfcCuentaBeneficiario;
            clienteConfigCfdi.CuentaOrdenante = String.IsNullOrEmpty(cuentaOrdenante) ? clienteConfigCfdi.CuentaOrdenante : cuentaOrdenante;
            clienteConfigCfdi.BancoOrdenante = String.IsNullOrEmpty(bancoOrdenante) ? clienteConfigCfdi.BancoOrdenante : bancoOrdenante;
            clienteConfigCfdi.RFCCuentaOrdenante = String.IsNullOrEmpty(rfcCuentaOrdenante) ? clienteConfigCfdi.RFCCuentaOrdenante : rfcCuentaOrdenante;
            empresaConfigCfdi.Save();
            clienteConfigCfdi.Save();

            return detalle.ID;
        }
        public static bool ValidarParcialidades(ComprobantePago comprobantePago)
        {
            bool valido;
            int factura_id, ultima_parcialidad;
            string sql, sql2;
            ASDatabase.ASDBTable asTable;

            valido = true;
            try
            {
                // Obtener facturas que se van a sellar, en orden de parcialidad
                sql = @"SELECT cpf.factura_id, cpf.parcialidad
                    FROM tbl_comprobante_pago_facturas cpf
	                    INNER JOIN tbl_comprobante_pago_detalle cpd ON cpf.comprobante_pago_detalle_id=cpd.id
	                    INNER JOIN tbl_comprobantes_pago cp ON cpd.comprobante_pago_id=cp.comprobante_cfdi_id
                    WHERE cp.comprobante_cfdi_id=@comprobante_pago_id
                    ORDER BY cpf.factura_id, cpf.parcialidad";

                sql2 = @"SELECT ISNULL(MAX(cpf.parcialidad),0) AS ultima_parcialidad
                            FROM tbl_comprobante_pago_facturas cpf
	                            INNER JOIN tbl_comprobante_pago_detalle cpd ON cpf.comprobante_pago_detalle_id=cpd.id
	                            INNER JOIN tbl_comprobantes_pago cp ON cpd.comprobante_pago_id=cp.comprobante_cfdi_id
								INNER JOIN tbl_comprobantes_cfdi cfdi ON cp.comprobante_cfdi_id=cfdi.id
                            WHERE factura_id=@factura_id AND ISNULL(DATALENGTH(cfdi.sello),0) > 0 AND cancelado=0";

                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("comprobante_pago_id", comprobantePago.ID),
                    ASDatabase.ASDBParameter.CreateParameter("factura_id", -1));

                factura_id = -1;
                ultima_parcialidad = 0;
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    if (factura_id != Convert.ToInt32(record.GetValue("factura_id")))
                    {
                        factura_id = Convert.ToInt32(record.GetValue("factura_id"));
                        ultima_parcialidad = 0;

                        // Obtener ultima parcialidad sellada de la factura
                        ultima_parcialidad = Convert.ToInt32(ASDatabase.ExecuteScalar(sql2,
                            ASDatabase.ASDBParameter.CreateParameter("factura_id", factura_id)));
                    }
                    ultima_parcialidad++;
                    if (ultima_parcialidad < Convert.ToInt32(record.GetValue("parcialidad")))
                    {
                        valido = false;
                        break;
                    }
                }
            }
            catch (Exception e)
            {
                throw new ASException("Error al intentar validad parcialidades.", e);
            }

            return valido;
        }
        public static bool ValidarCancelarParcialidades(int id)
        {
            bool valido;
            string sql;
            ASDatabase.ASDBTable asTable;

            valido = false;
            try
            {
                // Obtener facturas que se van a sellar, en orden de parcialidad
                sql = @"SELECT f.comprobante_cfdi_id, f.parcialidad, MAX(cpf.parcialidad), f.parcialidad-(MAX(cpf.parcialidad)+1)
	                FROM tbl_comprobante_pago_facturas cpf
		                INNER JOIN tbl_comprobante_pago_detalle cpd ON cpf.comprobante_pago_detalle_id=cpd.id
		                INNER JOIN tbl_facturas f ON cpf.factura_id=f.comprobante_cfdi_id
	                WHERE comprobante_cfdi_id=@comprobante_pago_id
	                GROUP BY f.comprobante_cfdi_id, f.parcialidad
	                HAVING f.parcialidad-(MAX(cpf.parcialidad)+1) > 0";

                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("comprobante_pago_id", id));
                if (asTable.Records.Count == 0)
                    return true;
            }
            catch (Exception e)
            {
                throw new ASException("Error al intentar validad parcialidades.", e);
            }

            return valido;
        }
        public override void Cancelar(string claveMotivoCancelacion, string folioSustitucionCancelacion, string clavePrivada = null, string keyPath = null, string certPath = null, string motivoCancelacion = null)
        {
            if (!ComprobantePago.ValidarCancelarParcialidades(ID))
                throw new ASSafeMessageException("Existen pagos posteriores para una o más de las facturas pagadas en este comprobante. Para cancelar este comprobante es necesario cancelar primero los pagos posteriores.");

            try
            {
                base.Cancelar(claveMotivoCancelacion, folioSustitucionCancelacion, clavePrivada, keyPath, certPath, motivoCancelacion);
                if (Timbrado)
                    SustituirConNuevoPago();
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar cancelar comprobante de pago.");
            }
        }
        public void SustituirConNuevoPago()
        {
            ComprobantePago nvoComprobantePago;

            nvoComprobantePago = new ComprobantePago(this.EmitidoRecibido);
            nvoComprobantePago.EmpresaID = this.EmpresaID;
            nvoComprobantePago.ClienteID = this.ClienteID;
            nvoComprobantePago.MonedaID = this.MonedaID;
            nvoComprobantePago.LugarExpedicion = this.LugarExpedicion;
            nvoComprobantePago.SustituyeAComprobantePagoID = this.ID;
            nvoComprobantePago.Save();

            // Sustitución de los CFDI previos
            nvoComprobantePago.Read(nvoComprobantePago.ID);
            nvoComprobantePago.AgregarComprobanteRelacionado("04", ID);

            PagoCancelaID = nvoComprobantePago.ID;
        }

        public static List<ComprobantePago> BuscarEmitidos(List<ComprobantePago> lista, string textoBuscar)
        {
            textoBuscar = textoBuscar.ToLower().Trim();
            if (!string.IsNullOrEmpty(textoBuscar))
                lista = lista.FindAll(
                    cfdi => cfdi.Numero.ToString() == textoBuscar ||
                    cfdi.UUID?.ToLower() == textoBuscar ||
                    (cfdi.Cliente.Nombre ?? "").ToLower().Contains(textoBuscar) ||
                    (cfdi.Cliente.RFC ?? "").ToLower().Contains(textoBuscar) ||
                    (cfdi.Cliente.NombreFiscal ?? "").ToLower().Contains(textoBuscar));

            return lista;
        }
        #endregion
    }
}
