using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class UnidadMedida : ASEObject
    {
        #region Private Fields
        private int _empresa_id;
        private string _nombre;
        private string _abreviacion;
        private string _cat_claveunidad;

        private Empresa _empresa;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value;
        }
        public string Abreviacion
        {
            get => _abreviacion;
            set => _abreviacion = value;
        }
        public string CatClaveUnidad
        {
            get { return _cat_claveunidad; }
            set { _cat_claveunidad = value; }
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
        #endregion

        #region Constructors
        public UnidadMedida() : base() { }
        public UnidadMedida(int id) : base(id) { }
        public UnidadMedida(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_unidades_medida";
            objName = "UnidadMedida";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(empresa_id, nombre, abreviacion, cat_claveunidad) VALUES (@empresa_id, @nombre, @abreviacion, @cat_claveunidad)";
            sqlUpdate = "UPDATE " + tblName + " SET nombre=@nombre, abreviacion=@abreviacion, cat_claveunidad=@cat_claveunidad WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _nombre = null;
            _abreviacion = null;
            _cat_claveunidad = null;

            _empresa = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("nombre", _nombre);
            record.AddColumn("abreviacion", _abreviacion);
            record.AddColumn("cat_claveunidad", _cat_claveunidad);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "nombre": _nombre = field.ValueString(); break;
                    case "abreviacion": _abreviacion = field.ValueString(); break;
                    case "cat_claveunidad": _cat_claveunidad = field.ValueString(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            // Validar que no se repita el nombre ni abreviacion
            ValidateNotDuplicated(_empresa_id, _nombre, _abreviacion, id);

            return true;
        }

        public static void Delete(int id)
        {
            UnidadMedida obj = new UnidadMedida();

            // Poner null en productos que usan unidad de medida que se va a borrar
            Producto.SetUnidadMedidaNull(id);

            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        private static void ValidateNotDuplicated(int empresaId, string nombre, string abreviacion, int? id = null)
        {
            UnidadMedida unidadMedida;

            unidadMedida = UnidadMedida.GetList(empresaId).Where(um => um.Nombre?.Trim().ToLower() == nombre?.Trim().ToLower() ||
                um.Abreviacion?.Trim().ToLower() == abreviacion?.Trim().ToLower()).FirstOrDefault();
            if (unidadMedida != null && unidadMedida.ID != id)
                throw new ASSafeMessageException("Nombre o abreviación de unidad de medida ya existe");
        }
        #endregion

        #region Public Methods
        public static List<UnidadMedida> GetList(int empresaId, bool addEmpty = false)
        {
            string sql;
            UnidadMedida item;
            List<UnidadMedida> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<UnidadMedida>();
            sql = @"SELECT * FROM " + new UnidadMedida().tblName + " WHERE empresa_id=@empresa_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new UnidadMedida());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new UnidadMedida();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new UnidadMedida().objName + " list");
            }

            return itemList;
        }
        public static UnidadMedida GetUnidadMedidaByID(int empresaId, int id) => GetList(empresaId).FirstOrDefault(um => um.id == id);
        public static UnidadMedida GetUnidadMedidaByAbreviacion(int empresaId, string abreviacion) => GetList(empresaId).FirstOrDefault(um => um.Abreviacion == abreviacion);
        public static UnidadMedida GetUnidadMedidaByClaveUnidad(int empresaId, string claveunidad) => GetList(empresaId).FirstOrDefault(um => um.CatClaveUnidad == claveunidad);

        #endregion
    }
}
