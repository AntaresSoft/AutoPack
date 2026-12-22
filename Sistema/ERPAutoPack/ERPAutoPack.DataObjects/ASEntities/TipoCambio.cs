using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class TipoCambio : ASEObject
    {
        #region Private Fields
        private DateTime _fecha;
        private double _tipocambio;
        #endregion

        #region Public Properties
        public DateTime Fecha
        {
            get => _fecha.Date;
        }
        public double Tipocambio
        {
            get => _tipocambio <= 0 ? 1 : _tipocambio;
            set => _tipocambio = value;
        }
        #endregion

        #region Constructors
        public TipoCambio() : base() { }
        public TipoCambio(int id) : base(id) { }
        public TipoCambio(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_tipo_cambio";
            objName = "TipoCambio";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(fecha, tipocambio) VALUES (@fecha, @tipocambio)";
            sqlUpdate = "";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _fecha = DateTime.Now;
            _tipocambio = 1;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("fecha", _fecha);
            record.AddColumn("tipocambio", _tipocambio);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "tipocambio": _tipocambio = field.ValueDouble(); break;
                    default: break;
                }
            }
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<TipoCambio> GetList(bool addEmpty = false)
        {
            string sql;
            TipoCambio item;
            List<TipoCambio> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<TipoCambio>();
            sql = @"SELECT * FROM " + new TipoCambio().tblName;
            try
            {
                asTable = ASDatabase.FillTable(sql);
                if (addEmpty)
                    itemList.Add(new TipoCambio());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new TipoCambio();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new TipoCambio().objName + " list");
            }

            return itemList;
        }
        public static void SetTipoCambio(double tipo_cambio)
        {
            TipoCambio tipoCambio;

            try
            {
                tipoCambio = new TipoCambio();
                tipoCambio.Tipocambio = tipo_cambio;
                tipoCambio.Save();
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar actualizar el tipo de cambio");
            }
        }
        public static TipoCambio GetTipoCambio()
        {
            TipoCambio tipoCambio;
            ASDatabase.ASDBRecord record;

            tipoCambio = new TipoCambio();
            try
            {
                record = ASDatabase.FillRecord("SELECT TOP 1 * FROM " + new TipoCambio().tblName + " ORDER BY fecha DESC, id DESC");

                if (record != null)
                    tipoCambio.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al obtener tipo de cambio", e);
            }

            return tipoCambio;
        }
        public static TipoCambio GetTipoCambio(DateTime fecha)
        {
            TipoCambio tipoCambio;
            ASDatabase.ASDBRecord record;

            tipoCambio = new TipoCambio();
            try
            {
                record = ASDatabase.FillRecord("SELECT TOP 1 * FROM " + new TipoCambio().tblName + " WHERE fecha<=@fecha ORDER BY fecha DESC, id DESC",
                    ASDatabase.ASDBParameter.CreateParameter("fecha", fecha.Date));

                if (record != null)
                    tipoCambio.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al obtener tipo de cambio", e);
            }

            return tipoCambio;
        }
        #endregion
    }
}
