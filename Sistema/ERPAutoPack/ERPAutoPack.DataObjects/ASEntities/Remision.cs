using AntaresSoft;
using AntaresSoft.Inventarios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Remision : ASRegistryHeaderObject
    {
        #region Private Fields
        private int _empresa_id;
        private int _cliente_id;
        private DateTime _fecha;
        private int _numero;
        private string _descripcion;
        private string _nota;
        private double _subtotal;
        private double _descuento;
        private double _impuesto;
        private double _total;
        private int _moneda_id;
        private double _tipo_cambio;
        private bool _guardado;
        private bool _cancelado;
        private DateTime? _fecha_cancelado;
        private int _cancelado_por_id;
        private int _vendedor_id;
        private string _vendedor_nombre;
        private string _orden_compra;
        private double _costo;
        private int _estatus;

        private bool _aplicar_inventario;
        private bool _inventario_parcial;
        private bool _inventario_procesado;
        private int _salida_id;
        private string _salida_id_list;
        private int _factura_id;

        private Empresa _empresa;
        private Cliente _cliente;
        private Moneda _moneda;
        private AppUser _canceladoPor;
        private Vendedor _vendedor;
        private Salida _salida;
        private Factura _factura;

        private List<RemisionDetalle> _detalle;
        private bool _detalleLoaded;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public int ClienteID
        {
            get => _cliente_id;
            set => _cliente_id = value;
        }
        public DateTime Fecha
        {
            get => _fecha.Date;
            set => _fecha = value.Date;
        }
        public int Numero
        {
            get => _numero;
        }
        public string Descripcion
        {
            get => _descripcion;
            set => _descripcion = value;
        }
        public string DescripcionShortDisplay =>
            string.IsNullOrEmpty(_descripcion) || _descripcion.Length <= 100 ? _descripcion : _descripcion.Substring(0, 100) + "...";
        public string Nota
        {
            get => _nota;
            set => _nota = string.IsNullOrEmpty(value) ? null : value.Trim().Trim('\n');
        }
        public double Subtotal
        {
            get => _subtotal;
        }
        public double Descuento
        {
            get => _descuento;
        }
        public double Impuesto
        {
            get => _impuesto;
        }
        public double Total
        {
            get => _total;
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
        public bool Guardado
        {
            get => _guardado;
        }
        public bool Cancelado
        {
            get => _cancelado;
        }
        public DateTime? FechaCancelado
        {
            get => _fecha_cancelado;
        }
        public int CanceladoPorID
        {
            get => _cancelado_por_id;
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
        public string OrdenCompra
        {
            get => _orden_compra;
            set => _orden_compra = value;
        }
        public double Costo
        {
            get => _costo;
            set => _costo = value;
        }
        public double Ganancia => Subtotal - Costo;
        public int EstatusEntrega
        {
            get => _estatus;
            set => _estatus = value;
        }
        public string Estatus
        {
            get
            {
                if (_cancelado) return "Cancelada";
                else if (_guardado) return "Guardada";
                else return "Abierta";
            }
        }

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
            set => _salida_id_list = string.Join("|", value);
        }
        public int FacturaID
        {
            get => _factura_id;
            private set => _factura_id = value;
        }
        public bool FacturaCreada => FacturaID != -1;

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

        public List<RemisionDetalle> Detalle
        {
            get
            {
                GetDetalle();
                return _detalle;
            }
        }

        // Implement from ASRegistryHeaderObject
        public override string RegistryHeaderObjRef => Numero.ToString();
        #endregion

        #region Constructors
        public Remision() : base() { }
        public Remision(int id) : base(id) { }
        public Remision(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_remisiones";
            objName = "Remisión";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(registry_header_id, empresa_id, cliente_id, fecha, numero, descripcion,
                    moneda_id, tipo_cambio, vendedor_id, vendedor, orden_compra, estatus)
                VALUES (@registry_header_id, @empresa_id, @cliente_id, @fecha, @numero, @descripcion,
                    @moneda_id, @tipo_cambio, @vendedor_id, @vendedor, @orden_compra, @estatus)";
            sqlUpdate = "UPDATE " + tblName + @" SET 
                    cliente_id=@cliente_id, fecha=@fecha, descripcion=@descripcion, nota=@nota,
                    subtotal=@subtotal, descuento=@descuento, impuesto=@impuesto, moneda_id=@moneda_id, tipo_cambio=@tipo_cambio,
                    guardado=@guardado, cancelado=@cancelado, fecha_cancelado=@fecha_cancelado, cancelado_por_id=@cancelado_por_id,
                    vendedor_id=@vendedor_id, vendedor=@vendedor, orden_compra=@orden_compra, costo=@costo,
                    aplicar_inventario=@aplicar_inventario, inventario_parcial=@inventario_parcial, inventario_procesado=@inventario_procesado, estatus=@estatus,
                    salida_id=@salida_id, salida_id_list=@salida_id_list, factura_id=@factura_id
                WHERE id=@id";
            base.Init();
        }

        public override void Initialize()
        {
            base.Initialize();

            _empresa_id = -1;
            _cliente_id = -1;
            _fecha = DateTime.Now.Date;
            _numero = 0;
            _descripcion = null;
            _nota = null;
            _subtotal = 0;
            _descuento = 0;
            _impuesto = 0;
            _total = 0;
            _moneda_id = -1;
            _tipo_cambio = 1;
            _guardado = false;
            _cancelado = false;
            _fecha_cancelado = null;
            _cancelado_por_id = -1;
            _vendedor_id = -1;
            _vendedor_nombre = null;
            _orden_compra = null;
            _costo = 0;
            _estatus = 0;

            _aplicar_inventario = false;
            _inventario_parcial = false;
            _inventario_procesado = false;
            _salida_id = -1;
            _salida_id_list = null;
            _factura_id = -1;

            _empresa = null;
            _cliente = null;
            _moneda = null;
            _canceladoPor = null;
            _vendedor = null;
            _salida = null;
            _factura = null;

            _detalle = new List<RemisionDetalle>();
            _detalleLoaded = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            if (IsNew)
                _numero = GetSigFolio(EmpresaID);

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("cliente_id", _cliente_id);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("numero", _numero);
            record.AddColumn("descripcion", _descripcion);
            record.AddColumn("nota", _nota);
            record.AddColumn("subtotal", _subtotal);
            record.AddColumn("descuento", _descuento);
            record.AddColumn("impuesto", _impuesto);
            record.AddColumn("moneda_id", _moneda_id);
            record.AddColumn("tipo_cambio", _tipo_cambio);
            record.AddColumn("guardado", _guardado);
            record.AddColumn("cancelado", _cancelado);
            record.AddColumn("fecha_cancelado", _fecha_cancelado);
            record.AddColumn("cancelado_por_id", _cancelado_por_id, -1);
            record.AddColumn("vendedor_id", _vendedor_id, -1);
            record.AddColumn("vendedor", _vendedor_nombre);
            record.AddColumn("orden_compra", _orden_compra);
            record.AddColumn("costo", _costo);
            record.AddColumn("estatus", _estatus);

            record.AddColumn("aplicar_inventario", _aplicar_inventario);
            record.AddColumn("inventario_parcial", _inventario_parcial);
            record.AddColumn("inventario_procesado", _inventario_procesado);
            record.AddColumn("salida_id", _salida_id, -1);
            record.AddColumn("salida_id_list", _salida_id_list);
            record.AddColumn("factura_id", _factura_id, -1);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);

            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "cliente_id": _cliente_id = field.ValueInt32(); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "numero": _numero = field.ValueInt32(); break;
                    case "descripcion": _descripcion = field.ValueString(); break;
                    case "nota": _nota = field.ValueString(); break;
                    case "subtotal": _subtotal = field.ValueDouble(); break;
                    case "descuento": _descuento = field.ValueDouble(); break;
                    case "impuesto": _impuesto = field.ValueDouble(); break;
                    case "total": _total = field.ValueDouble(); break;
                    case "moneda_id": _moneda_id = field.ValueInt32(); break;
                    case "tipo_cambio": _tipo_cambio = field.ValueDouble(); break;
                    case "guardado": _guardado = field.ValueBoolean(); break;
                    case "cancelado": _cancelado = field.ValueBoolean(); break;
                    case "fecha_cancelado": _fecha_cancelado = field.ValueDateTime(true); break;
                    case "cancelado_por_id": _cancelado_por_id = field.ValueInt32(-1); break;
                    case "vendedor_id": _vendedor_id = field.ValueInt32(-1); break;
                    case "vendedor": _vendedor_nombre = field.ValueString(); break;
                    case "orden_compra": _orden_compra = field.ValueString(); break;
                    case "costo": _costo = field.ValueDouble(); break;
                    case "estatus": _estatus = field.ValueInt32(); break;

                    case "aplicar_inventario": _aplicar_inventario = field.ValueBoolean(); break;
                    case "inventario_parcial": _inventario_parcial = field.ValueBoolean(); break;
                    case "inventario_procesado": _inventario_procesado = field.ValueBoolean(); break;
                    case "salida_id": _salida_id = field.ValueInt32(-1); break;
                    case "salida_id_list": _salida_id_list = field.ValueString(); break;
                    case "factura_id": _factura_id = field.ValueInt32(-1); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            // Validar que no se repita el código
            ValidateNotDuplicated(_empresa_id, _numero, id);

            return base.BeforeSave();
        }
        #endregion

        #region Private Methods
        internal string TblName => tblName;
        private static void ValidateNotDuplicated(int empresaId, int numero, int? id)
        {
            Remision Remision;

            Remision = GetByNumero(empresaId, numero);
            if (Remision.ID != -1 && Remision.ID != id)
                throw new ASSafeMessageException(string.Format("Número de remisión ({0}) ya existe. Cambia la configuración del siguiente número de folio", numero));
        }
        private static int GetSigFolio(int empresaId) => ControlFolio.GetSigFolio(empresaId, ControlFolio.TipoFolio.Remisiones, singleSerie: true);
        private void GetDetalle()
        {
            if (!_detalleLoaded)
                _detalle = RemisionDetalle.GetListByRemisionID(ID);

            _detalleLoaded = true;
        }

        internal void CalcularTotales()
        {
            _subtotal = Detalle.Sum(d => d.Importe);
            _descuento = Detalle.Sum(d => d.Descuento);
            _impuesto = Detalle.Sum(d => d.Impuesto);

            IgnoreLogRegistryHeader = true;
            Save();
        }

        private void GetCostos()
        {
            string remSerie;
            double iva;
            Gasto gasto;

            remSerie = ControlFolio.GetSerieSingleSerie(EmpresaID, ControlFolio.TipoFolio.Remisiones);
            if ((InventarioProcesado || InventarioParcial) && !Cancelado)
            {
                foreach (RemisionDetalle detalle in Detalle.Where(dtl => dtl.ProductoID != -1 &&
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
                            gasto.RemisionID = ID;
                            gasto.RemisionFolio = string.Format("{0}{1}", remSerie, Numero);
                            gasto.RemisionDetalleID = detalle.ID;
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
        public static List<Remision> GetList(int empresaId, bool incluirCancelados = false, bool addEmpty = false)
        {
            string sql;
            Remision item;
            List<Remision> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Remision>();
            sql = @"SELECT * FROM " + new Remision().tblName + " WHERE empresa_id=@empresa_id AND borrado=0" +
                (!incluirCancelados ? " AND cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new Remision());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Remision();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Remision().objName + " list");
            }

            return itemList;
        }
        public static Remision GetByNumero(int empresaId, int numero)
        {
            Remision remision;
            ASDatabase.ASDBRecord record;

            remision = new Remision();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Remision().tblName + " WHERE empresa_id=@empresa_id AND numero=@numero AND borrado=0",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("numero", numero));

                if (record != null)
                    remision.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar remisión por número", e);
            }

            return remision;
        }

        public void SetGuardado()
        {
            if (_cancelado)
                throw new ASSafeMessageException("La remisión está cancelada. Ya no puede ser modificada");
            if (!Detalle.Any(dtl => !dtl.EsNota))
                throw new ASSafeMessageException("La remisión está vacía, no puede ser guardada");

            _guardado = true;
            if (AplicarInventarioProductos)
                AplicarInventario = true;

            IgnoreLogRegistryHeader = true;
            Save();
        }
        public void SetEditar()
        {
            if (_cancelado)
                throw new ASSafeMessageException("La remisión está cancelada. Ya no puede ser modificada");
            if (_inventario_procesado)
                throw new ASSafeMessageException("El inventario de la remisión ya ha sido procesado. Ya no puede ser modificada");

            _guardado = false;
            AplicarInventario = false;

            IgnoreLogRegistryHeader = true;
            Save();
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

                if (SalidaID != -1 && !SalidaIDList.Any())
                    Salida.Cancelar();
                else
                    foreach (Salida salida in SalidaList)
                        salida.Cancelar();

                AddRegistryHeaderLog("Cancelada");
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar cancelar remisión.");
            }
        }
        public void CrearFactura(int facturaId)
        {
            Factura factura;
            FacturaDetalle facturaDetalle;

            factura = new Factura(facturaId);
            factura.Descripcion = Descripcion;
            factura.OrdenCompraFolio = OrdenCompra;
            factura.VendedorID = VendedorID;
            factura.VendedorNombre = VendedorNombre;
            factura.SetDatosInventario(AplicarInventario, InventarioParcial, InventarioProcesado, SalidaID, SalidaIDList);
            factura.Save();

            foreach (RemisionDetalle detalle in Detalle)
            {
                facturaDetalle = new FacturaDetalle();
                facturaDetalle.FacturaID = facturaId;
                facturaDetalle.ProductoID = detalle.ProductoID;
                facturaDetalle.Codigo = detalle.Codigo;
                facturaDetalle.Concepto = detalle.Concepto;
                facturaDetalle.Cantidad = detalle.Cantidad;
                facturaDetalle.UnidadMedidaID = detalle.UnidadMedidaID;
                facturaDetalle.UnidadMedida = detalle.UnidadMedida;
                facturaDetalle.PrecioUnitario = detalle.PrecioUnitario;
                facturaDetalle.Descuento = detalle.Descuento;
                facturaDetalle.OrdenCompra = detalle.OrdenCompra;
                facturaDetalle.ClaveProdServ = detalle.ProductoConfigCFDI?.CatClaveProdServ;
                facturaDetalle.ClaveUnidad = detalle.UnidadMedidaObj?.CatClaveUnidad;
                facturaDetalle.OrdenCompra = detalle.OrdenCompra;
                facturaDetalle.EsNota = detalle.EsNota;
                facturaDetalle.AplicarInventario = detalle.AplicarInventario;
                facturaDetalle.InventarioProcesado = detalle.InventarioProcesado;
                facturaDetalle.SalidaDetalleID = detalle.SalidaDetalleID;
                facturaDetalle.CostosGenerados = detalle.CostosGenerados;
                facturaDetalle.Save();

                factura.FacturaDetalle.Add(facturaDetalle);

                // Ligar gastos generados en remision a la factura creada
                if (detalle.CostosGenerados)
                    foreach (Gasto gasto in Gasto.GetRemisionDetalleGastos(detalle.ID))
                    {
                        gasto.FacturaID = factura.ID;
                        gasto.FacturaFolio = factura.SerieNumero;
                        gasto.FacturaDetalleID = facturaDetalle.ID;
                        gasto.Save();
                    }
            }

            FacturaID = factura.ID;

            IgnoreLogRegistryHeader = true;
            Save();

            AddRegistryHeaderLog(string.Format("Factura {0} creada", factura.SerieNumero));
        }

        public static List<Remision> Buscar(List<Remision> lista, string textoBuscar)
        {
            int empresaId;
            Dictionary<int, Cliente> clientes;

            if (!lista.Any())
                return lista;

            empresaId = lista.First().EmpresaID;
            clientes = Cliente.GetList(empresaId, false).ToDictionary(cte => cte.ID, cte => cte);

            textoBuscar = textoBuscar.ToLower().Trim();
            if (!string.IsNullOrEmpty(textoBuscar))
                lista = lista.FindAll(c =>
                    c.Numero.ToString() == textoBuscar ||
                    (c.Descripcion ?? "").ToLower().Contains(textoBuscar) ||
                    (c.Nota ?? "").ToLower().Contains(textoBuscar) ||
                    clientes.ContainsKey(c.ClienteID) &&
                        (clientes[c.ClienteID].Nombre.ToLower().Contains(textoBuscar) ||
                        (clientes[c.ClienteID].RFC ?? "").ToLower().Contains(textoBuscar) ||
                        (clientes[c.ClienteID].NombreFiscal ?? "").ToLower().Contains(textoBuscar)));

            return lista;
        }
        #endregion

        #region Inventarios
        public bool AplicarInventarioProductos => Detalle.Any(d => d.AplicarInventario);
        public void Procesar(int almacenId, int localidadId = -1, bool procesarSoloConStock = false)
        {
            Salida salida;
            SalidaDetalle salidaDetalle;

            if (NotSet)
                throw new ASSafeMessageException("La remisión no existe");
            if (Cancelado)
                throw new ASSafeMessageException("La remisión está cancelada. El inventario no puede ser procesado.");
            if (!Guardado)
                throw new ASSafeMessageException("La remisión no ha sido guardada. El inventario no puede ser procesado.");
            if (!AplicarInventario)
                throw new ASSafeMessageException("La remisión no contiene productos que apliquen inventario");

            if (InventarioProcesado)
                return;

            try
            {
                if (localidadId != -1)
                    foreach (RemisionDetalle detalle in Detalle.Where(d => d.AplicarInventario && !d.InventarioProcesado))
                        if (ConteoCiclico.IsLocalidadBloqueada(localidadId))
                            throw new ASSafeMessageException(string.Format("Localidad {0} se encuentra bloqueada por conteo cíclico", new Localidad(localidadId).Codigo));

                IgnoreLogRegistryHeader = true;

                if (SalidaID == -1 || InventarioParcial && Salida.Procesado)
                {
                    salida = Salida.CrearSalidaEnlazada(EmpresaID, ID, "Remisión", Numero.ToString());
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

                foreach (RemisionDetalle detalle in Detalle.Where(d => d.AplicarInventario && !d.InventarioProcesado))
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
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar procesar el inventario de la remisión");
            }

            try
            {
                salida.Procesar();

                if (salida.Procesado)
                {
                    InventarioProcesado = true;
                    Save();
                }

                foreach (RemisionDetalle detalle in Detalle.Where(d => d.AplicarInventario && !d.InventarioProcesado && d.SalidaDetalleID != -1))
                {
                    salidaDetalle = new SalidaDetalle(detalle.SalidaDetalleID);
                    if (!salidaDetalle.NotSet && salidaDetalle.Procesado)
                    {
                        detalle.InventarioProcesado = true;
                        detalle.Save();
                    }
                }

                if (procesarSoloConStock && Detalle.Any(d => d.AplicarInventario && !d.InventarioProcesado))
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
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar marcar remisión como inventario procesado");
            }

            try
            {
                GetCostos();
                AddRegistryHeaderLog("Costos agregados automáticamente a la remisión");
            }
            catch (Exception e)
            {
                throw new ASSafeMessageException("El inventario ha sido procesado correctamente pero ocurrió un error al generar los gastos automáticos", e);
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
    }
}
