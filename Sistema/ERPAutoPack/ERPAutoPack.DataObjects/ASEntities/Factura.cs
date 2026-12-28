using AntaresSoft;
using AntaresSoft.CFDI;
using AntaresSoft.Modulos;
using ERPAutoPack.DataObjects.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Factura : ComprobanteCFDI, ITerminosCondiciones
    {
        #region Private Fields
        protected int _comprobante_cfdi_id;
        protected double _iva;
        protected double _ieps;
        protected double _ret_iva;
        protected double _ret_isr;
        protected double _ret_ieps;
        private double _pago;
        private double _pago_pendiente;
        private bool _pagada;
        private int _parcialidad;
        private DateTime? _fecha_programada_pago;
        private bool _tax_exempt;

        private List<FacturaDetalle> _facturaDetalle;
        private bool _detalleLoaded;
        private List<FacturaTerminoCondicion> _terminosCondiciones;
        private bool _terminosCondicionesLoaded;

        private bool agregando;
        private bool _prev_tax_exempt;
        #endregion

        #region Public Properties
        public double IVA
        {
            get => _iva;
        }
        public double IEPS
        {
            get => _ieps;
        }
        public double RetIVA
        {
            get => _ret_iva;
        }
        public double RetISR
        {
            get => _ret_isr;
        }
        public double RetIEPS
        {
            get => _ret_ieps;
        }
        public double Pago
        {
            get => _pago;
            set => _pago = value;
        }
        public double Saldo
        {
            get => Total - Pago;
        }
        public double PagoPendiente
        {
            get => _pago_pendiente;
            set => _pago_pendiente = value;
        }
        public bool Pagada
        {
            get => _pagada || Saldo < 1;
        }
        public int Parcialidad
        {
            get => _parcialidad;
            set => _parcialidad = value;
        }
        public DateTime? FechaProgramadaPago
        {
            get => _fecha_programada_pago;
            set => _fecha_programada_pago = value;
        }
        public bool TaxExempt
        {
            get => _tax_exempt;
            set => _tax_exempt = value;
        }
        public string EstatusPago => Cancelado ? "Cancelado" : Pagada ? "Pagada" : Pago > 0 ? "Pago parcial" : "Pendiente";

        public List<FacturaDetalle> FacturaDetalle
        {
            get
            {
                GetDetalle();
                return _facturaDetalle;
            }
        }

        public bool NoEsCFDI;
        #endregion

        #region Constructors
        public Factura(ComprobanteCFDIEmitidoRecibido emitidoRecibido) : base(emitidoRecibido) { }
        public Factura(int id) : base(id) { }
        public Factura(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            base.Init();
            tblName = "tbl_facturas";
            objName = "Factura";
            sqlSelect = "SELECT * FROM tbl_comprobantes_cfdi c INNER JOIN " + tblName + " f ON c.id=f.comprobante_cfdi_id WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(comprobante_cfdi_id, tax_exempt) 
                VALUES (@id, @tax_exempt)";
            sqlUpdate = "UPDATE " + tblName + @" SET 
                    iva=@iva, ieps=@ieps, ret_iva=@ret_iva, ret_isr=@ret_isr, ret_ieps=@ret_ieps,
                    pago=@pago, pago_pendiente=@pago_pendiente, pagada=@pagada, parcialidad=@parcialidad,
                    fecha_programada_pago=@fecha_programada_pago,
                    tax_exempt=@tax_exempt
                WHERE comprobante_cfdi_id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _comprobante_cfdi_id = -1;
            _tipo_comprobante = "I";
            _iva = 0;
            _ieps = 0;
            _ret_iva = 0;
            _ret_isr = 0;
            _ret_ieps = 0;
            _pago = 0;
            _pago_pendiente = 0;
            _pagada = false;
            _parcialidad = 1;
            _fecha_programada_pago = null;
            _tax_exempt = false;

            _facturaDetalle = new List<FacturaDetalle>();
            _detalleLoaded = false;
            _terminosCondiciones = new List<FacturaTerminoCondicion>();
            _terminosCondicionesLoaded = false;

            _prev_tax_exempt = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            if (IsNew)
                agregando = true;

            record.AddColumn("iva", _iva);
            record.AddColumn("ieps", _ieps);
            record.AddColumn("ret_iva", _ret_iva);
            record.AddColumn("ret_isr", _ret_isr);
            record.AddColumn("ret_ieps", _ret_ieps);
            record.AddColumn("pago", _pago);
            record.AddColumn("pago_pendiente", _pago_pendiente);
            record.AddColumn("pagada", _pagada);
            record.AddColumn("parcialidad", _parcialidad);
            record.AddColumn("fecha_programada_pago", _fecha_programada_pago);
            record.AddColumn("tax_exempt", _tax_exempt);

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
                    case "iva": _iva = field.ValueDouble(); break;
                    case "ieps": _ieps = field.ValueDouble(); break;
                    case "ret_iva": _ret_iva = field.ValueDouble(); break;
                    case "ret_isr": _ret_isr = field.ValueDouble(); break;
                    case "ret_ieps": _ret_ieps = field.ValueDouble(); break;
                    case "pago": _pago = field.ValueDouble(); break;
                    case "pago_pendiente": _pago_pendiente = field.ValueDouble(); break;
                    case "pagada": _pagada = field.ValueBoolean(); break;
                    case "parcialidad": _parcialidad = field.ValueInt32(); break;
                    case "fecha_programada_pago": _fecha_programada_pago = field.ValueDateTime(true); break;
                    case "tax_exempt": _tax_exempt = field.ValueBoolean(); break;
                    default: break;
                }
            }

            _prev_tax_exempt = _tax_exempt;
        }

        protected override bool ValidarParaGuardar(out string msg)
        {
            msg = null;

            if (!EsEditable)
                msg = "Esta factura no puede ser editada.";
            if (!FacturaDetalle.Exists(d => !d.EsNota))
                msg = "La factura está vacía.";
            if (!NoEsCFDI && FacturaDetalle.Exists(d => !d.EsNota && (string.IsNullOrEmpty(d.ClaveProdServ) || string.IsNullOrEmpty(d.ClaveUnidad))))
                msg = "Existen conceptos en la factura con código de producto/servicio del SAT o clave de unidad de medida del SAT sin asignar";

            return msg == null;
        }
        protected override bool ValidarParaCrearCFDI()
        {
            if (NoEsCFDI)
                return true;

            if (EmpresaID == -1) throw new ASSafeMessageException("No se ha indicado el emisor de la factura.");
            if (ClienteID == -1) throw new ASSafeMessageException("No se ha indicado el receptor de la factura.");
            if (MonedaID == -1) throw new ASSafeMessageException("No se ha indicado la moneda de la factura.");
            if (string.IsNullOrEmpty(MonedaClave)) throw new ASSafeMessageException("No se ha indicado la moneda clave de la factura.");
            if (MonedaClave == "XXX") throw new ASSafeMessageException("La moneda debe ser distinta de 'XXX' para los comprobantes de factura.");
            if (TipoCambio <= 0) TipoCambio = 1;
            if (string.IsNullOrEmpty(MetodoPago)) throw new ASSafeMessageException("No se ha indicado el método de pago de la factura.");
            if (string.IsNullOrEmpty(FormaPago)) throw new ASSafeMessageException("No se ha indicado la forma de pago de la factura.");
            if (string.IsNullOrEmpty(UsoCFDI)) throw new ASSafeMessageException("No se ha indicado el uso del CFDI de la factura.");
            if (string.IsNullOrEmpty(LugarExpedicion)) throw new ASSafeMessageException("No se ha indicado el lugar de expedición de la factura.");

            return true;
        }
        protected override void LlenarCFDIConceptos(CFD cfd)
        {
            // Llenar el detalle de la factura
            try
            {
                foreach (FacturaDetalle detalle in new List<FacturaDetalle>(FacturaDetalle).Where(fd => !fd.EsNota))
                {
                    var concepto = cfd.AddConcepto(
                        detalle.ClaveProdServ,
                        detalle.Codigo,
                        detalle.ClaveUnidad,
                        detalle.UnidadMedida,
                        detalle.Concepto,
                        detalle.Cantidad,
                        detalle.PrecioUnitario,
                        detalle.Descuento,
                        detalle.ObjetoImp
                        );

                    // Impuestos por concepto
                    // Traslados
                    if (detalle.IVA > 0 ||
                        detalle.Factura.Cliente.IVAAplicar && ((detalle.ProductoConfigCFDI?.IVAGravado).GetValueOrDefault() || (detalle.ProductoConfigCFDI?.IVAExento).GetValueOrDefault()) ||
                        detalle.Factura.Cliente.IVAGravado || detalle.Factura.Cliente.IVAExento)
                        if (!(detalle.ProductoConfigCFDI?.IVAExento).GetValueOrDefault() && !detalle.Factura.Cliente.IVAExento)
                            cfd.AddConceptoTraslado(concepto, ASFacturas.Constants.ClavesImpuesto.IVA, ASFacturas.Constants.TiposFactor.Tasa, detalle.IVAPorc);
                        else
                            cfd.AddConceptoTraslado(concepto, ASFacturas.Constants.ClavesImpuesto.IVA, ASFacturas.Constants.TiposFactor.Exento);
                    if (detalle.IEPS > 0 ||
                        (detalle.ProductoConfigCFDI?.IEPSAplicar).GetValueOrDefault() || (detalle.ProductoConfigCFDI?.IEPSExento).GetValueOrDefault())
                        if (!(detalle.ProductoConfigCFDI?.IEPSExento).GetValueOrDefault())
                            if ((!detalle.ProductoConfigCFDI?.IEPSCuota).GetValueOrDefault())
                                cfd.AddConceptoTraslado(concepto, ASFacturas.Constants.ClavesImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Tasa, detalle.IEPSPorc);
                            else
                                cfd.AddConceptoTraslado(concepto, ASFacturas.Constants.ClavesImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Cuota, detalle.IEPSPorc);
                        else
                            cfd.AddConceptoTraslado(concepto, ASFacturas.Constants.ClavesImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Exento);

                    // Retenciones
                    if (detalle.RetISR > 0)
                        cfd.AddConceptoRetencion(concepto, ASFacturas.Constants.ClavesImpuesto.ISR, ASFacturas.Constants.TiposFactor.Tasa, detalle.ISRPorc);
                    if (detalle.RetIVA > 0)
                        cfd.AddConceptoRetencion(concepto, ASFacturas.Constants.ClavesImpuesto.IVA, ASFacturas.Constants.TiposFactor.Tasa, detalle.RetIVA / (concepto.Importe - concepto.Descuento));
                    if (detalle.RetIEPS > 0)
                        cfd.AddConceptoRetencion(concepto, ASFacturas.Constants.ClavesImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Tasa, detalle.IEPSPorc);
                }
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrio un error al intentar leer el detalle de la factura.", e);
            }
        }
        public override void ValidarParaSellar()
        {
        }

        internal override void AfterSellado()
        {
            IgnoreLogRegistryHeader = true;

            // Programar fecha de pago
            if (MetodoPago == "PPD")
            {
                FechaProgramadaPago = GetFechaProgramacionPago();
                Save();
            }

            base.AfterSellado();
        }

        protected override void AfterSave()
        {
            if (agregando && !NoAgregarTerminosCondiciones)
                IniciarTerminosCondiciones();

            if (_prev_tax_exempt != _tax_exempt)
            {
                _prev_tax_exempt = _tax_exempt;
                foreach (FacturaDetalle detalle in FacturaDetalle)
                    detalle.Save();
            }

            base.AfterSave();
        }
        #endregion

        #region Private Methods
        internal string TblName => tblName;
        private void GetDetalle()
        {
            if (!_detalleLoaded)
                _facturaDetalle = ASEntities.FacturaDetalle.GetListByFacturaID(ID);

            _detalleLoaded = true;
        }

        internal void CalcularTotales()
        {
            if (EsEditable)
            {
                _subtotal = FacturaDetalle.Sum(d => d.Importe);
                _descuento = FacturaDetalle.Sum(d => d.Descuento);
                _impuestos_trasladados = FacturaDetalle.Sum(d => d.ImpuestosTrasladados);
                _impuestos_retenidos = FacturaDetalle.Sum(d => d.ImpuestosRetenidos);

                _iva = FacturaDetalle.Sum(d => d.IVA);
                _ieps = FacturaDetalle.Sum(d => d.IEPS);
                _ret_iva = FacturaDetalle.Sum(d => d.RetIVA);
                _ret_isr = FacturaDetalle.Sum(d => d.RetISR);
                _ret_ieps = FacturaDetalle.Sum(d => d.RetIEPS);

                IgnoreLogRegistryHeader = true;
                Save();
            }
        }
        internal void AgregarPagoPendiente(double pago)
        {
            Parcialidad++;
            PagoPendiente += pago;

            IgnoreLogRegistryHeader = true;
            Save();
        }
        internal void AgregarPago(double pago)
        {
            Pago += pago;
            PagoPendiente -= pago;

            IgnoreLogRegistryHeader = true;
            Save();

            AddRegistryHeaderLog("Pago recibido");
        }
        internal void CancelarPago(double pago, int parcialidad)
        {
            if (Timbrado)
                Pago -= pago;
            else
                PagoPendiente -= pago;
            Parcialidad = parcialidad;
            if (Pago < 0)
                Pago = 0;
            if (PagoPendiente < 0)
                PagoPendiente = 0;

            IgnoreLogRegistryHeader = true;
            Save();
            AddRegistryHeaderLog("Pago cancelado");
        }
        internal void AgregarEgreso(double importeEgreso)
        {
            Pago += importeEgreso;

            IgnoreLogRegistryHeader = true;
            Save();

            AddRegistryHeaderLog("Nota de crédito relacionada");
        }
        internal void CancelarEgreso(double importeEgreso)
        {
            Pago -= importeEgreso;
            if (Pago < 0)
                Pago = 0;

            IgnoreLogRegistryHeader = true;
            Save();
            AddRegistryHeaderLog("Nota de crédito cancelada");
        }
        private DateTime? GetFechaProgramacionPago(Cliente cliente = null)
        {
            DateTime fechaPago;

            if (cliente == null)
                cliente = Cliente;

            if (Timbrado && !Cancelado && FechaTimbrado != null &&
                cliente.ID != -1 && cliente.PeriodoDePago != null && cliente.DiaDePago != null)
            {
                fechaPago = FechaTimbrado.Value.Date.AddDays((double)cliente.PeriodoDePago);

                if (cliente.DiaDePago > fechaPago.DayOfWeek)
                    fechaPago = fechaPago.AddDays((double)(cliente.DiaDePago - fechaPago.DayOfWeek));
                else
                    fechaPago = fechaPago.AddDays((double)(7 + cliente.DiaDePago - fechaPago.DayOfWeek));

                return fechaPago;
            }

            return null;
        }
        #endregion

        #region Public Methods
        public static List<Factura> GetFacturasEmitidas(int empresaId, bool addEmpty = false, bool incluir_cancelados = false)
        {
            string sql;
            Factura item;
            List<Factura> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Factura>();
            sql = @"SELECT
                        cfdi.*, f.*,
	                c.id AS c_id, c.borrado AS c_borrado, c.nombre AS c_nombre, c.rfc AS c_rfc, c.nombre_fiscal AS c_nombre_fiscal,
	                m.id AS m_id, m.clave AS m_clave, m.descripcion AS m_descripcion
                FROM tbl_comprobantes_cfdi cfdi INNER JOIN " + new Factura(ComprobanteCFDIEmitidoRecibido.Emitido).tblName + @" f ON cfdi.id=f.comprobante_cfdi_id
	                INNER JOIN tbl_clientes c ON cfdi.cliente_id=c.id
	                INNER JOIN tbl_monedas m ON cfdi.moneda_id=m.id
                WHERE cfdi.empresa_id=@empresa_id AND cfdi.emitido_recibido='E' AND cfdi.borrado=0" + (!incluir_cancelados ? " AND cfdi.cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new Factura(ComprobanteCFDIEmitidoRecibido.Emitido));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Factura(ComprobanteCFDIEmitidoRecibido.Emitido);
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Factura(ComprobanteCFDIEmitidoRecibido.Emitido).objName + " list");
            }

            return itemList;
        }
        public static List<Factura> GetFacturasRecibidas(int empresaId, bool addEmpty = false, bool incluir_cancelados = false)
        {
            string sql;
            Factura item;
            List<Factura> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Factura>();
            sql = @"SELECT
                        cfdi.*, f.*,
	                p.id AS p_id, p.borrado AS p_borrado, p.nombre AS p_nombre, p.rfc AS p_rfc, p.nombre_fiscal AS p_nombre_fiscal,
	                m.id AS m_id, m.clave AS m_clave, m.descripcion AS m_descripcion
                FROM tbl_comprobantes_cfdi cfdi INNER JOIN " + new Factura(ComprobanteCFDIEmitidoRecibido.Recibido).tblName + @" f ON cfdi.id=f.comprobante_cfdi_id
	                INNER JOIN tbl_proveedores p ON cfdi.proveedor_id=p.id
	                INNER JOIN tbl_monedas m ON cfdi.moneda_id=m.id
                WHERE cfdi.empresa_id=@empresa_id AND cfdi.emitido_recibido='R' AND cfdi.borrado=0" + (!incluir_cancelados ? " AND cfdi.cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new Factura(ComprobanteCFDIEmitidoRecibido.Emitido));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Factura(ComprobanteCFDIEmitidoRecibido.Emitido);
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Factura(ComprobanteCFDIEmitidoRecibido.Recibido).objName + " list");
            }

            return itemList;
        }
        public static List<Factura> GetFacturasEmitidasPendientePago(int empresaId, bool incluirPagoPendiente = false, bool incluirPagadas = false) =>
            GetFacturasEmitidas(empresaId).Where(fact =>
                fact.MetodoPago == "PPD" &&
                fact.Timbrado &&
                (incluirPagadas || !fact.Pagada) &&
                !fact.Cancelado &&
                (!incluirPagoPendiente || fact.Saldo - fact.PagoPendiente > 0.01)).ToList();

        public static List<Factura> BuscarEmitidas(List<Factura> lista, string textoBuscar)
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

        public static DateTime? GetFechaProgramacionPago(Factura factura, Cliente cliente = null) => factura.GetFechaProgramacionPago(cliente);

        public void CancelarInvoice()
        {
            NoEsCFDI = true;
            Cancelar(null);
        }

        #region ITerminosCondiciones implementación
        public string TermCondAreaCode => "FAC";
        public bool NoAgregarTerminosCondiciones { get; set; } = false;

        public List<TerminoCondicion> TerminosCondiciones
        {
            get
            {
                GetTerminosCondiciones();
                return _terminosCondiciones.Select(tc => (TerminoCondicion)tc).ToList();
            }
        }

        public void IniciarTerminosCondiciones()
        {
            string sql;

            sql = "DELETE FROM " + new FacturaTerminoCondicion().TblName + " WHERE factura_id=@id";
            try
            {
                // Borrar términos y condiciones anteriormente agregados a factura
                ASDatabase.ExecuteNonQuery(sql, ASDatabase.ASDBParameter.CreateParameter("id", id));

                // Agregar términos y condiciones iniciales
                foreach (TerminoCondicion terminoCondicion in TerminoCondicion.GetList(_empresa_id).Where(tc => tc.Area == TermCondAreaCode))
                    AgregarTerminoCondicion(terminoCondicion.Descripcion);
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar iniciar los términos y condiciones.");
            }
        }
        public TerminoCondicion AgregarTerminoCondicion(string descripcion)
        {
            FacturaTerminoCondicion terminoCondicion;

            terminoCondicion = new FacturaTerminoCondicion();
            terminoCondicion.FacturaID = ID;
            terminoCondicion.Descripcion = descripcion;
            terminoCondicion.Save();

            return terminoCondicion;
        }
        public void GetTerminosCondiciones()
        {
            if (!_terminosCondicionesLoaded)
                _terminosCondiciones = FacturaTerminoCondicion.GetList(ID);

            _terminosCondicionesLoaded = true;
        }
        #endregion
        #endregion
    }
}
