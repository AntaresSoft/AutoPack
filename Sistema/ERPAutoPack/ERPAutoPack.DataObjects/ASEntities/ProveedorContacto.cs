using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ProveedorContacto : ASEObject
    {
        #region Private Fields
        private int _proveedor_id;
        private int _contacto_id;
        private string _nombre;
        private string _telefono;
        private string _correo;
        private string _empresa;
        private string _departamento;
        private string _puesto;

        private Proveedor _proveedor;
        private Contacto _contacto;
        #endregion

        #region Public Properties
        public int ProveedorID
        {
            get => _proveedor_id;
            private set => _proveedor_id = value;
        }
        public int ContactoID
        {
            get => _contacto_id;
            private set => _contacto_id = value;
        }
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value;
        }
        public string Telefono
        {
            get => _telefono;
            private set => _telefono = value;
        }
        public string Correo
        {
            get => _correo;
            private set => _correo = value;
        }
        public string Empresa
        {
            get => _empresa;
            private set => _empresa = value;
        }
        public string Departamento
        {
            get => _departamento;
            private set => _departamento = value;
        }
        public string Puesto
        {
            get => _puesto;
            private set => _puesto = value;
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
        public Contacto Contacto
        {
            get
            {
                if (_contacto == null)
                    _contacto = new Contacto();
                if (_contacto_id != -1 && _contacto.NotSet)
                    _contacto.Read(_contacto_id);
                return _contacto;
            }
        }
        #endregion

        #region Constructors
        public ProveedorContacto() : base() { }
        public ProveedorContacto(int id) : base(id) { }
        public ProveedorContacto(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_proveedor_contactos";
            objName = "ProveedorContacto";
            sqlSelect = "SELECT pc.id, pc.proveedor_id, pc.contacto_id, c.nombre, c.telefono, c.correo, c.empresa, c.departamento, c.puesto FROM " +
                tblName + " pc INNER JOIN " + Contacto.TblName + " c ON pc.contacto_id=c.id WHERE pc.id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(proveedor_id, contacto_id) VALUES (@proveedor_id, @contacto_id)";
        }

        public override void Initialize()
        {
            base.Initialize();
            _proveedor_id = -1;
            _contacto_id = -1;
            _nombre = null;
            _telefono = null;
            _correo = null;
            _empresa = null;
            _departamento = null;
            _puesto = null;

            _proveedor = null;
            _contacto = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("proveedor_id", _proveedor_id);
            record.AddColumn("contacto_id", _contacto_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "proveedor_id": _proveedor_id = field.ValueInt32(); break;
                    case "contacto_id": _contacto_id = field.ValueInt32(); break;
                    case "nombre": _nombre = field.ValueString(); break;
                    case "telefono": _telefono = field.ValueString(); break;
                    case "correo": _correo = field.ValueString(); break;
                    case "empresa": _empresa = field.ValueString(); break;
                    case "departamento": _departamento = field.ValueString(); break;
                    case "puesto": _puesto = field.ValueString(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ProveedorContacto obj = new ProveedorContacto(id);
            obj.Contacto.Delete();
        }
        #endregion

        #region Private Methods
        internal static string TblName => new ProveedorContacto().tblName;

        internal static ProveedorContacto AgregarContacto(Proveedor proveedor,
            string nombre, string telefono, string correo, string departamento, string puesto)
        {
            Contacto contacto;
            ProveedorContacto proveedorContacto;

            contacto = Contacto.AgregarContacto(proveedor.EmpresaID, "Proveedor",
                nombre, telefono, correo, departamento, puesto);

            proveedorContacto = AgregarContactoAProveedor(proveedor, contacto);

            return proveedorContacto;
        }
        internal static ProveedorContacto AgregarContactoAProveedor(Proveedor proveedor, Contacto contacto)
        {
            ProveedorContacto proveedorContacto;

            proveedorContacto = new ProveedorContacto()
            {
                ProveedorID = proveedor.ID,
                ContactoID = contacto.ID
            };
            proveedorContacto.Save();

            contacto.EmpresaNombre = proveedor.Nombre;
            contacto.Save();

            proveedorContacto.Read(proveedorContacto.ID);
            return proveedorContacto;
        }

        internal static void ActualizarNombreEmpresa(Proveedor proveedor)
        {
            string sql;

            try
            {
                sql = "UPDATE " + Contacto.TblName + " SET empresa=@empresa " +
                    " FROM " + Contacto.TblName + " c INNER JOIN " + TblName + " pc ON c.id=pc.contacto_id WHERE pc.proveedor_id=@proveedor_id";
                ASDatabase.ExecuteNonQuery(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa", proveedor.Nombre),
                    ASDatabase.ASDBParameter.CreateParameter("proveedor_id", proveedor.ID));
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar actualizar nombre de empresa de contactos");
            }
        }
        #endregion

        #region Public Methods
        public static List<ProveedorContacto> GetListByProveedorID(int proveedorId, bool addEmpty = false)
        {
            string sql;
            ProveedorContacto item;
            List<ProveedorContacto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ProveedorContacto>();
            sql = @"SELECT pc. id, pc.proveedor_id, pc.contacto_id, c.nombre, c.telefono, c.correo, c.empresa, c.departamento, c.puesto FROM " +
                    TblName + " pc INNER JOIN " + Contacto.TblName + @" c ON pc.contacto_id=c.id 
                WHERE pc.proveedor_id=@proveedor_id AND c.borrado=0";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("proveedor_id", proveedorId));
                if (addEmpty)
                    itemList.Add(new ProveedorContacto());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ProveedorContacto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ProveedorContacto().objName + " list");
            }

            return itemList;
        }

        public static List<ProveedorContacto> Buscar(List<ProveedorContacto> lista, string textoBuscar)
        {
            textoBuscar = textoBuscar.ToLower().Trim();
            if (!string.IsNullOrEmpty(textoBuscar))
                lista = lista.Where(cto =>
                    cto.Nombre.ToLower().Contains(textoBuscar)).ToList();

            return lista;
        }
        #endregion
    }
}