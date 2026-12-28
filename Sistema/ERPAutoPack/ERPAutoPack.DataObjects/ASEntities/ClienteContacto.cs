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
        private int _cliente_id;
        private int _contacto_id;
        private string _nombre;
        private string _telefono;
        private string _correo;
        private string _empresa;
        private string _departamento;
        private string _puesto;

        private Cliente _cliente;
        private Contacto _contacto;
        #endregion

        #region Public Properties
        public int ClienteID
        {
            get => _cliente_id;
            private set => _cliente_id = value;
        }
        public int ContactoID
        {
            get => _contacto_id;
            private set => _contacto_id = value;
        }
        public string Nombre
        {
            get => _nombre;
            private set => _nombre = value;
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
        public ClienteContacto() : base() { }
        public ClienteContacto(int id) : base(id) { }
        public ClienteContacto(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_cliente_contactos";
            objName = "ClienteContacto";
            sqlSelect = "SELECT cc.id, cc.cliente_id, cc.contacto_id, c.nombre, c.telefono, c.correo, c.empresa, c.departamento, c.puesto FROM " +
                tblName + " cc INNER JOIN " + Contacto.TblName + " c ON cc.contacto_id=c.id WHERE cc.id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(cliente_id, contacto_id) VALUES (@cliente_id, @contacto_id)";
        }

        public override void Initialize()
        {
            base.Initialize();
            _cliente_id = -1;
            _contacto_id = -1;
            _nombre = null;
            _telefono = null;
            _correo = null;
            _empresa = null;
            _departamento = null;
            _puesto = null;

            _cliente = null;
            _contacto = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("cliente_id", _cliente_id);
            record.AddColumn("contacto_id", _contacto_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "cliente_id": _cliente_id = field.ValueInt32(); break;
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
            ClienteContacto obj = new ClienteContacto(id);
            obj.Contacto.Delete();
        }
        #endregion

        #region Private Methods
        internal static string TblName => new ClienteContacto().tblName;

        internal static ClienteContacto AgregarContacto(Cliente cliente,
            string nombre, string telefono, string correo, string departamento, string puesto)
        {
            Contacto contacto;
            ClienteContacto clienteContacto;

            contacto = Contacto.AgregarContacto(cliente.EmpresaID, "Cliente",
                nombre, telefono, correo, departamento, puesto);

            clienteContacto = AgregarContactoACliente(cliente, contacto);

            return clienteContacto;
        }
        internal static ClienteContacto AgregarContactoACliente(Cliente cliente, Contacto contacto)
        {
            ClienteContacto clienteContacto;

            clienteContacto = new ClienteContacto()
            {
                ClienteID = cliente.ID,
                ContactoID = contacto.ID
            };
            clienteContacto.Save();

            contacto.EmpresaNombre = cliente.Nombre;
            contacto.Save();

            clienteContacto.Read(clienteContacto.ID);
            return clienteContacto;
        }

        internal static void ActualizarNombreEmpresa(Cliente cliente)
        {
            string sql;

            try
            {
                sql = "UPDATE " + Contacto.TblName + " SET empresa=@empresa " +
                    " FROM " + Contacto.TblName + " c INNER JOIN " + TblName + " cc ON c.id=cc.contacto_id WHERE cc.cliente_id=@cliente_id";
                ASDatabase.ExecuteNonQuery(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa", cliente.Nombre),
                    ASDatabase.ASDBParameter.CreateParameter("cliente_id", cliente.ID));
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar actualizar nombre de empresa de contactos");
            }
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
            sql = @"SELECT cc. id, cc.cliente_id, cc.contacto_id, c.nombre, c.telefono, c.correo, c.empresa, c.departamento, c.puesto FROM " +
                    TblName + " cc INNER JOIN " + Contacto.TblName + @" c ON cc.contacto_id=c.id 
                WHERE cc.cliente_id=@cliente_id AND c.borrado=0";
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
                    cto.Nombre.ToLower().Contains(textoBuscar)).ToList();

            return lista;
        }
        #endregion
    }
}
