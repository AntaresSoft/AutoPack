using AntaresSoft;
using AntaresSoft.ASEntities;
using AntaresSoft.Modulos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ComprobantePagoFactura : ASEObject
    {
        #region Private Fields
        private int _comprobante_pago_detalle_id;
        private int _factura_id;
        private int _parcialidad;
        private double _saldo_anterior;
        private double _importe;
        private double _saldo_insoluto;
        private double _tipo_cambio;
        private string _objeto_imp;

        private ComprobantePagoDetalle _comprobantePagoDetalle;
        private Factura _factura;

        private List<ComprobantePagoImpuesto> _impuestos;
        private bool _impuestosLoaded;

        #endregion

        #region Public Properties
        public int ComprobantePagoDetalleID
        {
            get => _comprobante_pago_detalle_id;
            set => _comprobante_pago_detalle_id = value;
        }
        public int FacturaID
        {
            get => _factura_id;
            set => _factura_id = value;
        }
        public int Parcialidad
        {
            get => _parcialidad;
            set => _parcialidad = value;
        }
        public double SaldoAnterior
        {
            get => _saldo_anterior;
            set { _saldo_anterior = value; _saldo_insoluto = _saldo_anterior - _importe; }
        }
        public double Importe
        {
            get => _importe;
            set { _importe = value; _saldo_insoluto = _saldo_anterior - _importe; }
        }
        public double SaldoInsoluto
        {
            get => _saldo_insoluto;
        }
        public double TipoCambio
        {
            get => _tipo_cambio;
            set => _tipo_cambio = value;
        }
        public string ObjetoImp
        {
            get => _objeto_imp;
            set => _objeto_imp = value;
        }

        public ComprobantePagoDetalle ComprobantePagoDetalle
        {
            get
            {
                if (_comprobantePagoDetalle == null)
                    _comprobantePagoDetalle = new ComprobantePagoDetalle();
                if (_comprobante_pago_detalle_id != -1 && _comprobantePagoDetalle.NotSet)
                    _comprobantePagoDetalle.Read(_comprobante_pago_detalle_id);
                return _comprobantePagoDetalle;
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
        public ComprobantePagoFactura() : base() { }
        public ComprobantePagoFactura(int id) : base(id) { }
        public ComprobantePagoFactura(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_comprobante_pago_facturas";
            objName = "ComprobantePagoFactura";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(comprobante_pago_detalle_id, factura_id, parcialidad, saldo_anterior, importe, tipo_cambio, objeto_imp)
                VALUES (@comprobante_pago_detalle_id, @factura_id, @parcialidad, @saldo_anterior, @importe, @tipo_cambio, @objeto_imp)";
            sqlUpdate = "UPDATE " + tblName + @"
                SET comprobante_pago_detalle_id=@comprobante_pago_detalle_id, parcialidad=@parcialidad, saldo_anterior=@saldo_anterior, importe=@importe,
                    tipo_cambio=@tipo_cambio, objeto_imp=@objeto_imp
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _comprobante_pago_detalle_id = -1;
            _factura_id = -1;
            _parcialidad = 0;
            _saldo_anterior = 0;
            _importe = 0;
            _saldo_insoluto = 0;
            _tipo_cambio = 1;
            _objeto_imp = null;

            _comprobantePagoDetalle = null;
            _factura = null;

            _impuestos = new List<ComprobantePagoImpuesto>();
            _impuestosLoaded = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("comprobante_pago_detalle_id", _comprobante_pago_detalle_id);
            record.AddColumn("factura_id", _factura_id);
            record.AddColumn("parcialidad", _parcialidad);
            record.AddColumn("saldo_anterior", _saldo_anterior);
            record.AddColumn("importe", _importe);
            record.AddColumn("tipo_cambio", _tipo_cambio);
            record.AddColumn("objeto_imp", _objeto_imp);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "comprobante_pago_detalle_id": _comprobante_pago_detalle_id = field.ValueInt32(); break;
                    case "factura_id": _factura_id = field.ValueInt32(); break;
                    case "parcialidad": _parcialidad = field.ValueInt32(); break;
                    case "saldo_anterior": _saldo_anterior = field.ValueDouble(); break;
                    case "importe": _importe = field.ValueDouble(); break;
                    case "tipo_cambio": _tipo_cambio = field.ValueDouble(); break;
                    case "saldo_insoluto": _saldo_insoluto = field.ValueDouble(); break;
                    case "objeto_imp": _objeto_imp = field.ValueString(); break;
                    default: break;
                }
            }
        }

        protected override void AfterSave()
        {
            ComprobantePagoDetalle.CalcularTotales();

            base.AfterSave();
        }

        public static void Delete(int id)
        {
            string sql;
            ComprobantePagoFactura obj = new ComprobantePagoFactura(id);

            obj.BorrarImpuestos();
            Delete(id, obj.sqlDelete, obj.objName);
            obj.ComprobantePagoDetalle.ClearDetalle();

            if (obj.ComprobantePagoDetalle.Facturas.Count == 0)
                ComprobantePagoDetalle.Delete(obj.ComprobantePagoDetalleID);
            else
                obj.ComprobantePagoDetalle.CalcularTotales();

            // Actualizar parcialidad y pago pendiente en factura
            sql = @"UPDATE tbl_comprobante_pago_facturas SET parcialidad=parcialidad-1, saldo_anterior=saldo_anterior+@importe WHERE factura_id=@factura_id AND parcialidad>@parcialidad";
            ASDatabase.ExecuteNonQuery(sql,
                ASDatabase.ASDBParameter.CreateParameter("importe", obj.Importe * obj.TipoCambio),
                ASDatabase.ASDBParameter.CreateParameter("factura_id", obj.FacturaID),
                ASDatabase.ASDBParameter.CreateParameter("parcialidad", obj.Parcialidad));

            obj.Factura.Parcialidad--;
            obj.Factura.PagoPendiente -= obj.Importe * obj.TipoCambio;
            obj.Factura.Save();
        }
        #endregion

        #region Private Methods
        private void GetImpuestos()
        {
            if (!_impuestosLoaded)
                _impuestos = ComprobantePagoImpuesto.GetListByComprobantePagoFacturaID(ID);

            _impuestosLoaded = true;
        }
        internal void SetImpuestos()
        {
            double proporcionPago, impuestoBase;
            ComprobantePagoImpuesto impuestoDr;

            if (!IsNew)
                BorrarImpuestos();

            // Calcular la proporcion del pago
            proporcionPago = (Importe * TipoCambio) / Factura.Total;

            // Pago a impuestos trasladados
            // IVA
            foreach (var impuesto in Factura.FacturaDetalle.GroupBy(d => d.IVAPorc))
            {
                impuestoBase = impuesto.Sum(d => d.Total) * proporcionPago;
                if (impuestoBase > 0)
                    if (impuesto.Key > 0)
                        impuestoDr = ComprobantePagoImpuesto.AddImpuestoFacturaTraslado(ID, impuestoBase, ASFacturas.Constants.ClavesImpuesto.IVA, ASFacturas.Constants.TiposFactor.Tasa, impuesto.Key);
                    else if (impuesto.Key == 0)
                    {
                        // IVA 0
                        impuestoBase = Factura.FacturaDetalle.Where(d => d.IVAPorc == 0 && (d.ProductoConfigCFDI?.IVAGravado).GetValueOrDefault()).Sum(d => d.Total) * proporcionPago;
                        if (impuestoBase > 0)
                            impuestoDr = ComprobantePagoImpuesto.AddImpuestoFacturaTraslado(ID, impuestoBase, ASFacturas.Constants.ClavesImpuesto.IVA, ASFacturas.Constants.TiposFactor.Tasa, 0);
                        // IVA Exento
                        impuestoBase = Factura.FacturaDetalle.Where(d => d.IVAPorc == 0 && (d.ProductoConfigCFDI?.IVAExento).GetValueOrDefault()).Sum(d => d.Total) * proporcionPago;
                        if (impuestoBase > 0)
                            impuestoDr = ComprobantePagoImpuesto.AddImpuestoFacturaTraslado(ID, impuestoBase, ASFacturas.Constants.ClavesImpuesto.IVA, ASFacturas.Constants.TiposFactor.Exento, 0);
                    }
            }
            // IEPS
            foreach (var impuesto in Factura.FacturaDetalle.GroupBy(d => new { d.IEPSPorc, IEPSCuota = (d.ProductoConfigCFDI?.IEPSCuota).GetValueOrDefault() }))
            {
                impuestoBase = impuesto.Sum(d => d.Total) * proporcionPago;
                if (impuestoBase > 0)
                    if (impuesto.Key.IEPSPorc > 0 && !impuesto.Key.IEPSCuota)
                        impuestoDr = ComprobantePagoImpuesto.AddImpuestoFacturaTraslado(ID, impuestoBase, ASFacturas.Constants.ClavesImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Tasa, impuesto.Key.IEPSPorc);
                    else if (impuesto.Key.IEPSPorc > 0 && impuesto.Key.IEPSCuota)
                        impuestoDr = ComprobantePagoImpuesto.AddImpuestoFacturaTraslado(ID, impuestoBase, ASFacturas.Constants.ClavesImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Cuota, impuesto.Key.IEPSPorc);
                    else if (impuesto.Key.IEPSPorc == 0)
                    {
                        // IEPS 0
                        impuestoBase = Factura.FacturaDetalle.Where(d => d.IEPSPorc == 0 && (d.ProductoConfigCFDI?.IEPSAplicar).GetValueOrDefault()).Sum(d => d.Total) * proporcionPago;
                        if (impuestoBase > 0)
                            impuestoDr = ComprobantePagoImpuesto.AddImpuestoFacturaTraslado(ID, impuestoBase, ASFacturas.Constants.ClavesImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Tasa, 0);
                        // IEPS Exento
                        impuestoBase = Factura.FacturaDetalle.Where(d => d.IEPSPorc == 0 && (d.ProductoConfigCFDI?.IEPSExento).GetValueOrDefault()).Sum(d => d.Total) * proporcionPago;
                        if (impuestoBase > 0)
                            impuestoDr = ComprobantePagoImpuesto.AddImpuestoFacturaTraslado(ID, impuestoBase, ASFacturas.Constants.ClavesImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Exento, 0);
                    }
            }

            // Pago a impuestos retenidos
            // ISR
            if (Factura.FacturaDetalle.Any(d => d.RetISR > 0))
                foreach (var impuesto in Factura.FacturaDetalle.Where(d => d.RetISR > 0).GroupBy(d => d.ISRPorc))
                {
                    impuestoBase = impuesto.Sum(d => d.Total) * proporcionPago;
                    if (impuestoBase > 0)
                        impuestoDr = ComprobantePagoImpuesto.AddImpuestoFacturaRetencion(ID, impuestoBase, ASFacturas.Constants.ClavesImpuesto.ISR, ASFacturas.Constants.TiposFactor.Tasa, impuesto.Key);
                }
            // IVA
            if (Factura.FacturaDetalle.Any(d => d.RetIVA > 0))
                foreach (var impuesto in Factura.FacturaDetalle.Where(d => d.RetIVA > 0).GroupBy(d => d.RetIVAPorc))
                {
                    impuestoBase = impuesto.Sum(d => d.Total) * proporcionPago;
                    if (impuestoBase > 0)
                        impuestoDr = ComprobantePagoImpuesto.AddImpuestoFacturaRetencion(ID, impuestoBase, ASFacturas.Constants.ClavesImpuesto.IVA, ASFacturas.Constants.TiposFactor.Tasa, impuesto.Key);
                }
            // IEPS
            if (Factura.FacturaDetalle.Any(d => d.RetIEPS > 0))
                foreach (var impuesto in Factura.FacturaDetalle.Where(d => d.RetIEPS > 0).GroupBy(d => d.IEPSPorc))
                {
                    impuestoBase = impuesto.Sum(d => d.Total) * proporcionPago;
                    if (impuestoBase > 0)
                        impuestoDr = ComprobantePagoImpuesto.AddImpuestoFacturaRetencion(ID, impuestoBase, ASFacturas.Constants.ClavesImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Tasa, impuesto.Key);
                }

            ComprobantePagoDetalle.CalcularImpuestos();
        }
        private void BorrarImpuestos()
        {
            _impuestosLoaded = false;
            if (Impuestos.Any())
            {
                foreach (ComprobantePagoImpuesto impuesto in new List<ComprobantePagoImpuesto>(Impuestos).OrderByDescending(i => i.ID))
                    ComprobantePagoImpuesto.Delete(impuesto.ID);
                Impuestos.Clear();

                ComprobantePagoDetalle.CalcularImpuestos();
            }
        }
        #endregion

        #region Public Methods
        public static List<ComprobantePagoFactura> GetListByComprobantePagoDetalleID(int comprobantePagoDetalleId)
        {
            string sql;
            ComprobantePagoFactura item;
            List<ComprobantePagoFactura> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ComprobantePagoFactura>();
            sql = @"SELECT * FROM " + new ComprobantePagoFactura().tblName + " WHERE comprobante_pago_detalle_id=@comprobante_pago_detalle_id ORDER BY id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("comprobante_pago_detalle_id", comprobantePagoDetalleId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ComprobantePagoFactura();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ComprobantePagoFactura().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
