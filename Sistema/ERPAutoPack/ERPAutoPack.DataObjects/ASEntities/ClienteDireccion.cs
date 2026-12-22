using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ClienteDireccion : ASEObject
    {
        #region Private Fields
        private int _cliente_id;
        private int _direccion_id;

        private Cliente _cliente;
        private Direccion _direccion;
        #endregion

        #region Public Properties
        public int ClienteID
        {
            get => _cliente_id;
            set => _cliente_id = value;
        }
        public int DireccionID
        {
            get => _direccion_id;
            set => _direccion_id = value;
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
        #endregion

        #region Constructors
        public ClienteDireccion(int clienteId, int direccionId) : base()
        {
            _cliente_id = clienteId;
            _direccion_id = direccionId;
        }
        public ClienteDireccion(int id) : base(id) { }
        public ClienteDireccion(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_cliente_direcciones";
            objName = "ClienteDireccion";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(cliente_id, direccion_id) VALUES(@cliente_id, @direccion_id)";
            sqlUpdate = "";
            sqlDelete = "DELETE FROM " + tblName + " WHERE direccion_id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _cliente_id = -1;
            _direccion_id = -1;

            _cliente = null;
            _direccion = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("cliente_id", _cliente_id);
            record.AddColumn("direccion_id", _direccion_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "cliente_id": _cliente_id = field.ValueInt32(); break;
                    case "direccion_id": _direccion_id = field.ValueInt32(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ClienteDireccion obj = new ClienteDireccion(-1, -1);
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<Direccion> GetListByClienteID(int clienteId, bool addEmpty = false)
        {
            string sql;
            Direccion item;
            List<Direccion> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Direccion>();
            sql = @"SELECT d.* FROM " + new Direccion().TblName + " d INNER JOIN " + new ClienteDireccion(-1, -1).tblName + @" ed ON d.id=ed.direccion_id 
                WHERE cliente_id=@cliente_id ORDER BY id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("cliente_id", clienteId));
                if (addEmpty)
                    itemList.Add(new Direccion());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Direccion();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ClienteDireccion(-1, -1).objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
