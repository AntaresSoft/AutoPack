using AntaresSoft;
using ERPAutoPack.DataObjects.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Cotizacion : ASRegistryHeaderObject, IComentable, ITerminosCondiciones
    {
        #region Private Fields
        private int _empresa_id;
        private int _cliente_id;
        private int _cliente_contacto_id;
        private DateTime _fecha;
        private int? _prefijo_numero;
        private int _numero;
        private string _descripcion;
        private string _tiempo_entrega;
        private string _vigencia;
        private string _terminos_pago;
        private string _condiciones_entrega;
        private string _representante_ventas;
        private string _nota;
        private double _subtotal;
        private double _descuento_porc;
        private double _descuento;
        private double _impuesto_porc;
        private double _impuesto;
        private double _total;
        private double _pago;
        private bool _desglosar_impuesto;
        private int _moneda_id;
        private double _tipo_cambio;
        private int _vendedor_id;
        private bool _guardado;
        private bool _aprobado;
        private bool _pagado;
        private bool _cancelado;
        private DateTime? _fecha_aprobado;
        private DateTime? _fecha_pagado;
        private DateTime? _fecha_cancelado;
        private string _aprobado_por;
        private int _aprobado_por_id;
        private int _cancelado_por_id;
        private int _folder_id;
        private string _incluir_imagenes_ids;

        private Empresa _empresa;
        private Cliente _cliente;
        private ClienteContacto _clienteContacto;
        private Moneda _moneda;
        private Vendedor _vendedor;
        private AppUser _aprobadoPor;
        private AppUser _canceladoPor;
        private Folder _folder;

        private List<CotizacionDetalle> _detalle;
        private bool _detalleLoaded;
        private List<CotizacionTerminoCondicion> _terminosCondiciones;
        private bool _terminosCondicionesLoaded;
        private List<Comentario> _comentarios;
        private bool _comentariosLoaded;

        private bool agregando;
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
        public int ClienteContactoID
        {
            get => _cliente_contacto_id;
            set => _cliente_contacto_id = value;
        }
        public DateTime Fecha
        {
            get => _fecha.Date;
            set => _fecha = value.Date;
        }
        public int? PrefijoNumero
        {
            get => _prefijo_numero;
        }
        public int Numero
        {
            get => _numero;
        }
        public string Folio => PrefijoNumero == null ? Numero.ToString() : string.Format("{0}-{1}", PrefijoNumero, Numero);
        public string Descripcion
        {
            get => _descripcion;
            set => _descripcion = value;
        }
        public string DescripcionShortDisplay =>
            string.IsNullOrEmpty(_descripcion) || _descripcion.Length <= 100 ? _descripcion : _descripcion.Substring(0, 100) + "...";
        public string TiempoEntrega
        {
            get => _tiempo_entrega;
            set => _tiempo_entrega = value;
        }
        public string Vigencia
        {
            get => _vigencia;
            set => _vigencia = value;
        }
        public string TerminosPago
        {
            get => _terminos_pago;
            set => _terminos_pago = value;
        }
        public string CondicionesEntrega
        {
            get => _condiciones_entrega;
            set => _condiciones_entrega = value;
        }
        public string RepresentanteVentas
        {
            get => _representante_ventas;
            set => _representante_ventas = value;
        }
        public double Subtotal
        {
            get => _subtotal;
        }
        public double DescuentoPorc
        {
            get => _descuento_porc;
        }
        public double Descuento
        {
            get => _descuento;
        }
        public double ImpuestoPorc
        {
            get => _impuesto_porc;
            set => _impuesto_porc = value;
        }
        public double Impuesto
        {
            get => _impuesto;
        }
        public double Total
        {
            get => _total;
        }
        public double Pago
        {
            get => _pago;
        }
        public double Saldo
        {
            get => _total - _pago;
        }
        public bool DesglosarImpuesto
        {
            get => _desglosar_impuesto;
            set => _desglosar_impuesto = value;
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
        public string Nota
        {
            get => _nota;
            set => _nota = string.IsNullOrEmpty(value) ? null : value.Trim().Trim('\n');
        }
        public int VendedorID
        {
            get => _vendedor_id;
            set => _vendedor_id = value;
        }
        public bool Guardado
        {
            get => _guardado;
        }
        public bool Aprobado
        {
            get => _aprobado && !_cancelado;
        }
        public bool Pagado
        {
            get => _pagado;
        }
        public bool Cancelado
        {
            get => _cancelado;
        }
        public DateTime? FechaAbropado
        {
            get => _fecha_aprobado;
        }
        public DateTime? FechaPagado
        {
            get => _fecha_pagado;
        }
        public DateTime? FechaCancelado
        {
            get => _fecha_cancelado;
        }
        public string AprobadoPorNombre
        {
            get => _aprobado_por;
        }
        public int AprobadoPorID
        {
            get => _aprobado_por_id;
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
        public List<int> IncluirImagenesIDs => (_incluir_imagenes_ids ?? "-1").Split('|').Select(id => Convert.ToInt32(id)).ToList();
        public string Estatus
        {
            get
            {
                if (_cancelado) return "Cancelada";
                else if (_pagado) return "Pagada";
                else if (_aprobado) return "Aprobada";
                else if (_guardado) return "Guardada";
                else return "Abierta";
            }
        }
        public string EstatusPago
        {
            get
            {
                if (_cancelado) return "Cancelada";
                else if (_pagado) return "Pagada";
                else if (_pago > 0) return "Parcialmente Pagada";
                else return "Sin Pagar";
            }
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
        public ClienteContacto ClienteContacto
        {
            get
            {
                if (_clienteContacto == null)
                    _clienteContacto = new ClienteContacto();
                if (_cliente_contacto_id != -1 && _clienteContacto.NotSet)
                    _clienteContacto.Read(_cliente_contacto_id);
                return _clienteContacto;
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
        public AppUser AprobadoPor
        {
            get
            {
                if (_aprobadoPor == null)
                    _aprobadoPor = new AppUser();
                if (_aprobado_por_id != -1 && _aprobadoPor.NotSet)
                    _aprobadoPor.Read(_aprobado_por_id);
                return _aprobadoPor;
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

        public List<CotizacionDetalle> Detalle
        {
            get
            {
                GetDetalle();
                return _detalle;
            }
        }

        // Implement from ASRegistryHeaderObject
        public override string RegistryHeaderObjRef => PrefijoNumero == null ? Numero.ToString() : string.Format("{0}-{1}", PrefijoNumero, Numero);
        #endregion

        #region Constructors
        public Cotizacion() : base() { }
        public Cotizacion(int id) : base(id) { }
        public Cotizacion(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_cotizaciones";
            objName = "Cotización";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(registry_header_id, empresa_id, cliente_id, cliente_contacto_id, fecha, prefijo_numero, numero, descripcion,
                    tiempo_entrega, vigencia, terminos_pago, condiciones_entrega, representante_ventas, nota,
                    descuento_porc, impuesto_porc, desglosar_impuesto, moneda_id, tipo_cambio, folder_id, vendedor_id)
                VALUES (@registry_header_id, @empresa_id, @cliente_id, @cliente_contacto_id, @fecha, @prefijo_numero, @numero, @descripcion,
                    @tiempo_entrega, @vigencia, @terminos_pago, @condiciones_entrega, @representante_ventas, @nota,
                    @descuento_porc, @impuesto_porc, @desglosar_impuesto, @moneda_id, @tipo_cambio, @folder_id, @vendedor_id)";
            sqlUpdate = "UPDATE " + tblName + @" SET 
                    cliente_id=@cliente_id, cliente_contacto_id=@cliente_contacto_id, fecha=@fecha, descripcion=@descripcion,
                    tiempo_entrega=@tiempo_entrega, vigencia=@vigencia, terminos_pago=@terminos_pago, condiciones_entrega=@condiciones_entrega, representante_ventas=@representante_ventas, nota=@nota,
                    subtotal=@subtotal, descuento_porc=@descuento_porc, descuento=@descuento, impuesto_porc=@impuesto_porc, desglosar_impuesto=@desglosar_impuesto,
                    moneda_id=@moneda_id, tipo_cambio=@tipo_cambio,
                    guardado=@guardado, aprobado=@aprobado, pagado=@pagado, cancelado=@cancelado, fecha_aprobado=@fecha_aprobado, fecha_pagado=@fecha_pagado, fecha_cancelado=@fecha_cancelado,
                    aprobado_por=@aprobado_por, aprobado_por_id=@aprobado_por_id, cancelado_por_id=@cancelado_por_id,
                    folder_id=@folder_id, vendedor_id=@vendedor_id, incluir_imagenes_ids=@incluir_imagenes_ids
                WHERE id=@id";
            base.Init();
        }

        public override void Initialize()
        {
            base.Initialize();

            _empresa_id = -1;
            _cliente_id = -1;
            _cliente_contacto_id = -1;
            _fecha = DateTime.Now.Date;
            _prefijo_numero = null;
            _numero = 0;
            _descripcion = null;
            _tiempo_entrega = null;
            _vigencia = null;
            _terminos_pago = null;
            _condiciones_entrega = null;
            _representante_ventas = null;
            _nota = null;
            _subtotal = 0;
            _descuento_porc = 0;
            _descuento = 0;
            _impuesto_porc = 0;
            _impuesto = 0;
            _total = 0;
            _pago = 0;
            _desglosar_impuesto = true;
            _moneda_id = -1;
            _tipo_cambio = 1;
            _vendedor_id = -1;
            _aprobado = false;
            _pagado = false;
            _cancelado = false;
            _fecha_aprobado = null;
            _fecha_pagado = null;
            _fecha_cancelado = null;
            _aprobado_por = null;
            _aprobado_por_id = -1;
            _cancelado_por_id = -1;
            _folder_id = -1;
            _incluir_imagenes_ids = null;

            _empresa = null;
            _cliente = null;
            _clienteContacto = null;
            _moneda = null;
            _vendedor = null;
            _aprobadoPor = null;
            _canceladoPor = null;
            _folder = null;

            _detalle = new List<CotizacionDetalle>();
            _detalleLoaded = false;
            _terminosCondiciones = new List<CotizacionTerminoCondicion>();
            _terminosCondicionesLoaded = false;
            _comentarios = new List<Comentario>();
            _comentariosLoaded = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            if (IsNew)
            {
                agregando = true;
                GetSigFolio(EmpresaID, out _prefijo_numero, out _numero);
            }

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("cliente_id", _cliente_id);
            record.AddColumn("cliente_contacto_id", _cliente_contacto_id, -1);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("prefijo_numero", _prefijo_numero);
            record.AddColumn("numero", _numero);
            record.AddColumn("descripcion", _descripcion);
            record.AddColumn("tiempo_entrega", _tiempo_entrega);
            record.AddColumn("vigencia", _vigencia);
            record.AddColumn("terminos_pago", _terminos_pago);
            record.AddColumn("condiciones_entrega", _condiciones_entrega);
            record.AddColumn("representante_ventas", _representante_ventas);
            record.AddColumn("nota", _nota);
            record.AddColumn("subtotal", _subtotal);
            record.AddColumn("descuento", _descuento_porc == 0 ? _descuento : _subtotal * _descuento_porc);
            record.AddColumn("descuento_porc", _descuento_porc);
            record.AddColumn("impuesto_porc", _impuesto_porc);
            record.AddColumn("desglosar_impuesto", _desglosar_impuesto);
            record.AddColumn("moneda_id", _moneda_id);
            record.AddColumn("tipo_cambio", _tipo_cambio);
            record.AddColumn("vendedor_id", _vendedor_id, -1);
            record.AddColumn("guardado", _guardado);
            record.AddColumn("aprobado", _aprobado);
            record.AddColumn("pagado", _pagado);
            record.AddColumn("cancelado", _cancelado);
            record.AddColumn("fecha_aprobado", _fecha_aprobado);
            record.AddColumn("fecha_pagado", _fecha_pagado);
            record.AddColumn("fecha_cancelado", _fecha_cancelado);
            record.AddColumn("aprobado_por", _aprobado_por);
            record.AddColumn("aprobado_por_id", _aprobado_por_id, -1);
            record.AddColumn("cancelado_por_id", _cancelado_por_id, -1);
            record.AddColumn("folder_id", _folder_id, -1);
            record.AddColumn("incluir_imagenes_ids", _incluir_imagenes_ids);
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
                    case "cliente_contacto_id": _cliente_contacto_id = field.ValueInt32(-1); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "prefijo_numero": _prefijo_numero = field.ValueInt32(); break;
                    case "numero": _numero = field.ValueInt32(); break;
                    case "descripcion": _descripcion = field.ValueString(); break;
                    case "tiempo_entrega": _tiempo_entrega = field.ValueString(); break;
                    case "vigencia": _vigencia = field.ValueString(); break;
                    case "terminos_pago": _terminos_pago = field.ValueString(); break;
                    case "condiciones_entrega": _condiciones_entrega = field.ValueString(); break;
                    case "representante_ventas": _representante_ventas = field.ValueString(); break;
                    case "nota": _nota = field.ValueString(); break;
                    case "subtotal": _subtotal = field.ValueDouble(); break;
                    case "descuento_porc": _descuento_porc = field.ValueDouble(); break;
                    case "descuento": _descuento = field.ValueDouble(); break;
                    case "impuesto_porc": _impuesto_porc = field.ValueDouble(); break;
                    case "impuesto": _impuesto = field.ValueDouble(); break;
                    case "total": _total = field.ValueDouble(); break;
                    case "pago": _pago = field.ValueDouble(); break;
                    case "desglosar_impuesto": _desglosar_impuesto = field.ValueBoolean(); break;
                    case "moneda_id": _moneda_id = field.ValueInt32(); break;
                    case "tipo_cambio": _tipo_cambio = field.ValueDouble(); break;
                    case "vendedor_id": _vendedor_id = field.ValueInt32(-1); break;
                    case "guardado": _guardado = field.ValueBoolean(); break;
                    case "aprobado": _aprobado = field.ValueBoolean(); break;
                    case "pagado": _pagado = field.ValueBoolean(); break;
                    case "cancelado": _cancelado = field.ValueBoolean(); break;
                    case "fecha_aprobado": _fecha_aprobado = field.ValueDateTime(true); break;
                    case "fecha_pagado": _fecha_pagado = field.ValueDateTime(true); break;
                    case "fecha_cancelado": _fecha_cancelado = field.ValueDateTime(true); break;
                    case "aprobado_por": _aprobado_por = field.ValueString(); break;
                    case "aprobado_por_id": _aprobado_por_id = field.ValueInt32(-1); break;
                    case "cancelado_por_id": _cancelado_por_id = field.ValueInt32(-1); break;
                    case "folder_id": _folder_id = field.ValueInt32(-1); break;
                    case "incluir_imagenes_ids": _incluir_imagenes_ids = field.ValueString(); break;
                    default: break;
                }
            }
        }

        protected override void AfterSave()
        {
            if (agregando && !NoAgregarTerminosCondiciones)
                IniciarTerminosCondiciones();

            base.AfterSave();
        }
        #endregion

        #region Private Methods
        internal static string TblName => new Cotizacion().tblName;
        private static void GetSigFolio(int empresaId, out int? prefijoNumero, out int numero) =>
            ControlFolio.GetSigFolioCustom(empresaId, TblName, true, true, true, out prefijoNumero, out numero);
        private void GetDetalle()
        {
            if (!_detalleLoaded)
                _detalle = CotizacionDetalle.GetListByCotizacionID(ID);

            _detalleLoaded = true;
        }
        private void GetComentarios()
        {
            if (!_comentariosLoaded)
                _comentarios = CotizacionComentario.GetListByCotizacionID(ID);

            _comentariosLoaded = true;
        }

        internal static int GetSigSortDetalle(int id)
        {
            Cotizacion cotizacion;

            cotizacion = new Cotizacion(id);
            if (cotizacion.Detalle.Count == 0)
                return 10;
            else
                return cotizacion.Detalle.Max(cm => cm.Sort) + 10;
        }
        internal static void SortDetalle(int id)
        {
            int nvo_orden;
            Cotizacion cotizacion;
            List<CotizacionDetalle> detalles;

            cotizacion = new Cotizacion(id);
            detalles = cotizacion.Detalle.OrderBy(d => d.Sort).ToList();
            nvo_orden = 10;
            foreach (CotizacionDetalle detalle in detalles)
            {
                detalle.Sort = nvo_orden;
                detalle.Save();
                nvo_orden += 10;
            }
        }

        internal void CalcularTotales()
        {
            _subtotal = Detalle.Sum(d => d.Importe);
            _descuento = Detalle.Sum(d => d.Descuento);

            IgnoreLogRegistryHeader = true;
            Save();
        }
        #endregion

        #region Public Methods
        public static List<Cotizacion> GetList(int empresaId, bool incluirCancelados = false, bool addEmpty = false)
        {
            string sql;
            Cotizacion item;
            List<Cotizacion> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Cotizacion>();
            sql = @"SELECT * FROM " + new Cotizacion().tblName + " WHERE empresa_id=@empresa_id AND borrado=0" +
                (!incluirCancelados ? " AND cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new Cotizacion());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Cotizacion();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Cotizacion().objName + " list");
            }

            return itemList;
        }
        public static Cotizacion GetByNumero(int empresaId, string numero)
        {
            Cotizacion cotizacion;
            ASDatabase.ASDBRecord record;

            cotizacion = new Cotizacion();
            try
            {
                numero = numero.Replace("-", "");
                record = ASDatabase.FillRecord("SELECT * FROM " + new Cotizacion().tblName + " WHERE empresa_id=@empresa_id AND CONCAT(prefijo_numero,numero)=@numero AND borrado=0",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("numero", numero));

                if (record != null)
                    cotizacion.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar cotización por número", e);
            }

            return cotizacion;
        }

        public void SetDescuentoPorc(double descuentoPorc)
        {
            if (_subtotal == 0)
                return;

            try
            {
                foreach (CotizacionDetalle detalle in Detalle)
                    detalle.SetDescuentoGeneral(descuentoPorc != 0);

                _descuento = 0;
                _descuento_porc = descuentoPorc;

                IgnoreLogRegistryHeader = true;
                Save();
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar aplicar descuento general a la cotización", e);
            }
        }
        public void SetGuardado()
        {
            if (_cancelado)
                throw new ASSafeMessageException("La cotización está cancelada. Ya no puede ser modificada");
            if (!Detalle.Any(dtl => !dtl.EsNota))
                throw new ASSafeMessageException("La cotización está vacía, no puede ser guardada");

            _guardado = true;

            IgnoreLogRegistryHeader = true;
            Save();
        }
        public void SetEditar()
        {
            if (_cancelado)
                throw new ASSafeMessageException("La cotización está cancelada. Ya no puede ser modificada");
            if (_aprobado)
                throw new ASSafeMessageException("La cotización ya ha sido aprobada. No puede ser modificada");

            _guardado = false;

            IgnoreLogRegistryHeader = true;
            Save();
        }
        public void Aprobar(string aprobadoPorNombre)
        {
            try
            {
                if (!Detalle.Exists(d => !d.EsNota))
                    throw new ASSafeMessageException("La cotización está vacía, no puede ser aprobada");

                if (string.IsNullOrWhiteSpace(aprobadoPorNombre))
                    aprobadoPorNombre = new AppUser(WebAppUtilities.CurrentUserID).Name;

                _aprobado = true;
                _aprobado_por = aprobadoPorNombre;
                _aprobado_por_id = WebAppUtilities.CurrentUserID;
                _fecha_aprobado = DateTime.Today;

                IgnoreLogRegistryHeader = true;
                Save();

                AddRegistryHeaderLog("Aprobada");
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar aprobar cotización");
            }
        }
        public void EditarAprobada()
        {
            if (_cancelado)
                throw new ASSafeMessageException("La cotización está cancelada. Ya no puede ser modificada");
            if (!_guardado || !_aprobado)
                return;

            try
            {
                _aprobado = false;
                _fecha_aprobado = null;
                _aprobado_por = null;
                _aprobado_por_id = -1;

                IgnoreLogRegistryHeader = true;
                Save();

                AddRegistryHeaderLog("Cancelar aprobación.");
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar quitar aprobación de cotización");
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

                AddRegistryHeaderLog("Cancelada");
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar cancelar cotización.");
            }
        }
        public void SetIncluirImagenesIDs(string ids)
        {
            _incluir_imagenes_ids = ids?.Trim('|');
            Save();
        }
        public void Copiar(int copiarDeCotizacionId)
        {
            Cotizacion cotizacion;
            CotizacionDetalle cotDetalle;

            cotizacion = new Cotizacion(copiarDeCotizacionId);

            foreach (CotizacionDetalle detalle in cotizacion.Detalle)
            {
                cotDetalle = new CotizacionDetalle();
                cotDetalle.CotizacionID = ID;
                cotDetalle.Sort = detalle.Sort;
                cotDetalle.ProductoID = detalle.ProductoID;
                cotDetalle.Concepto = detalle.Concepto;
                cotDetalle.Cantidad = detalle.Cantidad;
                cotDetalle.UnidadMedidaID = detalle.UnidadMedidaID;
                cotDetalle.UnidadMedida = detalle.UnidadMedida;
                cotDetalle.PrecioUnitario = detalle.PrecioUnitario;
                cotDetalle.Descuento = detalle.Descuento;
                cotDetalle.EsNota = detalle.EsNota;
                cotDetalle.Save();
            }

            foreach (Comentario comentario in cotizacion.Comentarios)
                AgregarComentario(comentario.ComentarioText);
        }

        public Archivo AdjuntarArchivo(string path)
        {
            if (_folder_id == -1)
            {
                Folder.Nombre = string.Format("Cotizacion-{0}", id);
                Folder.Save();

                FolderID = Folder.ID;

                IgnoreLogRegistryHeader = true;
                Save();
            }

            return Folder.AgregarArchivo(path);
        }

        public static List<Cotizacion> Buscar(List<Cotizacion> lista, string textoBuscar)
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
                    c.Folio.StartsWith(textoBuscar) ||
                    (c.Descripcion ?? "").ToLower().Contains(textoBuscar) ||
                    clientes.ContainsKey(c.ClienteID) &&
                        (clientes[c.ClienteID].Nombre.ToLower().Contains(textoBuscar) ||
                        (clientes[c.ClienteID].RFC ?? "").ToLower().Contains(textoBuscar) ||
                        (clientes[c.ClienteID].NombreFiscal ?? "").ToLower().Contains(textoBuscar)) ||
                    (c.RepresentanteVentas ?? "").ToLower().Contains(textoBuscar));

            return lista;
        }
        #endregion

        #region IComentable implementación
        public int RefObjectID => ID;

        public List<Comentario> Comentarios
        {
            get
            {
                GetComentarios();
                return _comentarios;
            }
        }

        public void ReadRefObjectByID(int id) => Read(id);
        public void AgregarComentario(string comentario)
        {
            Comentario nvoComentario;
            CotizacionComentario cotizacionComentario;

            nvoComentario = new Comentario();
            nvoComentario.ComentarioText = comentario;
            nvoComentario.Save();

            cotizacionComentario = new CotizacionComentario();
            cotizacionComentario.CotizacionID = ID;
            cotizacionComentario.ComentarioID = nvoComentario.ID;
            cotizacionComentario.Save();
        }
        #endregion

        #region ITerminosCondiciones implementación
        public string TermCondAreaCode => "COT";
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

            sql = "DELETE FROM " + new CotizacionTerminoCondicion().TblName + " WHERE cotizacion_id=@id";
            try
            {
                // Borrar términos y condiciones anteriormente agregados a cotización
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
            CotizacionTerminoCondicion terminoCondicion;

            terminoCondicion = new CotizacionTerminoCondicion();
            terminoCondicion.CotizacionID = ID;
            terminoCondicion.Descripcion = descripcion;
            terminoCondicion.Save();

            return terminoCondicion;
        }
        public void GetTerminosCondiciones()
        {
            if (!_terminosCondicionesLoaded)
                _terminosCondiciones = CotizacionTerminoCondicion.GetList(ID);

            _terminosCondicionesLoaded = true;
        }
        #endregion
    }
}
