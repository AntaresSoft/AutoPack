using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class Vendedor : ASEObject
    {
        #region Private Fields
        private int _empresa_id;
        private DateTime _fecha_alta;
        private string _nombre;
        private bool _borrado;
        #endregion

        #region Public Properties
        public int EempresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public DateTime FechaAlta
        {
            get => _fecha_alta;
            private set => _fecha_alta = value;
        }
        public string Nombre
        {
            get => _nombre;
            set => _nombre = value;
        }
        public bool Borrado
        {
            get => _borrado;
            set => _borrado = value;
        }
        #endregion

        #region Constructors
        public Vendedor() : base() { }
        public Vendedor(int id) : base(id) { }
        public Vendedor(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_vendedores";
            objName = "Vendedor";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(empresa_id, fecha_alta, nombre) VALUES (@empresa_id, @fecha_alta, @nombre)";
            sqlUpdate = "UPDATE " + tblName + " SET nombre=@nombre, borrado=@borrado WHERE id=@id";
            sqlDelete = "UPDATE " + tblName + " SET borrado=1 WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _fecha_alta = DateTime.Now;
            _nombre = null;
            _borrado = false;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("fecha_alta", _fecha_alta);
            record.AddColumn("nombre", _nombre);
            record.AddColumn("borrado", _borrado);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "fecha_alta": _fecha_alta = field.ValueDateTime(); break;
                    case "nombre": _nombre = field.ValueString(); break;
                    case "borrado": _borrado = field.ValueBoolean(); break;
                    default: break;
                }
            }
        }

        protected override bool BeforeSave()
        {
            // Validar que no se repita el código
            ValidateNotDuplicated(_empresa_id, _nombre, id);

            return base.BeforeSave();
        }

        protected override void AfterSave()
        {
            ActualizarNombre();
        }

        public static void Delete(int id)
        {
            Vendedor obj = new Vendedor();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        private static void ValidateNotDuplicated(int empresaId, string nombre, int? id)
        {
            Vendedor vendedor;

            vendedor = Vendedor.GetList(empresaId).FirstOrDefault(v => v.Nombre?.ToLower() == nombre?.ToLower());
            if (vendedor != null && vendedor.ID != -1 && vendedor.ID != id)
                throw new ASSafeMessageException(string.Format("Nombre de vendedor ya existe", nombre));
        }
        private void ActualizarNombre()
        {
            try
            {
                ASDatabase.ExecuteNonQuery("UPDATE " + Cotizacion.TblName + " SET representante_ventas=@vendedor WHERE vendedor_id=@vendedor_id",
                    ASDatabase.ASDBParameter.CreateParameter("vendedor", Nombre),
                    ASDatabase.ASDBParameter.CreateParameter("vendedor_id", ID));

                ASDatabase.ExecuteNonQuery("UPDATE " + new Factura(ComprobanteCFDI.ComprobanteCFDIEmitidoRecibido.None).TblName + " SET vendedor=@vendedor WHERE vendedor_id=@vendedor_id",
                    ASDatabase.ASDBParameter.CreateParameter("vendedor", Nombre),
                    ASDatabase.ASDBParameter.CreateParameter("vendedor_id", ID));
            }
            catch (Exception e)
            {
                throw new ASException("Ocurrió un error al intentar actualizar el nombre del vendedor", e);
            }
        }
        #endregion

        #region Public Methods
        public static List<Vendedor> GetList(int empresaId, bool addEmpty = false)
        {
            string sql;
            Vendedor item;
            List<Vendedor> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Vendedor>();
            sql = @"SELECT * FROM " + new Vendedor().tblName + " WHERE empresa_id=@empresa_id AND borrado=0";
            try
            {
                asTable = ASDatabase.FillTable(sql,
                    ASDatabase.ASDBParameter.CreateParameter("empresa_id", empresaId));
                if (addEmpty)
                    itemList.Add(new Vendedor());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Vendedor();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new Vendedor().objName + " list");
            }

            return itemList;
        }
        #endregion
    }
}
