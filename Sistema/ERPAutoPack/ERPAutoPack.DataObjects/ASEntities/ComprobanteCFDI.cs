using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.CFDI;
using AntaresSoft.Modulos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public abstract class ComprobanteCFDI : ASRegistryHeaderObject
    {
        #region Delegates
        public event Action<ComprobanteCFDI, string> CrearPDF;
        public event Func<ComprobanteCFDI, MemoryStream> AbrirPDF;
        public event Func<ComprobanteCFDI, MemoryStream> AbrirAcuseCancelacion;
        #endregion

        #region Events
        protected static void OnCrearPDF(ComprobanteCFDI comp, string path)
        {
            if (comp.CrearPDF != null)
                comp.CrearPDF(comp, path);
            else
                ASFacturas.CrearPDFDefault(comp, path);
        }
        protected static void OnAbrirPDF(ComprobanteCFDI comp)
        {
            if (comp.AbrirPDF != null)
                WebAppUtilities.OpenFile(comp.AbrirPDF(comp), string.Format("{0}-{1}.pdf", comp.EmisorRFC, comp.SerieNumero), "application/pdf");
            else
                WebAppUtilities.OpenFile(ASFacturas.AbrirPDFDefault(comp), string.Format("{0}-{1}.pdf", comp.EmisorRFC, comp.UUID), "application/pdf");
        }
        protected static void OnAbrirAcuseCancelacion(ComprobanteCFDI comp)
        {
            if (comp.AbrirAcuseCancelacion != null)
                WebAppUtilities.OpenFile(comp.AbrirAcuseCancelacion(comp), string.Format("{0}-{1}-AcuseCancelacion.pdf", comp.EmisorRFC, comp.SerieNumero), "application/pdf");
            else
                WebAppUtilities.OpenFile(ASFacturas.AbrirAcuseCancelacionDefault(comp), string.Format("{0}-{1}-AcuseCancelacion.pdf", comp.EmisorRFC, comp.UUID), "application/pdf");
        }
        #endregion

        #region Enumerators
        public enum ComprobanteCFDIEmitidoRecibido { None, Emitido, Recibido };
        #endregion

        #region Private Fields
        protected string tblNombreComprobante, sqlInsertComprobante, sqlUpdateComprobante;
        protected bool Creando { get; set; } = true;
        private bool SavingHeaderCFDI;

        protected int _empresa_id;
        protected int _cliente_id;
        protected int _proveedor_id;
        protected string _emitido_recibido;
        protected string _tipo_comprobante;
        protected string _version_comprobante;
        protected DateTime _fecha;
        protected string _serie;
        protected string _numero;
        protected string _emisor_rfc;
        protected string _emisor_nombre;
        protected string _emisor_regimen_fiscal;
        protected string _receptor_rfc;
        protected string _receptor_nombre;
        protected string _receptor_domicilio_fiscal;
        protected string _receptor_regimen_fiscal;
        protected string _receptor_residencia_fiscal;
        protected string _receptor_numregidtrib;
        protected string _lugar_expedicion;
        protected int _moneda_id;
        protected string _moneda_clave;
        protected double _tipo_cambio;
        protected string _forma_pago;
        protected string _metodo_pago;
        protected string _condiciones_pago;
        protected string _confirmacion;
        protected string _usocfdi;
        protected bool _tiene_cfdi_relacionados;
        protected string _tipo_relacion;
        protected string _exportacion;
        protected string _nota;
        protected double _subtotal;
        protected double _descuento;
        protected double _impuestos_trasladados;
        protected double _impuestos_retenidos;
        protected double _total;
        protected bool _informacion_global;
        protected string _global_periodicidad;
        protected string _global_meses;
        protected short? _global_año;
        protected string _complemento_xml;
        protected string _addenda_xml;
        protected bool _importado;
        protected bool _guardado;
        protected bool _cancelado;
        protected bool _cancelacion_pendiente;
        protected DateTime? _fecha_cancelacion;
        protected string _motivo_cancelacion;
        protected string _clave_motivo_cancelacion;
        protected string _folio_sustitucion_cancelacion;
        protected string _xml_acuse_cancelacion;
        protected string _certificado_serie;
        protected string _certificado;
        protected string _cadena_original;
        protected string _sello;
        protected string _uuid;
        protected string _timbre_version;
        protected DateTime? _fecha_timbrado;
        protected string _certificado_serie_sat;
        protected string _cadena_original_timbre;
        protected string _sello_sat;
        protected string _rfc_prov_certif;
        protected string _xml_str;
        protected string _xml_path;
        protected string _pdf_path;
        protected int _usuario_timbra_id;
        protected int _usuario_cancela_id;

        protected Empresa _empresa;
        protected Cliente _cliente;
        protected Proveedor _proveedor;
        protected Moneda _moneda;
        protected AppUser _usuarioTimbra;
        protected AppUser _usuarioCancela;

        protected List<ComprobanteRelacionado> _comprobantesRelacionados;
        private bool _comprobantesRelacionadosLoaded;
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
        public int ProveedorID
        {
            get => _proveedor_id;
            set => _proveedor_id = value;
        }
        public ComprobanteCFDIEmitidoRecibido EmitidoRecibido
        {
            get => _emitido_recibido == "E" ? ComprobanteCFDIEmitidoRecibido.Emitido : _emitido_recibido == "R" ? ComprobanteCFDIEmitidoRecibido.Recibido : ComprobanteCFDIEmitidoRecibido.None;
        }
        public string TipoComprobante
        {
            get => _tipo_comprobante;
            set => _tipo_comprobante = value;
        }
        public string TipoComprobanteNombre
        {
            get
            {
                switch (_tipo_comprobante)
                {
                    case "I": return "Factura";
                    case "E": return "Nota de Crédito";
                    case "P": return "Complemento de Pago";
                    case "N": return "Nómina";
                    case "T": return "Traslado";
                    default: return null;
                }
            }
        }
        public string TipoComprobanteNombreCatalogo
        {
            get
            {
                switch (_tipo_comprobante)
                {
                    case "I": return "Ingreso";
                    case "E": return "Egreso";
                    case "P": return "Pago";
                    case "N": return "Nómina";
                    case "T": return "Traslado";
                    default: return null;
                }
            }
        }
        public string VersionComprobante
        {
            get => _version_comprobante;
        }
        public DateTime Fecha
        {
            get => _fecha;
            set => _fecha = value;
        }
        public string Serie
        {
            get => _serie;
            set => _serie = value;
        }
        public string Numero
        {
            get => _numero;
            set => _numero = value;
        }
        public string SerieNumero
        {
            get => string.IsNullOrEmpty(Serie) ? Numero : $"{Serie}-{Numero}";
        }
        public string EmisorRFC
        {
            get
            {
                if (string.IsNullOrEmpty(_emisor_rfc))
                    LeerDatosEmisorReceptor();
                return _emisor_rfc;
            }
        }
        public string EmisorNombre
        {
            get
            {
                if (string.IsNullOrEmpty(_emisor_nombre))
                    LeerDatosEmisorReceptor();
                return _emisor_nombre;
            }
        }
        public string EmisorRegimenFiscal
        {
            get
            {
                if (string.IsNullOrEmpty(_emisor_regimen_fiscal))
                    LeerDatosEmisorReceptor();
                return _emisor_regimen_fiscal;
            }
        }
        public string ReceptorRFC
        {
            get
            {
                if (string.IsNullOrEmpty(_receptor_rfc))
                    LeerDatosEmisorReceptor();
                return _receptor_rfc;
            }
        }
        public string ReceptorNombre
        {
            get
            {
                if (string.IsNullOrEmpty(_receptor_nombre))
                    LeerDatosEmisorReceptor();
                return _receptor_nombre;
            }
        }
        public string ReceptorDomicilioFiscal
        {
            get
            {
                if (string.IsNullOrEmpty(_receptor_domicilio_fiscal))
                    LeerDatosEmisorReceptor();
                return _receptor_domicilio_fiscal;
            }
        }
        public string ReceptorRegimenFiscal
        {
            get
            {
                if (string.IsNullOrEmpty(_receptor_regimen_fiscal))
                    LeerDatosEmisorReceptor();
                return _receptor_regimen_fiscal;
            }
        }
        public string ReceptorResidenciaFiscal
        {
            get
            {
                if (Cliente.EsExtranjero && string.IsNullOrEmpty(_receptor_residencia_fiscal))
                    LeerDatosEmisorReceptor();
                return
                    _receptor_residencia_fiscal;
            }
        }
        public string ReceptorNumRegIdTrib
        {
            get
            {
                if (Cliente.EsExtranjero && string.IsNullOrEmpty(_receptor_numregidtrib))
                    LeerDatosEmisorReceptor();
                return _receptor_numregidtrib;
            }
        }
        public string LugarExpedicion
        {
            get => _lugar_expedicion;
            set => _lugar_expedicion = value;
        }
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
        public string FormaPago
        {
            get => _forma_pago;
            set => _forma_pago = value;
        }
        public string MetodoPago
        {
            get => _metodo_pago;
            set => _metodo_pago = value;
        }
        public string CondicionesPago
        {
            get => _condiciones_pago;
            set => _condiciones_pago = value.Trim().Trim('\n');
        }
        public string Confirmacion
        {
            get => _confirmacion;
            set => _confirmacion = value;
        }
        public string UsoCFDI
        {
            get => _usocfdi;
            set => _usocfdi = value;
        }
        public bool TieneCFDIRelacionados
        {
            get => _tiene_cfdi_relacionados;
            private set => _tiene_cfdi_relacionados = value;
        }
        public string TipoRelacion
        {
            get => _tipo_relacion;
            set => _tipo_relacion = value;
        }
        public string Nota
        {
            get => _nota;
            set => _nota = value.Trim().Trim('\n');
        }
        public string Exportacion
        {
            get => _exportacion;
            set => _exportacion = value;
        }
        public double Subtotal
        {
            get => _subtotal;
            set => _subtotal = value;
        }
        public double Descuento
        {
            get => _descuento;
            set => _descuento = value;
        }
        public double ImpuestosTrasladados
        {
            get => _impuestos_trasladados;
        }
        public double ImpuestosRetenidos
        {
            get => _impuestos_retenidos;
        }
        public double Total
        {
            get => _total;
        }
        public bool InformacionGlobal
        {
            get => _informacion_global;
            set => _informacion_global = value;
        }
        public string GlobalPeriodicidad
        {
            get => _global_periodicidad;
            set => _global_periodicidad = value;
        }
        public string GlobalMeses
        {
            get => _global_meses;
            set => _global_meses = value;
        }
        public Nullable<short> GlobalAño
        {
            get => _global_año;
            set => _global_año = value;
        }
        public string ComplementoXML
        {
            get => _complemento_xml;
            set => _complemento_xml = value.Trim().Trim('\n');
        }
        public string AddendaXML
        {
            get => _addenda_xml;
            set => _addenda_xml = value.Trim().Trim('\n');
        }
        public bool Importado
        {
            get => _importado;
        }
        public bool Guardado
        {
            get => _guardado;
        }
        public bool Cancelado
        {
            get => _cancelado;
        }
        public bool CancelacionPendiente
        {
            get => _cancelacion_pendiente;
        }
        public Nullable<DateTime> FechaCancelacion
        {
            get => _fecha_cancelacion;
        }
        public string CertificadoSerie
        {
            get => _certificado_serie;
        }
        public string Certificado
        {
            get => _certificado;
        }
        public string CadenaOriginal
        {
            get => _cadena_original;
        }
        public string Sello
        {
            get => _sello;
        }
        public string UUID
        {
            get => _uuid;
        }
        public string TimbreVersion
        {
            get => _timbre_version;
        }
        public DateTime? FechaTimbrado
        {
            get => _fecha_timbrado;
        }
        public string MotivoCancelacion
        {
            get => _motivo_cancelacion;
            set => _motivo_cancelacion = value;
        }
        public string ClaveMotivoCancelacion
        {
            get => _clave_motivo_cancelacion;
            set => _clave_motivo_cancelacion = value;
        }
        public string FolioSustitucionCancelacion
        {
            get => _folio_sustitucion_cancelacion;
            set => _folio_sustitucion_cancelacion = value;
        }
        public string XmlAcuseCancelacion
        {
            get => _xml_acuse_cancelacion;
        }
        public string AcuseCancelacionSello
        {
            get
            {
                if (string.IsNullOrEmpty(XmlAcuseCancelacion))
                    _xml_acuse_cancelacion = ASFacturas.GetAcuseCancelacion(UUID);

                return ASFacturas.GetSelloAcuseCancelacion(XmlAcuseCancelacion);
            }
        }
        public string CertificadoSerieSAT
        {
            get => _certificado_serie_sat;
        }
        public string CadenaOriginalTimbre
        {
            get => _cadena_original_timbre;
        }
        public string SelloSAT
        {
            get => _sello_sat;
        }
        public string RFCProvCertif
        {
            get => _rfc_prov_certif;
        }
        public string XMLStr
        {
            get => _xml_str;
            private set => _xml_str = value;
        }
        public string XMLPath
        {
            get => _xml_path;
            private set => _xml_path = value;
        }
        public string PDFPath
        {
            get => _pdf_path;
            private set => _pdf_path = value;
        }
        public int UsuarioTimbraID
        {
            get => _usuario_timbra_id;
        }
        public int UsuarioCancelaID
        {
            get => _usuario_cancela_id;
        }
        public bool Timbrado
        {
            get => !string.IsNullOrEmpty(_sello);
        }
        public bool EsEditable
        {
            get => !Cancelado && !Importado && !Timbrado;
        }
        public string Estatus
        {
            get
            {
                if (_cancelado && !_cancelacion_pendiente) return "Cancelado";
                else if (_cancelado && _cancelacion_pendiente) return "Cancelación Pendiente";
                else if (!_cancelado && _cancelacion_pendiente) return "Cancelación Rechazada";
                else return "Activo";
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
        public Proveedor Proveedor
        {
            get
            {
                if (_proveedor == null)
                    _proveedor = new Proveedor();
                if (_proveedor_id != -1 && _proveedor.ID == -1)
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
        public AppUser UsuarioTimbra
        {
            get
            {
                if (_usuarioTimbra == null)
                    _usuarioTimbra = new AppUser();
                if (_usuario_timbra_id != -1 && _usuarioTimbra.NotSet)
                    _usuarioTimbra.Read(_usuario_timbra_id);
                return _usuarioTimbra;
            }
        }
        public AppUser UsuarioCancela
        {
            get
            {
                if (_usuarioCancela == null)
                    _usuarioCancela = new AppUser();
                if (_usuario_cancela_id != -1 && _usuarioCancela.NotSet)
                    _usuarioCancela.Read(_usuario_cancela_id);
                return _usuarioCancela;
            }
        }

        public List<ComprobanteRelacionado> ComprobantesRelacionados
        {
            get
            {
                GetComprobantesRelacionados();
                return _comprobantesRelacionados;
            }
        }

        public ControlFolio.TipoFolio TipoFolio => GetTipoFolio(this);
        // Implement from ASRegistryHeaderObject
        public override string RegistryHeaderObjRef => this.SerieNumero;
        #endregion

        #region Constructors
        public ComprobanteCFDI(ComprobanteCFDIEmitidoRecibido emitidoRecibido) : base()
        {
            switch (emitidoRecibido)
            {
                case ComprobanteCFDIEmitidoRecibido.None: _emitido_recibido = null; break;
                case ComprobanteCFDIEmitidoRecibido.Emitido: _emitido_recibido = "E"; break;
                case ComprobanteCFDIEmitidoRecibido.Recibido: _emitido_recibido = "R"; break;
            }
        }
        public ComprobanteCFDI(int id) : base(id) { }
        public ComprobanteCFDI(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblNombreComprobante = "tbl_comprobantes_cfdi";
            sqlInsertComprobante = "INSERT INTO " + tblNombreComprobante + @"(registry_header_id, empresa_id, cliente_id, proveedor_id, emitido_recibido, tipo_comprobante, version_comprobante, fecha, serie, numero,
                    lugar_expedicion, moneda_id, moneda_clave, tipo_cambio, forma_pago, metodo_pago, condiciones_pago, confirmacion, usocfdi, tipo_relacion,
                    exportacion, informacion_global, global_periodicidad, global_meses, global_año)
                VALUES (@registry_header_id, @empresa_id, @cliente_id, @proveedor_id, @emitido_recibido, @tipo_comprobante, @version_comprobante, @fecha, @serie, @numero,
                    @lugar_expedicion, @moneda_id, @moneda_clave, @tipo_cambio, @forma_pago, @metodo_pago, @condiciones_pago, @confirmacion, @usocfdi, @tipo_relacion,
                    @exportacion, @informacion_global, @global_periodicidad, @global_meses, @global_año)";
            sqlUpdateComprobante = "UPDATE " + tblNombreComprobante + @" SET cliente_id=@cliente_id, proveedor_id=@proveedor_id, fecha=@fecha,
                    emisor_rfc=@emisor_rfc, emisor_nombre=@emisor_nombre, emisor_regimen_fiscal=@emisor_regimen_fiscal,
                    receptor_rfc=@receptor_rfc, receptor_nombre=@receptor_nombre, receptor_domicilio_fiscal=@receptor_domicilio_fiscal, receptor_regimen_fiscal=@receptor_regimen_fiscal, receptor_residencia_fiscal=@receptor_residencia_fiscal, receptor_numregidtrib=@receptor_numregidtrib,
                    lugar_expedicion=@lugar_expedicion, moneda_id=@moneda_id, moneda_clave=@moneda_clave, tipo_cambio=@tipo_cambio,
                    forma_pago=@forma_pago, metodo_pago=@metodo_pago, condiciones_pago=@condiciones_pago, confirmacion=@confirmacion, usocfdi=@usocfdi, tiene_cfdi_relacionados=@tiene_cfdi_relacionados, tipo_relacion=@tipo_relacion, exportacion=@exportacion, nota=@nota,
                    subtotal=@subtotal, descuento=@descuento, impuestos_trasladados=@impuestos_trasladados, impuestos_retenidos=@impuestos_retenidos,
                    informacion_global=@informacion_global, global_periodicidad=@global_periodicidad, global_meses=@global_meses, global_año=@global_año,
                    complemento_xml=@complemento_xml, addenda_xml=@addenda_xml,
                    motivo_cancelacion=@motivo_cancelacion, clave_motivo_cancelacion=@clave_motivo_cancelacion, folio_sustitucion_cancelacion=@folio_sustitucion_cancelacion, xml_str=@xml_str, xml_path=@xml_path, pdf_path=@pdf_path
                WHERE id=@id";
            base.Init();
            sqlDelete = "UPDATE " + tblNombreComprobante + " SET borrado=1 WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _cliente_id = -1;
            _proveedor_id = -1;
            _emitido_recibido = null;
            _tipo_comprobante = null;
            _version_comprobante = ASFacturas._VersionComprobante;
            _fecha = DateTime.Now;
            _serie = null;
            _numero = null;
            _emisor_rfc = null;
            _emisor_nombre = null;
            _emisor_regimen_fiscal = null;
            _receptor_rfc = null;
            _receptor_nombre = null;
            _receptor_domicilio_fiscal = null;
            _receptor_regimen_fiscal = null;
            _receptor_residencia_fiscal = null;
            _receptor_numregidtrib = null;
            _lugar_expedicion = null;
            _moneda_id = -1;
            _moneda_clave = null;
            _tipo_cambio = 1;
            _forma_pago = null;
            _metodo_pago = null;
            _condiciones_pago = null;
            _confirmacion = null;
            _usocfdi = null;
            _tipo_relacion = null;
            _exportacion = null;
            _nota = null;
            _subtotal = 0;
            _descuento = 0;
            _impuestos_trasladados = 0;
            _impuestos_retenidos = 0;
            _total = 0;
            _informacion_global = false;
            _global_periodicidad = null;
            _global_meses = null;
            _global_año = null;
            _complemento_xml = null;
            _addenda_xml = null;
            _importado = false;
            _guardado = false;
            _cancelado = false;
            _cancelacion_pendiente = false;
            _fecha_cancelacion = null;
            _certificado_serie = null;
            _certificado = null;
            _cadena_original = null;
            _sello = null;
            _uuid = null;
            _timbre_version = null;
            _fecha_timbrado = null;
            _motivo_cancelacion = null;
            _certificado_serie_sat = null;
            _cadena_original_timbre = null;
            _sello_sat = null;
            _rfc_prov_certif = null;
            _xml_str = null;
            _xml_path = null;
            _pdf_path = null;
            _usuario_timbra_id = -1;
            _usuario_cancela_id = -1;

            _empresa = new Empresa();
            _cliente = new Cliente();
            _proveedor = new Proveedor();
            _moneda = new Moneda();
            _usuarioTimbra = null;
            _usuarioCancela = null;

            _comprobantesRelacionados = new List<ComprobanteRelacionado>();
            _comprobantesRelacionadosLoaded = false;

            Creando = true;
            SavingHeaderCFDI = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            if (IsNew && EmitidoRecibido == ComprobanteCFDIEmitidoRecibido.Emitido && !Importado && SavingHeaderCFDI)
            {   
                _version_comprobante = Empresa.ConfigCFDI().VersionComprobante;
                GetSigNumero(this, false);
            }

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("cliente_id", _cliente_id, -1);
            record.AddColumn("proveedor_id", _proveedor_id, -1);
            record.AddColumn("emitido_recibido", _emitido_recibido);
            record.AddColumn("tipo_comprobante", _tipo_comprobante);
            record.AddColumn("version_comprobante", _version_comprobante);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("serie", _serie);
            record.AddColumn("numero", _numero);
            record.AddColumn("emisor_rfc", _emisor_rfc);
            record.AddColumn("emisor_nombre", _emisor_nombre);
            record.AddColumn("emisor_regimen_fiscal", _emisor_regimen_fiscal);
            record.AddColumn("receptor_rfc", _receptor_rfc);
            record.AddColumn("receptor_nombre", _receptor_nombre);
            record.AddColumn("receptor_domicilio_fiscal", _receptor_domicilio_fiscal);
            record.AddColumn("receptor_regimen_fiscal", _receptor_regimen_fiscal);
            record.AddColumn("receptor_residencia_fiscal", _receptor_residencia_fiscal);
            record.AddColumn("receptor_numregidtrib", _receptor_numregidtrib);
            record.AddColumn("lugar_expedicion", _lugar_expedicion);
            record.AddColumn("moneda_id", _moneda_id);
            record.AddColumn("moneda_clave", _moneda_clave);
            record.AddColumn("tipo_cambio", _tipo_cambio);
            record.AddColumn("forma_pago", _forma_pago);
            record.AddColumn("metodo_pago", _metodo_pago);
            record.AddColumn("condiciones_pago", _condiciones_pago);
            record.AddColumn("confirmacion", _confirmacion);
            record.AddColumn("usocfdi", _usocfdi);
            record.AddColumn("tiene_cfdi_relacionados", _tiene_cfdi_relacionados);
            record.AddColumn("tipo_relacion", _tipo_relacion);
            record.AddColumn("exportacion", _exportacion);
            record.AddColumn("nota", _nota);
            record.AddColumn("subtotal", _subtotal);
            record.AddColumn("descuento", _descuento);
            record.AddColumn("impuestos_trasladados", _impuestos_trasladados);
            record.AddColumn("impuestos_retenidos", _impuestos_retenidos);
            record.AddColumn("informacion_global", _informacion_global);
            record.AddColumn("global_periodicidad", _global_periodicidad);
            record.AddColumn("global_meses", _global_meses);
            record.AddColumn("global_año", _global_año);
            record.AddColumn("complemento_xml", _complemento_xml);
            record.AddColumn("addenda_xml", _addenda_xml);
            record.AddColumn("importado", _importado);
            record.AddColumn("certificado_serie", _certificado_serie);
            record.AddColumn("certificado", _certificado);
            record.AddColumn("cadena_original", _cadena_original);
            record.AddColumn("sello", _sello);
            record.AddColumn("uuid", _uuid);
            record.AddColumn("timbre_version", _timbre_version);
            record.AddColumn("fecha_timbrado", _fecha_timbrado);
            record.AddColumn("motivo_cancelacion", _motivo_cancelacion);
            record.AddColumn("clave_motivo_cancelacion", _clave_motivo_cancelacion);
            record.AddColumn("folio_sustitucion_cancelacion", _folio_sustitucion_cancelacion);
            record.AddColumn("certificado_serie_sat", _certificado_serie_sat);
            record.AddColumn("cadena_original_timbre", _cadena_original_timbre);
            record.AddColumn("sello_sat", _sello_sat);
            record.AddColumn("rfc_prov_certif", _rfc_prov_certif);
            record.AddColumn("xml_str", _xml_str);
            record.AddColumn("xml_path", _xml_path);
            record.AddColumn("pdf_path", _pdf_path);
            record.AddColumn("usuario_timbra_id", _usuario_timbra_id, -1);
            record.AddColumn("usuario_cancela_id", _usuario_cancela_id, -1);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);

            Creando = false;

            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "cliente_id": _cliente_id = field.ValueInt32(-1); break;
                    case "proveedor_id": _proveedor_id = field.ValueInt32(-1); break;
                    case "emitido_recibido": _emitido_recibido = field.ValueString(); break;
                    case "tipo_comprobante": _tipo_comprobante = field.ValueString(); break;
                    case "version_comprobante": _version_comprobante = field.ValueString(); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "serie": _serie = field.ValueString(); break;
                    case "numero": _numero = field.ValueString(); break;
                    case "emisor_rfc": _emisor_rfc = field.ValueString(); break;
                    case "emisor_nombre": _emisor_nombre = field.ValueString(); break;
                    case "emisor_regimen_fiscal": _emisor_regimen_fiscal = field.ValueString(); break;
                    case "receptor_rfc": _receptor_rfc = field.ValueString(); break;
                    case "receptor_nombre": _receptor_nombre = field.ValueString(); break;
                    case "receptor_domicilio_fiscal": _receptor_domicilio_fiscal = field.ValueString(); break;
                    case "receptor_regimen_fiscal": _receptor_regimen_fiscal = field.ValueString(); break;
                    case "receptor_residencia_fiscal": _receptor_residencia_fiscal = field.ValueString(); break;
                    case "receptor_numregidtrib": _receptor_numregidtrib = field.ValueString(); break;
                    case "lugar_expedicion": _lugar_expedicion = field.ValueString(); break;
                    case "moneda_id": _moneda_id = field.ValueInt32(); break;
                    case "moneda_clave": _moneda_clave = field.ValueString(); break;
                    case "tipo_cambio": _tipo_cambio = field.ValueDouble(); break;
                    case "forma_pago": _forma_pago = field.ValueString(); break;
                    case "metodo_pago": _metodo_pago = field.ValueString(); break;
                    case "condiciones_pago": _condiciones_pago = field.ValueString(); break;
                    case "confirmacion": _confirmacion = field.ValueString(); break;
                    case "usocfdi": _usocfdi = field.ValueString(); break;
                    case "tiene_cfdi_relacionados": _tiene_cfdi_relacionados = field.ValueBoolean(); break;
                    case "tipo_relacion": _tipo_relacion = field.ValueString(); break;
                    case "exportacion": _exportacion = field.ValueString(); break;
                    case "nota": _nota = field.ValueString(); break;
                    case "subtotal": _subtotal = field.ValueDouble(); break;
                    case "descuento": _descuento = field.ValueDouble(); break;
                    case "impuestos_trasladados": _impuestos_trasladados = field.ValueDouble(); break;
                    case "impuestos_retenidos": _impuestos_retenidos = field.ValueDouble(); break;
                    case "total": _total = field.ValueDouble(); break;
                    case "informacion_global": _informacion_global = field.ValueBoolean(); break;
                    case "global_periodicidad": _global_periodicidad = field.ValueString(); break;
                    case "global_meses": _global_meses = field.ValueString(); break;
                    case "global_año": _global_año = field.ValueInt16(); break;
                    case "complemento_xml": _complemento_xml = field.ValueString(); break;
                    case "addenda_xml": _addenda_xml = field.ValueString(); break;
                    case "importado": _importado = field.ValueBoolean(); break;
                    case "guardado": _guardado = field.ValueBoolean(); break;
                    case "cancelado": _cancelado = field.ValueBoolean(); break;
                    case "cancelacion_pendiente": _cancelacion_pendiente = field.ValueBoolean(); break;
                    case "fecha_cancelacion": _fecha_cancelacion = field.ValueDateTime(true); break;
                    case "motivo_cancelacion": _motivo_cancelacion = field.ValueString(); break;
                    case "clave_motivo_cancelacion": _clave_motivo_cancelacion = field.ValueString(); break;
                    case "folio_sustitucion_cancelacion": _folio_sustitucion_cancelacion = field.ValueString(); break;
                    case "xml_acuse_cancelacion": _xml_acuse_cancelacion = field.ValueString(); break;
                    case "certificado_serie": _certificado_serie = field.ValueString(); break;
                    case "certificado": _certificado = field.ValueString(); break;
                    case "cadena_original": _cadena_original = field.ValueString(); break;
                    case "sello": _sello = field.ValueString(); break;
                    case "uuid": _uuid = field.ValueString(); break;
                    case "timbre_version": _timbre_version = field.ValueString(); break;
                    case "fecha_timbrado": _fecha_timbrado = field.ValueDateTime(true); break;
                    case "certificado_serie_sat": _certificado_serie_sat = field.ValueString(); break;
                    case "cadena_original_timbre": _cadena_original_timbre = field.ValueString(); break;
                    case "sello_sat": _sello_sat = field.ValueString(); break;
                    case "rfc_prov_certif": _rfc_prov_certif = field.ValueString(); break;
                    case "xml_str": _xml_str = field.ValueString(); break;
                    case "xml_path": _xml_path = field.ValueString(); break;
                    case "pdf_path": _pdf_path = field.ValueString(); break;
                    case "usuario_timbra_id": _usuario_timbra_id = field.ValueInt32(-1); break;
                    case "usuario_cancela_id": _usuario_cancela_id = field.ValueInt32(-1); break;
                    default: break;
                }
            }

            _empresa.Fill(ASDatabase.GetRowsWithPrefix(record, "e_"));
            _cliente.Fill(ASDatabase.GetRowsWithPrefix(record, "c_"));
            _proveedor.Fill(ASDatabase.GetRowsWithPrefix(record, "p_"));
            _moneda.Fill(ASDatabase.GetRowsWithPrefix(record, "m_"));
        }

        protected override bool BeforeSave()
        {
            if (!SavingHeaderCFDI)
            {
                SavingHeaderCFDI = true;

                _moneda_clave = Moneda.Clave;
                if (NotSet && !ValidarParaCrearCFDI())
                    return false;
            }

            return base.BeforeSave();
        }

        protected override void AfterSave()
        {
            // Actualizar siguiente folio
            if (Creando && EmitidoRecibido == ComprobanteCFDIEmitidoRecibido.Emitido && !Importado)
                GetSigNumero(this, true);

            base.AfterSave();
        }
        #endregion

        #region Private Methods
        protected void SaveComprobante()
        {
            if (SavingHeaderCFDI)
            {
                SavingHeaderCFDI = false;

                // Guardar los datos de ComprobanteCfdi
                SaveObject(Creating ? sqlInsertComprobante : sqlUpdateComprobante, tblNombreComprobante);
            }
        }

        private static ControlFolio.TipoFolio GetTipoFolio(ComprobanteCFDI comprobante)
        {
            switch (comprobante.TipoComprobante)
            {
                case "I": return ControlFolio.TipoFolio.Factura;
                case "E": return ControlFolio.TipoFolio.NotaCredito;
                case "P": return ControlFolio.TipoFolio.ComprobantePago;
                case "N": return ControlFolio.TipoFolio.ReciboNomina;
                case "T": return ControlFolio.TipoFolio.ComprobanteTraslado;
                default: return ControlFolio.TipoFolio.None;
            }
        }
        private static void GetSigNumero(ComprobanteCFDI comprobante, bool actualizar)
        {
            ControlFolio.TipoFolio tipoFolio;

            tipoFolio = GetTipoFolio(comprobante);

            if (tipoFolio == ControlFolio.TipoFolio.None)
                return;

            if (comprobante.Empresa.Direccion.ClavePais == "MEX")
            {
                comprobante.Serie = ControlFolio.GetSerieSingleSerie(comprobante.EmpresaID, tipoFolio);
                comprobante.Numero = ControlFolio.GetSigFolio(comprobante.EmpresaID, tipoFolio, actualizar, true).ToString();
            }
            else
            {
                int? serie;
                int numero;
                ControlFolio.GetSigFolioInvoice(comprobante.EmpresaID, comprobante.tblNombreComprobante, true, true, true, out serie, out numero);
                comprobante.Serie = serie?.ToString();
                comprobante.Numero = numero.ToString();
            }
        }
        private void GetComprobantesRelacionados()
        {
            string sql;
            ComprobanteRelacionado compRel;
            ASDatabase.ASDBTable asTable;

            if (!_comprobantesRelacionadosLoaded)
            {
                sql = @"SELECT * FROM tbl_comprobantes_relacionados WHERE comprobante_cfdi_id=@comprobante_cfdi_id ORDER BY id";
                try
                {
                    asTable = ASDatabase.FillTable(sql, new ASDatabase.ASDBParameter("comprobante_cfdi_id", id));
                    foreach (ASDatabase.ASDBRecord record in asTable)
                    {
                        compRel = new ComprobanteRelacionado();
                        compRel.Fill(record);
                        _comprobantesRelacionados.Add(compRel);
                    }

                    _comprobantesRelacionadosLoaded = true;
                }
                catch (Exception e)
                {
                    throw ASUtilities.ThrowASException(e, "Error al leer comprobantes relacionados.");
                }
            }
        }

        internal void Cancelar(string xmlAcuseCancelacion, bool pendiente = false, bool setFecha = true, bool setUsuarioCancela = true)
        {
            string sql;
            bool yaCancelado;

            if (IsNew) throw new ASSafeMessageException("Los datos deben ser guardados antes de realizar esta operación");
            try
            {
                yaCancelado = Cancelado;

                sql = string.Format("UPDATE {0} SET cancelado=1, cancelacion_pendiente=@cancelacion_pendiente, xml_acuse_cancelacion=@xml_acuse_cancelacion", tblNombreComprobante);
                if (setFecha)
                    sql += ", fecha_cancelacion=getdate()";
                if (setUsuarioCancela)
                    sql += ", usuario_cancela_id=@usuario_id";
                sql += " WHERE id=@id";
                ASDatabase.ExecuteNonQuery(sql, new ASDatabase.ASDBParameter("id", id),
                    new ASDatabase.ASDBParameter("cancelacion_pendiente", pendiente),
                    new ASDatabase.ASDBParameter("xml_acuse_cancelacion", string.IsNullOrEmpty(xmlAcuseCancelacion) ? "" : xmlAcuseCancelacion),
                    new ASDatabase.ASDBParameter("usuario_id", WebAppUtilities.CurrentUserID));

                // Correr procesos despues de cancelado
                if (!yaCancelado)
                    AfterCancelado();
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, string.Format("Error al cancelar {0}.", objName));
            }
        }
        internal void LeerDatosEmisorReceptor(bool save = false)
        {
            if (EmitidoRecibido == ComprobanteCFDIEmitidoRecibido.Emitido && !Importado)
            {
                _emisor_rfc = Empresa.RFC;
                _emisor_nombre = !string.IsNullOrEmpty(Empresa.NombreFiscal) ? Empresa.NombreFiscal : Empresa.Nombre;
                _emisor_regimen_fiscal = Empresa.DatosFiscales().RegimenFiscal;

                _receptor_rfc = Cliente.RFC;
                _receptor_nombre = !string.IsNullOrEmpty(Cliente.NombreFiscal) ? Cliente.NombreFiscal : Cliente.Nombre;
                _receptor_domicilio_fiscal = !Cliente.EsGenericoPublicoEnGeneral && !Cliente.EsExtranjero ? Cliente.Direccion.CP : LugarExpedicion;
                _receptor_regimen_fiscal = Cliente.ConfigCFDI().RegimenFiscal;
                _receptor_residencia_fiscal = Cliente.EsExtranjero ? Cliente.Direccion.ClavePais : null;
                _receptor_numregidtrib = Cliente.EsExtranjero ? Cliente.ConfigCFDI().NumRegIdTrib : null;

                IgnoreLogRegistryHeader = true;
                if (save)
                    Save();
            }
        }
        private void AgregarComprobanteRelacionado(string tipo_relacion, int relacionadoConId = -1, string relacionadoConUuid = null)
        {
            ComprobanteCFDI comprobante;
            ComprobanteRelacionado comprobanteRelacionado;

            if (relacionadoConId == -1 && string.IsNullOrEmpty(relacionadoConUuid))
                throw new ASSafeMessageException("Para agregar un comprobante relacionado se debe indicar el UUID o el ID del comprobante.");

            if (relacionadoConId != -1)
            {
                comprobante = GetComprobanteByID(relacionadoConId);
                if (comprobante == null || comprobante.id == -1 || !comprobante.Timbrado)
                    throw new ASSafeMessageException("El comprobante al que se intenta agregar un comprobante relacionado no existe.");
                relacionadoConUuid = comprobante.UUID;
            }
            else if (!string.IsNullOrEmpty(relacionadoConUuid))
            {
                comprobante = GetComprobanteByUUID(EmpresaID, relacionadoConUuid);

                if (comprobante == null || comprobante.ID == -1)
                {
                    relacionadoConUuid = relacionadoConUuid.Replace(" ", "").Replace("-", "").Trim().ToUpper();
                    if (relacionadoConUuid.Length != 32)
                        throw new ASSafeMessageException("UUID ingresado inválido. Número de caracteres incorrecto.");

                    relacionadoConUuid = string.Format("{0}-{1}-{2}-{3}-{4}", relacionadoConUuid.Substring(0, 8), relacionadoConUuid.Substring(8, 4), relacionadoConUuid.Substring(12, 4), relacionadoConUuid.Substring(16, 4), relacionadoConUuid.Substring(20, 12));
                    relacionadoConId = -1;
                }
                else
                {
                    relacionadoConId = comprobante.ID;
                    relacionadoConUuid = comprobante.UUID;
                }
            }

            comprobanteRelacionado = new ComprobanteRelacionado();
            comprobanteRelacionado.ComprobanteID = ID;
            comprobanteRelacionado.RelacionadoID = relacionadoConId;
            comprobanteRelacionado.UUID = relacionadoConUuid;

            IgnoreLogRegistryHeader = true;
            comprobanteRelacionado.Save();

            if (!TieneCFDIRelacionados || tipo_relacion != null)
            {
                TieneCFDIRelacionados = true;
                if (tipo_relacion != null)
                    TipoRelacion = tipo_relacion;

                IgnoreLogRegistryHeader = true;
                Save();
            }
        }

        private string CrearXmlFile(string fileName)
        {
            string xmlFile;

            if (string.IsNullOrEmpty(fileName))
                return null;

            xmlFile = fileName + (!fileName.Contains(".xml") ? ".xml" : "");
            if (!string.IsNullOrEmpty(fileName))
            {
                try
                {
                    // Borrar archivo si ya existe
                    if (File.Exists(fileName))
                        File.Delete(fileName);

                    // Generar y guardar archivo XML
                    File.WriteAllText(FrameworkUtilities.MapPath(xmlFile), XMLStr);
                }
                catch (Exception e)
                {
                    throw new ASException("Ocurrió un error al intentar guardar archivo XML del CFDI", e);
                }
            }

            return xmlFile;
        }
        private string CrearPdfFile(string fileName)
        {
            string pdfFile;

            if (string.IsNullOrEmpty(fileName))
                return null;

            pdfFile = fileName + (!fileName.Contains(".pdf") ? ".pdf" : "");
            if (!string.IsNullOrEmpty(fileName))
            {
                try
                {
                    // Borrar archivo si ya existe
                    if (File.Exists(fileName))
                        File.Delete(fileName);

                    // Generar y guardar archivo PDF
                    OnCrearPDF(this, FrameworkUtilities.MapPath(pdfFile));
                }
                catch (Exception e)
                {
                    throw new ASException("Ocurrió un error al intentar guardar archivo PDF del CFDI", e);
                }
            }

            return pdfFile;
        }

        protected abstract bool ValidarParaGuardar(out string msg);
        protected abstract bool ValidarParaCrearCFDI();
        protected abstract void LlenarCFDIConceptos(CFD cfd);

        internal virtual void AfterSellado()
        {
            // Definir procesos despues de sellar
            AddRegistryHeaderLog("Comprobante sellado");
        }
        internal virtual void AfterCancelado()
        {
            // Definir procesos despues de cancelar
            AddRegistryHeaderLog("Comprobante cancelado");
        }
        #endregion

        #region Public Methods
        public static ComprobanteCFDI GetComprobanteCFDIInstanceByTipoComprobante(int comprobante_id, string tipo_comprobante)
        {
            switch (tipo_comprobante)
            {
                case "I": return new Factura(comprobante_id);
                case "E": return new NotaCredito(comprobante_id);
                case "P": return new ComprobantePago(comprobante_id);
                default:
                    throw new ASSafeMessageException(string.Format("Tipo de comprobante {0} no está implementado en el sistema.", tipo_comprobante));
            }
        }
        public static ComprobanteCFDI GetComprobanteByID(int comprobante_id)
        {
            string sql;
            ASDatabase.ASDBRecord record;

            sql = @"SELECT id, tipo_comprobante FROM tbl_comprobantes_cfdi WHERE id=@id AND borrado=0";
            try
            {
                record = ASDatabase.FillRecord(sql, new ASDatabase.ASDBParameter("id", comprobante_id));

                if (record == null)
                    return null;

                return GetComprobanteCFDIInstanceByTipoComprobante(Convert.ToInt32(record.GetValue("id")), Convert.ToString(record.GetValue("tipo_comprobante")));
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al buscar comprobante cfdi por ID.");
            }
        }
        public static T GetComprobanteByFolio<T>(int empresa_id, ComprobanteCFDIEmitidoRecibido emitidoRecibido, string folio, int proveedor_id = -1, bool todosProveedores = false) where T : ComprobanteCFDI
        {
            string strSQL, tipo_comprobante;
            ASDatabase.ASDBTable table;

            if (string.IsNullOrEmpty(folio))
                throw new ASSafeMessageException("No se ha indicado el Folio");
            else
                folio = folio.Replace("-", "").Trim().ToLower();

            if (typeof(T) == typeof(Factura)) tipo_comprobante = "I";
            else if (typeof(T) == typeof(NotaCredito)) tipo_comprobante = "E";
            else if (typeof(T) == typeof(ComprobantePago)) tipo_comprobante = "P";
            else if (typeof(T) == typeof(ComprobanteCFDI)) throw new ASSafeMessageException("No es posible buscar comprobante cfdi generico por folio.");
            else throw new ASSafeMessageException(string.Format("No se ha implementado la busqueda por folio para comprobantes de tipo {0}", typeof(T)));

            strSQL = @"SELECT id
                FROM tbl_comprobantes_cfdi
                WHERE empresa_id=@empresa_id AND tipo_comprobante=@tipo_comprobante AND ISNULL(serie,'') + CAST(numero AS varchar(100))=@folio AND emitido_recibido=@emitido_recibido AND borrado=0";
            if (emitidoRecibido == ComprobanteCFDIEmitidoRecibido.Recibido && !todosProveedores)
                if (proveedor_id == -1)
                    throw new ASSafeMessageException("Para buscar comprobante por folio se debe indicar el proveedor.");
                else
                    strSQL += " AND proveedor_id=@proveedor_id";
            try
            {
                table = ASDatabase.FillTable(strSQL,
                    new ASDatabase.ASDBParameter("empresa_id", empresa_id),
                    new ASDatabase.ASDBParameter("tipo_comprobante", tipo_comprobante),
                    new ASDatabase.ASDBParameter("folio", folio),
                    new ASDatabase.ASDBParameter("emitido_recibido", emitidoRecibido == ComprobanteCFDIEmitidoRecibido.Emitido ? "E" : emitidoRecibido == ComprobanteCFDIEmitidoRecibido.Recibido ? "R" : ""),
                    new ASDatabase.ASDBParameter("proveedor_id", proveedor_id)
                    );
                if (table.Records.Count > 1)
                    throw new ASSafeMessageException("Se encontró más de un comprobante con el folio ingresado. Intente buscar por el UUID");
                else if (table.Records.Count == 1)
                    return (T)GetComprobanteCFDIInstanceByTipoComprobante(Convert.ToInt32(table.Records.First().GetValue("id")), tipo_comprobante);
                else
                    return null;
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar buscar comprobante por Folio.");
            }
        }
        public static ComprobanteCFDI GetComprobanteByUUID(int empresa_id, string uuid = null)
        {
            string strSQL;
            ComprobanteCFDI comprobante;
            ASDatabase.ASDBRecord record;

            if (string.IsNullOrEmpty(uuid))
                throw new ASSafeMessageException("No se ha indicado el UUID");
            else
                uuid = uuid.Replace("-", "");

            strSQL = @"SELECT id, tipo_comprobante FROM tbl_comprobantes_cfdi WHERE empresa_id=@empresa_id AND REPLACE(uuid,'-','') = @uuid AND borrado=0";
            try
            {
                record = ASDatabase.FillRecord(strSQL, new ASDatabase.ASDBParameter("empresa_id", empresa_id),
                    new ASDatabase.ASDBParameter("uuid", uuid));

                if (record == null)
                    return null;

                comprobante = GetComprobanteCFDIInstanceByTipoComprobante(Convert.ToInt32(record.GetValue("id")), Convert.ToString(record.GetValue("tipo_comprobante")));
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar buscar comprobante por UUID.");
            }

            return comprobante;
        }
        public static ComprobanteCFDI GetComprobanteByQR(int empresa_id, string codigoQR = null)
        {
            try
            {
                ASFacturas.CodigoBarrasComprobante codigoBarras = ASFacturas.LeerCodigoBarras(codigoQR);
                return GetComprobanteByUUID(empresa_id, codigoBarras.id);
            }
            catch (ASSafeMessageException)
            {
                return null;
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al buscar codigo QR");
            }
        }
        public static T GetComprobanteByFolioUUIDQR<T>(int empresa_id, string buscar, ComprobanteCFDIEmitidoRecibido emitidoRecibido) where T : ComprobanteCFDI
        {
            ComprobanteCFDI comprobante;

            try
            {
                comprobante = GetComprobanteByFolio<T>(empresa_id, emitidoRecibido, buscar, todosProveedores: true);
                if (comprobante == null || comprobante.ID == -1)
                    comprobante = GetComprobanteByUUID(empresa_id, buscar);
                if (comprobante == null || comprobante.ID == -1)
                    comprobante = GetComprobanteByQR(empresa_id, buscar);
            }
            catch (ASException e)
            {
                throw e;
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al buscar comprobante.");
            }

            if (comprobante != null && comprobante.ID != -1 && comprobante.EmitidoRecibido == emitidoRecibido)
                return (T)comprobante;
            else
                return null;
        }

        public void SetGuardado(bool noValidar = false)
        {
            string sql, msg;

            if (IsNew) throw new ASSafeMessageException("Los datos deben ser guardados antes de realizar esta operación");
            sql = string.Format("UPDATE {0} SET guardado=1 WHERE id=@id", tblNombreComprobante);
            try
            {
                if (!noValidar && !ValidarParaGuardar(out msg))
                    throw new ASSafeMessageException(string.Format("El comprobante no pudo ser guardado. {0}", msg));

                ASDatabase.ExecuteNonQuery(sql, new ASDatabase.ASDBParameter("id", id));
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, string.Format("Error al guardar {0}.", objName));
            }
        }
        public void SetEditar()
        {
            string sql;

            if (IsNew) throw new ASSafeMessageException("Los datos deben ser guardados antes de realizar esta operación");
            sql = string.Format("UPDATE {0} SET guardado=0 WHERE id=@id", tblNombreComprobante);
            try
            {
                if (!EsEditable)
                    throw new ASSafeMessageException("Este comprobante no puede ser editado.");

                ASDatabase.ExecuteNonQuery(sql, new ASDatabase.ASDBParameter("id", id));
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, string.Format("Error al cambiar {0} a modo edición.", objName));
            }
        }
        public void GuardarSelloDigital(int id, CFD cfd, int usuarioTimbraId, bool generarTimbre = true)
        {
            string sql;
            List<ASDatabase.ASDBParameter> parametros;

            if (generarTimbre)
                generarTimbre = ASUtilities.GetAppSetting("generarTimbre") != "false";
            sql = @"UPDATE " + tblNombreComprobante + @"
                SET certificado_serie=@certificado_serie, certificado=@certificado, cadena_original=@cadena_original, sello=@sello,
                    uuid=@uuid, timbre_version=@timbre_version, fecha_timbrado=@fecha_timbrado, certificado_serie_sat=@certificado_serie_sat, cadena_original_timbre=@cadena_original_timbre,
                    sello_sat=@sello_sat, rfc_prov_certif=@rfc_prov_certif, usuario_timbra_id=@usuario_timbra_id
                WHERE id=@id";
            try
            {
                parametros = new List<ASDatabase.ASDBParameter>();
                parametros.Add(new ASDatabase.ASDBParameter("id", id));
                parametros.Add(new ASDatabase.ASDBParameter("certificado_serie", cfd.Comprobante.NoCertificado));
                parametros.Add(new ASDatabase.ASDBParameter("certificado", cfd.Comprobante.Certificado));
                parametros.Add(new ASDatabase.ASDBParameter("cadena_original", cfd.CadenaOriginal));
                parametros.Add(new ASDatabase.ASDBParameter("sello", cfd.SelloDigital));
                if (generarTimbre && !string.IsNullOrEmpty(cfd.TimbreFiscal.Uuid))
                {
                    parametros.Add(new ASDatabase.ASDBParameter("uuid", cfd.TimbreFiscal.Uuid));
                    parametros.Add(new ASDatabase.ASDBParameter("timbre_version", cfd.TimbreFiscal.Version));
                    parametros.Add(new ASDatabase.ASDBParameter("fecha_timbrado", cfd.TimbreFiscal.FechaTimbrado));
                    parametros.Add(new ASDatabase.ASDBParameter("certificado_serie_sat", cfd.TimbreFiscal.NoCertificadoSat.Substring(0, 20)));
                    parametros.Add(new ASDatabase.ASDBParameter("cadena_original_timbre", cfd.CadenaOriginalTimbreFiscal));
                    parametros.Add(new ASDatabase.ASDBParameter("sello_sat", cfd.TimbreFiscal.SelloSat));
                    parametros.Add(new ASDatabase.ASDBParameter("rfc_prov_certif", cfd.TimbreFiscal.RfcProvCertif));
                }
                else
                {
                    parametros.Add(new ASDatabase.ASDBParameter("uuid", DBNull.Value));
                    parametros.Add(new ASDatabase.ASDBParameter("timbre_version", DBNull.Value));
                    parametros.Add(new ASDatabase.ASDBParameter("fecha_timbrado", DBNull.Value));
                    parametros.Add(new ASDatabase.ASDBParameter("certificado_serie_sat", DBNull.Value));
                    parametros.Add(new ASDatabase.ASDBParameter("cadena_original_timbre", DBNull.Value));
                    parametros.Add(new ASDatabase.ASDBParameter("sello_sat", DBNull.Value));
                    parametros.Add(new ASDatabase.ASDBParameter("rfc_prov_certif", DBNull.Value));
                }
                if (usuarioTimbraId == -1)
                    parametros.Add(new ASDatabase.ASDBParameter("usuario_timbra_id", DBNull.Value));
                else
                    parametros.Add(new ASDatabase.ASDBParameter("usuario_timbra_id", usuarioTimbraId));

                ASDatabase.ExecuteNonQuery(sql, parametros.ToArray());

                // Guardar xml generado
                XMLStr = cfd.XmlStr;

                IgnoreLogRegistryHeader = true;
                Save();
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrio un error al intentar guardar los datos del timbrado.", e);
            }
        }
        public virtual void Cancelar(string claveMotivoCancelacion, string folioSustitucionCancelacion, string clavePrivada = null, string keyPath = null, string certPath = null, string motivoCancelacion = null)
        {
            bool cancelada, cancelacionPendiente;
            string xmlAcuseCancelacion;

            xmlAcuseCancelacion = "";
            if (IsNew) throw new ASSafeMessageException("Los datos deben ser guardados antes de realizar esta operación");
            try
            {
                cancelada = cancelacionPendiente = false;
                if (EmitidoRecibido == ComprobanteCFDIEmitidoRecibido.Recibido || !Timbrado)
                    cancelada = true;
                else
                {
                    if (clavePrivada == null)
                        throw new ASSafeMessageException("Se debe proporcionar la clave privada para cancelar este comprobante.");

                    cancelada = ASFacturas.CancelarCFDI(this, claveMotivoCancelacion, folioSustitucionCancelacion, clavePrivada, keyPath, certPath, out xmlAcuseCancelacion, out cancelacionPendiente);
                }

                if (cancelada)
                {
                    // Guardar datos de cancelado
                    MotivoCancelacion = motivoCancelacion;
                    ClaveMotivoCancelacion = claveMotivoCancelacion;
                    FolioSustitucionCancelacion = folioSustitucionCancelacion;
                    IgnoreLogRegistryHeader = true;
                    Save();
                    // Cancelar factura en sistema
                    Cancelar(xmlAcuseCancelacion, pendiente: cancelacionPendiente);
                }
                else
                    throw new ASSafeMessageException("El comprobante no pudo ser cancelado.");
            }
            catch (ASSafeMessageException e)
            {
                if (e.Message == "Cancelación rechazada")
                    RechazarCancelacion();
                throw e;
            }
            catch (ASException e)
            {
                throw e;
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar cancelar comprobante.", e);
            }
        }

        public void RechazarCancelacion()
        {
            string sql;

            if (IsNew) throw new ASSafeMessageException("Los datos deben ser guardados antes de realizar esta operación");
            sql = string.Format("UPDATE {0} SET cancelado=0, cancelacion_pendiente=1, fecha_cancelacion=null, clave_motivo_cancelacion=null, folio_sustitucion_cancelacion=null, xml_acuse_cancelacion=null WHERE id=@id", tblNombreComprobante);
            try
            {
                ASDatabase.ExecuteNonQuery(sql, new ASDatabase.ASDBParameter("id", id));

                AddRegistryHeaderLog("Cancelación de comprobante CFDI rechazada");
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al rechazar cancelación de comprobante");
            }
        }

        public void AgregarComprobanteRelacionado(string tipo_relacion, int relacionadoId) => AgregarComprobanteRelacionado(tipo_relacion, relacionadoConId: relacionadoId);
        public void AgregarComprobanteRelacionado(string tipo_relacion, string relacionadoUuid) => AgregarComprobanteRelacionado(tipo_relacion, relacionadoConUuid: relacionadoUuid);
        public void AgregarComprobanteRelacionado(int relacionadoId) => AgregarComprobanteRelacionado(null, relacionadoConId: relacionadoId);
        public void AgregarComprobanteRelacionado(string relacionadoUuid) => AgregarComprobanteRelacionado(null, relacionadoConUuid: relacionadoUuid);
        public void BorrarComprobanteRelacionado(int comprobante_relacionado_id)
        {
            ComprobanteRelacionado.Delete(comprobante_relacionado_id);
            _comprobantesRelacionados.Clear();
            if (ComprobantesRelacionados.Count == 0)
            {
                TieneCFDIRelacionados = false;
                if (TipoComprobante != ASFacturas.Constants.TiposComprobante.Egreso)
                    TipoRelacion = null;

                IgnoreLogRegistryHeader = true;
                Save();
            }
        }

        public abstract void ValidarParaSellar();
        public void LlenarCFDI(CFD cfd)
        {
            if (IsNew)
                throw new ASSafeMessageException("Comprobante no existe o no ha sido guardado. No puede ser sellado.");
            if (cfd == null)
                cfd = new CFD(VersionComprobante);

            if (cfd.Error)
                throw new ASSafeMessageException(cfd.ErrorMsg);

            try
            {
                // Datos del comprobante
                cfd.SetComprobante(
                    TipoComprobante,
                    Fecha,
                    Serie,
                    Numero,
                    FormaPago,
                    MetodoPago,
                    LugarExpedicion,
                    MonedaClave,
                    TipoCambio,
                    Sello,
                    !Timbrado ? Empresa.ConfigCFDI().CSDCertificadoSerie : CertificadoSerie,
                    !Timbrado ? Empresa.ConfigCFDI().CSDCertificado : Certificado,
                    CondicionesPago,
                    null,
                    null,
                    Confirmacion,
                    Exportacion
                    );

                // Datos informacion global
                if (InformacionGlobal)
                    cfd.SetInformacionGlobal(GlobalPeriodicidad, GlobalMeses, GlobalAño.Value);

                // Datos del emisor
                cfd.SetEmisor(
                    (EmisorRFC ?? "").ToUpper().Trim(),
                    (EmisorNombre ?? "").ToUpper().Trim(),
                    EmisorRegimenFiscal
                    );

                // Datos del receptor
                cfd.SetReceptor(
                    (ReceptorRFC ?? "").ToUpper().Trim(),
                    (ReceptorNombre ?? "").ToUpper().Trim(),
                    UsoCFDI,
                    ReceptorRegimenFiscal,
                    ReceptorDomicilioFiscal,
                    ReceptorResidenciaFiscal,
                    ReceptorNumRegIdTrib
                );

                // Llenar comprobantes relacionados
                foreach (ComprobanteRelacionado comprobanteRelacionado in new List<ComprobanteRelacionado>(ComprobantesRelacionados))
                    cfd.AddCfdiRelacionado(TipoRelacion, comprobanteRelacionado.UUID);

                // Timbre Fiscal Digital
                cfd.SetTimbreFiscal(
                    TimbreVersion,
                    UUID,
                    FechaTimbrado,
                    RFCProvCertif,
                    null,
                    cfd.SelloDigital,
                    CertificadoSerieSAT,
                    SelloSAT
                    );
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrio un error al intentar leer datos del comprobante.", e);
            }

            LlenarCFDIConceptos(cfd);

            // Addendas
            //cfd = LeerAddendas(id, cfd);
        }
        public void GuardarCFDIFiles(string saveDirectory, string fileName)
        {
            fileName = saveDirectory + fileName;
            if (!string.IsNullOrEmpty(fileName))
            {
                try
                {
                    // Generar archivos y guardar paths en la BD
                    XMLPath = CrearXmlFile(fileName);
                    PDFPath = CrearPdfFile(fileName);

                    IgnoreLogRegistryHeader = true;
                    Save();
                }
                catch (Exception e)
                {
                    throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar guardar archivo del CFDI");
                }
            }
        }
        public void RegenerarXmlFile() => CrearXmlFile(XMLPath);
        public void RegenerarPdfFile() => CrearPdfFile(PDFPath);
        public void DescargarXML(bool preview = false)
        {
            if (IsNew)
                throw new ASSafeMessageException("Comprobante no existe");
            try
            {
                if (!string.IsNullOrEmpty(XMLPath) && File.Exists(FrameworkUtilities.MapPath(XMLPath)))
                    WebAppUtilities.DownloadFile(FrameworkUtilities.MapPath(XMLPath), "application/xml");
                else
                {
                    if (string.IsNullOrEmpty(XMLStr))
                    {
                        // Crear y guardar XML
                        CFD cfd = new CFD(VersionComprobante);
                        LlenarCFDI(cfd);
                        cfd.GenerarXml();
                        XMLStr = cfd.XmlStr;
                        IgnoreLogRegistryHeader = true;
                        if (!preview)
                            Save();
                    }
                    if (!preview)
                        RegenerarXmlFile();
                    if (string.IsNullOrEmpty(XMLPath) || !WebAppUtilities.DownloadFile(FrameworkUtilities.MapPath(XMLPath), "application/xml"))
                        WebAppUtilities.OpenFile(XMLStr, string.Format("{0}-{1}.xml", EmisorRFC, UUID), "application/xml");
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar descargar XML");
            }
        }
        public void DescargarPDF()
        {
            if (IsNew)
                throw new ASSafeMessageException("Comprobante no existe");
            try
            {
                if (!Cancelado && !string.IsNullOrEmpty(PDFPath))
                {
                    if (!WebAppUtilities.DownloadFile(FrameworkUtilities.MapPath(PDFPath), "application/pdf"))
                    {
                        RegenerarPdfFile();
                        if (!WebAppUtilities.DownloadFile(FrameworkUtilities.MapPath(PDFPath), "application/pdf"))
                            OnAbrirPDF(this);
                    }
                }
                else
                    OnAbrirPDF(this);   // Crear y guardar PDF
            }
            catch (ThreadAbortException e)
            {
                throw new ASSafeMessageException("", e);
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar descargar PDF");
            }
        }
        public void DescargarAcuseCancelacion()
        {
            if (IsNew)
                throw new ASSafeMessageException("Comprobante no existe");
            try
            {
                if (!Cancelado)
                    throw new ASSafeMessageException("Comprobante no está cancelado");
                else if (!Timbrado)
                    throw new ASSafeMessageException("El comprobante no había sido timbrado, no se puede generar el acuse de cancelación");
                else
                    OnAbrirAcuseCancelacion(this);
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar descargar acuse de cancelacion", e);
            }
        }
        #endregion
    }
}
