using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ObjectTemplate : ASEObject
    {
        #region Private Fields
        #endregion

        #region Public Properties
        #endregion

        #region Constructors
        public ObjectTemplate() : base() { }
        public ObjectTemplate(int id) : base(id) { }
        public ObjectTemplate(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "";
            objName = "";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(...) VALUES (...)";
            sqlUpdate = "UPDATE " + tblName + " SET ... WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            //record.AddColumn("field_name", field_name);

            throw new NotImplementedException();
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    //case "field_name": field_name = field.ValueInt32(); break;
                    default: break;
                }
            }

            throw new NotImplementedException();
        }

        public static void Delete(int id)
        {
            ObjectTemplate obj = new ObjectTemplate();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<ObjectTemplate> GetList(bool addEmpty = false)
        {
            string sql;
            ObjectTemplate item;
            List<ObjectTemplate> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ObjectTemplate>();
            sql = @"SELECT * FROM " + new ObjectTemplate().tblName;
            try
            {
                asTable = ASDatabase.FillTable(sql);
                if (addEmpty)
                    itemList.Add(new ObjectTemplate());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ObjectTemplate();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ObjectTemplate().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
