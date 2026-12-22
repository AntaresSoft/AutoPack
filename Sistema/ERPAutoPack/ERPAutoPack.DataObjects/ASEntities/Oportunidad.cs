using AntaresSoft;
using ERPAutoPack.DataObjects.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Oportunidad : ASRegistryHeaderObject, IComentable
    {
        #region Public Enumerators
        public enum TiposProyecto { None, Maquinado, MRO }
        public enum TiposEstatus { None, EnProceso, Ganada, Perdida, StandBy }
        public enum EstatusOportunidad { No_Iniciado, Lead, Interés_Cliente, Cotización, PR, Orden_Emitida }
        public enum EstatusAvance { No_Iniciado, Bosquejo, Cotización_Material, Automatización, Cotización_Final }
        #endregion

        #region Private Fields
        private int _empresa_id;
        private int _cliente_id;
        private int _folder_id;
        private int _numero;
        private string _planta;
        private string _contacto;
        private string _tipo_proyecto;
        private string _proyecto;
        private int _prioridad;
        private int _sort;
        private string _vendedores_id;
        private bool _terminado;
        private bool _cancelado;
        private DateTime _fecha_creado;
        private DateTime? _fecha_conclusion;
        private DateTime? _fecha_terminado;
        private DateTime? _fecha_cancelado;
        private DateTime? _fecha_ultima_actualizacion;
        private DateTime? _fecha_seguimiento;
        private string _estatus;
        private int _avance_estatus;
        private double _avance_porc;
        private int _oportunidad_estatus;
        private double _oportunidad_porc;
        private double _monto;
        private int _moneda_id;

        private Empresa _empresa;
        private Cliente _cliente;
        private Folder _folder;
        private Moneda _moneda;

        private List<Comentario> _comentarios;
        private bool _comentariosLoaded;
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
        public int FolderID
        {
            get => _folder_id;
            set => _folder_id = value;
        }
        public int Numero
        {
            get => _numero;
            private set => _numero = value;
        }
        public string Planta
        {
            get => _planta;
            set => _planta = value;
        }
        public string Contacto
        {
            get => _contacto;
            set => _contacto = value;
        }
        public TiposProyecto TipoProyecto
        {
            get => _tipo_proyecto == "Q" ? TiposProyecto.Maquinado : _tipo_proyecto == "M" ? TiposProyecto.MRO : TiposProyecto.None;
            set => _tipo_proyecto = value == TiposProyecto.Maquinado ? "Q" : value == TiposProyecto.MRO ? "M" : null;
        }
        public string Proyecto
        {
            get => _proyecto;
            set => _proyecto = value;
        }
        public int Prioridad
        {
            get => _prioridad;
            set => _prioridad = value;
        }
        public int Sort
        {
            get => _sort;
            set => _sort = value;
        }
        public List<int> VendedoresID
        {
            get => (_vendedores_id ?? "-1").Split('|').Select(id => Convert.ToInt32(id)).ToList();
            set => _vendedores_id = value == null || !value.Any() ? null : string.Join("|", value);
        }
        public string Responsables { get; private set; }
        public bool Terminado
        {
            get => _terminado;
            private set => _terminado = value;
        }
        public bool Cancelado
        {
            get => _cancelado;
            private set => _cancelado = value;
        }
        public DateTime FechaCreado
        {
            get => _fecha_creado.Date;
            set => _fecha_creado = value.Date;
        }
        public DateTime? FechaConclusion
        {
            get => _fecha_conclusion?.Date;
            set => _fecha_conclusion = value?.Date;
        }
        public DateTime? FechaTerminado
        {
            get => _fecha_terminado?.Date;
            private set => _fecha_terminado = value?.Date;
        }
        public DateTime? FechaCancelado
        {
            get => _fecha_cancelado?.Date;
            private set => _fecha_cancelado = value?.Date;
        }
        public DateTime? FechaUltimaActualizacion
        {
            get => _fecha_ultima_actualizacion?.Date;
            set => _fecha_ultima_actualizacion = value?.Date;
        }
        public DateTime? FechaSeguimiento
        {
            get => _fecha_seguimiento?.Date;
            private set => _fecha_seguimiento = value?.Date;
        }
        public TiposEstatus Estatus
        {
            get => 
                _estatus == "I" ? TiposEstatus.EnProceso :
                _estatus == "G" ? TiposEstatus.Ganada :
                _estatus == "P" ? TiposEstatus.Perdida :
                _estatus == "S" ? TiposEstatus.StandBy :
                TiposEstatus.None;
            set => _estatus =
                value == TiposEstatus.EnProceso ? "I" :
                value == TiposEstatus.Ganada ? "G" :
                value == TiposEstatus.Perdida ? "P" :
                value == TiposEstatus.StandBy ? "S" :
                null;
        }
        public int AvanceEstatus
        {
            get => _avance_estatus;
            private set => _avance_estatus = value;
        }
        public double AvancePorc
        {
            get => _avance_porc;
            private set => _avance_porc = value;
        }
        public int OportunidadEstatus
        {
            get => _oportunidad_estatus;
            private set => _oportunidad_estatus = value;
        }
        public double OportunidadPorc
        {
            get => _oportunidad_porc;
            private set => _oportunidad_porc = value;
        }
        public double Monto
        {
            get => _monto;
            set => _monto = value;
        }
        public int MonedaID
        {
            get => _moneda_id;
            set => _moneda_id = value;
        }
        public string CurrentEstatus =>
            Cancelado ? "CANCELADO" :
            Estatus == TiposEstatus.None ? "NO INICIADO" :
            Estatus == TiposEstatus.EnProceso ? "EN PROCESO" :
            Estatus == TiposEstatus.StandBy ? "STAND BY" :
            Estatus.ToString().ToUpper();
        public bool FechaPorVencer => !Cancelado && !Terminado && FechaConclusion != null && FechaConclusion.Value >= DateTime.Today && FechaConclusion.Value <= DateTime.Today.AddDays(7);
        public bool FechaVencida => !Cancelado && !Terminado && FechaConclusion != null && FechaConclusion.Value < DateTime.Today;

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

        // Implement from ASRegistryHeaderObject
        public override string RegistryHeaderObjRef => Numero.ToString();
        #endregion

        #region Constructors
        public Oportunidad() : base() { }
        public Oportunidad(int id) : base(id) { }
        public Oportunidad(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_oportunidades";
            objName = "Oportunidad";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(registry_header_id, empresa_id, cliente_id, folder_id, numero, planta, contacto, tipo_proyecto, proyecto, prioridad,
                    sort, vendedores_id, fecha_creado, fecha_conclusion, monto, moneda_id)
                VALUES (@registry_header_id, @empresa_id, @cliente_id, @folder_id, @numero, @planta, @contacto, @tipo_proyecto, @proyecto, @prioridad,
                    @sort, @vendedores_id, @fecha_creado, @fecha_conclusion, @monto, @moneda_id)";
            sqlUpdate = "UPDATE " + tblName + @" SET cliente_id=@cliente_id, folder_id=@folder_id, planta=@planta, contacto=@contacto,
                    tipo_proyecto=@tipo_proyecto, proyecto=@proyecto, prioridad=@prioridad,
                    sort=@sort, vendedores_id=@vendedores_id, terminado=@terminado, cancelado=@cancelado,
                    fecha_creado=@fecha_creado, fecha_conclusion=@fecha_conclusion, fecha_terminado=@fecha_terminado, fecha_cancelado=@fecha_cancelado,
                    fecha_ultima_actualizacion=@fecha_ultima_actualizacion, fecha_seguimiento=@fecha_seguimiento, estatus=@estatus,
                    avance_estatus=@avance_estatus, avance_porc=@avance_porc, oportunidad_estatus=@oportunidad_estatus, oportunidad_porc=@oportunidad_porc,
                    monto=@monto, moneda_id=@moneda_id
                WHERE id=@id";
            base.Init();
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _cliente_id = -1;
            _folder_id = -1;
            _numero = 0;
            _planta = null;
            _contacto = null;
            _tipo_proyecto = null;
            _proyecto = null;
            _prioridad = 0;
            _sort = 0;
            _vendedores_id = null;
            _terminado = false;
            _cancelado = false;
            _fecha_creado = DateTime.Today;
            _fecha_conclusion = null;
            _fecha_terminado = null;
            _fecha_cancelado = null;
            _fecha_ultima_actualizacion = null;
            _fecha_seguimiento = null;
            _estatus = null;
            _avance_estatus = 0;
            _avance_porc = 0;
            _oportunidad_estatus = 0;
            _oportunidad_porc = 0;
            _monto = 0;
            _moneda_id = -1;

            _empresa = null;
            _cliente = null;
            _folder = null;
            _moneda = null;

            _comentarios = new List<Comentario>();
            _comentariosLoaded = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            if (IsNew)
                _numero = GetSigFolio(EmpresaID);

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("cliente_id", _cliente_id);
            record.AddColumn("folder_id", _folder_id, -1);
            record.AddColumn("numero", _numero);
            record.AddColumn("planta", _planta);
            record.AddColumn("contacto", _contacto);
            record.AddColumn("tipo_proyecto", _tipo_proyecto);
            record.AddColumn("proyecto", _proyecto);
            record.AddColumn("prioridad", _prioridad);
            record.AddColumn("sort", _sort);
            record.AddColumn("vendedores_id", _vendedores_id);
            record.AddColumn("terminado", _terminado);
            record.AddColumn("cancelado", _cancelado);
            record.AddColumn("fecha_creado", _fecha_creado);
            record.AddColumn("fecha_conclusion", _fecha_conclusion);
            record.AddColumn("fecha_terminado", _fecha_terminado);
            record.AddColumn("fecha_cancelado", _fecha_cancelado);
            record.AddColumn("fecha_ultima_actualizacion", _fecha_ultima_actualizacion);
            record.AddColumn("fecha_seguimiento", _fecha_seguimiento);
            record.AddColumn("estatus", _estatus);
            record.AddColumn("avance_estatus", _avance_estatus);
            record.AddColumn("avance_porc", _avance_porc);
            record.AddColumn("oportunidad_estatus", _oportunidad_estatus);
            record.AddColumn("oportunidad_porc", _oportunidad_porc);
            record.AddColumn("monto", _monto);
            record.AddColumn("moneda_id", _moneda_id);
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
                    case "folder_id": _folder_id = field.ValueInt32(-1); break;
                    case "numero": _numero = field.ValueInt32(); break;
                    case "planta": _planta = field.ValueString(); break;
                    case "contacto": _contacto = field.ValueString(); break;
                    case "tipo_proyecto": _tipo_proyecto = field.ValueString(); break;
                    case "proyecto": _proyecto = field.ValueString(); break;
                    case "prioridad": _prioridad = field.ValueInt32(); break;
                    case "sort": _sort = field.ValueInt32(); break;
                    case "vendedores_id": _vendedores_id = field.ValueString(); break;
                    case "terminado": _terminado = field.ValueBoolean(); break;
                    case "cancelado": _cancelado = field.ValueBoolean(); break;
                    case "fecha_creado": _fecha_creado = field.ValueDateTime(); break;
                    case "fecha_conclusion": _fecha_conclusion = field.ValueDateTime(true); break;
                    case "fecha_terminado": _fecha_terminado = field.ValueDateTime(true); break;
                    case "fecha_cancelado": _fecha_cancelado = field.ValueDateTime(true); break;
                    case "fecha_ultima_actualizacion": _fecha_ultima_actualizacion = field.ValueDateTime(true); break;
                    case "fecha_seguimiento": _fecha_seguimiento = field.ValueDateTime(true); break;
                    case "estatus": _estatus = field.ValueString(); break;
                    case "avance_estatus": _avance_estatus = field.ValueInt32(); break;
                    case "avance_porc": _avance_porc = field.ValueDouble(); break;
                    case "oportunidad_estatus": _oportunidad_estatus = field.ValueInt32(); break;
                    case "oportunidad_porc": _oportunidad_porc = field.ValueDouble(); break;
                    case "monto": _monto = field.ValueDouble(); break;
                    case "moneda_id": _moneda_id = field.ValueInt32(); break;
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
        private static void ValidateNotDuplicated(int empresaId, int numero, int? id)
        {
            Oportunidad oportunidad;

            oportunidad = GetByNumero(empresaId, numero);
            if (oportunidad.ID != -1 && oportunidad.ID != id)
                throw new ASSafeMessageException(string.Format("Número de oportunidad ({0}) ya existe. Cambia la configuración del siguiente número de folio", numero));
        }
        private static int GetSigFolio(int empresaId) => ControlFolio.GetSigFolio(empresaId, ControlFolio.TipoFolio.Oportunidades, singleSerie: true);
        private void GetComentarios()
        {
            if (!_comentariosLoaded)
                _comentarios = OportunidadComentario.GetListByOportunidadID(ID);

            _comentariosLoaded = true;
        }
        #endregion

        #region Public Methods
        public static List<Oportunidad> GetList(int empresaId, bool incluirCancelados = false, bool addEmpty = false)
        {
            string sql;
            Oportunidad item;
            List<Oportunidad> itemList;
            ASDatabase.ASDBTable asTable;
            Dictionary<int, string> vendedores;

            itemList = new List<Oportunidad>();
            sql = @"SELECT * FROM " + new Oportunidad().tblName + " WHERE empresa_id=@empresa_id AND borrado=0" +
                (!incluirCancelados ? " AND cancelado=0" : "");
            try
            {
                vendedores = Vendedor.GetList(empresaId).ToDictionary(v => v.ID, v => v.Nombre);
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new Oportunidad());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Oportunidad();
                    item.Fill(record);
                    itemList.Add(item);

                    foreach (int vendedorId in item.VendedoresID)
                        if (vendedores.ContainsKey(vendedorId))
                            item.Responsables += vendedores[vendedorId] + " / ";
                    item.Responsables = item.Responsables?.Trim().Trim('/');
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Oportunidad().objName + " list");
            }

            return itemList;
        }
        public static Oportunidad GetByNumero(int empresaId, int numero)
        {
            Oportunidad oportunidad;
            ASDatabase.ASDBRecord record;

            oportunidad = new Oportunidad();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Oportunidad().tblName + " WHERE empresa_id=@empresa_id AND numero=@numero AND borrado=0",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("numero", numero));

                if (record != null)
                    oportunidad.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar oportunidad por número", e);
            }

            return oportunidad;
        }

        public void AvanceSiguienteEstatus()
        {
            int maxValue;

            try
            {
                maxValue = Enum.GetNames(typeof(EstatusAvance)).Length - 1;
                if (AvanceEstatus < maxValue)
                    AvanceEstatus++;
                AvancePorc = (double)AvanceEstatus / maxValue;
                FechaUltimaActualizacion = DateTime.Today;
                if (Estatus == TiposEstatus.None)
                    Estatus = TiposEstatus.EnProceso;

                IgnoreLogRegistryHeader = true;
                Save();

                AddRegistryHeaderLog(string.Format("Cambio de estatus. Avance: {0}", (EstatusAvance)AvanceEstatus));
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar cambiar de estatus de Avance.");
            }
        }
        public void AvanceRegresarEstatus()
        {
            int maxValue;

            try
            {
                maxValue = Enum.GetNames(typeof(EstatusAvance)).Length - 1;
                if (AvanceEstatus > 0)
                    AvanceEstatus--;
                AvancePorc = (double)AvanceEstatus / maxValue;
                FechaUltimaActualizacion = DateTime.Today;

                IgnoreLogRegistryHeader = true;
                Save();

                AddRegistryHeaderLog(string.Format("Cambio de estatus. Avance: {0}", (EstatusAvance)AvanceEstatus));
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar cambiar de estatus de Avance.");
            }
        }
        public void OportunidadSiguienteEstatus()
        {
            int maxValue;

            try
            {
                maxValue = Enum.GetNames(typeof(EstatusOportunidad)).Length - 1;
                if (OportunidadEstatus < maxValue)
                    OportunidadEstatus++;
                OportunidadPorc = (double)OportunidadEstatus / maxValue;
                FechaUltimaActualizacion = DateTime.Today;
                if (Estatus == TiposEstatus.None)
                    Estatus = TiposEstatus.EnProceso;

                IgnoreLogRegistryHeader = true;
                Save();

                AddRegistryHeaderLog(string.Format("Cambio de estatus. Oportunidad: {0}", (EstatusOportunidad)OportunidadEstatus));
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar cambiar de estatus de Oportunidad.");
            }
        }
        public void OportunidadRegresarEstatus()
        {
            int maxValue;

            try
            {
                maxValue = Enum.GetNames(typeof(EstatusOportunidad)).Length - 1;
                if (OportunidadEstatus > 0)
                    OportunidadEstatus--;
                OportunidadPorc = (double)OportunidadEstatus / maxValue;
                FechaUltimaActualizacion = DateTime.Today;

                IgnoreLogRegistryHeader = true;
                Save();

                AddRegistryHeaderLog(string.Format("Cambio de estatus. Oportunidad: {0}", (EstatusOportunidad)OportunidadEstatus));
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar cambiar de estatus de Oportunidad.");
            }
        }
        public void Terminar()
        {
            try
            {
                Terminado = true;
                FechaTerminado = DateTime.Today;
                FechaUltimaActualizacion = DateTime.Today;

                IgnoreLogRegistryHeader = true;
                Save();

                AddRegistryHeaderLog("Terminada");
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar terminar oportunidad.");
            }
        }
        public void Cancelar()
        {
            try
            {
                Cancelado = true;
                FechaCancelado = DateTime.Today;
                FechaUltimaActualizacion = DateTime.Today;

                IgnoreLogRegistryHeader = true;
                Save();

                AddRegistryHeaderLog("Cancelada");
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al intentar cancelar oportunidad.");
            }
        }

        public Archivo AdjuntarArchivo(string path)
        {
            if (_folder_id == -1)
            {
                Folder.Nombre = string.Format("Oportunidad-{0}", id);
                Folder.Save();

                FolderID = Folder.ID;

                IgnoreLogRegistryHeader = true;
                Save();
            }

            return Folder.AgregarArchivo(path);
        }


        //public void SubirOrden()
        //{
        //    _sort -= 15;
        //    Save();
        //    Oportunidad.SortDetalle(_);
        //}
        //public void BajarOrden()
        //{
        //    _sort += 15;
        //    Save();
        //    Oportunidad.SortDetalle(_cotizacion_id);
        //}
        //public void IntercambiarOrden(Oportunidad cotizacionDetalleDestino)
        //{
        //    int orden_tmp;

        //    orden_tmp = _sort;
        //    _sort = cotizacionDetalleDestino._sort;
        //    cotizacionDetalleDestino._sort = orden_tmp;
        //    Save();
        //    cotizacionDetalleDestino.Save();
        //}

        public static List<Oportunidad> Buscar(List<Oportunidad> lista, string textoBuscar)
        {
            int empresaId;

            if (!lista.Any())
                return lista;

            empresaId = lista.First().EmpresaID;

            textoBuscar = textoBuscar.ToLower().Trim();
            if (!string.IsNullOrEmpty(textoBuscar))
                lista = lista.FindAll(op =>
                    op.Numero.ToString() == textoBuscar ||
                    (op.Planta ?? "").ToLower().Contains(textoBuscar) ||
                    (op.Proyecto ?? "").ToLower().Contains(textoBuscar));

            return lista;
        }
        public static List<Oportunidad> SortBy(List<Oportunidad> list, string sortBy)
        {
            switch (sortBy)
            {
                case "Folio": list = list.OrderBy(rep => rep.Numero).ToList(); break;
                case "FechaCreado": list = list.OrderBy(rep => rep.FechaCreado).ToList(); break;
                case "Planta": list = list.OrderBy(rep => rep.Planta).ToList(); break;
                case "Proyecto": list = list.OrderBy(rep => rep.Proyecto).ToList(); break;
                case "Monto": list = list.OrderBy(rep => rep.Monto).ToList(); break;
                case "FechaTerminado": list = list.OrderBy(rep => rep.FechaConclusion).ToList(); break;
                case "Prioridad": list = list.OrderBy(rep => rep.Prioridad).ToList(); break;

                case "FolioD": list = list.OrderByDescending(rep => rep.Numero).ToList(); break;
                case "FechaCreadoD": list = list.OrderByDescending(rep => rep.FechaCreado).ToList(); break;
                case "PlantaD": list = list.OrderByDescending(rep => rep.Planta).ToList(); break;
                case "ProyectoD": list = list.OrderByDescending(rep => rep.Proyecto).ToList(); break;
                case "MontoD": list = list.OrderByDescending(rep => rep.Monto).ToList(); break;
                case "FechaTerminadoD": list = list.OrderByDescending(rep => rep.FechaConclusion).ToList(); break;
                case "PrioridadD": list = list.OrderByDescending(rep => rep.Prioridad).ToList(); break;
            }

            return list;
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
            OportunidadComentario oportunidadComentario;

            nvoComentario = new Comentario();
            nvoComentario.ComentarioText = comentario;
            nvoComentario.Save();

            oportunidadComentario = new OportunidadComentario();
            oportunidadComentario.OportunidadID = ID;
            oportunidadComentario.ComentarioID = nvoComentario.ID;
            oportunidadComentario.Save();
        }
        #endregion
    }
}
