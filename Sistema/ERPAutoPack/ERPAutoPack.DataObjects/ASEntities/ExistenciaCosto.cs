using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ExistenciaCosto : ASEObject
    {
        #region Private Fields
        private int _existencia_id;
        private DateTime _fecha;
        private double _costo;
        private int _moneda_id;
        private double _tipo_cambio;
        private double _cantidad;

        private Existencia _existencia;
        private Moneda _moneda;
        #endregion

        #region Public Properties
        public int ExistenciaID
        {
            get => _existencia_id;
            set => _existencia_id = value;
        }
        public DateTime Fecha
        {
            get => _fecha;
            set => _fecha = value;
        }
        public double Costo
        {
            get => _costo;
            set => _costo = value;
        }
        public int MonedaID
        {
            get => _moneda_id;
            set => _moneda_id = value;
        }
        public double TipoCambio
        {
            get => _tipo_cambio;
            set => _tipo_cambio = value;
        }
        public double Cantidad
        {
            get => _cantidad;
            set => _cantidad = value;
        }

        public Existencia Existencia
        {
            get
            {
                if (_existencia == null)
                    _existencia = new Existencia();
                if (_existencia_id != -1 && _existencia.NotSet)
                    _existencia.Read(_existencia_id);
                return _existencia;
            }
        }
        public Moneda Moneda
        {
            get
            {
                if (_moneda == null)
                    _moneda = new Moneda();
                if (_moneda_id != -1 && _moneda.NotSet)
                    _moneda.Read(_moneda_id);
                return _moneda;
            }
        }
        #endregion

        #region Constructors
        public ExistenciaCosto() : base() { }
        public ExistenciaCosto(int id) : base(id) { }
        public ExistenciaCosto(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_existencia_costos";
            objName = "ExistenciaCosto";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(existencia_id, fecha, costo, moneda_id, tipo_cambio, cantidad) 
                VALUES (@existencia_id, @fecha, @costo, @moneda_id, @tipo_cambio, @cantidad)";
            sqlUpdate = "UPDATE " + tblName + @" SET moneda_id=@moneda_id, tipo_cambio=@tipo_cambio, cantidad=@cantidad
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _existencia_id = -1;
            _fecha = DateTime.Now;
            _costo = 0;
            _moneda_id = -1;
            _tipo_cambio = 1;
            _cantidad = 0;

            _existencia = null;
            _moneda = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("existencia_id", _existencia_id);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("costo", _costo);
            record.AddColumn("moneda_id", _moneda_id);
            record.AddColumn("tipo_cambio", _tipo_cambio);
            record.AddColumn("cantidad", _cantidad);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "existencia_id": _existencia_id = field.ValueInt32(); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "costo": _costo = field.ValueDouble(); break;
                    case "moneda_id": _moneda_id = field.ValueInt32(); break;
                    case "tipo_cambio": _tipo_cambio = field.ValueDouble(); break;
                    case "cantidad": _cantidad = field.ValueDouble(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ExistenciaCosto obj = new ExistenciaCosto();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        internal static void PushCantidad(int productoId, int almacenId, int unidadMediadId, double costo, int monedaId, double tipoCambio, double cantidad)
        {
            Existencia existencia;
            ExistenciaCosto existenciaCosto;

            // Obtener la existencia del producto por unidad de medida
            existencia = Existencia.GetExistenciaProducto(productoId, almacenId).Where(ex => ex.UnidadMedidaID == unidadMediadId).FirstOrDefault();

            if (existencia != null && !existencia.NotSet)
            {
                // Obtener la existencia del producto por costo
                existenciaCosto = GetListByExistenciaID(existencia.ID).OrderByDescending(exc => exc.Fecha).FirstOrDefault();

                // Crear o actualizar la existencia del producto por costo
                if (existenciaCosto == null || existenciaCosto.Costo != costo ||
                    existenciaCosto.MonedaID != monedaId || existenciaCosto.TipoCambio != tipoCambio)
                {
                    existenciaCosto = new ExistenciaCosto();
                    existenciaCosto.ExistenciaID = existencia.ID;
                    existenciaCosto.Fecha = DateTime.Now;
                    existenciaCosto.Costo = costo;
                    existenciaCosto.MonedaID = monedaId;
                    existenciaCosto.TipoCambio = tipoCambio;
                    existenciaCosto.Cantidad = cantidad;
                }
                else
                    existenciaCosto.Cantidad += cantidad;

                existenciaCosto.Save();
            }
        }
        internal static List<ExistenciaCosto> PullCantidad(int productoId, int almacenId, int unidadMedidaId, double cantidad)
        {
            int ultimoCostoId;
            double tipoCambio, cantidadSalida, ultimoCosto;
            List<ExistenciaCosto> costos, costosUtilizados;

            ultimoCostoId = -1;
            tipoCambio = 1;
            ultimoCosto = 0;

            costos = GetListByProductoID(productoId, almacenId, unidadMedidaId, true);
            costosUtilizados = new List<ExistenciaCosto>();

            foreach (ExistenciaCosto costo in costos)
            {
                ultimoCostoId = costo.ID;
                tipoCambio = costo.TipoCambio;
                ultimoCosto = costo.Costo;

                if (costo.Cantidad <= cantidad)
                    cantidadSalida = costo.Cantidad;
                else
                    cantidadSalida = cantidad;

                cantidad -= cantidadSalida;

                // Actualizar existencia costo
                costo.Cantidad -= cantidadSalida;
                costo.Save();

                costosUtilizados.Add(new ExistenciaCosto
                {
                    ID = costo.ID,
                    Fecha = costo.Fecha,
                    Costo = costo.Costo,
                    MonedaID = costo.MonedaID,
                    TipoCambio = costo.TipoCambio,
                    Cantidad = cantidadSalida
                });

                if (cantidad <= 0)
                    break;
            }

            // Usar último costo si se acabó el inventario de costos
            if (cantidad > 0 && ultimoCostoId != -1)
            {
                costosUtilizados.Add(new ExistenciaCosto
                {
                    ID = ultimoCostoId,
                    Costo = ultimoCosto,
                    TipoCambio = tipoCambio,
                    Cantidad = cantidad
                });
            }

            return costosUtilizados;
        }
        #endregion

        #region Public Methods
        public static List<ExistenciaCosto> GetListByExistenciaID(int existenciaId)
        {
            string sql;
            ExistenciaCosto item;
            List<ExistenciaCosto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ExistenciaCosto>();
            sql = @"SELECT * FROM " + new ExistenciaCosto().tblName + " WHERE existencia_id=@existencia_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("existencia_id", existenciaId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ExistenciaCosto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ExistenciaCosto().objName + " list");
            }

            return itemList;
        }
        public static List<ExistenciaCosto> GetListByProductoID(int productoId, int almacenId = -1, int unidadMedidaId = -1, bool soloConExistencia = false)
        {
            string sql;
            ExistenciaCosto item;
            List<ExistenciaCosto> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ExistenciaCosto>();
            sql = @"SELECT exc.* FROM " + new ExistenciaCosto().tblName + @" exc 
                    INNER JOIN " + new Existencia().TblName + @" ex ON exc.existencia_id=ex.id
                WHERE ex.producto_id=@producto_id " +
                    (almacenId == -1 ? "" : " AND ex.almacen_id=@almacen_id ") +
                    (unidadMedidaId == -1 ? "" : " AND ex.unidad_medida_id=@unidad_medida_id ") + 
                    (!soloConExistencia ? "" : " AND exc.cantidad > 0 ") + 
                "ORDER BY exc.fecha";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("almacen_id", almacenId),
                    ASDatabase.ASDBParameter.CreateParameter("producto_id", productoId),
                    ASDatabase.ASDBParameter.CreateParameter("unidad_medida_id", unidadMedidaId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ExistenciaCosto();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ExistenciaCosto().objName + " list");
            }

            return itemList;
        }
        public static Dictionary<Tuple<int, int, int>, double> GetExistenciaCostoUltimo()
        {
            string sql;
            ASDatabase.ASDBTable asTable;
            Dictionary<Tuple<int, int, int>, double> productosUltimoCosto;

            productosUltimoCosto = new Dictionary<Tuple<int, int, int>, double>();
            sql = string.Format(@"SELECT DISTINCT exi.producto_id, exi.almacen_id, exi.unidad_medida_id, exic.costo
                FROM
	                {0} exi
	                INNER JOIN {1} exic ON exi.id=exic.existencia_id
	                INNER JOIN (
		                SELECT id, fecha, MAX(fecha) OVER(PARTITION BY existencia_id) AS fechamax
		                FROM {1}) exicmax ON exic.id=exicmax.id
                WHERE exicmax.fecha=exicmax.fechamax",
                new Existencia().TblName,
                new ExistenciaCosto().tblName);
            try
            {
                asTable = ASDatabase.FillTable(sql);
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    productosUltimoCosto.Add(
                        new Tuple<int, int, int>(
                            Convert.ToInt32(record.GetValue("producto_id")),
                            Convert.ToInt32(record.GetValue("almacen_id")),
                            Convert.ToInt32(record.GetValue("unidad_medida_id"))),
                        Convert.ToDouble(record.GetValue("costo")));
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to list of product costs");
            }

            return productosUltimoCosto;
        }
        #endregion
    }
}
