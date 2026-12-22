using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class CatClaveProdServDB : ASEObject
    {
        #region Enumerators
        public enum TipoCatClaveProdServ { General, Division, Clase };
        #endregion

        #region Private Fields
        protected string _clave;
        protected string _descripcion;
        private int _incluir_iva;
        private int _incluir_ieps;
        protected string _tipo;
        protected string _division;
        protected string _clase;
        protected bool _mostrar;
        private bool _estimulo;
        protected string _palabras_similares;
        #endregion

        #region Public Properties
        public string Clave
        {
            get => _clave;
        }
        public string Descripcion
        {
            get => _descripcion;
        }
        public int IncluirIVA
        {
            get => _incluir_iva;
        }
        public int IncluirIEPS
        {
            get => _incluir_ieps;
        }
        public string Tipo
        {
            get => _tipo;
        }
        public string Division
        {
            get => _division;
        }
        public string Clase
        {
            get => _clase;
        }
        public bool Mostrar
        {
            get => _mostrar;
        }
        public bool Estimulo
        {
            get => _estimulo;
        }
        public string PalabrasSimilares
        {
            get => _palabras_similares;
        }
        #endregion

        #region Constructors
        public CatClaveProdServDB() : base() { }
        public CatClaveProdServDB(int id) : base(id) { }
        public CatClaveProdServDB(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_cat_claveprodserv";
            objName = "ClaveProdServ";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "";
            sqlUpdate = "";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _clave = null;
            _descripcion = null;
            _incluir_iva = 0;
            _incluir_ieps = 0;
            _tipo = null;
            _division = null;
            _clase = null;
            _mostrar = true;
            _estimulo = false;
            _palabras_similares = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            throw new ASException(String.Format("Este método no puede ser utilizado con este objeto: {0}", objName));
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "clave": _clave = field.ValueString(); break;
                    case "descripcion": _descripcion = field.ValueString(); break;
                    case "incluir_iva": _incluir_iva = field.ValueInt32(); break;
                    case "incluir_ieps": _incluir_ieps = field.ValueInt32(); break;
                    case "tipo": _tipo = field.ValueString(); break;
                    case "division": _division = field.ValueString(); break;
                    case "clase": _clase = field.ValueString(); break;
                    case "mostrar": _mostrar = field.ValueBoolean(); break;
                    case "estimulo": _estimulo = field.ValueBoolean(); break;
                    case "palabras_similares": _palabras_similares = field.ValueString(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            CatClaveProdServDB obj = new CatClaveProdServDB();
            throw new ASException(String.Format("Este método no puede ser utilizado con este objeto: {0}", obj.objName));
        }
        #endregion

        #region Private Methods
        private static List<CatClaveProdServDB> GetCatalogo(List<CatClaveProdServDB> productos, TipoCatClaveProdServ tipo = TipoCatClaveProdServ.General, string valor = null, bool agregarVacio = false)
        {
            switch (tipo)
            {
                case TipoCatClaveProdServ.Division:
                    productos = productos.FindAll(p => p.Tipo == valor && !p.Mostrar).OrderBy(p => p.Division).ToList();
                    break;
                case TipoCatClaveProdServ.Clase:
                    productos = productos.FindAll(p => p.Division == valor && p.Clave.EndsWith("00") && p.Mostrar).OrderBy(p => p.Clase).ToList();
                    break;
            }

            return productos;
        }
        #endregion

        #region Public Methods
        public static List<CatClaveProdServDB> GetList(bool addEmpty = false)
        {
            string sql;
            CatClaveProdServDB item;
            List<CatClaveProdServDB> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<CatClaveProdServDB>();
            sql = @"SELECT * FROM " + new CatClaveProdServDB().tblName;
            try
            {
                asTable = ASDatabase.FillTable(sql);
                if (addEmpty)
                    itemList.Add(new CatClaveProdServDB());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new CatClaveProdServDB();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new CatClaveProdServDB().objName + " list");
            }

            return itemList;
        }
        public static List<CatClaveProdServDB> GetList(TipoCatClaveProdServ tipo, string valor = null, bool addEmpty = false)
        {
            List<CatClaveProdServDB> productos;

            productos = GetList(addEmpty);
            return GetCatalogo(productos, tipo, valor, addEmpty);
        }
        public static ListDictionary GetListaTipo()
        {
            ListDictionary listaTipos;

            listaTipos = new ListDictionary();
            listaTipos.Add("Todos", "00");
            listaTipos.Add("Materias primas, químicos, papel y combustibles", "01");
            listaTipos.Add("Herramientas y equipos industriales", "02");
            listaTipos.Add("Suministros y componentes", "03");
            listaTipos.Add("Suministros y equipos de construcción, edificaciones y transportes", "04");
            listaTipos.Add("Productos farmacéuticos, suministros y equipos de laboratorio y médicos", "05");
            listaTipos.Add("Suministros y equipos de servicios, limpieza y comida", "06");
            listaTipos.Add("Suministros y equipos tecnológicos, de comunicaciones y de negocios", "07");
            listaTipos.Add("Suministros y equipos de defensa y seguridad", "08");
            listaTipos.Add("Suministros y equipos de consumo, domésticos y personales", "09");
            listaTipos.Add("Servicios", "10");
            listaTipos.Add("Bienes Inmuebles", "11");

            return listaTipos;
        }
        public static ListDictionary GetListaDivision(string division)
        {
            ListDictionary listaDivisiones;
            List<CatClaveProdServDB> productos;

            productos = GetList(TipoCatClaveProdServ.Division, division).OrderBy(p => p.Division).ToList();
            listaDivisiones = new ListDictionary();
            listaDivisiones.Add("Todos", "00");
            foreach (CatClaveProdServDB p in productos)
                listaDivisiones.Add(p.Division + " - " + p.Descripcion, p.Division);

            return listaDivisiones;
        }
        public static ListDictionary GetListaClase(string clase)
        {
            ListDictionary listaClases;
            List<CatClaveProdServDB> productos;

            productos = GetList(TipoCatClaveProdServ.Clase, clase).OrderBy(p => p.Clase).ToList();
            listaClases = new ListDictionary();
            listaClases.Add("Todos", "000000");
            foreach (CatClaveProdServDB p in productos)
                listaClases.Add(p.Clase + " - " + p.Descripcion, p.Clase);

            return listaClases;
        }

        public static List<CatClaveProdServDB> BuscarByClave(string clave, bool addEmpty = false)
        {
            string sql;
            CatClaveProdServDB item;
            List<CatClaveProdServDB> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<CatClaveProdServDB>();
            sql = @"SELECT * FROM " + new CatClaveProdServDB().tblName + " WHERE clave LIKE @clave";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("clave", string.Format("%{0}%", clave)));
                if (addEmpty)
                    itemList.Add(new CatClaveProdServDB());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new CatClaveProdServDB();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new CatClaveProdServDB().objName + " list");
            }

            return itemList;
        }
        #endregion
    }

    // Extencion de metodo de List<CatalogoSAT> para buscar por clave o descripcion
    public static class CatClaveProdServExtensions
    {
        public static CatClaveProdServDB GetByClave(this List<CatClaveProdServDB> catalogo, string clave) => catalogo.First(c => c.Clave == clave);

        public static string GetDescripcionByClave(this List<CatClaveProdServDB> catalogo, string clave)
        {
            CatClaveProdServDB catalogoSAT;

            catalogoSAT = catalogo.GetByClave(clave);
            return catalogoSAT == null ? string.Empty : catalogoSAT.Descripcion;
        }

        public static CatClaveProdServDB GetByDescripcion(this List<CatClaveProdServDB> catalogo, string descripcion) => catalogo.First(c => c.Descripcion == descripcion);

        public static string GetClaveByDescripcion(this List<CatClaveProdServDB> catalogo, string descripcion)
        {
            CatClaveProdServDB catalogoSAT;

            catalogoSAT = catalogo.GetByDescripcion(descripcion);
            return catalogoSAT == null ? string.Empty : catalogoSAT.Clave;
        }
    }
}