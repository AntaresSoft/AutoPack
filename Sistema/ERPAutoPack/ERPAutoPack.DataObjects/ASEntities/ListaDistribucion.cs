using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ListaDistribucion : ASEObject
    {
        #region Private Fields
        private string _nombre;
        private string _correos;
        #endregion

        #region Public Properties
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value;
        }
        public List<string> Correos
        {
            get => _correos.Split(';').ToList();
            set => _correos = string.Join(";", value);
        }
        public string CorreosStr => _correos;
        #endregion

        #region Constructors
        public ListaDistribucion() : base() { }
        public ListaDistribucion(int id) : base(id) { }
        public ListaDistribucion(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_listas_distribucion";
            objName = "ListaDistribución";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(nombre, correos) VALUES (@nombre, @correos)";
            sqlUpdate = "UPDATE " + tblName + " SET nombre=@nombre, correos=@correos WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("nombre", _nombre);
            record.AddColumn("correos", _correos);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "nombre": _nombre = field.ValueString(); break;
                    case "correos": _correos = field.ValueString(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            ValidateNotDuplicated(_nombre, id);
            FixCorreos();
            return true;
        }

        public static void Delete(int id)
        {
            ListaDistribucion obj = new ListaDistribucion();

            if (CorreoDefinido.GetList().Any(cd => cd.ListaDistribucionID == id))
                throw new ASSafeMessageException("Esta lista de distribución está siendo utilizada en un o mas correos definidos. No puede ser borrada");
            else
                Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        private static void ValidateNotDuplicated(string nombre, int? id = null)
        {
            ListaDistribucion listaDistribucion;

            listaDistribucion = ListaDistribucion.GetList().Where(ld => ld.Nombre?.Trim().ToLower() == nombre?.Trim().ToLower()).FirstOrDefault();
            if (listaDistribucion != null && listaDistribucion.ID != id)
                throw new ASSafeMessageException("Nombre de lista de distribución ya existe");
        }
        private void FixCorreos()
        {
            _correos = ASEmail.GetValidatedEmailAddress(_correos);
        }
        #endregion

        #region Public Methods
        public static List<ListaDistribucion> GetList(bool addEmpty = false)
        {
            string sql;
            ListaDistribucion item;
            List<ListaDistribucion> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ListaDistribucion>();
            sql = @"SELECT * FROM " + new ListaDistribucion().tblName;
            try
            {
                asTable = ASDatabase.FillTable(sql);
                if (addEmpty)
                    itemList.Add(new ListaDistribucion());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ListaDistribucion();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ListaDistribucion().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
