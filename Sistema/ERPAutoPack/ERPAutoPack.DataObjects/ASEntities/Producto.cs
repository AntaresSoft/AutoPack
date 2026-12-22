using AntaresSoft;
using AntaresSoft.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Producto : ASRegistryHeaderObject, IProducto
    {
        #region Private Fields
        private int _empresa_id;
        private bool _activo;
        private string _codigo;
        private string _nombre;
        private string _codigo_barras;
        private string _imagen_path;
        private bool _aplicar_inventario;
        private int _unidad_medida_entrada_id;
        private int _unidad_medida_salida_id;
        private double _unidad_medida_factor;
        private double _minimo;
        private double _maximo;
        private bool _estructurado;
        private bool _permitir_negativos;
        private double _peso_kg;
        private string _cuenta;
        private double _precio_unitario;
        private double _costo_unitario;
        private int _moneda_precio_id;
        private int _moneda_costo_id;

        private Empresa _empresa;
        private UnidadMedida _unidadMedidaEntrada;
        private UnidadMedida _unidadMedidaSalida;
        private Moneda _monedaPrecio;
        private Moneda _monedaCosto;

        private List<ProductoUnidadMedida> _unidadesMedida;
        private bool _unidadesMedidaLoaded;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public bool Activo
        {
            get => _activo;
            set => _activo = value;
        }
        public string Codigo
        {
            get => _codigo;
            set => _codigo = value;
        }
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value;
        }
        public string CodigoBarras
        {
            get => _codigo_barras;
            set => _codigo_barras = value;
        }
        public string ImagenPath
        {
            get => _imagen_path;
            set => _imagen_path = value;
        }
        public bool AplicarInventario
        {
            get => _aplicar_inventario;
            set => _aplicar_inventario = value;
        }
        public int UnidadMedidaEntradaID
        {
            get => _unidad_medida_entrada_id;
            set => _unidad_medida_entrada_id = value;
        }
        public int UnidadMedidaSalidaID
        {
            get => _unidad_medida_salida_id;
            set => _unidad_medida_salida_id = value;
        }
        public string UMEntrada { get; private set; }
        public string UMSalida { get; private set; }
        public double UnidadMedidaFactor
        {
            get => _unidad_medida_factor;
            set => _unidad_medida_factor = value;
        }
        public double Minimo
        {
            get => _minimo;
            set => _minimo = value;
        }
        public double Maximo
        {
            get => _maximo;
            set => _maximo = value;
        }
        public bool Estructurado
        {
            get => _estructurado;
            set => _estructurado = value;
        }
        public bool PermitirNegativos
        {
            get => _permitir_negativos;
            set => _permitir_negativos = value;
        }
        public double PesoKG
        {
            get => _peso_kg;
            set => _peso_kg = value;
        }
        public string Cuenta
        {
            get => _cuenta;
            set => _cuenta = value;
        }
        public double PrecioUnitario
        {
            get => _precio_unitario;
            set => _precio_unitario = value;
        }
        public double CostoUnitario
        {
            get => _costo_unitario;
            set => _costo_unitario = value;
        }
        public int MonedaPrecioID
        {
            get => _moneda_precio_id;
            set => _moneda_precio_id = value;
        }
        public string MonedaPrecioClave { get; private set; }
        public int MonedaCostoID
        {
            get => _moneda_costo_id;
            set => _moneda_costo_id = value;
        }
        public string MonedaCostoClave { get; private set; }

        public Empresa Empresa
        {
            get
            {
                if (_empresa == null)
                    _empresa = new Empresa();
                if (_empresa_id != -1 && _empresa.NotSet)
                    _empresa.Read(_empresa_id);
                return _empresa;
            }
        }
        public UnidadMedida UnidadMedidaEntrada
        {
            get
            {
                if (_unidadMedidaEntrada == null)
                    _unidadMedidaEntrada = new UnidadMedida();
                if (_unidad_medida_entrada_id != -1 && _unidadMedidaEntrada.NotSet)
                    _unidadMedidaEntrada.Read(_unidad_medida_entrada_id);
                return _unidadMedidaEntrada;
            }
        }
        public UnidadMedida UnidadMedidaSalida
        {
            get
            {
                if (_unidadMedidaSalida == null)
                    _unidadMedidaSalida = new UnidadMedida();
                if (_unidad_medida_salida_id != -1 && _unidadMedidaSalida.NotSet)
                    _unidadMedidaSalida.Read(_unidad_medida_salida_id);
                return _unidadMedidaSalida;
            }
        }
        public Moneda MonedaPrecio
        {
            get
            {
                if (_monedaPrecio == null)
                    _monedaPrecio = new Moneda();
                if (_moneda_precio_id != -1 && _monedaPrecio.NotSet)
                    _monedaPrecio.Read(_moneda_precio_id);
                return _monedaPrecio;
            }
        }
        public Moneda MonedaCosto
        {
            get
            {
                if (_monedaCosto == null)
                    _monedaCosto = new Moneda();
                if (_moneda_costo_id != -1 && _monedaCosto.NotSet)
                    _monedaCosto.Read(_moneda_costo_id);
                return _monedaCosto;
            }
        }

        public List<ProductoUnidadMedida> UnidadesMedida
        {
            get
            {
                GetUnidadesMedida();
                return _unidadesMedida;
            }
        }

        // Implement from ASRegistryHeaderObject
        public override string RegistryHeaderObjRef => "";
        #endregion

        #region Constructors
        public Producto() : base() { }
        public Producto(int id) : base(id) { }
        public Producto(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_productos";
            objName = "Producto";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(registry_header_id, empresa_id, codigo, nombre, codigo_barras, imagen_path, 
                    aplicar_inventario, unidad_medida_entrada_id, unidad_medida_salida_id, unidad_medida_factor, minimo, maximo,
                    estructurado, permitir_negativos, peso_kg, cuenta, precio_unitario, costo_unitario, moneda_precio_id, moneda_costo_id)
                VALUES (@registry_header_id, @empresa_id, @codigo, @nombre, @codigo_barras, @imagen_path, 
                    @aplicar_inventario, @unidad_medida_entrada_id, @unidad_medida_salida_id, @unidad_medida_factor, @minimo, @maximo,
                    @estructurado, @permitir_negativos, @peso_kg, @cuenta, @precio_unitario, @costo_unitario, @moneda_precio_id, @moneda_costo_id)";
            sqlUpdate = "UPDATE " + tblName + @"
                SET activo=@activo, codigo=@codigo, nombre=@nombre, codigo_barras=@codigo_barras, imagen_path=@imagen_path, 
                    aplicar_inventario=@aplicar_inventario, unidad_medida_entrada_id=@unidad_medida_entrada_id, unidad_medida_salida_id=@unidad_medida_salida_id,
                    unidad_medida_factor=@unidad_medida_factor, minimo=@minimo, maximo=@maximo,
                    estructurado=@estructurado, permitir_negativos=@permitir_negativos, peso_kg=@peso_kg, cuenta=@cuenta, 
                    precio_unitario=@precio_unitario, costo_unitario=@costo_unitario, moneda_precio_id=@moneda_precio_id, moneda_costo_id=@moneda_costo_id
                WHERE id=@id";
            base.Init();
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _activo = true;
            _codigo = null;
            _nombre = null;
            _codigo_barras = null;
            _imagen_path = null;
            _aplicar_inventario = true;
            _unidad_medida_entrada_id = -1;
            _unidad_medida_salida_id = -1;
            _unidad_medida_factor = 1;
            _minimo = 0;
            _maximo = 0;
            _estructurado = false;
            _permitir_negativos = false;
            _peso_kg = 0;
            _cuenta = null;
            _precio_unitario = 0;
            _costo_unitario = 0;
            _moneda_precio_id = -1;
            _moneda_costo_id = -1;

            _empresa = null;
            _unidadMedidaEntrada = null;
            _unidadMedidaSalida = null;
            _monedaPrecio = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            base.SetRecordForSave(record);

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("activo", _activo);
            record.AddColumn("codigo", _codigo);
            record.AddColumn("nombre", _nombre);
            record.AddColumn("codigo_barras", _codigo_barras);
            record.AddColumn("imagen_path", _imagen_path);
            record.AddColumn("aplicar_inventario", _aplicar_inventario);
            record.AddColumn("unidad_medida_entrada_id", _unidad_medida_entrada_id, -1);
            record.AddColumn("unidad_medida_salida_id", _unidad_medida_salida_id, -1);
            record.AddColumn("unidad_medida_factor", _unidad_medida_factor);
            record.AddColumn("minimo", _minimo);
            record.AddColumn("maximo", _maximo);
            record.AddColumn("estructurado", _estructurado);
            record.AddColumn("permitir_negativos", _permitir_negativos);
            record.AddColumn("peso_kg", _peso_kg);
            record.AddColumn("cuenta", _cuenta);
            record.AddColumn("precio_unitario", _precio_unitario);
            record.AddColumn("costo_unitario", _costo_unitario);
            record.AddColumn("moneda_precio_id", _moneda_precio_id);
            record.AddColumn("moneda_costo_id", _moneda_costo_id);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            base.ReadFieldsFromRecord(record);

            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "activo": _activo = field.ValueBoolean(); break;
                    case "codigo": _codigo = field.ValueString(); break;
                    case "nombre": _nombre = field.ValueString(); break;
                    case "codigo_barras": _codigo_barras = field.ValueString(); break;
                    case "imagen_path": _imagen_path = field.ValueString(); break;
                    case "aplicar_inventario": _aplicar_inventario = field.ValueBoolean(); break;
                    case "unidad_medida_entrada_id": _unidad_medida_entrada_id = field.ValueInt32(-1); break;
                    case "unidad_medida_salida_id": _unidad_medida_salida_id = field.ValueInt32(-1); break;
                    case "unidad_medida_factor": _unidad_medida_factor = field.ValueDouble(); break;
                    case "minimo": _minimo = field.ValueDouble(); break;
                    case "maximo": _maximo = field.ValueDouble(); break;
                    case "estructurado": _estructurado = field.ValueBoolean(); break;
                    case "permitir_negativos": _permitir_negativos = field.ValueBoolean(); break;
                    case "peso_kg": _peso_kg = field.ValueDouble(); break;
                    case "cuenta": _cuenta = field.ValueString(); break;
                    case "precio_unitario": _precio_unitario = field.ValueDouble(); break;
                    case "costo_unitario": _costo_unitario = field.ValueDouble(); break;
                    case "moneda_precio_id": _moneda_precio_id = field.ValueInt32(); break;
                    case "moneda_costo_id": _moneda_costo_id = field.ValueInt32(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            // Validar que no se repita el código
            ValidateNotDuplicated(_empresa_id, _codigo, id);
            if (_unidad_medida_factor <= 0)
                _unidad_medida_factor = 1;

            return true;
        }

        protected override void AfterRead()
        {
            UMEntrada = UnidadMedidaEntrada.Abreviacion;
            UMSalida = UnidadMedidaSalida.Abreviacion;
            MonedaPrecioClave = MonedaPrecio.Clave;
            MonedaCostoClave = MonedaCosto.Clave;
        }
        #endregion

        #region Private Methods
        private static void ValidateNotDuplicated(int empresaId, string codigo, int? id)
        {
            Producto producto;

            producto = Producto.GetList(empresaId, false).Where(p => p.Codigo?.Trim().ToLower() == codigo?.Trim().ToLower()).FirstOrDefault();
            if (producto != null && producto.ID != id)
                throw new ASSafeMessageException("Código de producto ya existe");
        }
        internal static void SetUnidadMedidaNull(int unidadMedidaId)
        {
            ASDatabase.ExecuteNonQuery("UPDATE " + new Producto().tblName + " SET unidad_medida_entrada_id = NULL WHERE unidad_medida_entrada_id=@unidad_medida_id",
                ASDatabase.ASDBParameter.CreateParameter("unidad_medida_id", unidadMedidaId));
            ASDatabase.ExecuteNonQuery("UPDATE " + new Producto().tblName + " SET unidad_medida_salida_id = NULL WHERE unidad_medida_salida_id=@unidad_medida_id",
                ASDatabase.ASDBParameter.CreateParameter("unidad_medida_id", unidadMedidaId));
        }

        private void GetUnidadesMedida()
        {
            if (!_unidadesMedidaLoaded)
                _unidadesMedida = ProductoUnidadMedida.GetListByProductoID(ID);

            _unidadesMedidaLoaded = true;
        }
        #endregion

        #region Public Methods
        public static List<Producto> GetList(int empresaId, bool onlyActives = true, bool addEmpty = false)
        {
            string sql;
            Producto item;
            List<Producto> itemList;
            Dictionary<int, string> unidadesMedida, monedas;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Producto>();
            sql = @"SELECT * FROM " + new Producto().tblName + " WHERE empresa_id=@empresa_id AND borrado=0";
            if (onlyActives)
                sql += " AND activo=1";
            try
            {
                unidadesMedida = UnidadMedida.GetList(empresaId).ToDictionary(um => um.ID, um => um.Abreviacion);
                monedas = Moneda.GetList().ToDictionary(m => m.ID, m => m.Clave);
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new Producto());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Producto();
                    item.Fill(record);
                    item.UMEntrada = unidadesMedida.ContainsKey(item.UnidadMedidaEntradaID) ? unidadesMedida[item.UnidadMedidaEntradaID] : "";
                    item.UMSalida = unidadesMedida.ContainsKey(item.UnidadMedidaSalidaID) ? unidadesMedida[item.UnidadMedidaSalidaID] : "";
                    item.MonedaPrecioClave = monedas.ContainsKey(item.MonedaPrecioID) ? monedas[item.MonedaPrecioID] : "";
                    item.MonedaCostoClave = monedas.ContainsKey(item.MonedaCostoID) ? monedas[item.MonedaCostoID] : "";
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Producto().objName + " list");
            }

            return itemList;
        }
        public static Producto GetByCodigo(int empresaId, string codigo)
        {
            Producto producto;
            ASDatabase.ASDBRecord record;

            producto = new Producto();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Producto().tblName + " WHERE empresa_id=@empresa_id AND codigo=@codigo AND activo=1 AND borrado=0",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("codigo", codigo));

                if (record != null)
                {
                    producto.Fill(record);
                    producto.AfterRead();
                }
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar producto por código.", e);
            }

            return producto;
        }
        public static Producto GetByCodigoBarras(int empresaId, string codigo)
        {
            Producto producto;
            ASDatabase.ASDBRecord record;

            producto = new Producto();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new Producto().tblName + " WHERE empresa_id=@empresa_id AND codigo_barras=@codigo AND activo=1 AND borrado=0",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("codigo", codigo));

                if (record != null)
                {
                    producto.Fill(record);
                    producto.AfterRead();
                }
            }
            catch (Exception e)
            {
                throw new ASException("Error al buscar producto por código de barras.", e);
            }

            return producto;
        }

        public double GetUnidadMedidaFactor(int unidadMedidaFrom, int unidadMedidaTo)
        {
            ProductoUnidadMedida productoUnidadMedida;

            if (unidadMedidaFrom == unidadMedidaTo)
                return 1;
            else if (unidadMedidaFrom == UnidadMedidaEntradaID && unidadMedidaTo == UnidadMedidaSalidaID)
                return UnidadMedidaFactor;
            else
            {
                productoUnidadMedida = UnidadesMedida.FirstOrDefault(pum => pum.UnidadMedidaID == unidadMedidaTo);
                return productoUnidadMedida == null ? 1 : !productoUnidadMedida.Invertido ? productoUnidadMedida.Factor : 1 / productoUnidadMedida.Factor;
            }
        }

        public static List<Producto> Buscar(List<Producto> lista, string textoBuscar)
        {
            textoBuscar = textoBuscar.ToLower().Trim();
            if (!String.IsNullOrEmpty(textoBuscar))
                lista = lista.FindAll(l =>
                    (l.Codigo ?? "").ToLower().Trim().Contains(textoBuscar) || l.Nombre.ToLower().Trim().Contains(textoBuscar) ||
                    l.Cuenta?.ToLower().Trim() == textoBuscar);

            return lista;
        }
        #endregion

        #region Implement IProducto
        public List<IExistencia> GetExistencias(IAlmacen almacen, ILocalidad localidad) =>
            Existencia.GetExistenciaProducto(ID, ((Almacen)almacen)?.ID ?? -1, ((Localidad)localidad)?.ID ?? -1).Select(e => (IExistencia)e).ToList();
        public IExistencia AddExistencia(IAlmacen almacen, int unidadMedidaId)
        {
            IExistencia existencia;

            existencia = new Existencia();
            existencia.ProductoID = ID;
            existencia.AlmacenID = ((Almacen)almacen).ID;
            existencia.UnidadMedidaID = unidadMedidaId;
            existencia.Save();

            return existencia;
        }
        public IExistencia AddExistencia(ILocalidad localidad, int unidadMedidaId)
        {
            IExistencia existencia;

            existencia = new Existencia();
            existencia.ProductoID = ID;
            existencia.AlmacenID = ((Localidad)localidad).AlmacenID;
            existencia.LocalidadID = ((Localidad)localidad).ID;
            existencia.UnidadMedidaID = unidadMedidaId;
            existencia.Save();

            return existencia;
        }
        #endregion
    }
}
