using AntaresSoft;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Contacto : ASRegistryHeaderObject
    {
        #region Private Fields
        private int _empresa_id;
        private string _tipo;
        private string _nombre;
        private string _telefono;
        private string _correo;
        private string _empresa_nombre;
        private string _departamento;
        private string _puesto;

        private Empresa _empresa;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public string Tipo
        {
            get => _tipo ?? "Otro";
            set => _tipo = value?.ToLower() == "otro" ? null : value;
        }
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value;
        }
        public string Telefono
        {
            get => _telefono;
            set => _telefono = value;
        }
        public string Correo
        {
            get => _correo;
            set => _correo = value;
        }
        public string EmpresaNombre
        {
            get => _empresa_nombre;
            set => _empresa_nombre = value;
        }
        public string Departamento
        {
            get => _departamento;
            set => _departamento = value;
        }
        public string Puesto
        {
            get => _puesto;
            set => _puesto = value;
        }
        public bool EditarEmpresa => string.IsNullOrEmpty(_tipo);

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

        // Implement from ASRegistryHeaderObject
        public override string RegistryHeaderObjRef => Nombre;
        #endregion

        #region Constructors
        public Contacto() : base() { }
        public Contacto(int id) : base(id) { }
        public Contacto(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_contactos";
            objName = "Contacto";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(registry_header_id, empresa_id, tipo,
                    nombre, telefono, correo, empresa, departamento, puesto)
                VALUES (@registry_header_id, @empresa_id, @tipo,
                    @nombre, @telefono, @correo, @empresa, @departamento, @puesto)";
            sqlUpdate = "UPDATE " + tblName + @" SET nombre=@nombre, telefono=@telefono, correo=@correo,
                    empresa=@empresa, departamento=@departamento, puesto=@puesto
                WHERE id=@id";
            base.Init();
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _tipo = null;
            _nombre = null;
            _telefono = null;
            _correo = null;
            _empresa_nombre = null;
            _departamento = null;
            _puesto = null;

            _empresa = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("tipo", _tipo);
            record.AddColumn("nombre", _nombre);
            record.AddColumn("telefono", _telefono);
            record.AddColumn("correo", _correo);
            record.AddColumn("empresa", _empresa_nombre);
            record.AddColumn("departamento", _departamento);
            record.AddColumn("puesto", _puesto);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);

            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "tipo": _tipo = field.ValueString(); break;
                    case "nombre": _nombre = field.ValueString(); break;
                    case "telefono": _telefono = field.ValueString(); break;
                    case "correo": _correo = field.ValueString(); break;
                    case "empresa": _empresa_nombre = field.ValueString(); break;
                    case "departamento": _departamento = field.ValueString(); break;
                    case "puesto": _puesto = field.ValueString(); break;
                    default: break;
                }
            }
        }

        protected override void BeforeDelete()
        {
            //CleanContactos();
            base.BeforeDelete();
        }
        #endregion

        #region Private Methods
        internal static string TblName => new Contacto().tblName;

        internal static Contacto AgregarContacto(int empresaId, string tipo,
            string contactoNombre, string telefono, string correo, string departamento, string puesto)
        {
            Contacto contactoObj;

            contactoObj = new Contacto()
            {
                EmpresaID = empresaId,
                Tipo = tipo,
                Nombre = contactoNombre,
                Telefono = telefono,
                Correo = correo,
                Departamento = departamento,
                Puesto = puesto
            };
            contactoObj.Save();

            return contactoObj;
        }
        #endregion

        #region Public Methods
        public static List<Contacto> GetList(int empresaId, bool addEmpty = false, bool includeDeleted = false)
        {
            string sql;
            Contacto item;
            List<Contacto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Contacto>();
            sql = @"SELECT * FROM " + new Contacto().tblName + " WHERE empresa_id=@empresa_id";
            if (!includeDeleted)
                sql += " AND borrado=0";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new Contacto());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Contacto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Contacto().objName + " list");
            }

            return itemList;
        }

        public static List<Contacto> Buscar(List<Contacto> lista, string textoBuscar)
        {
            textoBuscar = textoBuscar.ToLower().Trim();
            if (!string.IsNullOrEmpty(textoBuscar))
                lista = lista.Where(cto =>
                    cto.Nombre.ToLower().Contains(textoBuscar) ||
                    (cto.Telefono ?? "").ToLower().Contains(textoBuscar) ||
                    (cto.Correo ?? "").ToLower().Contains(textoBuscar) ||
                    (cto.EmpresaNombre ?? "").ToLower().Contains(textoBuscar) ||
                    (cto.Departamento ?? "").ToLower().Contains(textoBuscar) ||
                    (cto.Puesto ?? "").ToLower().Contains(textoBuscar)).ToList();

            return lista;
        }
        #endregion
    }
}