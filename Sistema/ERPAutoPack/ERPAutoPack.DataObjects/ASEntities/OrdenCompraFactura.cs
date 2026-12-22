using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class OrdenCompraFactura : ASEObject
    {
        #region Private Fields
        private int _orden_compra_id;
        private string _factura_numero;
        private double _total;

        private OrdenCompra _ordenCompra;
        #endregion

        #region Public Properties
        public int OrdenCompraID
        {
            get => _orden_compra_id;
            set => _orden_compra_id = value;
        }
        public string FacturaNumero
        {
            get => _factura_numero?.Trim();
            set => _factura_numero = value?.Trim();
        }
        public double Total
        {
            get => _total;
            set => _total = value;
        }

        public OrdenCompra OrdenCompra
        {
            get
            {
                if (_ordenCompra == null)
                    _ordenCompra = new OrdenCompra();
                if (_orden_compra_id != -1 && _ordenCompra.NotSet)
                    _ordenCompra.Read(_orden_compra_id);
                return _ordenCompra;
            }
        }
        #endregion

        #region Constructors
        public OrdenCompraFactura() : base() { }
        public OrdenCompraFactura(int id) : base(id) { }
        public OrdenCompraFactura(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_orden_compra_facturas";
            objName = "OrdenCompraFactura";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(orden_compra_id, factura_numero, total) VALUES (@orden_compra_id, @factura_numero, @total)";
            sqlUpdate = "UPDATE " + tblName + " SET factura_numero=@factura_numero, total=@total WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _orden_compra_id = -1;
            _factura_numero = null;
            _total = 0;

            _ordenCompra = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("orden_compra_id", _orden_compra_id);
            record.AddColumn("factura_numero", _factura_numero);
            record.AddColumn("total", _total);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "orden_compra_id": _orden_compra_id = field.ValueInt32(); break;
                    case "factura_numero": _factura_numero = field.ValueString(); break;
                    case "total": _total = field.ValueDouble(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            OrdenCompraFactura obj = new OrdenCompraFactura(id);
            obj.OrdenCompra.BorrarFactura(id);
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<OrdenCompraFactura> GetListByOrdenCompraID(int ordenCompraId)
        {
            string sql;
            OrdenCompraFactura item;
            List<OrdenCompraFactura> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<OrdenCompraFactura>();
            sql = @"SELECT * FROM " + new OrdenCompraFactura().tblName + " WHERE orden_compra_id=@orden_compra_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("orden_compra_id", ordenCompraId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new OrdenCompraFactura();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new OrdenCompraFactura().objName + " list");
            }

            return itemList;
        }
        public static List<OrdenCompraFactura> GetListAll(int empresaId)
        {
            string sql;
            OrdenCompraFactura item;
            List<OrdenCompraFactura> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<OrdenCompraFactura>();
            sql = string.Format("SELECT ocf.* FROM {0} ocf INNER JOIN {1} oc ON ocf.orden_compra_id=oc.id WHERE empresa_id=@empresa_id",
                new OrdenCompraFactura().tblName,
                OrdenCompra.TblName);
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new OrdenCompraFactura();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new OrdenCompraFactura().objName + " list all");
            }

            return itemList;
        }
        #endregion
    }
}
