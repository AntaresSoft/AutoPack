using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class CorreoDefinido : ASEObject
    {
        #region Private Fields
        private string _nombre;
        private string _sub_categoria;
        private int _lista_distribucion_id;
        private string _subject;
        private string _mensaje;

        private ListaDistribucion _listaDistribucion;
        #endregion

        #region Public Properties
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value;
        }
        public string SubCategoria
        {
            get => _sub_categoria;
            set => _sub_categoria = value;
        }
        public int ListaDistribucionID
        {
            get => _lista_distribucion_id;
            set => _lista_distribucion_id = value;
        }
        public string Subject
        {
            get => _subject;
            set => _subject = value;
        }
        public string Mensaje
        {
            get => _mensaje;
            set => _mensaje = value;
        }

        public ListaDistribucion ListaDistribucion
        {
            get
            {
                if (_listaDistribucion == null)
                    _listaDistribucion = new ListaDistribucion();
                if (_lista_distribucion_id != -1 && _listaDistribucion.ID == -1)
                    _listaDistribucion.Read(_lista_distribucion_id);
                return _listaDistribucion;
            }
        }
        #endregion

        #region Constructors
        public CorreoDefinido() : base() { }
        public CorreoDefinido(int id) : base(id) { }
        public CorreoDefinido(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_correos_definidos";
            objName = "CorreoDefinido";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(nombre, sub_categoria, lista_distribucion_id, subject, mensaje) 
                VALUES (@nombre, @sub_categoria, @lista_distribucion_id, @subject, @mensaje)";
            sqlUpdate = "UPDATE " + tblName + @"
                SET nombre=@nombre, sub_categoria=@sub_categoria, lista_distribucion_id=@lista_distribucion_id, subject=@subject, mensaje=@mensaje
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _nombre = null;
            _sub_categoria = null;
            _lista_distribucion_id = -1;
            _subject = null;
            _mensaje = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("nombre", _nombre);
            record.AddColumn("sub_categoria", _sub_categoria);
            record.AddColumn("lista_distribucion_id", _lista_distribucion_id);
            record.AddColumn("subject", _subject);
            record.AddColumn("mensaje", _mensaje);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "nombre": _nombre = field.ValueString(); break;
                    case "sub_categoria": _sub_categoria = field.ValueString(); break;
                    case "lista_distribucion_id": _lista_distribucion_id = field.ValueInt32(); break;
                    case "subject": _subject = field.ValueString(); break;
                    case "mensaje": _mensaje = field.ValueString(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            CorreoDefinido obj = new CorreoDefinido();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<CorreoDefinido> GetList(bool addEmpty = false)
        {
            string sql;
            CorreoDefinido item;
            List<CorreoDefinido> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<CorreoDefinido>();
            sql = @"SELECT * FROM " + new CorreoDefinido().tblName;
            try
            {
                asTable = ASDatabase.FillTable(sql);
                if (addEmpty)
                    itemList.Add(new CorreoDefinido());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new CorreoDefinido();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new CorreoDefinido().objName + " list");
            }

            return itemList;
        }
        public static CorreoDefinido GetByNombre(string nombre) => GetList().FirstOrDefault(cd => cd.Nombre == nombre && cd.SubCategoria == null);
        public static CorreoDefinido GetBySubcategoria(string nombre, string subCategoria) => GetList().FirstOrDefault(cd => cd.Nombre == nombre && cd.SubCategoria == subCategoria);
        #endregion
    }
}
