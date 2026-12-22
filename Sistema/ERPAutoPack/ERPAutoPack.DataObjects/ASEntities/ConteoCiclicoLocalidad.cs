using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ConteoCiclicoLocalidad : ASEObject
    {
        #region Private Fields
        private int _conteo_ciclico_id;
        private int _almacen_id;
        private int _localidad_id;
        private string _localidad_codigo;

        private ConteoCiclico _conteoCiclico;
        private Almacen _almacen;
        private Localidad _localidad;
        #endregion

        #region Public Properties
        public int ConteoCiclicoID
        {
            get => _conteo_ciclico_id;
            set => _conteo_ciclico_id = value;
        }
        public int AlmacenID
        {
            get => _almacen_id;
            set => _almacen_id = value;
        }
        public int LocalidadID
        {
            get => _localidad_id;
            set => _localidad_id = value;
        }
        public string LocalidadCodigo
        {
            get => string.IsNullOrEmpty(_localidad_codigo) ? Localidad.Codigo : _localidad_codigo;
            private set => _localidad_codigo = value;
        }

        public ConteoCiclico ConteoCiclico
        {
            get
            {
                if (_conteoCiclico == null)
                    _conteoCiclico = new ConteoCiclico();
                if (_conteo_ciclico_id != -1 && _conteoCiclico.NotSet)
                    _conteoCiclico.Read(_conteo_ciclico_id);
                return _conteoCiclico;
            }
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
        public Localidad Localidad
        {
            get
            {
                if (_localidad == null)
                    _localidad = new Localidad();
                if (_localidad_id != -1 && _localidad.NotSet)
                    _localidad.Read(_localidad_id);
                return _localidad;
            }
        }
        #endregion

        #region Constructors
        public ConteoCiclicoLocalidad() : base() { }
        public ConteoCiclicoLocalidad(int id) : base(id) { }
        public ConteoCiclicoLocalidad(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_conteo_ciclico_localidades";
            objName = "ConteoCiclicoLocaliad";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(conteo_ciclico_id, almacen_id, localidad_id) VALUES (@conteo_ciclico_id, @almacen_id, @localidad_id)";
            sqlUpdate = "UPDATE " + tblName + " SET almacen_id=@almacen_id, localidad_id=@localidad_id WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _conteo_ciclico_id = -1;
            _almacen_id = -1;
            _localidad_id = -1;
            _localidad_codigo = null;

            _conteoCiclico = null;
            _almacen = null;
            _localidad = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("conteo_ciclico_id", _conteo_ciclico_id);
            record.AddColumn("almacen_id", _almacen_id);
            record.AddColumn("localidad_id", _localidad_id, -1);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "conteo_ciclico_id": _conteo_ciclico_id = field.ValueInt32(); break;
                    case "almacen_id": _almacen_id = field.ValueInt32(); break;
                    case "localidad_id": _localidad_id = field.ValueInt32(-1); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ConteoCiclicoLocalidad obj = new ConteoCiclicoLocalidad();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        internal string TblName => tblName;
        #endregion

        #region Public Methods
        public static List<ConteoCiclicoLocalidad> GetListByConteoCiclicoID(int conteoCiclicoId)
        {
            string sql;
            ConteoCiclicoLocalidad item;
            List<ConteoCiclicoLocalidad> itemList;
            ASDatabase.ASDBTable asTable;
            Dictionary<int, string> localidades;

            itemList = new List<ConteoCiclicoLocalidad>();
            sql = @"SELECT * FROM " + new ConteoCiclicoLocalidad().tblName + " WHERE conteo_ciclico_id=@conteo_ciclico_id";
            try
            {
                localidades = Localidad.GetList().ToDictionary(loc => loc.ID, loc => loc.Codigo);

                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("conteo_ciclico_id", conteoCiclicoId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ConteoCiclicoLocalidad();
                    item.Fill(record);
                    item.LocalidadCodigo = localidades.ContainsKey(item.LocalidadID) ? localidades[item.LocalidadID] : null;
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ConteoCiclicoLocalidad().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
