using AntaresSoft;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class _RegistryHeaderObjectTemplate : ASRegistryHeaderObject
    {
        #region Private Fields
        #endregion

        #region Public Properties


        // Implement from ASRegistryHeaderObject
        public override string RegistryHeaderObjRef => "";
        #endregion

        #region Constructors
        public _RegistryHeaderObjectTemplate() : base() { }
        public _RegistryHeaderObjectTemplate(int id) : base(id) { }
        public _RegistryHeaderObjectTemplate(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "";
            objName = "";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(registry_header_id, ...) VALUES (@registry_header_id, ...)";
            sqlUpdate = "UPDATE " + tblName + " SET ... WHERE id=@id";
            base.Init();
        }

        public override void Initialize()
        {
            base.Initialize();
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            //record.AddColumn("field_name", field_name);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);

            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    //case "field_name": field_name = field.ValueInt32(); break;
                    default: break;
                }
            }
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<_RegistryHeaderObjectTemplate> GetList(bool addEmpty = false)
        {
            string sql;
            _RegistryHeaderObjectTemplate item;
            List<_RegistryHeaderObjectTemplate> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<_RegistryHeaderObjectTemplate>();
            sql = @"SELECT * FROM " + new _RegistryHeaderObjectTemplate().tblName + " WHERE borrado=0";
            try
            {
                asTable = ASDatabase.FillTable(sql);
                if (addEmpty)
                    itemList.Add(new _RegistryHeaderObjectTemplate());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new _RegistryHeaderObjectTemplate();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new _RegistryHeaderObjectTemplate().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
