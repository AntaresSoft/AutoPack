using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ControlFolio : ASEObject
    {
        #region Public Enumerators
        public enum TipoFolio { None, Clientes, Proveedores, Cotizaciones, OrdenesCompra, Gastos, Factura, NotaCredito, ComprobantePago, ReciboNomina, ComprobanteTraslado,
            Entrada, Salida, ConteoCiclico, Remisiones, Oportunidades
        }
        #endregion

        #region Private Fields
        private int _empresa_id;
        private string _tipo;
        private string _serie;
        private int _sig_folio;

        private Empresa _empresa;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public TipoFolio Tipo
        {
            get => _tipo == null ? TipoFolio.None : (TipoFolio)Enum.Parse(typeof(TipoFolio), _tipo);
            internal set => _tipo = value.ToString();
        }
        public string Serie
        {
            get => _serie;
            internal set => _serie = value;
        }
        public int SigFolio
        {
            get => _sig_folio;
            internal set => _sig_folio = value;
        }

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
        #endregion

        #region Constructors
        public ControlFolio() : base() { }
        public ControlFolio(int id) : base(id) { }
        public ControlFolio(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_control_folios";
            objName = "ControlFolio";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(empresa_id, tipo, serie, sig_folio) VALUES (@empresa_id, @tipo, @serie, @sig_folio)";
            sqlUpdate = "UPDATE " + tblName + " SET serie=@serie, sig_folio=@sig_folio WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();

            _empresa_id = -1;
            _tipo = null;
            _serie = null;
            _sig_folio = 1;

            _empresa = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("tipo", _tipo);
            record.AddColumn("serie", _serie);
            record.AddColumn("sig_folio", _sig_folio);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "tipo": _tipo = field.ValueString(); break;
                    case "serie": _serie = field.ValueString(); break;
                    case "sig_folio": _sig_folio = field.ValueInt32(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ControlFolio obj = new ControlFolio();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static List<ControlFolio> GetList(int empresaId, bool addEmpty = false)
        {
            string sql;
            ControlFolio item;
            List<ControlFolio> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ControlFolio>();
            sql = @"SELECT * FROM " + new ControlFolio().tblName + " WHERE empresa_id=@empresa_id";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new ControlFolio());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ControlFolio();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ControlFolio().objName + " list");
            }

            return itemList;
        }
        public static List<ControlFolio> GetSeriesList(int empresaId, TipoFolio tipoFolio, bool addEmpty = false)
        {
            string sql;
            ControlFolio item;
            List<ControlFolio> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ControlFolio>();
            sql = @"SELECT * FROM " + new ControlFolio().tblName + " WHERE empresa_id=@empresa_id AND tipo=@tipo";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("tipo", tipoFolio.ToString()));
                if (addEmpty)
                    itemList.Add(new ControlFolio());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ControlFolio();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ControlFolio().objName + " list");
            }

            return itemList;
        }
        public static ControlFolio GetFolioByTipo(int empresaId, TipoFolio tipoFolio, bool singleSerie = false)
        {
            string sql;
            ControlFolio controlFolio;
            ASDatabase.ASDBRecord record;

            controlFolio = new ControlFolio();
            try
            {
                if (!singleSerie)
                    sql = "SELECT * FROM " + new ControlFolio().tblName + " WHERE empresa_id=@empresa_id AND tipo=@tipo AND serie IS NULL";
                else
                    sql = "SELECT TOP 1 * FROM " + new ControlFolio().tblName + " WHERE empresa_id=@empresa_id AND tipo=@tipo";
                record = ASDatabase.FillRecord(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("tipo", tipoFolio.ToString()));

                if (record != null)
                    controlFolio.Fill(record);
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, string.Format("Ocurrió un error al buscar folio por tipo. ({0})", tipoFolio.ToString()));
            }

            return controlFolio;
        }
        public static ControlFolio GetFolioByTipoSerie(int empresaId, TipoFolio tipoFolio, string serie)
        {
            ControlFolio controlFolio;
            ASDatabase.ASDBRecord record;

            controlFolio = new ControlFolio();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new ControlFolio().tblName + 
                    " WHERE empresa_id=@empresa_id AND tipo=@tipo AND serie=@serie",
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("tipo", tipoFolio.ToString()),
                    ASDatabase.ASDBParameter.CreateParameter("serie", serie));

                if (record != null)
                    controlFolio.Fill(record);
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, string.Format("Ocurrió un error al buscar folio por tipo. ({0})", tipoFolio.ToString()));
            }

            return controlFolio;
        }
        public static string GetSerieSingleSerie(int empresaId, TipoFolio tipoFolio) => GetFolioByTipo(empresaId, tipoFolio, true)?.Serie;
        public static int GetSigFolio(int empresaId, TipoFolio tipoFolio, bool actualizar = true, bool singleSerie = false)
        {
            int sigFolio;
            ControlFolio controlFolio;

            if (tipoFolio == TipoFolio.None)
                return 0;

            try
            {
                controlFolio = GetFolioByTipo(empresaId, tipoFolio, singleSerie);
                if (controlFolio.ID == -1)
                {
                    controlFolio.EmpresaID = empresaId;
                    controlFolio.Tipo = tipoFolio;
                    controlFolio.SigFolio = 1;
                    if (actualizar)
                        controlFolio.Save();
                }

                sigFolio = controlFolio.SigFolio;

                if (actualizar)
                {
                    controlFolio.SigFolio++;
                    controlFolio.Save();
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, string.Format("Ocurrió un error al intentar obtener el siguiente número de folio. ({0})", tipoFolio.ToString()));
            }

            return sigFolio;
        }
        public static int GetSigFolio(int empresaId, TipoFolio tipoFolio, string serie, bool actualizar = true)
        {
            int sigFolio;
            ControlFolio controlFolio;

            if (tipoFolio == TipoFolio.None)
                return 0;

            try
            {
                controlFolio = GetFolioByTipoSerie(empresaId, tipoFolio, serie);
                if (controlFolio.ID == -1)
                {
                    controlFolio.EmpresaID = empresaId;
                    controlFolio.Tipo = tipoFolio;
                    controlFolio.Serie = serie;
                    controlFolio.SigFolio = 1;
                    if (actualizar)
                        controlFolio.Save();
                }

                sigFolio = controlFolio.SigFolio;

                if (actualizar)
                {
                    controlFolio.SigFolio++;
                    controlFolio.Save();
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, string.Format("Ocurrió un error al intentar obtener el siguiente número de folio. ({0})", tipoFolio.ToString()));
            }

            return sigFolio;
        }
        public static void SetSigFolio(int empresaId, TipoFolio tipoFolio, int sigFolio, string serie = null, bool updateSerie = false)
        {
            ControlFolio controlFolio;

            if (tipoFolio == TipoFolio.None)
                return;

            try
            {
                if (!updateSerie && serie == null)
                    controlFolio = GetFolioByTipo(empresaId, tipoFolio);
                else if (!updateSerie)
                    controlFolio = GetFolioByTipoSerie(empresaId, tipoFolio, serie);
                else
                    controlFolio = GetSeriesList(empresaId, tipoFolio).FirstOrDefault();

                if (controlFolio == null || controlFolio.NotSet)
                    controlFolio = new ControlFolio() { EmpresaID = empresaId, Tipo = tipoFolio };

                controlFolio.Serie = string.IsNullOrWhiteSpace(serie) ? null : serie;
                controlFolio.SigFolio = sigFolio;
                controlFolio.Save();
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, string.Format("Ocurrió un error al intentar guardar siguiente número de folio. ({0})", tipoFolio.ToString()));
            }
        }

        public static void GetSigFolioCustom(int empresaId, string table, bool año, bool mes, bool dia, out int? prefijoNumero, out int numero, bool fullAño = false)
        {
            string sql, prefijo;
            ControlFolio controlFolio;

            controlFolio = new ControlFolio();
            try
            {
                prefijo = "";
                if (año) prefijo += DateTime.Today.ToString(fullAño ? "yyyy" : "yy");
                if (mes) prefijo += DateTime.Today.ToString("MM");
                if (dia) prefijo += DateTime.Today.ToString("dd");
                prefijoNumero = prefijo == "" ? null : (int?)Convert.ToInt32(prefijo);

                sql = "SELECT ISNULL(MAX(CAST(numero AS int)),0) FROM " + table + " WHERE empresa_id=@empresa_id" +
                    (prefijoNumero == null ? "" : " AND prefijo_numero=@prefijo_numero");

                numero = Convert.ToInt32(ASDatabase.ExecuteScalar(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("prefijo_numero", prefijoNumero == null ? 0 : prefijoNumero)));
                numero++;
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, string.Format("Ocurrió un error al buscar siguiente folio."));
            }
        }
        public static void GetSigFolioInvoice(int empresaId, string table, bool año, bool mes, bool dia, out int? prefijoNumero, out int numero, bool fullAño = false)
        {
            string sql, prefijo;
            ControlFolio controlFolio;

            controlFolio = new ControlFolio();
            try
            {
                prefijo = "";
                if (año) prefijo += DateTime.Today.ToString(fullAño ? "yyyy" : "yy");
                if (mes) prefijo += DateTime.Today.ToString("MM");
                if (dia) prefijo += DateTime.Today.ToString("dd");
                prefijoNumero = prefijo == "" ? null : (int?)Convert.ToInt32(prefijo);

                sql = "SELECT ISNULL(MAX(CAST(numero AS int)),0) FROM " + table + " WHERE empresa_id=@empresa_id" +
                    (prefijoNumero == null ? "" : " AND serie=@serie");

                numero = Convert.ToInt32(ASDatabase.ExecuteScalar(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId),
                    ASDatabase.ASDBParameter.CreateParameter("serie", prefijoNumero == null ? 0 : prefijoNumero)));
                numero++;
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, string.Format("Ocurrió un error al buscar siguiente folio."));
            }
        }
        #endregion
    }
}
