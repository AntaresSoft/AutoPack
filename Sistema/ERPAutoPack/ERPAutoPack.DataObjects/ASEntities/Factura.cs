using AntaresSoft;
using AntaresSoft.CFDI;
using AntaresSoft.Inventarios;
using AntaresSoft.Modulos;
using ERPAutoPack.DataObjects.Exceptions;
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
        private string _descripcion;
        private int _orden_compra_id;
        private string _orden_compra;
        private int _vendedor_id;
        private string _vendedor_nombre;
        private double _costo;
        private bool _tax_exempt;

        private bool _aplicar_inventario;
        private bool _inventario_parcial;
        private bool _inventario_procesado;
        private int _salida_id;
        private string _salida_id_list;

        private int _direccion_envio_id;

        private OrdenCompra _ordenCompra;
        private Vendedor _vendedor;

        private Salida _salida;

        private Direccion _direccionEnvio;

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
        public string Descripcion
        {
            get => _descripcion;
            set => _descripcion = value;
        }
        public int OrdenCompraID
        {
            get => _orden_compra_id;
            set => _orden_compra_id = value;
        }
        public string OrdenCompraFolio
        {
            get => _orden_compra;
            set => _orden_compra = value;
        }
        public int VendedorID
        {
            get => _vendedor_id;
            set => _vendedor_id = value;
        }
        public string VendedorNombre
        {
            get => _vendedor_nombre;
            set => _vendedor_nombre = value;
        }
        public double Costo
        {
            get => _costo;
            set => _costo = value;
        }
        public double Ganancia => Subtotal - Costo;
        public bool TaxExempt
        {
            get => _tax_exempt;
            set => _tax_exempt = value;
        }
        public string EstatusPago => Cancelado ? "Cancelado" : Pagada ? "Pagada" : Pago > 0 ? "Pago parcial" : "Pendiente";

        public bool AplicarInventario
        {
            get => _aplicar_inventario;
            private set => _aplicar_inventario = value;
        }
        public bool InventarioParcial
        {
            get => _inventario_parcial;
            private set => _inventario_parcial = value;
        }
        public bool InventarioProcesado
        {
            get => _inventario_procesado;
            private set => _inventario_procesado = value;
        }
        public int SalidaID
        {
            get => _salida_id;
            private set => _salida_id = value;
        }
        public List<int> SalidaIDList
        {
            get => _salida_id_list == null ? new List<int>() : _salida_id_list?.Split('|').Select(id => Convert.ToInt32(id)).ToList();
            private set => _salida_id_list = string.Join("|", value);
        }

        public int DireccionEnvioID
        {
            get => _direccion_envio_id;
            set => _direccion_envio_id = value;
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
        public Vendedor Vendedor
        {
            get
            {
                if (_vendedor == null)
                    _vendedor = new Vendedor();
                if (_vendedor_id != -1 && _vendedor.NotSet)
                    _vendedor.Read(_vendedor_id);
                return _vendedor;
            }
        }

        public Salida Salida
        {
            get
            {
                if (_salida == null)
                    _salida = new Salida();
                if (_salida_id != -1 && _salida.NotSet)
                    _salida.Read(_salida_id);
                return _salida;
            }
        }
        public List<Salida> SalidaList
        {
            get
            {
                List<Salida> salidas;

                salidas = new List<Salida>();
                foreach (int salidaId in SalidaIDList)
                    salidas.Add(new Salida(salidaId));

                return salidas;
            }
        }

        public Direccion DireccionEnvio
        {
            get
            {
                if (_direccionEnvio == null)
                    _direccionEnvio = new Direccion();
                if (_direccion_envio_id != -1 && _direccionEnvio.NotSet)
                    _direccionEnvio.Read(_direccion_envio_id);

                return _direccionEnvio;
            }
        }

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
            sqlInsert = "INSERT INTO " + tblName + @"(comprobante_cfdi_id, descripcion, orden_compra_id, orden_compra, vendedor, costo, vendedor_id, direccion_envio_id,
                    aplicar_inventario, inventario_parcial, inventario_procesado, salida_id, salida_id_list, tax_exempt) 
                VALUES (@id, @descripcion, @orden_compra_id, @orden_compra, @vendedor, @costo, @vendedor_id, @direccion_envio_id,
                    @aplicar_inventario, @inventario_parcial, @inventario_procesado, @salida_id, @salida_id_list, @tax_exempt)";
            sqlUpdate = "UPDATE " + tblName + @" SET 
                    iva=@iva, ieps=@ieps, ret_iva=@ret_iva, ret_isr=@ret_isr, ret_ieps=@ret_ieps,
                    pago=@pago, pago_pendiente=@pago_pendiente, pagada=@pagada, parcialidad=@parcialidad,
                    fecha_programada_pago=@fecha_programada_pago,
                    descripcion=@descripcion, orden_compra_id=@orden_compra_id, orden_compra=@orden_compra, vendedor=@vendedor, costo=@costo, vendedor_id=@vendedor_id,
                    aplicar_inventario=@aplicar_inventario, inventario_parcial=@inventario_parcial, inventario_procesado=@inventario_procesado,
                    salida_id=@salida_id, salida_id_list=@salida_id_list, direccion_envio_id=@direccion_envio_id,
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
            _descripcion = null;
            _orden_compra_id = -1;
            _orden_compra = null;
            _vendedor_id = -1;
            _vendedor_nombre = null;
            _costo = 0;
            _tax_exempt = false;

            _aplicar_inventario = false;
            _inventario_parcial = false;
            _inventario_procesado = false;
            _salida_id = -1;
            _salida_id_list = null;
            _direccion_envio_id = -1;

            _ordenCompra = null;
            _vendedor = null;

            _salida = null;
            _direccionEnvio = null;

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
            record.AddColumn("descripcion", _descripcion);
            record.AddColumn("orden_compra_id", _orden_compra_id, -1);
            record.AddColumn("orden_compra", _orden_compra);
            record.AddColumn("vendedor_id", _vendedor_id, -1);
            record.AddColumn("vendedor", _vendedor_nombre);
            record.AddColumn("costo", _costo);
            record.AddColumn("tax_exempt", _tax_exempt);

            record.AddColumn("aplicar_inventario", _aplicar_inventario);
            record.AddColumn("inventario_parcial", _inventario_parcial);
            record.AddColumn("inventario_procesado", _inventario_procesado);
            record.AddColumn("salida_id", _salida_id, -1);
            record.AddColumn("salida_id_list", _salida_id_list);

            record.AddColumn("direccion_envio_id", _direccion_envio_id, -1);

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
                    case "descripcion": _descripcion = field.ValueString(); break;
                    case "orden_compra_id": _orden_compra_id = field.ValueInt32(-1); break;
                    case "orden_compra": _orden_compra = field.ValueString(); break;
                    case "vendedor_id": _vendedor_id = field.ValueInt32(-1); break;
                    case "vendedor": _vendedor_nombre = field.ValueString(); break;
                    case "costo": _costo = field.ValueDouble(); break;
                    case "tax_exempt": _tax_exempt = field.ValueBoolean(); break;

                    case "aplicar_inventario": _aplicar_inventario = field.ValueBoolean(); break;
                    case "inventario_parcial": _inventario_parcial = field.ValueBoolean(); break;
                    case "inventario_procesado": _inventario_procesado = field.ValueBoolean(); break;
                    case "salida_id": _salida_id = field.ValueInt32(-1); break;
                    case "salida_id_list": _salida_id_list = field.ValueString(); break;

                    case "direccion_envio_id": _direccion_envio_id = field.ValueInt32(-1); break;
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
                            cfd.AddConceptoTraslado(concepto, ASFacturas.Constants.TiposImpuesto.IVA, ASFacturas.Constants.TiposFactor.Tasa, detalle.IVAPorc);
                        else
                            cfd.AddConceptoTraslado(concepto, ASFacturas.Constants.TiposImpuesto.IVA, ASFacturas.Constants.TiposFactor.Exento);
                    if (detalle.IEPS > 0 ||
                        (detalle.ProductoConfigCFDI?.IEPSAplicar).GetValueOrDefault() || (detalle.ProductoConfigCFDI?.IEPSExento).GetValueOrDefault())
                        if (!(detalle.ProductoConfigCFDI?.IEPSExento).GetValueOrDefault())
                            if ((!detalle.ProductoConfigCFDI?.IEPSCuota).GetValueOrDefault())
                                cfd.AddConceptoTraslado(concepto, ASFacturas.Constants.TiposImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Tasa, detalle.IEPSPorc);
                            else
                                cfd.AddConceptoTraslado(concepto, ASFacturas.Constants.TiposImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Cuota, detalle.IEPSPorc);
                        else
                            cfd.AddConceptoTraslado(concepto, ASFacturas.Constants.TiposImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Exento);

                    // Retenciones
                    if (detalle.RetISR > 0)
                        cfd.AddConceptoRetencion(concepto, ASFacturas.Constants.TiposImpuesto.ISR, ASFacturas.Constants.TiposFactor.Tasa, detalle.ISRPorc);
                    if (detalle.RetIVA > 0)
                        cfd.AddConceptoRetencion(concepto, ASFacturas.Constants.TiposImpuesto.IVA, ASFacturas.Constants.TiposFactor.Tasa, detalle.RetIVA / (concepto.Importe - concepto.Descuento));
                    if (detalle.RetIEPS > 0)
                        cfd.AddConceptoRetencion(concepto, ASFacturas.Constants.TiposImpuesto.IEPS, ASFacturas.Constants.TiposFactor.Tasa, detalle.IEPSPorc);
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

            if (!AplicarInventario && AplicarInventarioProductos)
            {
                AplicarInventario = true;
                Save();
            }

            base.AfterSellado();
        }
        internal override void AfterCancelado()
        {
            if (SalidaID != -1 && !SalidaIDList.Any())
                Salida.Cancelar();
            else
                foreach (Salida salida in SalidaList)
                    salida.Cancelar();

            foreach (Gasto gasto in Gasto.GetFacturaGastos(ID))
                gasto.Cancelar();

            base.AfterCancelado();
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

            IgnoreLogRegistryHeader = true;
            Save();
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

        internal void SetDatosInventario(bool aplicarInventario, bool inventarioParcial, bool inventarioProcesado,
            int salidaId, List<int> salidaIdList)
        {
            AplicarInventario = aplicarInventario;
            InventarioParcial = inventarioParcial;
            InventarioProcesado = inventarioProcesado;
            SalidaID = salidaId;
            SalidaIDList = salidaIdList;
        }
        private void GetCostos(bool pendientesInvProcesado = false)
        {
            double iva;
            Gasto gasto;
            if ((Timbrado || pendientesInvProcesado) && (InventarioProcesado || InventarioParcial) && !Cancelado)
            {
                foreach (FacturaDetalle detalle in FacturaDetalle.Where(dtl => dtl.ProductoID != -1 &&
                dtl.InventarioProcesado && !dtl.CostosGenerados))
                {   
                    iva = EmpresaDatosFiscales.GetIVAPorcByEmpresaID(EmpresaID);
                    foreach (SalidaDetalleCosto detalleCosto in detalle.SalidaDetalle.DetalleCostos.OrderBy(dtlc => dtlc.Fecha))
                        if (detalleCosto.ExistenciaCosto.Costo > 0)
                        {
                            gasto = new Gasto();
                            gasto.EmpresaID = EmpresaID;
                            gasto.Fecha = DateTime.Now;
                            gasto.Concepto = string.Format("Costo - {0}", detalle.Concepto);
                            gasto.Subtotal = detalleCosto.ExistenciaCosto.Costo * detalleCosto.Cantidad;
                            gasto.IVA = iva;
                            gasto.MonedaID = detalleCosto.ExistenciaCosto.MonedaID;
                            gasto.TipoCambio = detalleCosto.ExistenciaCosto.TipoCambio;
                            gasto.CostoUnitario = detalleCosto.ExistenciaCosto.Costo;
                            gasto.Cantidad = detalleCosto.Cantidad;
                            gasto.ClienteID = ClienteID;
                            gasto.FacturaID = ID;
                            gasto.FacturaFolio = SerieNumero;
                            gasto.FacturaDetalleID = detalle.ID;
                            gasto.ProductoCodigo = detalle.Codigo;
                            gasto.ExistenciaCostoID = detalleCosto.ExistenciaCostoID;

                            gasto.Save();
                        }

                    detalle.CostosGenerados = true;
                    detalle.Save();
                }
            }
        }
        #endregion

        #region Public Methods
        public static List<Factura> GetFacturasEmitidas(int empresaId, bool addEmpty = false, bool incluir_cancelados = false, string buscarOrdenCompra = null)
        {
            string sql;
            Factura item;
            List<Factura> itemList;
            ASDatabase.ASDBTable asTable;
            List<ASDatabase.ASDBParameter> parameters;

            itemList = new List<Factura>();
            sql = @"SELECT
                        cfdi.*, f.*,
	                c.id AS c_id, c.borrado AS c_borrado, c.nombre AS c_nombre, c.rfc AS c_rfc, c.nombre_fiscal AS c_nombre_fiscal,
	                m.id AS m_id, m.clave AS m_clave, m.descripcion AS m_descripcion
                FROM tbl_comprobantes_cfdi cfdi INNER JOIN " + new Factura(ComprobanteCFDIEmitidoRecibido.Emitido).tblName + @" f ON cfdi.id=f.comprobante_cfdi_id
	                INNER JOIN tbl_clientes c ON cfdi.cliente_id=c.id
	                INNER JOIN tbl_monedas m ON cfdi.moneda_id=m.id
                WHERE cfdi.empresa_id=@empresa_id AND cfdi.emitido_recibido='E' AND cfdi.borrado=0" + (!incluir_cancelados ? " AND cfdi.cancelado=0" : "");
            if (!string.IsNullOrEmpty(buscarOrdenCompra))
                sql += " AND (f.orden_compra=@orden_compra OR cfdi.id IN (SELECT factura_id FROM tbl_factura_detalle WHERE orden_compra=@orden_compra))";
            try
            {
                parameters = new List<ASDatabase.ASDBParameter>();
                parameters.Add(ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (!string.IsNullOrEmpty(buscarOrdenCompra))
                    parameters.Add(ASDatabase.ASDBParameter.CreateParameter("orden_compra", buscarOrdenCompra));
                asTable = ASDatabase.FillTable(sql, parameters.ToArray());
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
                    (cfdi.Cliente.NombreFiscal ?? "").ToLower().Contains(textoBuscar) ||
                    (cfdi.Descripcion ?? "").ToLower().Contains(textoBuscar) ||
                    (cfdi.VendedorNombre ?? "").ToLower().Contains(textoBuscar) ||
                    (cfdi.OrdenCompraFolio ?? "").ToLower().Contains(textoBuscar));

            return lista;
        }

        public static DateTime? GetFechaProgramacionPago(Factura factura, Cliente cliente = null) => factura.GetFechaProgramacionPago(cliente);

        public void CancelarInvoice()
        {
            NoEsCFDI = true;
            Cancelar(null);
        }

        public void GenerarCostosPendientes()
        {
            GetCostos(true);
        }

        #region Inventarios
        public bool AplicarInventarioProductos => FacturaDetalle.Any(d => d.AplicarInventario);
        public void Procesar(int almacenId, int localidadId = -1, bool procesarSoloConStock = false)
        {
            Salida salida;
            SalidaDetalle salidaDetalle;

            if (NotSet)
                throw new ASSafeMessageException("La factura no existe");
            if (Cancelado)
                throw new ASSafeMessageException("La factura está cancelada. El inventario no puede ser procesado.");
            if (!Guardado || !Timbrado)
                throw new ASSafeMessageException("La factura no ha sido timbrada. El inventario no puede ser procesado.");
            if (!AplicarInventario)
                throw new ASSafeMessageException("La factura no contiene productos que apliquen inventario");

            if (InventarioProcesado)
                return;

            try
            {
                if (localidadId != -1)
                    foreach (FacturaDetalle detalle in FacturaDetalle.Where(d => d.AplicarInventario && !d.InventarioProcesado))
                        if (ConteoCiclico.IsLocalidadBloqueada(localidadId))
                            throw new ASSafeMessageException(string.Format("Localidad {0} se encuentra bloqueada por conteo cíclico", new Localidad(localidadId).Codigo));

                IgnoreLogRegistryHeader = true;

                if (SalidaID == -1 || InventarioParcial && Salida.Procesado)
                {
                    salida = Salida.CrearSalidaEnlazada(EmpresaID, ID, "Factura", SerieNumero);
                    SalidaID = salida.ID;
                    SalidaIDListAdd(SalidaID);
                    Save();
                }
                else
                {
                    salida = Salida;

                    if (salida.Procesado)
                    {
                        InventarioProcesado = true;
                        Save();
                        return;
                    }

                    foreach (SalidaDetalle detalle in salida.Detalle.Where(d => !d.Procesado))
                        SalidaDetalle.Delete(detalle.ID);
                    salida.ClearDetalle();
                }

                foreach (FacturaDetalle detalle in FacturaDetalle.Where(d => d.AplicarInventario && !d.InventarioProcesado))
                {
                    salidaDetalle = new SalidaDetalle();
                    salidaDetalle.SalidaID = salida.ID;
                    salidaDetalle.ProductoID = detalle.ProductoID;
                    salidaDetalle.Cantidad = detalle.Cantidad;
                    salidaDetalle.AlmacenID = almacenId;
                    salidaDetalle.LocalidadID = localidadId;
                    salidaDetalle.UnidadMedidaID = detalle.UnidadMedidaID;
                    salidaDetalle.UnidadMedidaFactor = detalle.Producto.GetUnidadMedidaFactor(detalle.Producto.UnidadMedidaSalidaID, detalle.UnidadMedidaID);

                    if (!procesarSoloConStock || ValidarExistencia(salidaDetalle))
                    {
                        salidaDetalle.Save();

                        detalle.SalidaDetalleID = salidaDetalle.ID;
                        detalle.Save();
                    }
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar procesar el inventario de la factura");
            }

            try
            {
                salida.Procesar();

                if (salida.Procesado)
                {
                    InventarioProcesado = true;
                    Save();
                }

                foreach (FacturaDetalle detalle in FacturaDetalle.Where(d => d.AplicarInventario && !d.InventarioProcesado && d.SalidaDetalleID != -1))
                {
                    salidaDetalle = new SalidaDetalle(detalle.SalidaDetalleID);
                    if (!salidaDetalle.NotSet && salidaDetalle.Procesado)
                    {
                        detalle.InventarioProcesado = true;
                        detalle.Save();
                    }
                }

                if (procesarSoloConStock && FacturaDetalle.Any(d => d.AplicarInventario && !d.InventarioProcesado))
                {
                    InventarioProcesado = false;
                    InventarioParcial = true;
                    Save();
                }

                AddRegistryHeaderLog("Inventario Procesado");
            }
            catch (ASInventarioNoToStockException e)
            {
                throw e;
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar marcar factura como inventario procesado");
            }

            try
            {
                GetCostos();
                AddRegistryHeaderLog("Costos agregados automáticamente a la factura");
            }
            catch (Exception e)
            {
                throw new ASAfterSelladoException("El inventario ha sido procesado correctamente pero ocurrió un error al generar los gastos automáticos", e);
            }
        }
        private bool ValidarExistencia(SalidaDetalle detalle)
        {
            return !(detalle.LocalidadID == -1 && !ASInventarios.ValidarExistencia(detalle.Producto, detalle.Almacen, detalle.Cantidad / detalle.UnidadMedidaFactor, detalle.UnidadMedidaID) ||
                detalle.LocalidadID != -1 && !ASInventarios.ValidarExistencia(detalle.Producto, detalle.Localidad, detalle.Cantidad / detalle.UnidadMedidaFactor, detalle.UnidadMedidaID));
        }
        private void SalidaIDListAdd(int id)
        {
            List<int> salidaIdList = SalidaIDList;
            salidaIdList.Add(id);
            SalidaIDList = salidaIdList;
        }
        #endregion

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
