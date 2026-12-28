using AntaresSoft;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Proveedor : ASRegistryHeaderObject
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
        private double _impuesto_porc;
        private int? _periodo_pago;
        private int? _dia_de_pago;

        private Empresa _empresa;
        private Direccion _direccion;

        private List<Direccion> _direcciones;
        private bool _direccionesLoaded;
        private List<ProveedorContacto> _contactos;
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
        public string IdFiscal
        {
            get => _id_fiscal;
            set => _id_fiscal = value;
        }
        public double ImpuestoPorc
        {
            get => _impuesto_porc;
            set => _impuesto_porc = value;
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
        public List<ProveedorContacto> Contactos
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
        public Proveedor() : base() { }
        public Proveedor(int id) : base(id) { }
        public Proveedor(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_proveedores";
            objName = "Proveedor";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(registry_header_id, empresa_id, numero, nombre, rfc, nombre_fiscal, id_fiscal, impuesto_porc, 
                    periodo_pago, dia_de_pago)
                VALUES (@registry_header_id, @empresa_id, @numero, @nombre, @rfc, @nombre_fiscal, @id_fiscal, @impuesto_porc, 
                    @periodo_pago, @dia_de_pago)";
            sqlUpdate = "UPDATE " + tblName + @" SET
                    activo=@activo, direccion_id=@direccion_id, nombre=@nombre, rfc=@rfc, nombre_fiscal=@nombre_fiscal, id_fiscal=@id_fiscal, impuesto_porc=@impuesto_porc,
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
            _impuesto_porc = 0;
            _periodo_pago = null;
            _dia_de_pago = null;

            _empresa = null;
            _direccion = null;

            _direcciones = new List<Direccion>();
            _direccionesLoaded = false;
            _contactos = new List<ProveedorContacto>();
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
            record.AddColumn("impuesto_porc", _impuesto_porc);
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
                    case "id_fiscal": _id_fiscal = field.ValueString(); break;
                    case "impuesto_porc": _impuesto_porc = field.ValueDouble(); break;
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
                ProveedorContacto.ActualizarNombreEmpresa(this);
            }

            base.AfterSave();
        }
        #endregion

        #region Private Methods
        private static void ValidateNotDuplicated(int empresaId, string rfc, string nombreFiscal, int? id)
        {
            Proveedor proveedor;

            if (!String.IsNullOrWhiteSpace(rfc))
            {
                if (rfc.ToUpper().Trim() != "XAXX010101000")
                    proveedor = Proveedor.GetByRFC(empresaId, rfc);
                else
                    proveedor = Proveedor.GetList(empresaId, false).Where(c => c.RFC?.ToUpper().Trim() == rfc?.ToUpper().Trim() &&
                    c.NombreFiscal?.ToUpper().Trim() == nombreFiscal?.ToUpper().Trim()).FirstOrDefault();
                if (proveedor != null && proveedor.ID != -1 && proveedor.ID != id)
                    throw new ASSafeMessageException("RFC de proveedor ya existe");
            }
        }
        private static int GetSigFolio(int empresaId) => ControlFolio.GetSigFolio(empresaId, ControlFolio.TipoFolio.Proveedores);
        private void GetDirecciones()
        {
            if (!_direccionesLoaded)
                _direcciones = ProveedorDireccion.GetListByProveedorID(ID);

            _direccionesLoaded = true;
        }
        private void GetContactos()
        {
            if (!_contactosLoaded)
                _contactos = ProveedorContacto.GetListByProveedorID(ID);

            _contactosLoaded = true;
        }
        #endregion

        #region Public Methods
        public static List<Proveedor> GetList(int empresaId, bool onlyActives = true, bool addEmpty = false)
        {
            string sql;
            Proveedor item;
            List<Proveedor> itemList;
            Dictionary<int, Direccion> direcciones;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Proveedor>();
            sql = @"SELECT * FROM " + new Proveedor().tblName + " WHERE empresa_id=@empresa_id AND borrado=0";
            if (onlyActives)
                sql += " AND activo=1";
            try
            {
                direcciones = Direccion.GetList().ToDictionary(d => d.ID, d => d);
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new Proveedor());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Proveedor();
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
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Proveedor().objName + " list");
            }

            return itemList;
        }
        public static Proveedor GetByNumero(int empresaId, int numero)
        {
            Proveedor proveedor;
            ASDatabase.ASDBRecord record;

            proveedor = new Proveedor();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Proveedor().tblName + " WHERE empresa_id=@empresa_id AND numero=@numero AND borrado=0",
                     ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                     ASDatabase.ASDBParameter.CreateParameter("numero", numero));

                if (record != null)
                    proveedor.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar proveedor por número", e);
            }

            return proveedor;
        }
        public static Proveedor GetByRFC(int empresaId, string rfc)
        {
            Proveedor proveedor;
            ASDatabase.ASDBRecord record;

            proveedor = new Proveedor();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Proveedor().tblName + @" WHERE empresa_id=@empresa_id AND
                    rfc=@rfc AND rfc<>'XAXX010101000' AND rfc<>'XEXX010101000' AND borrado=0",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("rfc", rfc));

                if (record != null)
                    proveedor.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar proveedor por RFC", e);
            }

            return proveedor;
        }
        public static Proveedor GetByNombreFiscal(int empresaId, string nombre)
        {
            Proveedor proveedor;
            ASDatabase.ASDBRecord record;

            proveedor = new Proveedor();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Proveedor().tblName + " WHERE empresa_id=@empresa_id AND UPPER(nombre_fiscal)=UPPER(@nombre) AND borrado=0",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("nombre", nombre));

                if (record != null)
                    proveedor.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar proveedor por nombre fiscal", e);
            }

            return proveedor;
        }

        public Direccion AgregarDireccion()
        {
            Direccion newDireccion;
            ProveedorDireccion proveedorDireccion;

            if (IsNew)
                throw new ASSafeMessageException("El proveedor no ha sido creado. No se puede crear su dirección");

            newDireccion = new Direccion();
            newDireccion.Save();

            // Agregar a lista de direcciones de proveedor
            proveedorDireccion = new ProveedorDireccion(ID, newDireccion.ID);
            proveedorDireccion.Save();

            if (_direccion_id == -1)
            {
                _direccion_id = newDireccion.ID;
                _direccion = newDireccion;

                IgnoreLogRegistryHeader = true;
                Save();
            }

            return newDireccion;
        }
        public ProveedorContacto AgregarContacto(string nombre, string telefono = null, string correo = null, string departamento = null, string puesto = null)
            => ProveedorContacto.AgregarContacto(this, nombre, telefono, correo, departamento, puesto);
        public ProveedorContacto AgregarContacto(Contacto contacto) =>
            ProveedorContacto.AgregarContactoAProveedor(this, contacto);

        public static List<Proveedor> Buscar(List<Proveedor> lista, string textoBuscar)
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
