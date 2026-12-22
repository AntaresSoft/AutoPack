using AntaresSoft;
using AntaresSoft.ASEntities;
using AntaresSoft.ASWebFrameworkLib;
using System;
using System.Collections.Generic;
using System.IO;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Archivo : ASEObject
    {
        #region Private Fields
        private int _folder_id;
        private DateTime _fecha;
        private string _nombre;
        private string _path;
        private string _tipo;
        private bool _imagen;

        private Folder _folder;
        #endregion

        #region Public Properties
        public int FolderID
        {
            get { return _folder_id; }
            set { _folder_id = value; }
        }
        public DateTime Fecha
        {
            get { return _fecha; }
        }
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value.Trim(); }
        }
        public string Path
        {
            get { return _path; }
            set { _path = value.Trim(); }
        }
        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }
        public bool Imagen
        {
            get { return _imagen; }
            set { _imagen = value; }
        }

        public Folder Folder
        {
            get
            {
                if (_folder_id != -1 && _folder.ID == -1)
                    _folder.Read(_folder_id);
                return _folder;
            }
        }
        #endregion

        #region Constructors
        public Archivo() : base() { }
        public Archivo(int id) : base(id) { }
        public Archivo(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_archivos";
            objName = "Archivo";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(folder_id, nombre, path, tipo, imagen) VALUES (@folder_id, @nombre, @path, @tipo, @imagen)";
            sqlUpdate = "UPDATE " + tblName + " SET nombre=@nombre, path=@path, tipo=@tipo, imagen=@imagen WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _folder_id = -1;
            _fecha = DateTime.Now;
            _nombre = null;
            _path = null;
            _tipo = null;
            _imagen = false;

            _folder = new Folder();
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("folder_id", _folder_id);
            record.AddColumn("nombre", _nombre);
            record.AddColumn("path", _path);
            record.AddColumn("tipo", _tipo);
            record.AddColumn("imagen", _imagen);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "folder_id": _folder_id = field.ValueInt32(); break;
                    case "nombre": _nombre = field.ValueString(); break;
                    case "path": _path = field.ValueString(); break;
                    case "tipo": _tipo = field.ValueString(); break;
                    case "imagen": _imagen = field.ValueBoolean(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            Archivo obj = new Archivo(id);

            try
            {
                // Borrar archivo de disco
                if (File.Exists(FrameworkUtilities.MapPath(obj.Path)))
                    File.Delete(FrameworkUtilities.MapPath(obj.Path));

                Delete(id, obj.sqlDelete, obj.objName);
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar borrar archivo");
            }
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<Archivo> GetList(int folderId)
        {
            string sql;
            Archivo item;
            List<Archivo> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Archivo>();
            sql = @"SELECT * FROM " + new Archivo().tblName + " WHERE folder_id=@folder_id";
            try
            {
                asTable = ASDatabase.FillTable(sql, ASDatabase.ASDBParameter.CreateParameter("folder_id", folderId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Archivo();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Archivo().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
