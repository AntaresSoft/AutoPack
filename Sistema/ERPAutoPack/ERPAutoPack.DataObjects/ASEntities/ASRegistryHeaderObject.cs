using AntaresSoft;
using AntaresSoft.ASEntities;
using System;

namespace ERPAutoPack.DataObjects.ASEntities
{
    [Serializable]
    public abstract class ASRegistryHeaderObject : ASEObject
    {
        #region Private Fields
        private int _registry_header_id;
        private bool _borrado;

        protected RegistryHeader _registryHeader;

        private bool Adding;
        protected bool IgnoreLogRegistryHeader;
        #endregion

        #region Public Properties
        abstract public string RegistryHeaderObjRef { get; }

        public int RegistryHeaderID => _registry_header_id;
        public bool Borrado => _borrado;

        public RegistryHeader RegistryHeader
        {
            get
            {
                if (_registryHeader == null)
                    _registryHeader = new RegistryHeader();
                if (_registry_header_id != -1 && _registryHeader.ID == -1)
                    _registryHeader.Read(_registry_header_id);
                return _registryHeader;
            }
        }
        #endregion

        #region Constructors
        public ASRegistryHeaderObject() : base() { }
        public ASRegistryHeaderObject(int id) : base(id) { }
        public ASRegistryHeaderObject(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            sqlDelete = "UPDATE " + tblName + " SET borrado=1 WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _registry_header_id = -1;
            _borrado = false;

            _registryHeader = new RegistryHeader();

            Adding = false;
            IgnoreLogRegistryHeader = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("registry_header_id", _registry_header_id, -1);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "registry_header_id": _registry_header_id = field.ValueInt32(-1); break;
                    case "borrado": _borrado = field.ValueBoolean(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            SetRegistryHeaderID();

            if (IsNew)
                Adding = true;
            else if (!IgnoreLogRegistryHeader)
                RegistryHeader.Modified(tblName, ID, objName, RegistryHeaderObjRef);

            return base.BeforeSave();
        }

        protected override void AfterSave()
        {
            if (Adding && !IgnoreLogRegistryHeader)
                RegistryHeader.Added(tblName, ID, objName, RegistryHeaderObjRef);

            base.AfterSave();
        }
        #endregion

        #region Private Methods
        private void SetRegistryHeaderID()
        {
            if (_registry_header_id == -1)
            {
                _registry_header_id = RegistryHeader.CreateNew().ID;
                if (!IsNew)
                    ASDatabase.ExecuteNonQuery("UPDATE " + tblName + " SET registry_header_id=@registry_header_id WHERE id=@id",
                    ASDatabase.ASDBParameter.CreateParameter("registry_header_id", _registry_header_id),
                    ASDatabase.ASDBParameter.CreateParameter("id", id));
            }

        }
        #endregion

        #region Public Methods
        public void Delete()
        {
            BeforeDelete();

            Delete(ID, sqlDelete, objName);
            SetRegistryHeaderID();
            if (!IgnoreLogRegistryHeader)
                RegistryHeader.Deleted(tblName, ID, objName, RegistryHeaderObjRef);

            AfterDelete();
        }

        public void AddRegistryHeaderLog(string descripcion)
        {
            RegistryHeader.LogMessage(descripcion, tblName, ID, objName, RegistryHeaderObjRef);
        }
        #endregion

        #region Virtual Methods
        protected virtual void BeforeDelete() { }
        protected virtual void AfterDelete() { }
        #endregion
    }
}
