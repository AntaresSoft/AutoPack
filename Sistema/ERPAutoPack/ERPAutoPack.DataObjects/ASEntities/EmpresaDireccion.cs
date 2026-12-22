using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class EmpresaDireccion : ASEObject
    {
        #region Private Fields
        private int _empresa_id;
        private int _direccion_id;

        private Empresa _empresa;
        private Direccion _direccion;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public int DireccionID
        {
            get => _direccion_id;
            set => _direccion_id = value;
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
                if (_direccion_id != -1 && _direccion.NotSet)
                    _direccion.Read(_direccion_id);
                return _direccion;
            }
        }
        #endregion

        #region Constructors
        public EmpresaDireccion() : base() { }
        public EmpresaDireccion(int id) : base(id) { }
        public EmpresaDireccion(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_empresa_direcciones";
            objName = "EmpresaDireccion";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(empresa_id, direccion_id) VALUES(@empresa_id, @direccion_id)";
            sqlUpdate = "";
            sqlDelete = "DELETE FROM " + tblName + " WHERE direccion_id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _direccion_id = -1;

            _empresa = null;
            _direccion = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("direccion_id", _direccion_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "direccion_id": _direccion_id = field.ValueInt32(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            EmpresaDireccion obj = new EmpresaDireccion();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<Direccion> GetListByEmpresaID(int empresaId, bool addEmpty = false)
        {
            string sql;
            Direccion item;
            List<Direccion> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Direccion>();
            sql = @"SELECT d.* FROM " + new Direccion().TblName + " d INNER JOIN " + new EmpresaDireccion().tblName + @" ed ON d.id=ed.direccion_id 
                WHERE empresa_id=@empresa_id ORDER BY id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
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
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new EmpresaDireccion().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
