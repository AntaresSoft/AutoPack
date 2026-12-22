using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class CuentaPorPagarPago : ASEObject
    {
        #region Private Fields
        private int _cuenta_por_pagar_id;
        private DateTime _fecha_pago;
        private double _importe;
        private int _moneda_id;
        private double _tipo_cambio;
        private double _tipo_cambio_real;
        private string _referencia;

        private CuentaPorPagar _cuentaPorPagar;
        private Moneda _moneda;
        #endregion

        #region Public Properties
        public int CuentaPorPagarID
        {
            get => _cuenta_por_pagar_id;
            set => _cuenta_por_pagar_id = value;
        }
        public DateTime FechaPago
        {
            get => _fecha_pago.Date;
            set => _fecha_pago = value.Date;
        }
        public double Importe
        {
            get => _importe;
            set => _importe = value;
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
        public double TipoCambioReal
        {
            get => _tipo_cambio_real;
            private set => _tipo_cambio_real = value;
        }
        public string Referencia
        {
            get => _referencia;
            set => _referencia = value;
        }

        public CuentaPorPagar CuentaPorPagar
        {
            get
            {
                if (_cuentaPorPagar == null)
                    _cuentaPorPagar = new CuentaPorPagar();
                if (_cuenta_por_pagar_id != -1 && _cuentaPorPagar.NotSet)
                    _cuentaPorPagar.Read(_cuenta_por_pagar_id);
                return _cuentaPorPagar;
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
        public CuentaPorPagarPago() : base() { }
        public CuentaPorPagarPago(int id) : base(id) { }
        public CuentaPorPagarPago(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_cuenta_por_pagar_pagos";
            objName = "CuentaPorPagarPago";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(cuenta_por_pagar_id, fecha_pago, importe, moneda_id, tipo_cambio, tipo_cambio_real, referencia) 
                VALUES (@cuenta_por_pagar_id, @fecha_pago, @importe, @moneda_id, @tipo_cambio, @tipo_cambio_real, @referencia)";
            sqlUpdate = "UPDATE " + tblName + @" SET fecha_pago=@fecha_pago, importe=@importe, moneda_id=@moneda_id,
                    tipo_cambio=@tipo_cambio, tipo_cambio_real=@tipo_cambio_real, referencia=@referencia
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _cuenta_por_pagar_id = -1;
            _fecha_pago = DateTime.Today;
            _importe = 0;
            _moneda_id = -1;
            _tipo_cambio = 1;
            _tipo_cambio_real = 1;
            _referencia = null;

            _cuentaPorPagar = null;
            _moneda = null;
    }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("cuenta_por_pagar_id", _cuenta_por_pagar_id);
            record.AddColumn("fecha_pago", _fecha_pago);
            record.AddColumn("importe", _importe);
            record.AddColumn("moneda_id", _moneda_id);
            record.AddColumn("tipo_cambio", _tipo_cambio);
            record.AddColumn("tipo_cambio_real", _tipo_cambio_real);
            record.AddColumn("referencia", _referencia);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "cuenta_por_pagar_id": _cuenta_por_pagar_id = field.ValueInt32(); break;
                    case "fecha_pago": _fecha_pago = field.ValueDateTime(); break;
                    case "importe": _importe = field.ValueDouble(); break;
                    case "moneda_id": _moneda_id = field.ValueInt32(); break;
                    case "tipo_cambio": _tipo_cambio = field.ValueDouble(); break;
                    case "tipo_cambio_real": _tipo_cambio_real = field.ValueDouble(); break;
                    case "referencia": _referencia = field.ValueString(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            // Ajustar tipo de cambio
            if (TipoCambio <= 0)
                TipoCambio = 1;
            TipoCambioReal = CuentaPorPagar.MonedaID != MonedaID && Moneda.Clave == Moneda.MonedaLocalClave ? 1 / TipoCambio : TipoCambio;

            return base.BeforeSave();
        }

        protected override void AfterSave()
        {
            CuentaPorPagar.CalcularTotales();
        }

        public static void Delete(int id)
        {
            CuentaPorPagarPago obj = new CuentaPorPagarPago(id);
            Delete(id, obj.sqlDelete, obj.objName);
            obj.CuentaPorPagar.CalcularTotales();
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<CuentaPorPagarPago> GetListByCuentaPorPagarID(int cuentaPorPagarId)
        {
            string sql;
            CuentaPorPagarPago item;
            List<CuentaPorPagarPago> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<CuentaPorPagarPago>();
            sql = @"SELECT * FROM " + new CuentaPorPagarPago().tblName + " WHERE cuenta_por_pagar_id=@cuenta_por_pagar_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("cuenta_por_pagar_id", cuentaPorPagarId));
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new CuentaPorPagarPago();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new CuentaPorPagarPago().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
