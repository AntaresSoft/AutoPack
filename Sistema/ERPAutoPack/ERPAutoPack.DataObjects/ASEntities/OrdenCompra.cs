using AntaresSoft;
using ERPAutoPack.DataObjects.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class OrdenCompra : ASRegistryHeaderObject, IComentable, ITerminosCondiciones
    {
        #region Private Fields
        private int _empresa_id;
        private int _proveedor_id;
        private int _proveedor_contacto_id;
        private DateTime _fecha;
        private int? _prefijo_numero;
        private int _numero;
        private string _descripcion;
        private string _nota;
        private double _subtotal;
        private double _descuento;
        private double _impuesto_porc;
        private double _impuesto;
        private double _total;
        private double _pago;
        private bool _desglosar_impuesto;
        private int _moneda_id;
        private double _tipo_cambio;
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
        private int _direccion_envio_id;

        private Empresa _empresa;
        private Proveedor _proveedor;
        private ProveedorContacto _proveedorContacto;
        private Moneda _moneda;
        private AppUser _aprobadoPor;
        private AppUser _canceladoPor;
        private Folder _folder;
        private Direccion _direccionEnvio;

        private List<OrdenCompraDetalle> _detalle;
        private bool _detalleLoaded;
        private List<OrdenCompraTerminoCondicion> _terminosCondiciones;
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
        public int ProveedorID
        {
            get => _proveedor_id;
            set => _proveedor_id = value;
        }
        public int ProveedorContactoID
        {
            get => _proveedor_contacto_id;
            set => _proveedor_contacto_id = value;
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
            set => _numero = value;
        }
        public string Folio =>
            ControlFolio.GetSerieSingleSerie(EmpresaID, ControlFolio.TipoFolio.OrdenesCompra) +
            (PrefijoNumero == null ? Numero.ToString() : string.Format("{0}-{1}", PrefijoNumero, Numero));
        public string Descripcion
        {
            get => _descripcion;
            set => _descripcion = value;
        }
        public string DescripcionShortDisplay =>
            String.IsNullOrEmpty(_descripcion) || _descripcion.Length <= 100 ? _descripcion : _descripcion.Substring(0, 100) + "...";
        public string Nota
        {
            get => _nota;
            set => _nota = String.IsNullOrEmpty(value) ? null : value.Trim().Trim('\n');
        }
        public double Subtotal
        {
            get => _subtotal;
        }
        public double Descuento
        {
            get => _descuento;
            set => _descuento = value;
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
        public int DireccionEnvioID
        {
            get => _direccion_envio_id;
            set => _direccion_envio_id = value;
        }
        public string Estatus
        {
            get
            {
                if (_cancelado) return "Cancelada";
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
        public ProveedorContacto ProveedorContacto
        {
            get
            {
                if (_proveedorContacto == null)
                    _proveedorContacto = new ProveedorContacto();
                if (_proveedor_contacto_id != -1 && _proveedorContacto.NotSet)
                    _proveedorContacto.Read(_proveedor_contacto_id);
                return _proveedorContacto;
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

        public List<OrdenCompraDetalle> Detalle
        {
            get
            {
                GetDetalle();
                return _detalle;
            }
        }

        // Implement from ASRegistryHeaderObject
        public override string RegistryHeaderObjRef => Folio;
        #endregion

        #region Constructors
        public OrdenCompra() : base() { }
        public OrdenCompra(int id) : base(id) { }
        public OrdenCompra(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_ordenes_compra";
            objName = "OrdenCompra";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(registry_header_id, empresa_id, proveedor_id, proveedor_contacto_id,
                    fecha, prefijo_numero, numero, descripcion, nota,
                    impuesto_porc, desglosar_impuesto, moneda_id, tipo_cambio, folder_id, direccion_envio_id)
                VALUES (@registry_header_id, @empresa_id, @proveedor_id, @proveedor_contacto_id,
                    @fecha, @prefijo_numero, @numero, @descripcion, @nota,
                    @impuesto_porc, @desglosar_impuesto, @moneda_id, @tipo_cambio, @folder_id, @direccion_envio_id)";
            sqlUpdate = "UPDATE " + tblName + @" SET numero=@numero,
                    proveedor_id=@proveedor_id, proveedor_contacto_id=@proveedor_contacto_id,
                    fecha=@fecha, descripcion=@descripcion, nota=@nota,
                    subtotal=@subtotal, descuento=@descuento, impuesto_porc=@impuesto_porc, desglosar_impuesto=@desglosar_impuesto,
                    moneda_id=@moneda_id, tipo_cambio=@tipo_cambio,
                    guardado=@guardado, aprobado=@aprobado, pagado=@pagado, cancelado=@cancelado,
                    fecha_aprobado=@fecha_aprobado, fecha_pagado=@fecha_pagado, fecha_cancelado=@fecha_cancelado,
                    aprobado_por=@aprobado_por, aprobado_por_id=@aprobado_por_id, cancelado_por_id=@cancelado_por_id, folder_id=@folder_id, direccion_envio_id=@direccion_envio_id
                WHERE id=@id";
            base.Init();
        }

        public override void Initialize()
        {
            base.Initialize();

            _empresa_id = -1;
            _proveedor_id = -1;
            _proveedor_contacto_id = -1;
            _fecha = DateTime.Now.Date;
            _prefijo_numero = null;
            _numero = 0;
            _descripcion = null;
            _nota = null;
            _subtotal = 0;
            _descuento = 0;
            _impuesto_porc = 0;
            _impuesto = 0;
            _total = 0;
            _pago = 0;
            _desglosar_impuesto = true;
            _moneda_id = -1;
            _tipo_cambio = 1;
            _guardado = false;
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
            _direccion_envio_id = -1;

            _empresa = null;
            _proveedor = null;
            _proveedorContacto = null;
            _moneda = null;
            _aprobadoPor = null;
            _canceladoPor = null;
            _folder = null;
            _direccionEnvio = null;

            _detalle = new List<OrdenCompraDetalle>();
            _detalleLoaded = false;
            _terminosCondiciones = new List<OrdenCompraTerminoCondicion>();
            _terminosCondicionesLoaded = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            if (IsNew)
            {
                agregando = true;
                _numero = GetSigFolio(EmpresaID);
            }

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("proveedor_id", _proveedor_id, -1);
            record.AddColumn("proveedor_contacto_id", _proveedor_contacto_id, -1);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("prefijo_numero", _prefijo_numero);
            record.AddColumn("numero", _numero);
            record.AddColumn("descripcion", _descripcion);
            record.AddColumn("nota", _nota);
            record.AddColumn("subtotal", _subtotal);
            record.AddColumn("descuento", _descuento);
            record.AddColumn("impuesto_porc", _impuesto_porc);
            record.AddColumn("desglosar_impuesto", _desglosar_impuesto);
            record.AddColumn("moneda_id", _moneda_id);
            record.AddColumn("tipo_cambio", _tipo_cambio);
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
            record.AddColumn("direccion_envio_id", _direccion_envio_id, -1);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);

            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "proveedor_id": _proveedor_id = field.ValueInt32(-1); break;
                    case "proveedor_contacto_id": _proveedor_contacto_id = field.ValueInt32(-1); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "prefijo_numero": _prefijo_numero = field.ValueInt32(true); break;
                    case "numero": _numero = field.ValueInt32(); break;
                    case "descripcion": _descripcion = field.ValueString(); break;
                    case "nota": _nota = field.ValueString(); break;
                    case "subtotal": _subtotal = field.ValueDouble(); break;
                    case "descuento": _descuento = field.ValueDouble(); break;
                    case "impuesto_porc": _impuesto_porc = field.ValueDouble(); break;
                    case "impuesto": _impuesto = field.ValueDouble(); break;
                    case "total": _total = field.ValueDouble(); break;
                    case "pago": _pago = field.ValueDouble(); break;
                    case "desglosar_impuesto": _desglosar_impuesto = field.ValueBoolean(); break;
                    case "moneda_id": _moneda_id = field.ValueInt32(); break;
                    case "tipo_cambio": _tipo_cambio = field.ValueDouble(); break;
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
                    case "direccion_envio_id": _direccion_envio_id = field.ValueInt32(-1); break;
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
        internal static string TblName => new OrdenCompra().tblName;
        private static int GetSigFolio(int empresaId) => ControlFolio.GetSigFolio(empresaId, ControlFolio.TipoFolio.OrdenesCompra, singleSerie: true);

        private void GetDetalle()
        {
            if (!_detalleLoaded)
                _detalle = OrdenCompraDetalle.GetListByOrdenCompraID(ID);

            _detalleLoaded = true;
        }
        private void GetComentarios()
        {
            if (!_comentariosLoaded)
                _comentarios = OrdenCompraComentario.GetListByOrdenCompraID(ID);

            _comentariosLoaded = true;
        }

        internal static int GetSigSortDetalle(int id)
        {
            OrdenCompra ordenCompra;

            ordenCompra = new OrdenCompra(id);
            if (ordenCompra.Detalle.Count == 0)
                return 10;
            else
                return ordenCompra.Detalle.Max(cm => cm.Sort) + 10;
        }
        internal static void SortDetalle(int id)
        {
            int nvo_orden;
            OrdenCompra ordenCompra;
            List<OrdenCompraDetalle> detalles;

            ordenCompra = new OrdenCompra(id);
            detalles = ordenCompra.Detalle.OrderBy(d => d.Sort).ToList();
            nvo_orden = 10;
            foreach (OrdenCompraDetalle detalle in detalles)
            {
                detalle.Sort = nvo_orden;
                detalle.Save();
                nvo_orden += 10;
            }
        }

        internal void CalcularTotales()
        {
            _subtotal = Detalle.Sum(d => d.Total);

            IgnoreLogRegistryHeader = true;
            Save();
        }
        #endregion

        #region Public Methods
        public static List<OrdenCompra> GetList(int empresaId, bool incluirCancelados = false, bool addEmpty = false)
        {
            string sql;
            OrdenCompra item;
            List<OrdenCompra> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<OrdenCompra>();
            sql = @"SELECT * FROM " + new OrdenCompra().tblName + " WHERE borrado=0 AND empresa_id=@empresa_id" +
                (!incluirCancelados ? " AND cancelado=0" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new OrdenCompra());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new OrdenCompra();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new OrdenCompra().objName + " list");
            }

            return itemList;
        }
        public static OrdenCompra GetByNumero(int empresaId, string numero)
        {
            OrdenCompra ordenCompra;
            ASDatabase.ASDBRecord record;

            ordenCompra = new OrdenCompra();
            try
            {
                numero = numero.Replace("-", "");
                record = ASDatabase.FillRecord("SELECT * FROM " + new OrdenCompra().tblName +
                    " WHERE borrado=0 AND empresa_id=@empresa_id AND CONCAT(prefijo_numero,numero)=@numero",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("numero", numero));

                if (record != null)
                    ordenCompra.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar orden de compra por número", e);
            }

            return ordenCompra;
        }

        public void SetGuardado()
        {
            if (_cancelado)
                throw new ASSafeMessageException("La orden de compra está cancelada. Ya no puede ser modificada");
            if (!Detalle.Any(dtl => !dtl.EsNota))
                throw new ASSafeMessageException("La orden decompra está vacía, no puede ser guardada");

            _guardado = true;

            IgnoreLogRegistryHeader = true;
            Save();
        }
        public void SetEditar()
        {
            if (_cancelado)
                throw new ASSafeMessageException("La orden de compra está cancelada. Ya no puede ser modificada");
            if (_aprobado)
                throw new ASSafeMessageException("La orden de compra ya ha sido aprobada. No puede ser modificada");

            _guardado = false;

            IgnoreLogRegistryHeader = true;
            Save();
        }
        public void Aprobar(string aprobadoPorNombre)
        {
            try
            {
                if (!Detalle.Exists(d => !d.EsNota))
                    throw new ASSafeMessageException("La orden de compra está vacía, no puede ser aprobada");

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
                throw ASUtilities.ThrowASException(e, "Error al intentar aprobar orden de compra");
            }
        }
        public void EditarAprobada()
        {
            if (_cancelado)
                throw new ASSafeMessageException("La orden de compra está cancelada. Ya no puede ser modificada");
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

                AddRegistryHeaderLog("Cancelar aprobación");
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar quitar aprobación de orden de compra");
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
                throw ASUtilities.ThrowASException(e, "Error al intentar cancelar orden de compra.");
            }
        }
        public void Copiar(int copiarDeOrdenCompraId)
        {
            OrdenCompra ordenCompra;
            OrdenCompraDetalle ocDetalle;

            ordenCompra = new OrdenCompra(copiarDeOrdenCompraId);

            foreach (OrdenCompraDetalle detalle in ordenCompra.Detalle)
            {
                ocDetalle = new OrdenCompraDetalle();
                ocDetalle.OrdenCompraID = ID;
                ocDetalle.Sort = detalle.Sort;
                ocDetalle.ProductoID = detalle.ProductoID;
                ocDetalle.Concepto = detalle.Concepto;
                ocDetalle.CodigoProveedor = detalle.CodigoProveedor;
                ocDetalle.Cantidad = detalle.Cantidad;
                ocDetalle.UnidadMedidaID = detalle.UnidadMedidaID;
                ocDetalle.UnidadMedida = detalle.UnidadMedida;
                ocDetalle.PrecioUnitario = detalle.PrecioUnitario;
                ocDetalle.EsNota = detalle.EsNota;
                ocDetalle.Save();
            }

            foreach (Comentario comentario in ordenCompra.Comentarios)
                AgregarComentario(comentario.ComentarioText);
        }

        public Archivo AdjuntarArchivo(string path)
        {
            if (_folder_id == -1)
            {
                Folder.Nombre = string.Format("OrdenCompra-{0}", id);
                Folder.Save();

                FolderID = Folder.ID;

                IgnoreLogRegistryHeader = true;
                Save();
            }

            return Folder.AgregarArchivo(path);
        }

        public static List<OrdenCompra> Buscar(List<OrdenCompra> lista, string textoBuscar)
        {
            int empresaId;
            Dictionary<int, Proveedor> proveedores;

            if (!lista.Any())
                return lista;

            empresaId = lista.First().EmpresaID;
            proveedores = Proveedor.GetList(empresaId, false).ToDictionary(prv => prv.ID, prv => prv);

            textoBuscar = textoBuscar.ToLower().Trim();
            if (!string.IsNullOrEmpty(textoBuscar))
                lista = lista.FindAll(p =>
                    p.Folio.StartsWith(textoBuscar) ||
                    (p.Descripcion ?? "").ToLower().Contains(textoBuscar) ||
                    proveedores.ContainsKey(p.ProveedorID) &&
                        (proveedores[p.ProveedorID].Nombre.ToLower().Contains(textoBuscar) ||
                        (proveedores[p.ProveedorID].RFC ?? "").ToLower().Contains(textoBuscar) ||
                        (proveedores[p.ProveedorID].NombreFiscal ?? "").ToLower().Contains(textoBuscar)));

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
            OrdenCompraComentario cotizacionComentario;

            nvoComentario = new Comentario();
            nvoComentario.ComentarioText = comentario;
            nvoComentario.Save();

            cotizacionComentario = new OrdenCompraComentario();
            cotizacionComentario.OrdenCompraID = ID;
            cotizacionComentario.ComentarioID = nvoComentario.ID;
            cotizacionComentario.Save();
        }
        #endregion

        #region ITerminosCondiciones implementación
        public string TermCondAreaCode => "OC";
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

            sql = "DELETE FROM " + new OrdenCompraTerminoCondicion().TblName + " WHERE orden_compra_id=@id";
            try
            {
                // Borrar términos y condiciones anteriormente agregados a orden de compra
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
            OrdenCompraTerminoCondicion terminoCondicion;

            terminoCondicion = new OrdenCompraTerminoCondicion();
            terminoCondicion.OrdenCompraID = ID;
            terminoCondicion.Descripcion = descripcion;
            terminoCondicion.Save();

            return terminoCondicion;
        }
        public void GetTerminosCondiciones()
        {
            if (!_terminosCondicionesLoaded)
                _terminosCondiciones = OrdenCompraTerminoCondicion.GetList(ID);

            _terminosCondicionesLoaded = true;
        }
        #endregion
    }
}
