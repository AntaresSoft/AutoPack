using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Moneda: ASEObject
    {
        #region Private Fields
        private string _clave;
        private string _descripcion;
        #endregion

        #region Public Properties
        public string Clave
        {
            get => _clave;
            set => _clave = value;
        }
        public string Descripcion
        {
            get => _descripcion;
            set => _descripcion = value.Trim();
        }
        #endregion

        #region Constructors
        public Moneda() : base() { }
        public Moneda(int id) : base(id) { }
        public Moneda(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_monedas";
            objName = "Moneda";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(clave, descripcion) VALUES (@clave, @descripcion)";
            sqlUpdate = "UPDATE " + tblName + " SET clave=@clave, descripcion=@descripcion WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _clave = null;
            _descripcion = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("clave", _clave);
            record.AddColumn("descripcion", _descripcion);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "clave": _clave = field.ValueString(); break;
                    case "descripcion": _descripcion = field.ValueString(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            // Validar que no se repita el código
            ValidateNotDuplicated(_clave, id);

            return true;
        }

        public static void Delete(int id)
        {
            Moneda obj = new Moneda();

            obj.Read(id);
            if (obj.Clave == "MXN" || obj.Clave == "USD" || obj.Clave == "XXX" || obj.Clave == Moneda.MonedaLocalClave)
                throw new ASSafeMessageException("La moneda seleccionada no puede ser borrada");

            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        private static void ValidateNotDuplicated(string clave, int? id = null)
        {
            Moneda moneda;

            moneda = Moneda.GetList(false).Where(m => m.Clave?.Trim().ToLower() == clave?.Trim().ToLower()).FirstOrDefault();
            if (moneda != null && moneda.ID != id)
                throw new ASSafeMessageException("Código de producto ya existe");
        }
        #endregion

        #region Public Methods
        public static List<Moneda> GetList(bool addEmpty = false, bool incluirMonedaXXX = false)
        {
            string sql;
            Moneda item;
            List<Moneda> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Moneda>();
            sql = @"SELECT * FROM " + new Moneda().tblName + (!incluirMonedaXXX ? " WHERE clave <> 'XXX'" : "");
            try
            {
                asTable = ASDatabase.FillTable(sql);
                if (addEmpty)
                    itemList.Add(new Moneda());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Moneda();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Moneda().objName + " list");
            }

            return itemList;
        }

        public static Moneda GetMonedaByClave(string clave)
        {
            Moneda moneda;
            ASDatabase.ASDBRecord record;

            moneda = new Moneda();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Moneda().tblName + " WHERE clave=@clave",
                    ASDatabase.ASDBParameter.CreateParameter("clave", clave));

                if (record != null)
                    moneda.Fill(record);
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar moneda por clave", e);
            }

            return moneda;
        }
        public static string MonedaLocalClave => ASUtilities.GetAppSetting("MonedaLocal");
        public static double ConvertirTipoCambio(double importe, string monedaDe, string monedaA, double tipoCambio = 1)
        {
            if (tipoCambio <= 0)
                tipoCambio = 1;

            if (monedaDe != monedaA)
            {
                if (monedaA == MonedaLocalClave) tipoCambio = tipoCambio == 1 ? TipoCambio.GetTipoCambio().Tipocambio : tipoCambio;
                else tipoCambio = 1 / tipoCambio;
            }
            else
                tipoCambio = 1;

            return importe * tipoCambio;
        }
        public static double ConvertirTipoCambio(double importe, string monedaDe, string monedaA, double tipoCambioDe, double tipoCambioA)
        {
            double tipoCambio;

            tipoCambio = 1;
            if (tipoCambioDe <= 0)
                tipoCambioDe = 1;
            if (tipoCambioA <= 0)
                tipoCambioA = 1;

            if (monedaDe != monedaA)
                tipoCambio = tipoCambioDe / tipoCambioA;

            return importe * tipoCambio;
        }
        #endregion
    }
}
