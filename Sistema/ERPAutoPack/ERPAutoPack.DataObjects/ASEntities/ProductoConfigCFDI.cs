using AntaresSoft;
using AntaresSoft.ASEntities;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ProductoConfigCFDI : ASEObject
    {
        #region Enumerators
        public enum TipoIva { EnEmpresa, EnProducto, Gravado, Exento, NoAplicar }
        public enum TipoIeps { NoAplicar, AplicarPorc, AplicarCuota, Exento }
        #endregion

        #region Private Fields
        private int _producto_id;
        private string _cat_claveprodserv;
        private double _iva_porc;
        private bool _iva_aplicar;
        private bool _iva_gravado;
        private bool _iva_exento;
        private double _ieps_porc;
        private bool _ieps_aplicar;
        private bool _ieps_exento;
        private bool _ieps_cuota;
        private bool _ieps_desglosado;
        private double _ret_iva_porc;
        #endregion

        #region Public Properties
        public int ProductoID
        {
            get => _producto_id;
            set => _producto_id = value;
        }
        public string CatClaveProdServ
        {
            get => _cat_claveprodserv;
            set => _cat_claveprodserv = value;
        }
        public double IVAPorc
        {
            get => _iva_porc;
            set => _iva_porc = value;
        }
        public bool IVAAplicar
        {
            get => _iva_aplicar;
            set => _iva_aplicar = value;
        }
        public bool IVAGravado
        {
            get => _iva_gravado;
            set => _iva_gravado = value;
        }
        public bool IVAExento
        {
            get => _iva_exento;
            set => _iva_exento = value;
        }
        public double IEPSPorc
        {
            get => _ieps_porc;
            set => _ieps_porc = value;
        }
        public bool IEPSAplicar
        {
            get => _ieps_aplicar;
            set => _ieps_aplicar = value;
        }
        public bool IEPSExento
        {
            get => _ieps_exento;
            set => _ieps_exento = value;
        }
        public bool IEPSCuota
        {
            get => _ieps_cuota;
            set => _ieps_cuota = value;
        }
        public bool IEPSDesglosado
        {
            get => _ieps_desglosado;
            set => _ieps_desglosado = value;
        }
        public double RetIVAPorc
        {
            get => _ret_iva_porc;
            set => _ret_iva_porc = value;
        }
        public TipoIva TipoIVA
        {
            get
            {
                if (!_iva_aplicar)
                    return TipoIva.NoAplicar;
                else if (_iva_porc > 0)
                    return TipoIva.EnProducto;
                else if (_iva_gravado)
                    return TipoIva.Gravado;
                else if (_iva_exento)
                    return TipoIva.Exento;
                else
                    return TipoIva.EnEmpresa;
            }
        }
        public TipoIeps TipoIEPS
        {
            get
            {
                if (!_ieps_aplicar)
                    return TipoIeps.NoAplicar;
                else if (_ieps_exento)
                    return TipoIeps.Exento;
                else if (!_ieps_cuota)
                    return TipoIeps.AplicarPorc;
                else
                    return TipoIeps.AplicarCuota;
            }
        }
        #endregion

        #region Constructors
        public ProductoConfigCFDI() : base() { }
        public ProductoConfigCFDI(int id) : base(id) { }
        public ProductoConfigCFDI(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_producto_configcfdi";
            objName = "ProductoConfigCFDI";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE producto_id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(producto_id, cat_claveprodserv, iva_porc, iva_aplicar, iva_gravado, iva_exento, ieps_porc, ieps_aplicar,
                    ieps_exento, ieps_cuota, ieps_desglosado, ret_iva_porc)
                VALUES (@producto_id, @cat_claveprodserv, @iva_porc, @iva_aplicar, @iva_gravado, @iva_exento, @ieps_porc, @ieps_aplicar,
                    @ieps_exento, @ieps_cuota, @ieps_desglosado, @ret_iva_porc)";
            sqlUpdate = "UPDATE " + tblName + @" SET cat_claveprodserv=@cat_claveprodserv, iva_porc=@iva_porc, iva_aplicar=@iva_aplicar, iva_gravado=@iva_gravado,
                    iva_exento=@iva_exento, ieps_porc=@ieps_porc, ieps_aplicar=@ieps_aplicar, ieps_exento=@ieps_exento, ieps_cuota=@ieps_cuota,
                    ieps_desglosado=@ieps_desglosado, ret_iva_porc=@ret_iva_porc
                WHERE id=@id";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _producto_id = -1;
            _cat_claveprodserv = null;
            _iva_porc = 0;
            _iva_aplicar = true;
            _iva_gravado = false;
            _iva_exento = false;
            _ieps_porc = 0;
            _ieps_aplicar = false;
            _ieps_exento = false;
            _ieps_cuota = false;
            _ieps_desglosado = false;
            _ret_iva_porc = 0;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("producto_id", _producto_id);
            record.AddColumn("cat_claveprodserv", _cat_claveprodserv);
            record.AddColumn("iva_porc", _iva_porc);
            record.AddColumn("iva_aplicar", _iva_aplicar);
            record.AddColumn("iva_gravado", _iva_gravado);
            record.AddColumn("iva_exento", _iva_exento);
            record.AddColumn("ieps_porc", _ieps_porc);
            record.AddColumn("ieps_aplicar", _ieps_aplicar);
            record.AddColumn("ieps_exento", _ieps_exento);
            record.AddColumn("ieps_cuota", _ieps_cuota);
            record.AddColumn("ieps_desglosado", _ieps_desglosado);
            record.AddColumn("ret_iva_porc", _ret_iva_porc);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "producto_id": _producto_id = field.ValueInt32(); break;
                    case "cat_claveprodserv": _cat_claveprodserv = field.ValueString(); break;
                    case "iva_porc": _iva_porc = field.ValueDouble(); break;
                    case "iva_aplicar": _iva_aplicar = field.ValueBoolean(); break;
                    case "iva_gravado": _iva_gravado = field.ValueBoolean(); break;
                    case "iva_exento": _iva_exento = field.ValueBoolean(); break;
                    case "ieps_porc": _ieps_porc = field.ValueDouble(); break;
                    case "ieps_aplicar": _ieps_aplicar = field.ValueBoolean(); break;
                    case "ieps_exento": _ieps_exento = field.ValueBoolean(); break;
                    case "ieps_cuota": _ieps_cuota = field.ValueBoolean(); break;
                    case "ieps_desglosado": _ieps_desglosado = field.ValueBoolean(); break;
                    case "ret_iva_porc": _ret_iva_porc = field.ValueDouble(); break;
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
    public static class ProductoConfigCFDIHelper
    {
        public static ProductoConfigCFDI ConfigCFDI(this Producto producto)
        {
            ProductoConfigCFDI configCfdi;

            configCfdi = new ProductoConfigCFDI(producto.ID);
            if (configCfdi.NotSet)
            {
                configCfdi.ProductoID = producto.ID;
                configCfdi.Save();
            }

            return configCfdi;
        }
    }
    #endregion
}
