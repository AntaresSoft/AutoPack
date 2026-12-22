using AntaresSoft;
using AntaresSoft.ASEntities;
using AntaresSoft.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Localidad : ASEObject, ILocalidad
    {
        #region Private Fields
        private bool _borrado;
        private int _almacen_id;
        private string _nombre;
        private string _codigo;

        private Almacen _almacen;
        #endregion

        #region Public Properties
        public bool Borrado
        {
            get => _borrado;
        }
        public int AlmacenID
        {
            get => _almacen_id;
            set => _almacen_id = value;
        }
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value;
        }
        public string Codigo
        {
            get => _codigo;
            set => _codigo = value;
        }

        public Almacen Almacen
        {
            get
            {
                if (_almacen == null)
                    _almacen = new Almacen();
                if (_almacen_id != -1 && _almacen.NotSet)
                    _almacen.Read(_almacen_id);
                return _almacen;
            }
        }
        #endregion

        #region Constructors
        public Localidad() : base() { }
        public Localidad(int id) : base(id) { }
        public Localidad(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_localidades";
            objName = "Localidad";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(almacen_id, nombre, codigo) VALUES (@almacen_id, @nombre, @codigo)";
            sqlUpdate = "UPDATE " + tblName + " SET nombre=@nombre, codigo=@codigo WHERE id=@id";
            sqlDelete = "UPDATE " + tblName + " SET borrado=1 WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _borrado = false;
            _almacen_id = -1;
            _nombre = null;
            _codigo = null;

            _almacen = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("almacen_id", _almacen_id);
            record.AddColumn("nombre", _nombre);
            record.AddColumn("codigo", _codigo);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "borrado": _borrado = field.ValueBoolean(); break;
                    case "almacen_id": _almacen_id = field.ValueInt32(); break;
                    case "nombre": _nombre = field.ValueString(); break;
                    case "codigo": _codigo = field.ValueString(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            // Validar que no se repita
            ValidateNotDuplicated(_almacen_id, _nombre, _codigo, id);

            return true;
        }

        public static void Delete(int id)
        {
            Localidad obj = new Localidad(id);

            obj.sqlDelete = "DELETE FROM " + obj.tblName + " WHERE id=@id";
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        internal string TblName => tblName;
        private static void ValidateNotDuplicated(int almacenId, string nombre, string codigo, int? id = null)
        {
            Localidad localidad;

            localidad = Localidad.GetListByAlmacen(almacenId).Where(c => c.Nombre?.Trim().ToLower() == nombre?.Trim().ToLower()).FirstOrDefault();
            if (localidad != null && localidad.ID != id)
                throw new ASSafeMessageException("Nombre de localidad ya existe para el almacén seleccionado");

            if (!string.IsNullOrWhiteSpace(codigo))
            {
                localidad = Localidad.GetList().Where(c => c.Codigo?.Trim().ToLower() == codigo?.Trim().ToLower()).FirstOrDefault();
                if (localidad != null && localidad.ID != id)
                    throw new ASSafeMessageException("Código de localidad ya existe");
            }
        }
        #endregion

        #region Public Methods
        public static List<Localidad> GetList(bool addEmpty = false)
        {
            string sql;
            Localidad item;
            List<Localidad> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Localidad>();
            sql = @"SELECT * FROM " + new Localidad().tblName + " WHERE borrado=0";
            try
            {
                asTable = ASDatabase.FillTable(sql);
                if (addEmpty)
                    itemList.Add(new Localidad());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Localidad();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Localidad().objName + " list");
            }

            return itemList;
        }
        public static List<Localidad> GetListByAlmacen(int almacenId, bool addEmpty = false)
        {
            string sql;
            Localidad item;
            List<Localidad> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Localidad>();
            sql = @"SELECT * FROM " + new Localidad().tblName + " WHERE borrado=0 AND almacen_id=@almacen_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("almacen_id", almacenId));
                if (addEmpty)
                    itemList.Add(new Localidad());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Localidad();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Localidad().objName + " list by Almacen");
            }

            return itemList;
        }
        public static Localidad GetByCodigo(int almacenId, string codigo)
        {
            Localidad localidad;
            ASDatabase.ASDBRecord record;

            localidad = new Localidad();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Localidad().tblName + " WHERE codigo=@codigo AND borrado=0",
                    ASDatabase.ASDBParameter.CreateParameter("codigo", codigo));

                if (record != null)
                    localidad.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar localidad por código.", e);
            }

            return localidad;
        }
        #endregion

        #region Implement ILocalidad
        IAlmacen ILocalidad.Almacen => Almacen;
        #endregion
    }
}
