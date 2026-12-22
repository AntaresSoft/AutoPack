using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Empresa : ASEObject
    {
        #region Private Fields
        private int _direccion_id;
        private bool _activo;
        private bool _borrado;
        private DateTime _fecha_alta;
        private string _nombre;
        private string _rfc;
        private string _nombre_fiscal;
        private string _logo_path;
        private string _moneda_local;

        private Direccion _direccion;

        private List<Direccion> _direcciones;
        private bool _direccionesLoaded;
        #endregion

        #region Public Properties
        public int DireccionID
        {
            get => _direccion_id;
            set => _direccion_id = value;
        }
        public bool Activo
        {
            get => _activo;
            set => _activo = value;
        }
        public bool Borrado
        {
            get => _borrado;
        }
        public DateTime FechaAlta
        {
            get => _fecha_alta;
        }
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value;
        }
        public string RFC
        {
            get => _rfc?.ToUpper().Trim();
            set => _rfc = value?.ToUpper().Trim();
        }
        public string NombreFiscal
        {
            get => _nombre_fiscal;
            set => _nombre_fiscal = value;
        }
        public string LogoPath
        {
            get => _logo_path;
            set => _logo_path = value;
        }
        public string MonedaLocal
        {
            get => _moneda_local;
            set => _moneda_local = value;
        }

        public Direccion Direccion
        {
            get
            {
                if (_direccion == null)
                    _direccion = new Direccion();
                if (_direccion_id != -1 && _direccion.NotSet)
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
        #endregion

        #region Constructors
        public Empresa() : base() { }
        public Empresa(int id) : base(id) { }
        public Empresa(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_empresas";
            objName = "Empresa";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"( direccion_id, nombre, rfc, nombre_fiscal, logo_path, moneda_local)
                VALUES(@direccion_id, @nombre, @rfc, @nombre_fiscal, @logo_path, @moneda_local)";
            sqlUpdate = "UPDATE " + tblName + @" SET direccion_id=@direccion_id, activo=@activo, nombre=@nombre, rfc=@rfc,
                    nombre_fiscal=@nombre_fiscal, logo_path=@logo_path, moneda_local=@moneda_local
                WHERE id=@id";
            sqlDelete = "UPDATE " + tblName + " SET borrado=0 WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _direccion_id = -1;
            _activo = true;
            _borrado = false;
            _fecha_alta = DateTime.Now;
            _nombre = null;
            _rfc = null;
            _nombre_fiscal = null;
            _logo_path = null;
            _moneda_local = null;

            _direccion = null;

            _direcciones = new List<Direccion>();
            _direccionesLoaded = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("direccion_id", _direccion_id, -1);
            record.AddColumn("activo", _activo);
            record.AddColumn("borrado", _borrado);
            record.AddColumn("fecha_alta", _fecha_alta);
            record.AddColumn("nombre", _nombre);
            record.AddColumn("rfc", _rfc);
            record.AddColumn("nombre_fiscal", _nombre_fiscal);
            record.AddColumn("logo_path", _logo_path);
            record.AddColumn("moneda_local", _moneda_local);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "direccion_id": _direccion_id = field.ValueInt32(-1); break;
                    case "activo": _activo = field.ValueBoolean(); break;
                    case "borrado": _borrado = field.ValueBoolean(); break;
                    case "fecha_alta": _fecha_alta = field.ValueDateTime(); break;
                    case "nombre": _nombre = field.ValueString(); break;
                    case "rfc": _rfc = field.ValueString(); break;
                    case "nombre_fiscal": _nombre_fiscal = field.ValueString(); break;
                    case "logo_path": _logo_path = field.ValueString(); break;
                    case "moneda_local": _moneda_local = field.ValueString(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            Empresa obj = new Empresa();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        private void GetDirecciones()
        {
            if (!_direccionesLoaded)
                _direcciones = EmpresaDireccion.GetListByEmpresaID(ID);

            _direccionesLoaded = true;
        }
        #endregion

        #region Public Methods
        public static List<Empresa> GetList(bool onlyActives = true, bool addEmpty = false)
        {
            string sql;
            Empresa item;
            List<Empresa> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Empresa>();
            sql = @"SELECT * FROM " + new Empresa().tblName;
            if (onlyActives)
                sql += " WHERE activo=1";
            try
            {
                asTable = ASDatabase.FillTable(sql);
                if (addEmpty)
                    itemList.Add(new Empresa());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Empresa();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Empresa().objName + " list");
            }

            return itemList;
        }

        public static Empresa GetEmpresaByRFC(string rfc) => Empresa.GetList().Find(e => e.RFC == rfc);
        public static string GetNombreByID(int id)
        {
            string sql;
            Empresa empresa;
            ASDatabase.ASDBRecord asRecord;

            empresa = new Empresa();
            sql = @"SELECT * FROM " + new Empresa().tblName + " WHERE id=@id AND borrado=0";
            try
            {
                asRecord = ASDatabase.FillRecord(sql,
                    ASDatabase.ASDBParameter.CreateParameter("id", id));
                if (asRecord != null)
                    empresa.Fill(asRecord);
                else
                    throw new ASSafeMessageException("Empresa no encontrada por ID proporcionado");
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al obtener nombre de empresa.");
            }

            return empresa.Nombre;
        }
        public void CrearDireccion()
        {
            EmpresaDireccion empresaDireccion;

            if (IsNew)
                throw new ASSafeMessageException("La empresa no ha sido creada. No se puede crear su dirección.");
            _direccion = new Direccion();
            _direccion.Save();
            DireccionID = _direccion.ID;
            Save();

            empresaDireccion = new EmpresaDireccion();
            empresaDireccion.EmpresaID = ID;
            empresaDireccion.DireccionID = _direccion_id;
            empresaDireccion.Save();
        }
        #endregion
    }
}
