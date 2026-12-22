using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ProveedorDireccion : ASEObject
    {
        #region Private Fields
        private int _proveedor_id;
        private int _direccion_id;

        private Proveedor _proveedor;
        private Direccion _direccion;
        #endregion

        #region Public Properties
        public int ProveedorID
        {
            get => _proveedor_id;
            set => _proveedor_id = value;
        }
        public int DireccionID
        {
            get => _direccion_id;
            set => _direccion_id = value;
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
        public ProveedorDireccion(int proveedorId, int direccionId) : base()
        {
            _proveedor_id = proveedorId;
            _direccion_id = direccionId;
        }
        public ProveedorDireccion(int id) : base(id) { }
        public ProveedorDireccion(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_proveedor_direcciones";
            objName = "ProveedorDireccion";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(proveedor_id, direccion_id) VALUES(@proveedor_id, @direccion_id)";
            sqlUpdate = "";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _proveedor_id = -1;
            _direccion_id = -1;

            _proveedor = null;
            _direccion = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("proveedor_id", _proveedor_id);
            record.AddColumn("direccion_id", _direccion_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "proveedor_id": _proveedor_id = field.ValueInt32(); break;
                    case "direccion_id": _direccion_id = field.ValueInt32(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ProveedorDireccion obj = new ProveedorDireccion(-1, -1);
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<Direccion> GetListByProveedorID(int proveedorId, bool addEmpty = false)
        {
            string sql;
            Direccion item;
            List<Direccion> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Direccion>();
            sql = @"SELECT d.* FROM " + new Direccion().TblName + " d INNER JOIN " + new ProveedorDireccion(-1, -1).tblName + @" ed ON d.id=ed.direccion_id 
                WHERE proveedor_id=@proveedor_id ORDER BY id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("proveedor_id", proveedorId));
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
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ProveedorDireccion(-1, -1).objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}