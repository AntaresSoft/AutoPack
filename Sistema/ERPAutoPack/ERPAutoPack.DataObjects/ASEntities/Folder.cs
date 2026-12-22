using AntaresSoft;
using AntaresSoft.ASEntities;
using AntaresSoft.ASWebFrameworkLib;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Folder : ASEObject
    {
        #region Private Fields
        private string _nombre;

        private List<Archivo> _archivos;
        private bool _archivosLoaded = false;
        #endregion

        #region Public Properties
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        public List<Archivo> Archivos
        {
            get
            {
                GetArchivos();
                return _archivos;
            }
        }
        #endregion

        #region Constructors
        public Folder() : base() { }
        public Folder(int id) : base(id) { }
        public Folder(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_folders";
            objName = "Folder";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(nombre) VALUES (@nombre)";
            sqlUpdate = "";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _nombre = null;

            _archivos = new List<Archivo>();
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("nombre", _nombre);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "nombre": _nombre = field.ValueString(); break;
                    default: break;
                }
            }
        }
        #endregion

        #region Private Methods
        private void GetArchivos()
        {
            if (!_archivosLoaded)
                _archivos = Archivo.GetList(ID);

            _archivosLoaded = true;
        }
        #endregion

        #region Public Methods
        public static Archivo GetArchivoByNombre(int folder_id, string fileName)
        {
            Folder folder;

            folder = new Folder(folder_id);
            if (folder != null && folder.ID != -1)
                return folder.Archivos.Where(a => a.Nombre == fileName).FirstOrDefault();

            return null;
        }
        public Archivo AgregarArchivo(string path)
        {
            Archivo archivo;

            archivo = new Archivo();
            archivo.FolderID = ID;
            archivo.Nombre = System.IO.Path.GetFileName(path);
            archivo.Path = path;
            if (FrameworkUtilities.ValidateImageExtension(archivo.Nombre))
            {
                archivo.Imagen = true;
                archivo.Tipo = "Imagen";
            }
            else if (archivo.Nombre.Contains(".pdf"))
                archivo.Tipo = "PDF";
            else if (!string.IsNullOrWhiteSpace(System.IO.Path.GetExtension(archivo.Nombre)))
                archivo.Tipo = System.IO.Path.GetExtension(archivo.Nombre).Remove(0, 1).ToUpper();
            archivo.Save();

            _archivos.Add(archivo);

            return archivo;
        }
        public static int GetCountArchivos(int folderId)
        {
            int count;

            count = 0;
            try
            {
                count = Archivo.GetList(folderId).Count();
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al obtener conteo de archivos");
            }

            return count;
        }
        public bool ContieneArchivo(string fileName)
        {
            return Archivos.Exists(a => a.Nombre == fileName);
        }
        #endregion
    }
}
