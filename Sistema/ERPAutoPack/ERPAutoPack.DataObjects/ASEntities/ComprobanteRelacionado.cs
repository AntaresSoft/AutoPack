using AntaresSoft;
using AntaresSoft.ASEntities;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ComprobanteRelacionado : ASEObject
    {
        #region Private Fields
        private int _comprobante_cfdi_id;
        private int _relacionado_id;
        private string _uuid;

        private ComprobanteCFDI _comprobante;
        private ComprobanteCFDI _relacionado;
        #endregion

        #region Public Properties
        public int ComprobanteID
        {
            get => _comprobante_cfdi_id;
            set => _comprobante_cfdi_id = value;
        }
        public int RelacionadoID
        {
            get => _relacionado_id;
            set => _relacionado_id = value;
        }
        public string UUID
        {
            get => _uuid;
            set => _uuid = value;
        }

        public ComprobanteCFDI Comprobante
        {
            get
            {
                if (_comprobante_cfdi_id != -1 && _comprobante == null)
                    _comprobante = ComprobanteCFDI.GetComprobanteByID(_comprobante_cfdi_id);
                return _comprobante;
            }
        }
        public ComprobanteCFDI Relacionado
        {
            get
            {
                if (_relacionado_id != -1 && _relacionado == null)
                    _relacionado = ComprobanteCFDI.GetComprobanteByID(_relacionado_id);
                return _relacionado;
            }
        }
        #endregion

        #region Constructors
        public ComprobanteRelacionado() : base() { }
        public ComprobanteRelacionado(int id) : base(id) { }
        public ComprobanteRelacionado(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_comprobantes_relacionados";
            objName = "ComprobanteRelacionado";
            sqlSelect = "";
            sqlInsert = "INSERT INTO " + tblName + "(comprobante_cfdi_id, relacionado_id, uuid) VALUES(@comprobante_cfdi_id, @relacionado_id, @uuid)";
            sqlUpdate = "UPDATE " + tblName + " comprobante_cfdi_id=@comprobante_cfdi_id, relacionado_id=@relacionado_id, uuid=@uuid WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _comprobante_cfdi_id = -1;
            _relacionado_id = -1;
            _uuid = null;

            _comprobante = null;
            _relacionado = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("comprobante_cfdi_id", _comprobante_cfdi_id);
            record.AddColumn("relacionado_id", _relacionado_id, -1);
            record.AddColumn("uuid", _uuid);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "comprobante_cfdi_id": _comprobante_cfdi_id = field.ValueInt32(); break;
                    case "relacionado_id": _relacionado_id = field.ValueInt32(-1); break;
                    case "uuid": _uuid = field.ValueString(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ComprobanteRelacionado obj = new ComprobanteRelacionado();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        #endregion
    }
}
