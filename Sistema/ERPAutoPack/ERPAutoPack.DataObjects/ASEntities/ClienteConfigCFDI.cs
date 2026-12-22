using AntaresSoft;
using AntaresSoft.ASEntities;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ClienteConfigCFDI : ASEObject
    {
        #region Private Fields
        private int _cliente_id;
        private string _usocfdi;
        private string _numregidtrib;
        private string _cuenta_ordenante;
        private string _rfc_cuenta_ordenante;
        private string _banco_ordenante;
        private string _regimen_fiscal;
        #endregion

        #region Public Properties
        public int ClienteID
        {
            get => _cliente_id;
            set => _cliente_id = value;
        }
        public string UsoCFDI
        {
            get => _usocfdi;
            set => _usocfdi = value;
        }
        public string NumRegIdTrib
        {
            get => _numregidtrib?.Trim();
            set => _numregidtrib = value?.Trim();
        }
        public string CuentaOrdenante
        {
            get => _cuenta_ordenante?.ToUpper().Trim();
            set => _cuenta_ordenante = value?.ToUpper().Trim();
        }
        public string RFCCuentaOrdenante
        {
            get => _rfc_cuenta_ordenante?.ToUpper().Trim();
            set => _rfc_cuenta_ordenante = value?.ToUpper().Trim();
        }
        public string BancoOrdenante
        {
            get => _banco_ordenante?.Trim();
            set => _banco_ordenante = value?.Trim();
        }
        public string RegimenFiscal
        {
            get => _regimen_fiscal;
            set => _regimen_fiscal = value;
        }
        #endregion

        #region Constructors
        public ClienteConfigCFDI() : base() { }
        public ClienteConfigCFDI(int id) : base(id) { }
        public ClienteConfigCFDI(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_cliente_configcfdi";
            objName = "ClienteConfigCFDI";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE cliente_id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(cliente_id, usocfdi, numregidtrib, cuenta_ordenante, rfc_cuenta_ordenante, banco_ordenante, regimen_fiscal)
                VALUES (@cliente_id, @usocfdi, @numregidtrib, @cuenta_ordenante, @rfc_cuenta_ordenante, @banco_ordenante, @regimen_fiscal)";
            sqlUpdate = "UPDATE " + tblName + @" 
                SET usocfdi=@usocfdi, numregidtrib=@numregidtrib, cuenta_ordenante=@cuenta_ordenante, rfc_cuenta_ordenante=@rfc_cuenta_ordenante, banco_ordenante=@banco_ordenante,
                    regimen_fiscal=@regimen_fiscal
                WHERE id=@id";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _cliente_id = -1;
            _usocfdi = null;
            _numregidtrib = null;
            _cuenta_ordenante = null;
            _rfc_cuenta_ordenante = null;
            _banco_ordenante = null;
            _regimen_fiscal = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("cliente_id", _cliente_id);
            record.AddColumn("usocfdi", _usocfdi);
            record.AddColumn("numregidtrib", _numregidtrib);
            record.AddColumn("cuenta_ordenante", _cuenta_ordenante);
            record.AddColumn("rfc_cuenta_ordenante", _rfc_cuenta_ordenante);
            record.AddColumn("banco_ordenante", _banco_ordenante);
            record.AddColumn("regimen_fiscal", _regimen_fiscal);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "cliente_id": _cliente_id = field.ValueInt32(); break;
                    case "usocfdi": _usocfdi = field.ValueString(); break;
                    case "numregidtrib": _numregidtrib = field.ValueString(); break;
                    case "cuenta_ordenante": _cuenta_ordenante = field.ValueString(); break;
                    case "rfc_cuenta_ordenante": _rfc_cuenta_ordenante = field.ValueString(); break;
                    case "banco_ordenante": _banco_ordenante = field.ValueString(); break;
                    case "regimen_fiscal": _regimen_fiscal = field.ValueString(); break;
                    default: break;
                }
            }
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        #endregion
    }

    #region Helper
    public static class ClienteConfigCFDIHelper
    {
        public static ClienteConfigCFDI ConfigCFDI(this Cliente cliente)
        {
            ClienteConfigCFDI configCfdi;

            configCfdi = new ClienteConfigCFDI(cliente.ID);
            if (configCfdi.NotSet)
            {
                configCfdi.ClienteID = cliente.ID;
                configCfdi.Save();
            }

            return configCfdi;
        }
    }
    #endregion
}
