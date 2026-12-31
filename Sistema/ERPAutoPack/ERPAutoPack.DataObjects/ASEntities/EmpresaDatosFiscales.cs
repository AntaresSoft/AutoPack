using AntaresSoft;
using AntaresSoft.ASEntities;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class EmpresaDatosFiscales : ASEObject
    {
        #region Private Fields
        private int _empresa_id;
        private string _tipo_persona;
        private string _regimen_fiscal;
        private double _iva_porc;
        private bool _ret_iva;
        private bool _ret_isr;
        private bool _ret_ieps;
        private double _ret_iva_porc;
        private double _ret_isr_porc;
        private bool _estimulo_fronterizo;
        private double _iva_estimulo;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public string TipoPersona
        {
            get => _tipo_persona;
            set => _tipo_persona = value;
        }
        public string RegimenFiscal
        {
            get => _regimen_fiscal;
            set => _regimen_fiscal = value;
        }
        public double IVA
        {
            get => _iva_porc;
            set => _iva_porc = value;
        }
        public double IVAPorc => !_estimulo_fronterizo ? _iva_porc : _iva_estimulo;
        public bool RetIVA
        {
            get => _ret_iva;
            set => _ret_iva = value;
        }
        public bool RetISR
        {
            get => _ret_isr;
            set { _ret_isr = value; if (!_ret_isr) _ret_isr_porc = 0; }
        }
        public bool RetIEPS
        {
            get => _ret_ieps;
            set => _ret_ieps = value;
        }
        public double RetIVAPorc
        {
            get => _ret_iva_porc;
            set => _ret_iva_porc = value;
        }
        public double RetISRPorc
        {
            get => _ret_isr_porc;
            set { _ret_isr_porc = _ret_isr ? value : 0; }
        }
        public bool EstimuloFronterizo
        {
            get => _estimulo_fronterizo;
            set => _estimulo_fronterizo = value;
        }
        public double IVAEstimulo
        {
            get => _iva_estimulo;
            set => _iva_estimulo = value;
        }
        #endregion

        #region Constructors
        public EmpresaDatosFiscales() : base() { }
        public EmpresaDatosFiscales(int id) : base(id) { }
        public EmpresaDatosFiscales(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_empresa_datosfiscales";
            objName = "EmpresaDatosFiscales";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE empresa_id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(empresa_id, tipo_persona, regimen_fiscal, iva_porc, ret_iva, ret_isr, ret_ieps, ret_iva_porc, ret_isr_porc, estimulo_fronterizo, iva_estimulo)
                VALUES (@empresa_id, @tipo_persona, @regimen_fiscal, @iva_porc, @ret_iva, @ret_isr, @ret_ieps, @ret_iva_porc, @ret_isr_porc, @estimulo_fronterizo, @iva_estimulo)";
            sqlUpdate = "UPDATE " + tblName + @" SET tipo_persona=@tipo_persona, regimen_fiscal=@regimen_fiscal, iva_porc=@iva_porc, ret_iva=@ret_iva, ret_isr=@ret_isr, ret_ieps=@ret_ieps,
                    ret_iva_porc=@ret_iva_porc, ret_isr_porc=@ret_isr_porc, estimulo_fronterizo=@estimulo_fronterizo, iva_estimulo=@iva_estimulo
                WHERE id=@id";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _tipo_persona = null;
            _regimen_fiscal = "";
            _iva_porc = 0;
            _ret_iva = false;
            _ret_isr = false;
            _ret_ieps = false;
            _ret_iva_porc = 0;
            _ret_isr_porc = 0;
            _estimulo_fronterizo = false;
            _iva_estimulo = 0;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("tipo_persona", _tipo_persona);
            record.AddColumn("regimen_fiscal", _regimen_fiscal);
            record.AddColumn("iva_porc", _iva_porc);
            record.AddColumn("ret_iva", _ret_iva);
            record.AddColumn("ret_isr", _ret_isr);
            record.AddColumn("ret_ieps", _ret_ieps);
            record.AddColumn("ret_iva_porc", _ret_iva_porc);
            record.AddColumn("ret_isr_porc", _ret_isr_porc);
            record.AddColumn("estimulo_fronterizo", _estimulo_fronterizo);
            record.AddColumn("iva_estimulo", _estimulo_fronterizo ? _iva_estimulo : 0);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "tipo_persona": _tipo_persona = field.ValueString(); break;
                    case "regimen_fiscal": _regimen_fiscal = field.ValueString(); break;
                    case "iva_porc": _iva_porc = field.ValueDouble(); break;
                    case "ret_iva": _ret_iva = field.ValueBoolean(); break;
                    case "ret_isr": _ret_isr = field.ValueBoolean(); break;
                    case "ret_ieps": _ret_ieps = field.ValueBoolean(); break;
                    case "ret_iva_porc": _ret_iva_porc = field.ValueDouble(); break;
                    case "ret_isr_porc": _ret_isr_porc = field.ValueDouble(); break;
                    case "estimulo_fronterizo": _estimulo_fronterizo = field.ValueBoolean(); break;
                    case "iva_estimulo": _iva_estimulo = field.ValueDouble(); break;
                    default: break;
                }
            }
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static double GetIVAPorcByEmpresaID(int empresaId)
        {
            EmpresaDatosFiscales datosFiscales;

            datosFiscales = new EmpresaDatosFiscales(empresaId);
            return datosFiscales.IVAPorc;
        }
        public static double GetRetISRPorcByEmpresaID(int empresaId, out bool aplicarRetencion)
        {
            EmpresaDatosFiscales datosFiscales;

            datosFiscales = new EmpresaDatosFiscales(empresaId);
            aplicarRetencion = datosFiscales.RetISR;
            return datosFiscales.RetISR ? datosFiscales.RetISRPorc : 0;
        }
        #endregion
    }

    #region Helper
    public static class EmpresaDatosFiscalesHelper
    {
        public static EmpresaDatosFiscales DatosFiscales(this Empresa empresa)
        {
            EmpresaDatosFiscales datosFiscales;

            if (empresa.NotSet)
                throw new ASException("Error al intentar acceder a datos fiscales de empresa. La empresa no ha sido seleccionada.");

            datosFiscales = new EmpresaDatosFiscales(empresa.ID);
            if (datosFiscales.NotSet)
            {
                datosFiscales.EmpresaID = empresa.ID;
                datosFiscales.Save();
            }

            return datosFiscales;
        }
        public static double IVAPorc(this Empresa empresa) => new EmpresaDatosFiscales(empresa.ID).IVAPorc;
    }
    #endregion
}
