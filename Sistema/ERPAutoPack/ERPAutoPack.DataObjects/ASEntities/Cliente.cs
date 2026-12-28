using AntaresSoft;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Cliente : ASRegistryHeaderObject
    {
        #region Private Fields
        private int _empresa_id;
        private bool _activo;
        private int _direccion_id;
        private int _numero;
        private string _nombre;
        private string _rfc;
        private string _nombre_fiscal;
        private string _id_fiscal;
        private string _tipo_persona;
        private bool _iva_aplicar;
        private bool _iva_gravado;
        private bool _iva_exento;
        private int? _periodo_pago;
        private int? _dia_de_pago;

        private Empresa _empresa;
        private Direccion _direccion;

        private List<Direccion> _direcciones;
        private bool _direccionesLoaded;
        private List<ClienteContacto> _contactos;
        private bool _contactosLoaded;

        private string _prevNombre;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public bool Activo
        {
            get => _activo;
            set => _activo = value;
        }
        public int DireccionID
        {
            get => _direccion_id;
        }
        public int Numero
        {
            get => _numero;
        }
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value.Trim();
        }
        public string RFC
        {
            get => _rfc?.ToUpper().Trim();
            set => _rfc = value?.ToUpper().Trim();
        }
        public string NombreFiscal
        {
            get => _nombre_fiscal;
            set => _nombre_fiscal = value?.Trim();
        }
        public string NombreFiscalOComercial => string.IsNullOrEmpty(NombreFiscal) ? Nombre : NombreFiscal;
        public string IdFiscal
        {
            get => _id_fiscal;
            set => _id_fiscal = value;
        }
        public string TipoPersona
        {
            get => _tipo_persona;
            set => _tipo_persona = value;
        }
        public bool IVAAplicar
        {
            get => _iva_aplicar;
            set => _iva_aplicar = value;
        }
        public bool IVAGravado
        {
            get => _iva_gravado;
            set => _iva_gravado = value;
        }
        public bool IVAExento
        {
            get => _iva_exento;
            set => _iva_exento = value;
        }
        public bool EsGenericoPublicoEnGeneral
        {
            get => _rfc?.Trim().ToUpper() == "XAXX010101000";
        }
        public bool EsPublicoEnGeneral
        {
            get => EsGenericoPublicoEnGeneral && _nombre?.ToUpper().Trim() == "PUBLICO EN GENERAL";
        }
        public bool EsExtranjero
        {
            get => _rfc?.Trim().ToUpper() == "XEXX010101000";
        }
        public int? PeriodoDePago
        {
            get => _periodo_pago;
            set => _periodo_pago = value;
        }
        public DayOfWeek? DiaDePago
        {
            get => _dia_de_pago == null ? null : (DayOfWeek?)_dia_de_pago;
            set => _dia_de_pago = value == null ? null : _dia_de_pago = (int)value;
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
        public Direccion Direccion
        {
            get
            {
                if (_direccion == null)
                    _direccion = new Direccion();
                if (_direccion_id == -1)
                    AgregarDireccion();
                else if (_direccion.NotSet)
                    _direccion.Read(_direccion_id);

                return _direccion;
            }
        }

        public List<Direccion> Direcciones
        {
            get
            {
                GetDirecciones();
                return _direcciones;
            }
        }
        public List<ClienteContacto> Contactos
        {
            get
            {
                GetContactos();
                return _contactos;
            }
        }

        // Implement from ASRegistryHeaderObject
        public override string RegistryHeaderObjRef => Numero.ToString();
        #endregion

        #region Constructors
        public Cliente() : base() { }
        public Cliente(int id) : base(id) { }
        public Cliente(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_clientes";
            objName = "Cliente";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(registry_header_id, empresa_id, numero, nombre, rfc, nombre_fiscal, id_fiscal, tipo_persona, iva_aplicar, iva_gravado, iva_exento,
                    periodo_pago, dia_de_pago)
                VALUES (@registry_header_id, @empresa_id, @numero, @nombre, @rfc, @nombre_fiscal, @id_fiscal, @tipo_persona, @iva_aplicar, @iva_gravado, @iva_exento, 
                    @periodo_pago, @dia_de_pago)";
            sqlUpdate = "UPDATE " + tblName + @" SET
                    activo=@activo, direccion_id=@direccion_id, nombre=@nombre, rfc=@rfc, nombre_fiscal=@nombre_fiscal, id_fiscal=@id_fiscal, tipo_persona=@tipo_persona,
                    iva_aplicar=@iva_aplicar, iva_gravado=@iva_gravado, iva_exento=@iva_exento,
                    periodo_pago=@periodo_pago, dia_de_pago=@dia_de_pago
                WHERE id=@id";
            base.Init();
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _activo = true;
            _direccion_id = -1;
            _numero = 0;
            _nombre = null;
            _rfc = null;
            _nombre_fiscal = null;
            _id_fiscal = null;
            _tipo_persona = null;
            _iva_aplicar = true;
            _iva_gravado = false;
            _iva_exento = false;
            _periodo_pago = null;
            _dia_de_pago = null;

            _empresa = null;
            _direccion = null;

            _direcciones = new List<Direccion>();
            _direccionesLoaded = false;
            _contactos = new List<ClienteContacto>();
            _contactosLoaded = false;

            _prevNombre = _nombre;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            if (IsNew)
                _numero = GetSigFolio(EmpresaID);

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("activo", _activo);
            record.AddColumn("direccion_id", _direccion_id, -1);
            record.AddColumn("numero", _numero);
            record.AddColumn("nombre", _nombre);
            record.AddColumn("rfc", _rfc);
            record.AddColumn("nombre_fiscal", _nombre_fiscal);
            record.AddColumn("id_fiscal", _id_fiscal);
            record.AddColumn("tipo_persona", _tipo_persona);
            record.AddColumn("iva_aplicar", _iva_aplicar);
            record.AddColumn("iva_gravado", _iva_gravado);
            record.AddColumn("iva_exento", _iva_exento);
            record.AddColumn("periodo_pago", _periodo_pago);
            record.AddColumn("dia_de_pago", _dia_de_pago);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);

            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "activo": _activo = field.ValueBoolean(); break;
                    case "direccion_id": _direccion_id = field.ValueInt32(-1); break;
                    case "numero": _numero = field.ValueInt32(); break;
                    case "nombre": _nombre = field.ValueString(); break;
                    case "rfc": _rfc = field.ValueString(); break;
                    case "nombre_fiscal": _nombre_fiscal = field.ValueString(); break;
                    case "id_fiscal": _id_fiscal= field.ValueString(); break;
                    case "tipo_persona": _tipo_persona = field.ValueString(); break;
                    case "iva_aplicar": _iva_aplicar = field.ValueBoolean(); break;
                    case "iva_gravado": _iva_gravado = field.ValueBoolean(); break;
                    case "iva_exento": _iva_exento = field.ValueBoolean(); break;
                    case "periodo_pago": _periodo_pago = field.ValueInt32(true); break;
                    case "dia_de_pago": _dia_de_pago = field.ValueInt32(true); break;
                    default: break;
                }
            }

            _prevNombre = _nombre;
        }

        protected override bool BeforeSave()
        {
            // Validar que no se repita el código
            ValidateNotDuplicated(_empresa_id, _rfc, _nombre_fiscal, id);

            return base.BeforeSave();
        }

        protected override void AfterSave()
        {
            if (!IsNew && _nombre != _prevNombre)
            {
                ClienteContacto.ActualizarNombreEmpresa(this);
            }

            base.AfterSave();
        }
        #endregion

        #region Private Methods
        private static void ValidateNotDuplicated(int empresaId, string rfc, string nombreFiscal, int? id)
        {
            Cliente cliente;

            if (!String.IsNullOrWhiteSpace(rfc))
            {
                if (rfc.ToUpper().Trim() != "XAXX010101000")
                    cliente = Cliente.GetByRFC(empresaId, rfc);
                else
                    cliente = Cliente.GetList(empresaId, false).Where(c => c.RFC?.ToUpper().Trim() == rfc?.ToUpper().Trim() &&
                    c.NombreFiscal?.ToUpper().Trim() == nombreFiscal?.ToUpper().Trim()).FirstOrDefault();
                if (cliente != null && cliente.ID != -1 && cliente.ID != id)
                    throw new ASSafeMessageException("RFC de cliente ya existe");
            }
        }
        private static int GetSigFolio(int empresaId) => ControlFolio.GetSigFolio(empresaId, ControlFolio.TipoFolio.Clientes);
        private void GetDirecciones()
        {
            if(!_direccionesLoaded)
                _direcciones = ClienteDireccion.GetListByClienteID(ID);

            _direccionesLoaded = true;
        }
        private void GetContactos()
        {
            if (!_contactosLoaded)
                _contactos = ClienteContacto.GetListByClienteID(ID);

            _contactosLoaded = true;
        }
        #endregion

        #region Public Methods
        public static List<Cliente> GetList(int empresaId, bool onlyActives = true, bool addEmpty = false)
        {
            string sql;
            Cliente item;
            List<Cliente> itemList;
            Dictionary<int, Direccion> direcciones;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Cliente>();
            sql = @"SELECT * FROM " + new Cliente().tblName + " WHERE empresa_id=@empresa_id AND borrado=0";
            if (onlyActives)
                sql += " AND activo=1";
            try
            {
                direcciones = Direccion.GetList().ToDictionary(d => d.ID, d => d);
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new Cliente());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Cliente();
                    item.Fill(record);
                    if (item.DireccionID != -1 && direcciones.ContainsKey(item.DireccionID))
                        item._direccion = direcciones[item.DireccionID];
                    else if (item.DireccionID == -1)
                        item._direccion = new Direccion();
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Cliente().objName + " list");
            }

            return itemList;
        }
        public static Cliente GetByNumero(int empresaId, int numero)
        {
            Cliente cliente;
            ASDatabase.ASDBRecord record;

            cliente = new Cliente();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Cliente().tblName + " WHERE empresa_id=@empresa_id AND numero=@numero AND borrado=0",
                     ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                     ASDatabase.ASDBParameter.CreateParameter("numero", numero));

                if (record != null)
                    cliente.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar cliente por número", e);
            }

            return cliente;
        }
        public static Cliente GetByRFC(int empresaId, string rfc)
        {
            Cliente cliente;
            ASDatabase.ASDBRecord record;

            cliente = new Cliente();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Cliente().tblName + @" WHERE empresa_id=@empresa_id AND
                    rfc=@rfc AND rfc<>'XAXX010101000' AND rfc<>'XEXX010101000' AND borrado=0",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("rfc", rfc));

                if (record != null)
                    cliente.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar cliente por RFC", e);
            }

            return cliente;
        }
        public static Cliente GetByNombreFiscal(int empresaId, string nombre)
        {
            Cliente cliente;
            ASDatabase.ASDBRecord record;

            cliente = new Cliente();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Cliente().tblName + " WHERE empresa_id=@empresa_id AND UPPER(nombre_fiscal)=UPPER(@nombre) AND borrado=0",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("nombre", nombre));

                if (record != null)
                    cliente.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar cliente por nombre fiscal", e);
            }

            return cliente;
        }

        public Direccion AgregarDireccion()
        {
            Direccion newDireccion;
            ClienteDireccion clienteDireccion;

            if (IsNew)
                throw new ASSafeMessageException("El cliente no ha sido creado. No se puede crear su dirección");

            newDireccion = new Direccion();
            newDireccion.Save();

            // Agregar a lista de direcciones de cliente
            clienteDireccion = new ClienteDireccion(ID, newDireccion.ID);
            clienteDireccion.Save();

            if (_direccion_id == -1)
            {
                _direccion_id = newDireccion.ID;
                _direccion = newDireccion;

                IgnoreLogRegistryHeader = true;
                Save();
            }

            return newDireccion;
        }
        public ClienteContacto AgregarContacto(string nombre, string telefono = null, string correo = null, string departamento = null, string puesto = null)
            => ClienteContacto.AgregarContacto(this, nombre, telefono, correo, departamento, puesto);
        public ClienteContacto AgregarContacto(Contacto contacto) =>
            ClienteContacto.AgregarContactoACliente(this, contacto);

        public static List<Cliente> Buscar(List<Cliente> lista, string textoBuscar)
        {
            textoBuscar = textoBuscar.ToLower().Trim();
            if (!String.IsNullOrEmpty(textoBuscar))
                lista = lista.FindAll(p => 
                    (p.RFC ?? "").ToLower().Contains(textoBuscar) ||
                    p.Nombre.ToLower().Contains(textoBuscar) ||
                    (p.NombreFiscal ?? "").ToLower().Contains(textoBuscar) ||
                    (p.IdFiscal ?? "").ToLower().Contains(textoBuscar));

            return lista;
        }
        #endregion
    }
}
