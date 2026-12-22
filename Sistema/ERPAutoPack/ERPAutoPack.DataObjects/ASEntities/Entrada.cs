using AntaresSoft;
using AntaresSoft.ASEntities;
using AntaresSoft.ASWebFrameworkLib;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Entrada : ASEObject
    {
        #region Private Fields
        private int _empresa_id;
        private int _creado_por_id;
        private DateTime _fecha;
        private int _numero;
        private string _referencia;
        private string _nota;
        private string _origen;
        private bool _enlazado;
        private bool _procesado;
        private DateTime? _fecha_procesado;
        private int _procesado_por_id;
        private bool _cancelado;
        private DateTime? _fecha_cancelado;
        private int _cancelado_por_id;

        private Empresa _empresa;
        private AppUser _creadoPor;
        private AppUser _procesadoPor;
        private AppUser _canceladoPor;

        private List<EntradaDetalle> _detalle;
        private bool _detalleLoaded;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public int CreadoPorID => _creado_por_id;
        public DateTime Fecha => _fecha;
        public int Numero
        {
            get => _numero;
            set => _numero = value;
        }
        public string Referencia
        {
            get => _referencia;
            set => _referencia = value;
        }
        public string Nota
        {
            get => _nota;
            set => _nota = value;
        }
        public string Origen
        {
            get => _origen;
            private set => _origen = value;
        }
        public bool Enlazado
        {
            get => _enlazado;
            private set => _enlazado = value;
        }
        public bool Procesado
        {
            get => _procesado;
            private set => _procesado = value;
        }
        public DateTime? FechaProcesado
        {
            get => _fecha_procesado;
            private set => _fecha_procesado = value;
        }
        public int ProcesadoPorID
        {
            get => _procesado_por_id;
            private set => _procesado_por_id = value;
        }
        public bool Cancelado
        {
            get => _cancelado;
            private set => _cancelado = value;
        }
        public DateTime? FechaCancelado
        {
            get => _fecha_cancelado;
            private set => _fecha_cancelado = value;
        }
        public int CanceladoPorID
        {
            get => _cancelado_por_id;
            private set => _cancelado_por_id = value;
        }
        public string Estatus => Cancelado ? "CANCELADO" : Procesado ? "PROCESADO" : "ABIERTO";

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
        public AppUser CreadoPor
        {
            get
            {
                if (_creadoPor == null)
                    _creadoPor = new AppUser();
                if (_creado_por_id != -1 && _creadoPor.ID == -1)
                    _creadoPor.Read(_creado_por_id);
                return _creadoPor;
            }
        }
        public AppUser ProcesadoPor
        {
            get
            {
                if (_procesadoPor == null)
                    _procesadoPor = new AppUser();
                if (_procesado_por_id != -1 && _procesadoPor.ID == -1)
                    _procesadoPor.Read(_procesado_por_id);
                return _procesadoPor;
            }
        }
        public AppUser CanceladoPor
        {
            get
            {
                if (_canceladoPor == null)
                    _canceladoPor = new AppUser();
                if (_cancelado_por_id != -1 && _canceladoPor.ID == -1)
                    _canceladoPor.Read(_cancelado_por_id);
                return _canceladoPor;
            }
        }

        public List<EntradaDetalle> Detalle
        {
            get
            {
                GetDetalle();
                return _detalle;
            }
        }

        public bool ValidarLocalidadesBloqueadas { get; set; } = true;
        #endregion

        #region Constructors
        public Entrada() : base() { }
        public Entrada(int id) : base(id) { }
        public Entrada(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_entradas";
            objName = "Entrada";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(empresa_id, creado_por_id, fecha, numero, referencia, nota, origen, enlazado, procesado) 
                VALUES (@empresa_id, @creado_por_id, @fecha, @numero, @referencia, @nota, @origen, @enlazado, @procesado)";
            sqlUpdate = "UPDATE " + tblName + @" SET referencia=@referencia, nota=@nota,
                    procesado=@procesado, fecha_procesado=@fecha_procesado, procesado_por_id=@procesado_por_id,
                    cancelado=@cancelado, fecha_cancelado=@fecha_cancelado, cancelado_por_id=@cancelado_por_id
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _creado_por_id = -1;
            _fecha = DateTime.Now;
            _numero = 0;
            _referencia = null;
            _nota = null;
            _origen = "Entrada";
            _enlazado = false;
            _procesado = false;
            _fecha_procesado = null;
            _procesado_por_id = -1;
            _cancelado = false;
            _fecha_cancelado = null;
            _cancelado_por_id = -1;

            _empresa = null;
            _creadoPor = null;
            _procesadoPor = null;
            _canceladoPor = null;

            _detalle = new List<EntradaDetalle>();
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            if (IsNew)
            {
                _creado_por_id = WebAppUtilities.CurrentUserID;
                _numero = GetSigFolio(EmpresaID);
            }

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("creado_por_id", _creado_por_id);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("numero", _numero);
            record.AddColumn("referencia", _referencia);
            record.AddColumn("nota", _nota);
            record.AddColumn("origen", _origen);
            record.AddColumn("enlazado", _enlazado);
            record.AddColumn("procesado", _procesado);
            record.AddColumn("fecha_procesado", _fecha_procesado);
            record.AddColumn("procesado_por_id", _procesado_por_id, -1);
            record.AddColumn("cancelado", _cancelado);
            record.AddColumn("fecha_cancelado", _fecha_cancelado);
            record.AddColumn("cancelado_por_id", _cancelado_por_id, -1);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "creado_por_id": _creado_por_id = field.ValueInt32(); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "numero": _numero = field.ValueInt32(); break;
                    case "referencia": _referencia = field.ValueString(); break;
                    case "nota": _nota = field.ValueString(); break;
                    case "origen": _origen = field.ValueString(); break;
                    case "enlazado": _enlazado = field.ValueBoolean(); break;
                    case "procesado": _procesado = field.ValueBoolean(); break;
                    case "fecha_procesado": _fecha_procesado = field.ValueDateTime(true); break;
                    case "procesado_por_id": _procesado_por_id = field.ValueInt32(-1); break;
                    case "cancelado": _cancelado = field.ValueBoolean(); break;
                    case "fecha_cancelado": _fecha_cancelado = field.ValueDateTime(true); break;
                    case "cancelado_por_id": _cancelado_por_id = field.ValueInt32(-1); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            Entrada obj = new Entrada();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        private static int GetSigFolio(int empresaId) => ControlFolio.GetSigFolio(empresaId, ControlFolio.TipoFolio.Entrada);
        private void GetDetalle()
        {
            if (!_detalleLoaded)
                _detalle = EntradaDetalle.GetListByEntradaID(ID);

            _detalleLoaded = true;
        }
        internal void ValidateProcesado()
        {
            _detalleLoaded = false;
            if (!Detalle.Any(d => !d.Procesado))
            {
                Procesado = true;
                FechaProcesado = DateTime.Now;
                ProcesadoPorID = WebAppUtilities.CurrentUserID;
                Save();
            }
        }
        internal void Cancelar()
        {
            if (Cancelado)
                return;

            try
            {
                Cancelado = true;
                FechaCancelado = DateTime.Now;
                Save();

                // Realizar ajuste a inventario
                foreach (EntradaDetalle detalle in Detalle)
                {
                    if (detalle.LocalidadID == -1)
                        ASInventarios.ProcesarSalida(detalle.Producto, detalle.Almacen, detalle.Cantidad / detalle.UnidadMedidaFactor, detalle.Producto.UnidadMedidaEntradaID,
                            Origen, !Enlazado ? Numero.ToString() : Referencia, UserInfo.Username);
                    else
                        ASInventarios.ProcesarSalida(detalle.Producto, detalle.Localidad, detalle.Cantidad / detalle.UnidadMedidaFactor, detalle.Producto.UnidadMedidaEntradaID,
                            Origen, !Enlazado ? Numero.ToString() : Referencia, UserInfo.Username);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar cancelar Entrada");
            }
        }
        #endregion

        #region Public Methods
        public static List<Entrada> GetList(int empresaId)
        {
            string sql;
            Entrada item;
            List<Entrada> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Entrada>();
            sql = @"SELECT * FROM " + new Entrada().tblName + " WHERE empresa_id=@empresa_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Entrada();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Entrada().objName + " list");
            }

            return itemList;
        }
        public static List<EntradaDetalle> GetEntradasByProductoID(int productoId)
        {
            string sql;
            Entrada entrada;
            EntradaDetalle detalle;
            List<EntradaDetalle> listaDetalle;
            ASDatabase.ASDBTable asTable;

            listaDetalle = new List<EntradaDetalle>();
            sql = string.Format(@"SELECT dtl.*, ent.id AS ent_id, ent.fecha AS ent_fecha FROM {0} dtl INNER JOIN {1} ent ON dtl.entrada_id=ent.id  
                WHERE dtl.producto_id=@producto_id ORDER BY ent.fecha DESC",
                EntradaDetalle.TblName,
                new Entrada().tblName);
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("producto_id", productoId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    entrada = new Entrada();
                    entrada.ID = Convert.ToInt32(record.GetValue("ent_id"));
                    entrada._fecha = Convert.ToDateTime(record.GetValue("ent_fecha"));

                    detalle = new EntradaDetalle();
                    detalle.Fill(record);
                    detalle.SetEntrada(entrada);
                    listaDetalle.Add(detalle);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar obtener el detalle de entradas por producto");
            }

            return listaDetalle;
        }
        public static Entrada GetEntradaByNumero(int empresaId, int numero)
        {
            Entrada entrada;
            ASDatabase.ASDBRecord record;

            entrada = new Entrada();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Entrada().tblName + " WHERE empresa_id=@empresa_id AND numero=@numero",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("numero", numero));

                if (record != null)
                    entrada.Fill(record);
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al buscar entrada por número.");
            }

            return entrada;
        }
        public void Procesar()
        {
            Existencia existencia;

            if (Procesado)
                return;

            try
            {
                if (Cancelado)
                    throw new ASSafeMessageException("La entrada ha sido cancelada, no puede ser procesada");
                else if (Detalle.Count == 0)
                    throw new ASSafeMessageException("La entrada está vacía, no puede ser procesada");

                // Validar existencias de productos
                foreach (EntradaDetalle detalle in Detalle.Where(d => !d.Procesado))
                    if (!detalle.Producto.AplicarInventario)
                        throw new ASSafeMessageException(string.Format("Producto/Servicio seleccionado no aplica inventario. Producto: {0}. La salida no puede ser procesada",
                            detalle.Producto.Codigo));

                // Validar localidades bloqueadas
                if (ValidarLocalidadesBloqueadas)
                    foreach (EntradaDetalle detalle in Detalle.Where(d => !d.Procesado))
                        if (ConteoCiclico.IsLocalidadBloqueada(detalle.LocalidadID))
                            throw new ASSafeMessageException(string.Format("Localidad {0} se encuentra bloqueada por conteo cíclico", detalle.Localidad.Codigo));

                foreach (EntradaDetalle detalle in Detalle.Where(d => !d.Procesado))
                {
                    if (detalle.LocalidadID == -1)
                        existencia = (Existencia)ASInventarios.ProcesarEntrada(detalle.Producto, detalle.Almacen, detalle.Cantidad / detalle.UnidadMedidaFactor, detalle.Producto.UnidadMedidaEntradaID,
                            Origen, !Enlazado ? Numero.ToString() : Referencia, UserInfo.Username);
                    else
                        existencia = (Existencia)ASInventarios.ProcesarEntrada(detalle.Producto, detalle.Localidad, detalle.Cantidad / detalle.UnidadMedidaFactor, detalle.Producto.UnidadMedidaEntradaID,
                            Origen, !Enlazado ? Numero.ToString() : Referencia, UserInfo.Username);

                    detalle.Procesar(existencia.ID);
                }

                ValidateProcesado();
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar procesar la Entrada");
            }
        }
        public void Cancelar(int autorizado_por_usuario_id)
        {
            AppUser user;

            if (Cancelado)
                return;

            try
            {
                user = new AppUser(autorizado_por_usuario_id);
                if (user == null || user.NotSet)
                    throw new ASSafeMessageException("Se necesita autorización de usuario para cancelar una Entrada");
                else if (Enlazado)
                    throw new ASSafeMessageException("La entrada está enlazada con otra operación. No puede ser cancelada utilizando este método");

                CanceladoPorID = WebAppUtilities.CurrentUserID;
                Cancelar();
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar cancelar Entrada");
            }
        }
        public void ClearDetalle()
        {
            _detalle.Clear();
            _detalleLoaded = false;
        }

        public static Entrada CrearEntradaEnlazada(int empresaId, int enlazadoId, string origen, string referencia)
        {
            Entrada entrada;

            entrada = new Entrada();
            entrada.EmpresaID = empresaId;
            entrada.Origen = origen;
            entrada.Referencia = referencia;
            entrada.Enlazado = true;
            entrada.Save();

            return entrada;
        }
        #endregion
    }
}
