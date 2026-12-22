using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ClienteContacto : ASEObject
    {
        #region Private Fields
        private bool _deleted;
        private int _cliente_id;
        private string _contacto;
        private string _telefono;
        private string _correo;
        private string _puesto;

        private Cliente _cliente;
        #endregion

        #region Public Properties
        public bool Deleted
        {
            get => _deleted;
            private set => _deleted = value;
        }
        public int ClienteID
        {
            get => _cliente_id;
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
        #endregion

        #region Constructors
        public ClienteContacto() : base() { }
        public ClienteContacto(int id) : base(id) { }
        public ClienteContacto(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_cliente_contactos";
            objName = "ClienteContacto";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(cliente_id, contacto, telefono, correo, puesto) 
                VALUES (@cliente_id, @contacto, @telefono, @correo, @puesto)";
            sqlUpdate = "UPDATE " + tblName + " SET contacto=@contacto, telefono=@telefono, correo=@correo, puesto=@puesto WHERE id=@id";
            sqlDelete = "UPDATE " + tblName + " SET deleted=1 WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _deleted = false;
            _cliente_id = -1;
            _contacto = null;
            _telefono = null;
            _correo = null;
            _puesto = null;

            _cliente = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("cliente_id", _cliente_id);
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
                    case "cliente_id": _cliente_id = field.ValueInt32(); break;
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
            ClienteContacto obj = new ClienteContacto();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        internal static ClienteContacto AgregarContactoAClienteByClienteID(int clienteId, string contacto)
        {
            ClienteContacto clienteContacto;

            clienteContacto = new ClienteContacto();
            clienteContacto._cliente_id = clienteId;
            clienteContacto._contacto = contacto;
            clienteContacto.Save();

            return clienteContacto;
        }
        #endregion

        #region Public Methods
        public static List<ClienteContacto> GetListByClienteID(int clienteId, bool addEmpty = false)
        {
            string sql;
            ClienteContacto item;
            List<ClienteContacto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ClienteContacto>();
            sql = @"SELECT * FROM " + new ClienteContacto().tblName + " WHERE deleted=0 AND cliente_id=@cliente_id ORDER BY id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("cliente_id", clienteId));
                if (addEmpty)
                    itemList.Add(new ClienteContacto());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ClienteContacto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ClienteContacto().objName + " list");
            }

            return itemList;
        }

        public static List<ClienteContacto> Buscar(List<ClienteContacto> lista, string textoBuscar)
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
