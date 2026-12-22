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
        private bool _deleted;
        private int _proveedor_id;
        private string _contacto;
        private string _telefono;
        private string _correo;
        private string _puesto;

        private Proveedor _proveedor;
        #endregion

        #region Public Properties
        public bool Deleted
        {
            get => _deleted;
            private set => _deleted = value;
        }
        public int ProveedorID
        {
            get => _proveedor_id;
        }
        public string Contacto
        {
            get => _contacto;
            set => _contacto = value;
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
        public string Puesto
        {
            get => _puesto;
            set => _puesto = value;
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
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(proveedor_id, contacto, telefono, correo, puesto) 
                VALUES (@proveedor_id, @contacto, @telefono, @correo, @puesto)";
            sqlUpdate = "UPDATE " + tblName + " SET contacto=@contacto, telefono=@telefono, correo=@correo, puesto=@puesto WHERE id=@id";
            sqlDelete = "UPDATE " + tblName + " SET deleted=1 WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _deleted = false;
            _proveedor_id = -1;
            _contacto = null;
            _telefono = null;
            _correo = null;
            _puesto = null;

            _proveedor = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("proveedor_id", _proveedor_id);
            record.AddColumn("contacto", _contacto);
            record.AddColumn("telefono", _telefono);
            record.AddColumn("correo", _correo);
            record.AddColumn("puesto", _puesto);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "deleted": _deleted = field.ValueBoolean(); break;
                    case "proveedor_id": _proveedor_id = field.ValueInt32(); break;
                    case "contacto": _contacto = field.ValueString(); break;
                    case "telefono": _telefono = field.ValueString(); break;
                    case "correo": _correo = field.ValueString(); break;
                    case "puesto": _puesto = field.ValueString(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ProveedorContacto obj = new ProveedorContacto();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        internal static ProveedorContacto AgregarContactoAProveedorByProveedorID(int proveedorId, string contacto)
        {
            ProveedorContacto proveedorContacto;

            proveedorContacto = new ProveedorContacto();
            proveedorContacto._proveedor_id = proveedorId;
            proveedorContacto._contacto = contacto;
            proveedorContacto.Save();

            return proveedorContacto;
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
            sql = @"SELECT * FROM " + new ProveedorContacto().tblName + " WHERE deleted=0 AND proveedor_id=@proveedor_id ORDER BY id";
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
                    cto.Contacto.ToLower().Contains(textoBuscar)).ToList();

            return lista;
        }
        #endregion
    }
}