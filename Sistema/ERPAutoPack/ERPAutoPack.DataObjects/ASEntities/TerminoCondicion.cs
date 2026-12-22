using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class TerminoCondicion : ASEObject
    {
        #region Private Fields
        protected int _empresa_id;
        private string _area;
        protected int _sort;
        protected string _descripcion;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public string Area
        {
            get => _area;
            set => _area = value;
        }
        public int Sort
        {
            get => _sort;
            set => _sort = value;
        }
        public string Descripcion
        {
            get => _descripcion;
            set => _descripcion = value.Trim().Trim('\n');
        }
        #endregion

        #region Constructors
        public TerminoCondicion() : base() { }
        public TerminoCondicion(int id) : base(id) { }
        public TerminoCondicion(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_terminos_condiciones";
            objName = "TerminoCondición";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(empresa_id, area, sort, descripcion) VALUES (@empresa_id, @area, @sort, @descripcion)";
            sqlUpdate = "UPDATE " + tblName + " SET area=@area, sort=@sort, descripcion=@descripcion WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _area = null;
            _sort = 0;
            _descripcion = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("area", _area);
            record.AddColumn("sort", _sort);
            record.AddColumn("descripcion", _descripcion);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "area": _area = field.ValueString(); break;
                    case "sort": _sort = field.ValueInt32(); break;
                    case "descripcion": _descripcion = field.ValueString(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            if (IsNew)
                _sort = GetSigSort(_empresa_id, _area);
            return true;
        }

        public void Delete()
        {
            Delete(ID, sqlDelete, objName);
            SortTerminosCondiciones();
        }
        #endregion

        #region Private Methods
        private static int GetSigSort(int empresa_id, string area)
        {
            List<TerminoCondicion> terminosCondiciones;

            terminosCondiciones = GetList(empresa_id).Where(tc => tc.Area == area).ToList();
            if (terminosCondiciones.Count == 0)
                return 10;
            else
                return terminosCondiciones.Max(cm => cm.Sort) + 10;
        }
        private static void SortTerminosCondiciones(int empresa_id, string area)
        {
            int nvo_orden;
            List<TerminoCondicion> terminosCondiciones;

            terminosCondiciones = GetList(empresa_id).Where(tc => tc.Area == area).OrderBy(d => d.Sort).ToList();
            nvo_orden = 10;
            foreach (TerminoCondicion terminoCondicion in terminosCondiciones)
            {
                terminoCondicion.Sort = nvo_orden;
                terminoCondicion.Save();
                nvo_orden += 10;
            }
        }
        #endregion

        #region Public Methods
        public static List<TerminoCondicion> GetList(int empresaId, bool addEmpty = false)
        {
            string sql;
            TerminoCondicion item;
            List<TerminoCondicion> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<TerminoCondicion>();
            sql = @"SELECT * FROM " + new TerminoCondicion().tblName + " WHERE empresa_id=@empresa_id ORDER BY area, sort";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new TerminoCondicion());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new TerminoCondicion();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new TerminoCondicion().objName + " list");
            }

            return itemList;
        }

        public void SubirOrden()
        {
            _sort -= 15;
            Save();
            SortTerminosCondiciones();
        }
        public void BajarOrden()
        {
            _sort += 15;
            Save();
            SortTerminosCondiciones();
        }
        public void IntercambiarOrden(TerminoCondicion terminoCondicionDestino)
        {
            int orden_tmp;

            orden_tmp = _sort;
            _sort = terminoCondicionDestino._sort;
            terminoCondicionDestino._sort = orden_tmp;
            Save();
            terminoCondicionDestino.Save();
        }
        public virtual void SortTerminosCondiciones() => SortTerminosCondiciones(_empresa_id, _area);
        #endregion
    }
}
