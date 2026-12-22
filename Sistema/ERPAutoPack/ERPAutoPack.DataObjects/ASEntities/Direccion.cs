using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Direccion : ASEObject
    {
        #region Private Fields
        private string _direccion;
        private string _direccion2;
        private string _cp;
        private string _ciudad;
        private string _estado;
        private string _pais;
        private string _clave_pais;
        private string _telefono;
        private string _correo;
        private string _nombre_empresa;
        private string _contacto;
        #endregion

        #region Public Properties
        public string Direcciones
        {
            get => _direccion;
            set => _direccion = value;
        }
        public string Direcciones2
        {
            get => _direccion2;
            set => _direccion2 = value;
        }
        public string CP
        {
            get => _cp;
            set => _cp = value;
        }
        public string Ciudad
        {
            get => _ciudad;
            set => _ciudad = value;
        }
        public string Estado
        {
            get => _estado;
            set => _estado = value;
        }
        public string Pais
        {
            get => _pais;
            set => _pais = value;
        }
        public string ClavePais
        {
            get => _clave_pais;
            set => _clave_pais = value;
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
        public string NombreEmpresa
        {
            get => _nombre_empresa;
            set => _nombre_empresa = value;
        }
        public string Contacto
        {
            get => _contacto;
            set => _contacto = value;
        }
        public string Nombre
        {
            get => 
                string.IsNullOrEmpty(_direccion) && string.IsNullOrEmpty(_ciudad) ? "" :
                string.Format("{0}, {1}", _direccion, _ciudad)
            .Replace(" ,", ",")
            .Replace(",,,", ",")
            .Replace(",,", ",")
            .Replace("  ", " ").Trim(',').Trim();
        }

        public string DireccionCompleta =>
            string.Format(
                "{0} {1}, {2}, {3}, {4} {5}",
                Direcciones, Direcciones2, Ciudad, Estado, ClavePais, CP)
            .Replace(" ,", ",")
            .Replace(",,,", ",")
            .Replace(",,", ",")
            .Replace("  ", " ").Trim(',').Trim();
        #endregion

        #region Constructors
        public Direccion() : base() { }
        public Direccion(int id) : base(id) { }
        public Direccion(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_direcciones";
            objName = "Dirección";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(direccion, direccion2, cp, ciudad, estado, pais, clave_pais, telefono, correo, nombre_empresa, contacto) 
                VALUES(@direccion, @direccion2, @cp, @ciudad, @estado, @pais, @clave_pais, @telefono, @correo, @nombre_empresa, @contacto)";
            sqlUpdate = "UPDATE " + tblName + @" SET direccion=@direccion, direccion2=@direccion2, cp=@cp, ciudad=@ciudad, estado=@estado,
                    pais=@pais, clave_pais=@clave_pais, telefono=@telefono, correo=@correo, nombre_empresa=@nombre_empresa, contacto=@contacto
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _direccion = null;
            _direccion2 = null;
            _cp = null;
            _ciudad = null;
            _estado = null;
            _pais = null;
            _clave_pais = null;
            _telefono = null;
            _correo = null;
            _nombre_empresa = null;
            _contacto = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("direccion", _direccion);
            record.AddColumn("direccion2", _direccion2);
            record.AddColumn("cp", _cp);
            record.AddColumn("ciudad", _ciudad);
            record.AddColumn("estado", _estado);
            record.AddColumn("pais", _pais);
            record.AddColumn("clave_pais", _clave_pais);
            record.AddColumn("telefono", _telefono);
            record.AddColumn("correo", _correo);
            record.AddColumn("nombre_empresa", _nombre_empresa);
            record.AddColumn("contacto", _contacto);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "direccion": _direccion = field.ValueString(); break;
                    case "direccion2": _direccion2 = field.ValueString(); break;
                    case "cp": _cp = field.ValueString(); break;
                    case "ciudad": _ciudad = field.ValueString(); break;
                    case "estado": _estado = field.ValueString(); break;
                    case "pais": _pais = field.ValueString(); break;
                    case "clave_pais": _clave_pais = field.ValueString(); break;
                    case "telefono": _telefono = field.ValueString(); break;
                    case "correo": _correo = field.ValueString(); break;
                    case "nombre_empresa": _nombre_empresa = field.ValueString(); break;
                    case "contacto": _contacto = field.ValueString(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            Direccion obj = new Direccion();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        internal string TblName => tblName;
        #endregion

        #region Public Methods
        public static List<Direccion> GetList(bool addEmpty = false)
        {
            string sql;
            Direccion item;
            List<Direccion> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Direccion>();
            sql = @"SELECT * FROM " + new Direccion().tblName;
            try
            {
                asTable = ASDatabase.FillTable(sql);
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
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Direccion().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
