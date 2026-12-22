using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ExistenciaMovimiento : ASEObject
    {
        #region Private Fields
        private int _existencia_id;
        private DateTime _fecha;
        private string _tipo;
        private string _origen;
        private string _origen_referencia;
        private double _cantidad;
        private double _saldo;
        private string _username;

        private Existencia _existencia;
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
        }
        public string Tipo
        {
            get => _tipo;
            set => _tipo = value;
        }
        public ASInventarios.TipoMovimientoExistencia? TipoStr
        {
            get
            {
                switch (Tipo)
                {
                    case "C": return ASInventarios.TipoMovimientoExistencia.Crear;
                    case "E": return ASInventarios.TipoMovimientoExistencia.Entrada;
                    case "S": return ASInventarios.TipoMovimientoExistencia.Salida;
                    case "M": return ASInventarios.TipoMovimientoExistencia.Movimiento;
                    default: return null;
                }
            }
        }
        public string Origen
        {
            get => _origen;
            set => _origen = value;
        }
        public string OrigenReferencia
        {
            get => _origen_referencia;
            set => _origen_referencia = value;
        }
        public double Cantidad
        {
            get => _cantidad;
            set => _cantidad = value;
        }
        public double Saldo
        {
            get => _saldo;
            set => _saldo = value;
        }
        public string Username
        {
            get => _username;
            set => _username = value;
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
        #endregion

        #region Constructors
        public ExistenciaMovimiento() : base() { }
        public ExistenciaMovimiento(int id) : base(id) { }
        public ExistenciaMovimiento(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_existencia_movimientos";
            objName = "ExistenciaMovimiento";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(existencia_id, fecha, tipo, origen, origen_referencia, cantidad, saldo, username)
                VALUES (@existencia_id, @fecha, @tipo, @origen, @origen_referencia, @cantidad, @saldo, @username)";
            sqlUpdate = "";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _existencia_id = -1;
            _fecha = DateTime.Now;
            _tipo = null;
            _origen = null;
            _origen_referencia = null;
            _cantidad = 0;
            _saldo = 0;
            _username = null;

            _existencia = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("existencia_id", _existencia_id);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("tipo", _tipo);
            record.AddColumn("origen", _origen);
            record.AddColumn("origen_referencia", _origen_referencia);
            record.AddColumn("cantidad", _cantidad);
            record.AddColumn("saldo", _saldo);
            record.AddColumn("username", _username);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "existencia_id": _existencia_id = field.ValueInt32(); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "tipo": _tipo = field.ValueString(); break;
                    case "origen": _origen = field.ValueString(); break;
                    case "origen_referencia": _origen_referencia = field.ValueString(); break;
                    case "cantidad": _cantidad = field.ValueDouble(); break;
                    case "saldo": _saldo = field.ValueDouble(); break;
                    case "username": _username = field.ValueString(); break;
                    default: break;
                }
            }
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<ExistenciaMovimiento> GetListByProductoID(int productoId)
        {
            string sql;
            ExistenciaMovimiento item;
            List<ExistenciaMovimiento> itemList;
            ASDatabase.ASDBTable asTable;
            Dictionary<int, Existencia> existencias;

            itemList = new List<ExistenciaMovimiento>();
            sql = @"SELECT em.* 
                FROM " + new ExistenciaMovimiento().tblName + @" em 
                    INNER JOIN " + new Existencia().TblName + @" e ON em.existencia_id=e.id
                WHERE e.producto_id=@producto_id";
            try
            {
                existencias = Existencia.GetExistenciaProducto(productoId).ToDictionary(e => e.ID, e => e);

                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("producto_id", productoId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ExistenciaMovimiento();
                    item.Fill(record);
                    item._existencia = existencias.ContainsKey(item.ExistenciaID) ? existencias[item.ExistenciaID] : null;
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ExistenciaMovimiento().objName + " list");
            }

            return itemList;
        }
        public static void AddMovimiento(int existenciaId, ASInventarios.TipoMovimientoExistencia tipo,
            string origen, string origenReferencia, double cantidad, double saldo, string username)
        {
            string tipoStr;
            ExistenciaMovimiento historial;

            switch (tipo)
            {
                case ASInventarios.TipoMovimientoExistencia.Crear: tipoStr = "C"; break;
                case ASInventarios.TipoMovimientoExistencia.Entrada: tipoStr = "E"; break;
                case ASInventarios.TipoMovimientoExistencia.Salida: tipoStr = "S"; break;
                case ASInventarios.TipoMovimientoExistencia.Movimiento: tipoStr = "M"; break;
                default: tipoStr = ""; break;
            }

            historial = new ExistenciaMovimiento();
            historial.ExistenciaID = existenciaId;
            historial.Tipo = tipoStr;
            historial.Origen = origen;
            historial.OrigenReferencia = origenReferencia;
            historial.Cantidad = cantidad;
            historial.Saldo = saldo;
            historial.Username = username;
            historial.Save();
        }
        #endregion
    }
}
