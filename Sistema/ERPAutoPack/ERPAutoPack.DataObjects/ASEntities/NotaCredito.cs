using AntaresSoft;
using AntaresSoft.CFDI;
using AntaresSoft.Modulos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class NotaCredito : ComprobanteCFDI
    {
        #region Private Fields
        protected int _comprobante_cfdi_id;
        protected double _iva;
        protected double _ieps;
        protected double _ret_iva;
        protected double _ret_isr;
        protected double _ret_ieps;

        private List<NotaCreditoDetalle> _notaCreditoDetalle;
        private bool _detalleLoaded;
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

        public List<NotaCreditoDetalle> NotaCreditoDetalle
        {
            get
            {
                GetDetalle();
                return _notaCreditoDetalle;
            }
        }
        #endregion

        #region Constructors
        public NotaCredito(ComprobanteCFDIEmitidoRecibido emitidoRecibido) : base(emitidoRecibido) { }
        public NotaCredito(int id) : base(id) { }
        public NotaCredito(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            base.Init();
            tblName = "tbl_notas_credito";
            objName = "NotaCrédito";
            sqlSelect = "SELECT * FROM tbl_comprobantes_cfdi c INNER JOIN " + tblName + " nc ON c.id=nc.comprobante_cfdi_id WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(comprobante_cfdi_id) VALUES (@id)";
            sqlUpdate = "UPDATE " + tblName + @" SET 
                    iva=@iva, ieps=@ieps, ret_iva=@ret_iva, ret_isr=@ret_isr, ret_ieps=@ret_ieps
                WHERE comprobante_cfdi_id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _comprobante_cfdi_id = -1;
            _tipo_comprobante = "E";
            _usocfdi = "G02";
            _metodo_pago = "PUE";
            _iva = 0;
            _ieps = 0;
            _ret_iva = 0;
            _ret_isr = 0;
            _ret_ieps = 0;

            _notaCreditoDetalle = new List<NotaCreditoDetalle>();
            _detalleLoaded = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            _usocfdi = "G02";
            _metodo_pago = "PUE";
            base.SetRecordForSave(record);

            record.AddColumn("iva", _iva);
            record.AddColumn("ieps", _ieps);
            record.AddColumn("ret_iva", _ret_iva);
            record.AddColumn("ret_isr", _ret_isr);
            record.AddColumn("ret_ieps", _ret_ieps);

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
                    default: break;
                }
            }
        }

        protected override bool ValidarParaGuardar(out string msg)
        {
            msg = null;

            if (!EsEditable)
                msg = "Esta nota de crédito no puede ser editada.";
            if (!NotaCreditoDetalle.Exists(d => !d.EsNota))
                msg = "La nota de crédito está vacía.";
            if (NotaCreditoDetalle.Exists(d => !d.EsNota && (String.IsNullOrEmpty(d.ClaveProdServ) || String.IsNullOrEmpty(d.ClaveUnidad))))
                msg = "Existen conceptos en la nota de crédito con código de producto/servicio del SAT o clave de unidad de medida del SAT sin asignar";
            if (NotaCreditoDetalle.Exists(d => !d.EsNota && d.ClaveProdServ != "84111506"))
                msg = "La clave de producto del SAT de los conceptos de la nota de crédito deben de ser '84111506'";
            if (NotaCreditoDetalle.Exists(d => !d.EsNota && d.ClaveUnidad != "ACT"))
                msg = "La clave de unidad de medida del SAT de los conceptos de la nota de crédito deben de ser 'ACT'";

            return msg == null;
        }
        protected override bool ValidarParaCrearCFDI()
        {
            if (EmpresaID == -1) throw new ASSafeMessageException("No se ha indicado el emisor de la nota de crédito.");
            if (ClienteID == -1) throw new ASSafeMessageException("No se ha indicado el receptor de la nota de crédito.");
            if (MonedaID == -1) throw new ASSafeMessageException("No se ha indicado la moneda de la nota de crédito.");
            if (string.IsNullOrEmpty(MonedaClave)) throw new ASSafeMessageException("No se ha indicado la moneda clave de la nota de crédito.");
            if (TipoCambio <= 0) TipoCambio = 1;
            if (string.IsNullOrEmpty(MetodoPago)) throw new ASSafeMessageException("No se ha indicado el método de pago de la nota de crédito.");
            if (MetodoPago != "PUE") throw new ASSafeMessageException("El método de pago debe de ser 'PUE' para las notas de crédito.");
            if (string.IsNullOrEmpty(FormaPago)) throw new ASSafeMessageException("No se ha indicado la forma de pago de la nota de crédito.");
            if (string.IsNullOrEmpty(UsoCFDI)) throw new ASSafeMessageException("No se ha indicado el uso del CFDI de la nota de crédito.");
            if (UsoCFDI != "G02") throw new ASSafeMessageException("El uso de CFDI debe de ser 'G02' para las notas de crédito.");
            if (string.IsNullOrEmpty(LugarExpedicion)) throw new ASSafeMessageException("No se ha indicado el lugar de expedición de la nota de crédito.");
            if (string.IsNullOrEmpty(TipoRelacion)) throw new ASSafeMessageException("No se ha indicado el tipo de relación con el documento relacionado.");
            if (TipoRelacion != "01" && TipoRelacion != "03" && TipoRelacion != "04" && TipoRelacion != "07") throw new ASSafeMessageException("El tipo de relacion de la nota de crédito debe ser '01', '03', '04', o '07'.");

            return true;
        }
        protected override void LlenarCFDIConceptos(CFD cfd)
        {
            // Llenar el detalle de la nota de crédito
            try
            {
                foreach (NotaCreditoDetalle detalle in new List<NotaCreditoDetalle>(NotaCreditoDetalle).Where(fd => !fd.EsNota))
                {
                    // Datos de los conceptos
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
                    if (detalle.IVA > 0)
                        cfd.AddConceptoTraslado(concepto, ASFacturas.Constants.ClavesImpuesto.IVA, ASFacturas.Constants.TiposFactor.Tasa, detalle.IVAPorc);
                    if (detalle.IEPS > 0)
                        cfd.AddConceptoTraslado(concepto, ASFacturas.Constants.ClavesImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Tasa, detalle.IEPSPorc);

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
                throw new ASException("Ocurrio un error al intentar leer el detalle de la nota de crédito.", e);
            }
        }
        public override void ValidarParaSellar()
        {
        }

        internal override void AfterSellado()
        {
            base.AfterSellado();

            foreach (Factura factura in ComprobantesRelacionados
                .Where(comp => comp.Relacionado is Factura)
                .Select(comp => (Factura)comp.Relacionado)
                .Where(comp => comp.MetodoPago == "PPD"))
                factura.AgregarEgreso(Total * TipoCambio);
        }
        internal override void AfterCancelado()
        {
            base.AfterCancelado();

            foreach (Factura factura in ComprobantesRelacionados
                .Where(comp => comp.Relacionado is Factura)
                .Select(comp => (Factura)comp.Relacionado)
                .Where(comp => comp.MetodoPago == "PPD"))
                factura.CancelarEgreso(Total * TipoCambio);
        }
        #endregion

        #region Private Methods
        private void GetDetalle()
        {
            if (!_detalleLoaded)
                _notaCreditoDetalle = ASEntities.NotaCreditoDetalle.GetListByNotaCreditoID(ID);

            _detalleLoaded = true;
        }

        internal void CalcularTotales()
        {
            if (EsEditable)
            {
                _subtotal = NotaCreditoDetalle.Sum(d => d.Importe);
                _descuento = NotaCreditoDetalle.Sum(d => d.Descuento);
                _impuestos_trasladados = NotaCreditoDetalle.Sum(d => d.ImpuestosTrasladados);
                _impuestos_retenidos = NotaCreditoDetalle.Sum(d => d.ImpuestosRetenidos);

                _iva = NotaCreditoDetalle.Sum(d => d.IVA);
                _ieps = NotaCreditoDetalle.Sum(d => d.IEPS);
                _ret_iva = NotaCreditoDetalle.Sum(d => d.RetIVA);
                _ret_isr = NotaCreditoDetalle.Sum(d => d.RetISR);
                _ret_ieps = NotaCreditoDetalle.Sum(d => d.RetIEPS);

                IgnoreLogRegistryHeader = true;
                Save();
            }
        }
        #endregion

        #region Public Methods
        public static List<NotaCredito> GetNotasCreditoEmitidas(int empresaId, bool addEmpty = false, bool incluir_cancelados = false)
        {
            string sql;
            NotaCredito item;
            List<NotaCredito> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<NotaCredito>();
            sql = @"SELECT
                        cfdi.*, nc.*,
	                c.id AS c_id, c.borrado AS c_borrado, c.nombre AS c_nombre, c.rfc AS c_rfc, c.nombre_fiscal AS c_nombre_fiscal,
	                m.id AS m_id, m.clave AS m_clave, m.descripcion AS m_descripcion
                FROM tbl_comprobantes_cfdi cfdi INNER JOIN " + new NotaCredito(ComprobanteCFDIEmitidoRecibido.Emitido).tblName + @" nc ON cfdi.id=nc.comprobante_cfdi_id
	                INNER JOIN tbl_clientes c ON cfdi.cliente_id=c.id
	                INNER JOIN tbl_monedas m ON cfdi.moneda_id=m.id
                WHERE cfdi.empresa_id=@empresa_id AND cfdi.emitido_recibido='E' AND cfdi.borrado=0" + (!incluir_cancelados ? " AND cfdi.cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new NotaCredito(ComprobanteCFDIEmitidoRecibido.Emitido));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new NotaCredito(ComprobanteCFDIEmitidoRecibido.Emitido);
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new NotaCredito(ComprobanteCFDIEmitidoRecibido.Emitido).objName + " list");
            }

            return itemList;
        }
        public static List<NotaCredito> GetNotasCreditoRecibidas(int empresaId, bool addEmpty = false, bool incluir_cancelados = false)
        {
            string sql;
            NotaCredito item;
            List<NotaCredito> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<NotaCredito>();
            sql = @"SELECT
                        cfdi.*, nc.*,
	                p.id AS p_id, p.borrado AS p_borrado, p.nombre AS p_nombre, p.rfc AS p_rfc, p.nombre_fiscal AS p_nombre_fiscal,
	                m.id AS m_id, m.clave AS m_clave, m.descripcion AS m_descripcion
                FROM tbl_comprobantes_cfdi cfdi INNER JOIN " + new NotaCredito(ComprobanteCFDIEmitidoRecibido.Recibido).tblName + @" nc ON cfdi.id=nc.comprobante_cfdi_id
	                INNER JOIN tbl_empresas p ON cfdi.proveedor_id=p.id AND p.proveedor=1
	                INNER JOIN tbl_monedas m ON cfdi.moneda_id=m.id
                WHERE cfdi.empresa_id=@empresa_id AND cfdi.emitido_recibido='R' AND cfdi.borrado=0" + (!incluir_cancelados ? " AND cfdi.cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new NotaCredito(ComprobanteCFDIEmitidoRecibido.Emitido));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new NotaCredito(ComprobanteCFDIEmitidoRecibido.Emitido);
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new NotaCredito(ComprobanteCFDIEmitidoRecibido.Recibido).objName + " list");
            }

            return itemList;
        }

        public static List<NotaCredito> BuscarEmitidas(List<NotaCredito> lista, string textoBuscar)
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
