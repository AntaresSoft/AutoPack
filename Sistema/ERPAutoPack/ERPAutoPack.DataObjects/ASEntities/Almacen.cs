using AntaresSoft;
using AntaresSoft.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Almacen : ASRegistryHeaderObject, IAlmacen
    {
        #region Private Fields
        private int _empresa_id;
        private bool _activo;
        private string _nombre;
        private bool _estructurado;
        private bool _fifo;
        private bool _default_entrada;
        private bool _default_salida;

        private Empresa _empresa;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public bool Activo
        {
            get => _activo;
            set => _activo = value;
        }
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value;
        }
        public bool Estructurado
        {
            get => _estructurado;
            set => _estructurado = value;
        }
        public bool FIFO
        {
            get => _fifo;
            set => _fifo = value;
        }
        public bool DefaultEntrada
        {
            get => _default_entrada;
        }
        public bool DefaultSalida
        {
            get => _default_salida;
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

        // Implement from ASRegistryHeaderObject
        public override string RegistryHeaderObjRef => Nombre;
        #endregion

        #region Constructors
        public Almacen() : base() { }
        public Almacen(int id) : base(id) { }
        public Almacen(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_almacenes";
            objName = "Almacen";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(registry_header_id, empresa_id, nombre, estructurado, fifo) VALUES (@registry_header_id, @empresa_id, @nombre, @estructurado, @fifo)";
            sqlUpdate = "UPDATE " + tblName + @" SET activo=@activo, nombre=@nombre, estructurado=@estructurado, fifo=@fifo,
                default_entrada=@default_entrada, default_salida=@default_salida WHERE id=@id";
            base.Init();
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _activo = true;
            _nombre = null;
            _estructurado = false;
            _fifo = true;
            _default_entrada = false;
            _default_salida = false;

            _empresa = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("activo", _activo);
            record.AddColumn("nombre", _nombre);
            record.AddColumn("estructurado", _estructurado);
            record.AddColumn("fifo", _fifo);
            record.AddColumn("default_entrada", _default_entrada);
            record.AddColumn("default_salida", _default_salida);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);

            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "activo": _activo = field.ValueBoolean(); break;
                    case "nombre": _nombre = field.ValueString(); break;
                    case "estructurado": _estructurado = field.ValueBoolean(); break;
                    case "fifo": _fifo = field.ValueBoolean(); break;
                    case "default_entrada": _default_entrada = field.ValueBoolean(); break;
                    case "default_salida": _default_salida = field.ValueBoolean(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            // Validar que no se repita el nombre
            ValidateNotDuplicated(_empresa_id, _nombre, id);

            // Validar no desactivar almacen default
            if (!Activo && (DefaultEntrada || DefaultSalida))
                throw new ASSafeMessageException("Un almacén configurado como Almacen Default Entrada o Salida no puede estar inactivo");

            return base.BeforeSave();
        }

        protected override void BeforeDelete()
        {
            if (DefaultEntrada || DefaultSalida)
                throw new ASSafeMessageException("No se puede borrar un almacen configurado como Default Entrada o Default Salida");
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }
        #endregion

        #region Private Methods
        private static void ValidateNotDuplicated(int empresaId, string nombre, int? id = null)
        {
            Almacen almacen;

            almacen = GetList(empresaId, false).Where(c => c.Nombre?.Trim().ToLower() == nombre?.Trim().ToLower()).FirstOrDefault();
            if (almacen != null && almacen.ID != id)
                throw new ASSafeMessageException("Nombre de almacen ya existe");
        }
        #endregion

        #region Public Methods
        public static List<Almacen> GetList(int empresaId, bool onlyActives = true, bool addEmpty = false)
        {
            string sql;
            Almacen item;
            List<Almacen> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Almacen>();
            sql = @"SELECT * FROM " + new Almacen().tblName + " WHERE empresa_id=@empresa_id AND borrado=0";
            if (onlyActives)
                sql += " AND activo=1";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new Almacen());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Almacen();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Almacen().objName + " list");
            }

            return itemList;
        }
        public static int GetIDByNombre(int empresaId, string nombre)
        {
            Almacen almacen;
            ASDatabase.ASDBRecord record;

            almacen = new Almacen();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Almacen().tblName + " WHERE empresa_id=@empresa_id AND borrado=0 AND nombre=@nombre",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("nombre", nombre));

                if (record != null)
                    almacen.Fill(record);
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al buscar almacen por nombre");
            }

            return almacen.ID;
        }
        public static void SetAlmacenDefaultEntrada(int empresaId, int id)
        {
            Almacen almacen, prevAlmacen;

            if (id == -1)
                return;
            try
            {
                almacen = new Almacen(id);
                if (almacen != null && !almacen.NotSet)
                {
                    if (!almacen.Activo)
                        throw new ASSafeMessageException("Un almacén inactivo no puede ser configurado como Almacen Default Entrada o Salida");

                    prevAlmacen = GetAlmacenDefaultEntrada(empresaId);
                    if (prevAlmacen != null)
                    {
                        prevAlmacen._default_entrada = false;
                        prevAlmacen.Save();
                    }

                    almacen._default_entrada = true;
                    almacen.Save();
                }
            }
            catch (Exception e)
            {
                throw new ASException("Error al establecer almacén default de entrada.", e);
            }
        }
        public static void SetAlmacenDefaultSalida(int empresaId, int id)
        {
            Almacen almacen, prevAlmacen;

            if (id == -1)
                return;
            try
            {
                almacen = new Almacen(id);
                if (almacen != null && !almacen.NotSet)
                {
                    if (!almacen.Activo)
                        throw new ASSafeMessageException("Un almacén inactivo no puede ser configurado como Almacen Default Entrada o Salida");

                    prevAlmacen = GetAlmacenDefaultSalida(empresaId);
                    if (prevAlmacen != null)
                    {
                        prevAlmacen._default_salida = false;
                        prevAlmacen.Save();
                    }

                    almacen._default_salida = true;
                    almacen.Save();
                }
            }
            catch (Exception e)
            {
                throw new ASException("Error al establecer almacén default de salida.", e);
            }
        }
        public static Almacen GetAlmacenDefaultEntrada(int empresaId)
        {
            Almacen almacen;

            try
            {
                almacen = GetList(empresaId).FirstOrDefault(a => a.DefaultEntrada);
            }
            catch (Exception e)
            {
                throw new ASException("Error al obtener almacén default de entrada", e);
            }

            return almacen;
        }
        public static Almacen GetAlmacenDefaultSalida(int empresaId)
        {
            Almacen almacen;

            try
            {
                almacen = GetList(empresaId).FirstOrDefault(a => a.DefaultSalida);
            }
            catch (Exception e)
            {
                throw new ASException("Error al obtener almacén default de entrada", e);
            }

            return almacen;
        }
        #endregion
    }
}
