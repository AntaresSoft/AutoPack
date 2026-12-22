using AntaresSoft;
using AntaresSoft.ASEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class ConteoCiclico : ASEObject
    {
        #region Private Fields
        private int _empresa_id;
        private int _creado_por_id;
        private DateTime _fecha;
        private int _numero;
        private string _notas;
        private bool _capturado;
        private bool _completado;
        private DateTime? _fecha_completado;
        private int _entrada_id;
        private int _salida_id;
        private bool _cancelado;

        private Empresa _empresa;
        private AppUser _creadoPor;
        private Entrada _entrada;
        private Salida _salida;

        private List<ConteoCiclicoLocalidad> _localidades;
        private bool _localidadesLoaded;
        private List<ConteoCiclicoRegistro> _registros;
        private bool _registrosLoaded;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public int CreadoPorID
        {
            get => _creado_por_id;
            set => _creado_por_id = value;
        }
        public DateTime Fecha
        {
            get => _fecha;
            set => _fecha = value;
        }
        public int Numero
        {
            get => _numero;
            private set => _numero = value;
        }
        public string Notas
        {
            get => _notas;
            set => _notas = value;
        }
        public bool Capturado
        {
            get => _capturado;
            set => _capturado = value;
        }
        public bool Completado
        {
            get => _completado;
            private set => _completado = value;
        }
        public DateTime? FechaCompletado
        {
            get => _fecha_completado;
            private set => _fecha_completado = value;
        }
        public int EntradaID
        {
            get => _entrada_id;
            private set => _entrada_id = value;
        }
        public int SalidaID
        {
            get => _salida_id;
            private set => _salida_id = value;
        }
        public bool Cancelado
        {
            get => _cancelado;
            private set => _cancelado = value;
        }
        public string Estatus => Cancelado ? "CANCELADO" : Completado ? "COMPLETADO" : Capturado ? "CAPTURADO" : "CREADO";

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
        public AppUser CreadoPor
        {
            get
            {
                if (_creadoPor == null)
                    _creadoPor = new AppUser();
                if (_creado_por_id != -1 && _creadoPor.NotSet)
                    _creadoPor.Read(_creado_por_id);
                return _creadoPor;
            }
        }
        public Entrada Entrada
        {
            get
            {
                if (_entrada == null)
                    _entrada = new Entrada();
                if (_entrada_id != -1 && _entrada.NotSet)
                    _entrada.Read(_entrada_id);
                return _entrada;
            }
        }
        public Salida Salida
        {
            get
            {
                if (_salida == null)
                    _salida = new Salida();
                if (_salida_id != -1 && _salida.NotSet)
                    _salida.Read(_salida_id);
                return _salida;
            }
        }

        public List<ConteoCiclicoLocalidad> Localidades
        {
            get
            {
                GetLocalidades();
                return _localidades;
            }
        }
        public List<ConteoCiclicoRegistro> Registros
        {
            get
            {
                GetRegistros();
                return _registros;
            }
        }
        #endregion

        #region Constructors
        public ConteoCiclico() : base() { }
        public ConteoCiclico(int id) : base(id) { }
        public ConteoCiclico(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_conteos_ciclicos";
            objName = "ConteoCiclico";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE id=@id";
            sqlInsert = "INSERT INTO " + tblName + "(empresa_id, creado_por_id, fecha, numero) VALUES (@empresa_id, @creado_por_id, @fecha, @numero)";
            sqlUpdate = "UPDATE " + tblName + @" SET notas=@notas, capturado=@capturado, completado=@completado, fecha_completado=@fecha_completado, 
                    entrada_id=@entrada_id, salida_id=@salida_id, cancelado=@cancelado 
                WHERE id=@id";
            sqlDelete = "DELETE FROM " + tblName + " WHERE id=@id";
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _creado_por_id = -1;
            _fecha = DateTime.Now;
            _numero = 0;
            _notas = null;
            _capturado = false;
            _completado = false;
            _fecha_completado = null;
            _entrada_id = -1;
            _salida_id = -1;
            _cancelado = false;

            _creadoPor = null;
            _entrada = null;
            _salida = null;

            _empresa = null;
            _localidades = new List<ConteoCiclicoLocalidad>();
            _registros = new List<ConteoCiclicoRegistro>();
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            if (IsNew)
            {
                _creado_por_id = WebAppUtilities.CurrentUserID;
                _numero = GetSigFolio(EmpresaID);
            }

            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("creado_por_id", _creado_por_id);
            record.AddColumn("fecha", _fecha);
            record.AddColumn("numero", _numero);
            record.AddColumn("notas", _notas);
            record.AddColumn("capturado", _capturado);
            record.AddColumn("completado", _completado);
            record.AddColumn("fecha_completado", _fecha_completado);
            record.AddColumn("entrada_id", _entrada_id, -1);
            record.AddColumn("salida_id", _salida_id, -1);
            record.AddColumn("cancelado", _cancelado);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "creado_por_id": _creado_por_id = field.ValueInt32(); break;
                    case "fecha": _fecha = field.ValueDateTime(); break;
                    case "numero": _numero = field.ValueInt32(); break;
                    case "notas": _notas = field.ValueString(); break;
                    case "capturado": _capturado = field.ValueBoolean(); break;
                    case "completado": _completado = field.ValueBoolean(); break;
                    case "fecha_completado": _fecha_completado = field.ValueDateTime(true); break;
                    case "entrada_id": _entrada_id = field.ValueInt32(-1); break;
                    case "salida_id": _salida_id = field.ValueInt32(-1); break;
                    case "cancelado": _cancelado = field.ValueBoolean(); break;
                    default: break;
                }
            }
        }

        public static void Delete(int id)
        {
            ConteoCiclico obj = new ConteoCiclico();
            Delete(id, obj.sqlDelete, obj.objName);
        }
        #endregion

        #region Private Methods
        private static int GetSigFolio(int empresaId) => ControlFolio.GetSigFolio(empresaId, ControlFolio.TipoFolio.ConteoCiclico);
        private void GetLocalidades()
        {
            if (!_localidadesLoaded)
                _localidades = ConteoCiclicoLocalidad.GetListByConteoCiclicoID(ID);

            _localidadesLoaded = true;
        }
        private void GetRegistros()
        {
            if (!_registrosLoaded)
                _registros = ConteoCiclicoRegistro.GetListByConteoCiclicoID(ID);

            _registrosLoaded = true;
        }
        #endregion

        #region Public Methods
        public static List<ConteoCiclico> GetList(bool addEmpty = false)
        {
            string sql;
            ConteoCiclico item;
            List<ConteoCiclico> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<ConteoCiclico>();
            sql = @"SELECT * FROM " + new ConteoCiclico().tblName;
            try
            {
                asTable = ASDatabase.FillTable(sql);
                if (addEmpty)
                    itemList.Add(new ConteoCiclico());
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new ConteoCiclico();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "An error has occurred when trying to read " + new ConteoCiclico().objName + " list");
            }

            return itemList;
        }
        public static ConteoCiclico GetConteoCiclicoByNumero(int numero)
        {
            ConteoCiclico conteoCiclico;
            ASDatabase.ASDBRecord record;

            conteoCiclico = new ConteoCiclico();
            try
            {
                record = ASDatabase.FillRecord("SELECT * FROM " + new ConteoCiclico().tblName + " WHERE numero=@numero",
                    ASDatabase.ASDBParameter.CreateParameter("numero", numero));

                if (record != null)
                    conteoCiclico.Fill(record);
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Error al buscar conteo cíclico por número.");
            }

            return conteoCiclico;
        }
        public void GetProductos()
        {
            ConteoCiclicoRegistro registro;

            if (Cancelado)
                throw new ASSafeMessageException("Este conto cíclico está cancelado. No se puede proceder con la operación solicitada");
            else if (Completado)
                throw new ASSafeMessageException("El conteo cíclico ya ha sido completado. No puede ser modificado.");
            else if (EntradaID != -1 || SalidaID != -1)
                throw new ASSafeMessageException("El conteo cíclico está en proceso de completarse. No puede ser modificado.");

            foreach (ConteoCiclicoRegistro reg in Registros)
                ConteoCiclicoRegistro.Delete(reg.ID);
            Registros.Clear();

            _localidadesLoaded = false;
            foreach (ConteoCiclicoLocalidad localidad in Localidades)
            {
                foreach (Existencia existencia in Existencia.GetExistenciaLocalidad(localidad.LocalidadID))
                    if (existencia.Cantidad > 0)
                    {
                        registro = new ConteoCiclicoRegistro();
                        registro.ConteoCiclicoID = ID;
                        registro.AlmacenID = existencia.AlmacenID;
                        registro.LocalidadID = existencia.LocalidadID;
                        registro.ProductoID = existencia.ProductoID;
                        registro.UnidadMedidaID = existencia.UnidadMedidaID;
                        registro.CantidadActual = existencia.Cantidad;
                        registro.Save();
                    }
            }
        }
        public void Completar()
        {
            double cantidad;
            Entrada entrada;
            EntradaDetalle entradaDetalle;
            Salida salida;
            SalidaDetalle salidaDetalle;

            if (Cancelado)
                throw new ASSafeMessageException("Este conto cíclico está cancelado. No se puede proceder con la operación solicitada");
            if (!Capturado || Completado)
                return;

            entrada = null;
            salida = null;

            try
            {
                if (EntradaID != -1)
                {
                    entrada = new Entrada(EntradaID);
                    foreach (EntradaDetalle detalle in entrada.Detalle.Where(d => !d.Procesado))
                        EntradaDetalle.Delete(detalle.ID);
                    entrada.ClearDetalle();
                }
                if (SalidaID != -1)
                {
                    salida = new Salida(SalidaID);
                    foreach (SalidaDetalle detalle in salida.Detalle.Where(d => !d.Procesado))
                        SalidaDetalle.Delete(detalle.ID);
                    salida.ClearDetalle();
                }

                foreach (ConteoCiclicoRegistro registro in Registros)
                {
                    if (registro.Capturado && !registro.Procesado)
                    {
                        if (registro.CantidadActual < registro.CantidadNueva)
                        {
                            cantidad = registro.CantidadNueva - registro.CantidadActual;

                            if (entrada == null)
                            {
                                entrada = Entrada.CrearEntradaEnlazada(EmpresaID, ID, "Ajuste - CC", Numero.ToString());
                                EntradaID = entrada.ID;
                                Save();
                            }

                            entradaDetalle = new EntradaDetalle();
                            entradaDetalle.EntradaID = entrada.ID;
                            entradaDetalle.ProductoID = registro.ProductoID;
                            entradaDetalle.Cantidad = cantidad;
                            entradaDetalle.AlmacenID = registro.AlmacenID;
                            entradaDetalle.LocalidadID = registro.LocalidadID;
                            entradaDetalle.UnidadMedidaID = registro.UnidadMedidaID;
                            entradaDetalle.Save();

                            registro.EntradaDetalleID = entradaDetalle.ID;
                            registro.Save();
                        }
                        else if (registro.CantidadActual > registro.CantidadNueva)
                        {
                            cantidad = registro.CantidadActual - registro.CantidadNueva;

                            if (salida == null)
                            {
                                salida = Salida.CrearSalidaEnlazada(EmpresaID, ID, "Ajuste - CC", Numero.ToString());
                                SalidaID = salida.ID;
                                Save();
                            }

                            salidaDetalle = new SalidaDetalle();
                            salidaDetalle.SalidaID = salida.ID;
                            salidaDetalle.ProductoID = registro.ProductoID;
                            salidaDetalle.Cantidad = cantidad;
                            salidaDetalle.AlmacenID = registro.AlmacenID;
                            salidaDetalle.LocalidadID = registro.LocalidadID;
                            salidaDetalle.UnidadMedidaID = registro.UnidadMedidaID;
                            salidaDetalle.Save();

                            registro.SalidaDetalleID = salidaDetalle.ID;
                            registro.Save();
                        }
                        else
                        {
                            registro.Procesado = true;
                            registro.Save();
                        }
                    }
                }

                if (entrada != null && !entrada.Procesado)
                {
                    entrada.ValidarLocalidadesBloqueadas = false;
                    entrada.Procesar();
                    foreach (ConteoCiclicoRegistro registro in Registros.Where(r => !r.Procesado))
                    {
                        entradaDetalle = new EntradaDetalle(registro.EntradaDetalleID);
                        if (entradaDetalle.Procesado)
                        {
                            registro.Procesado = true;
                            registro.Save();
                        }
                    }
                }
                if (salida != null && !salida.Procesado)
                {
                    salida.ValidarLocalidadesBloqueadas = false;
                    salida.Procesar();
                    foreach (ConteoCiclicoRegistro registro in Registros.Where(r => !r.Procesado))
                    {
                        salidaDetalle = new SalidaDetalle(registro.SalidaDetalleID);
                        if (salidaDetalle.Procesado)
                        {
                            registro.Procesado = true;
                            registro.Save();
                        }
                    }
                }

                Completado = true;
                FechaCompletado = DateTime.Now;
                Save();
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar completar la captura del conteo cíclico");
            }
        }
        public void Cancelar()
        {
            if (Cancelado)
                return;
            if (Completado)
                throw new ASSafeMessageException("El conteo cíclico ya fue completado. No puede ser ya cancelado");
            else if (EntradaID != -1 || SalidaID != -1)
                throw new ASSafeMessageException("El conteo cíclico está en proceso de ser completado. No puede ser ya cancelado");

            try
            {
                Cancelado = true;
                Save();
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar cancelar el conteo cíclico");
            }
        }

        public static List<Localidad> GetLocalidadesBloqueadas()
        {
            string sql;
            Localidad item;
            List<Localidad> itemList;
            ASDatabase.ASDBTable asTable;

            itemList = new List<Localidad>();
            sql = @"SELECT loc.*
                FROM " + new ConteoCiclico().tblName + @" cc
	                INNER JOIN " + new ConteoCiclicoLocalidad().TblName + @" ccloc ON cc.id=ccloc.conteo_ciclico_id
	                INNER JOIN " + new Localidad().TblName + @" loc ON ccloc.localidad_id=loc.id
                WHERE cc.completado=0 AND cc.cancelado=0 AND loc.borrado=0";
            try
            {
                asTable = ASDatabase.FillTable(sql);
                foreach (ASDatabase.ASDBRecord record in asTable)
                {
                    item = new Localidad();
                    item.Fill(record);
                    itemList.Add(item);
                }
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar obtener lista de localidades bloqueadas");
            }

            return itemList;
        }
        public static bool IsLocalidadBloqueada(int localidadId) => GetLocalidadesBloqueadas().Any(loc => loc.ID == localidadId);
        #endregion
    }
}
