using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class EmpresaSatClave : ASEObject
    {
        #region Enumerators
        public enum TipoCatalogo { ProductoServicio, UnidadMedida }
        #endregion

        #region Private Fields
        private int _empresa_id;
        private string _tipo;
        private string _clave;
        private string _clave2;
        private string _descripcion;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
        }
        public TipoCatalogo Tipo
        {
            get => (TipoCatalogo)Enum.Parse(typeof(TipoCatalogo), _tipo);
        }
        public string Clave
        {
            get => _clave;
        }
        public string Clave2
        {
            get => _clave2;
        }
        public string Descripcion
        {
            get => _descripcion;
        }
        #endregion

        #region Constructors
        public EmpresaSatClave() : base() { }
        public EmpresaSatClave(int id) : base(id) { }
        public EmpresaSatClave(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_empresa_sat_claves";
            objName = "SATClave";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(empresa_id, tipo, clave, clave2) VALUES (@empresa_id, @tipo, @clave, @clave2)";
            sqlUpdate = "UPDATE " + tblName + " SET clave2=@clave2 WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _tipo = null;
            _clave = null;
            _clave2 = null;
            _descripcion = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("tipo", _tipo);
            record.AddColumn("clave", _clave);
            record.AddColumn("clave2", _clave2);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "tipo": _tipo = field.ValueString(); break;
                    case "clave": _clave = field.ValueString(); break;
                    case "clave2": _clave2 = field.ValueString(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            EmpresaSatClave obj = new EmpresaSatClave();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<EmpresaSatClave> GetListByEmpresaID(int empresaId, TipoCatalogo tipo, bool addEmpty = false)
        {
            string sql;
            EmpresaSatClave item;
            List<EmpresaSatClave> itemList;
            ASDatabase.ASDBTable asTable;
            Dictionary<string, string> sat_catalogo;

            itemList = new List<EmpresaSatClave>();
            sql = @"SELECT * FROM " + new EmpresaSatClave().tblName + " WHERE empresa_id=@empresa_id AND tipo=@tipo";
            try
            {
                if (tipo == TipoCatalogo.ProductoServicio)
                    sat_catalogo = CatClaveProdServDB.GetList(false).ToDictionary(cat => cat.Clave, cat => cat.Descripcion);
                else
                    sat_catalogo = AntaresSoft.CatalogosSAT.CatClaveUnidad.GetCatalogo(false).ToDictionary(cat => cat.Clave, cat => cat.Descripcion);

                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("tipo", tipo == TipoCatalogo.ProductoServicio ? "P" : "U"));
                if (addEmpty)
                    itemList.Add(new EmpresaSatClave());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new EmpresaSatClave();
                    item.Fill(record);
                    if (sat_catalogo.ContainsKey(item.Clave))
                        item._descripcion = sat_catalogo[item.Clave];
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new EmpresaSatClave().objName + " list");
            }

            return itemList;
        }
        public static EmpresaSatClave AgregarClave(int empresa_id, TipoCatalogo tipo, string clave)
        {
            EmpresaSatClave SatClave;

            if (!GetListByEmpresaID(empresa_id, tipo).Exists(cat => cat.Clave == clave))
            {
                SatClave = new EmpresaSatClave();
                SatClave._empresa_id = empresa_id;
                SatClave._tipo = tipo == TipoCatalogo.ProductoServicio ? "P" : "U";
                SatClave._clave = clave;
                SatClave.Save();
                return SatClave;
            }
            else
                return GetListByEmpresaID(empresa_id, tipo).Find(cat => cat.Clave == clave);
        }
        public static void SetClave2(int empresa_id, TipoCatalogo tipo, string clave, string clave2 = null)
        {
            EmpresaSatClave SatClave;

            SatClave = AgregarClave(empresa_id, tipo, clave);
            if (SatClave != null && SatClave.ID != -1 && SatClave.Clave2 != clave2)
            {
                SatClave._clave2 = clave2;
                SatClave.Save();
            }
        }
        #endregion
    }
}
