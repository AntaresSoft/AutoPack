using AntaresSoft;
using AntaresSoft.ASEntities;
using AntaresSoft.ASWebFrameworkLib;
using AntaresSoft.Modulos;
using System;
using System.IO;

namespace ERPAutoPack.DataObjects.ASEntities
{
    public class EmpresaConfigCFDI : ASEObject
    {
        #region Private Fields
        private int _empresa_id;
        private string _csd_certificado;
        private string _csd_certificado_serie;
        private DateTime? _csd_fechai;
        private DateTime? _csd_fechaf;
        private string _csd_cert_path;
        private string _csd_key_path;
        private string _lugar_expedicion;
        private string _cuenta_beneficiario;
        private string _rfc_cuenta_beneficiario;
        private string _version_comprobante;
        private string _version_pago;
        private string _version_nomina;
        #endregion

        #region Public Properties
        public int EmpresaID
        {
            get => _empresa_id;
            set => _empresa_id = value;
        }
        public string CSDCertificado
        {
            get => _csd_certificado;
            set => _csd_certificado = value;
        }
        public string CSDCertificadoSerie
        {
            get => _csd_certificado_serie;
            set => _csd_certificado_serie = value;
        }
        public DateTime? CSDFechaI
        {
            get => _csd_fechai;
            set => _csd_fechai = value;
        }
        public DateTime? CSDFechaF
        {
            get => _csd_fechaf;
            set => _csd_fechaf = value;
        }
        public string CSDCertPath
        {
            get => _csd_cert_path;
            set => _csd_cert_path = value;
        }
        public string CSDKeyPath
        {
            get => _csd_key_path;
            set => _csd_key_path = value;
        }
        public string LugarExpedicion
        {
            get => _lugar_expedicion?.Trim();
            set => _lugar_expedicion = value?.Trim();
        }
        public string CuentaBeneficiario
        {
            get => _cuenta_beneficiario?.ToUpper().Trim();
            set => _cuenta_beneficiario = value?.ToUpper().Trim();
        }
        public string RFCCuentaBeneficiario
        {
            get => _rfc_cuenta_beneficiario?.ToUpper().Trim();
            set => _rfc_cuenta_beneficiario = value?.ToUpper().Trim();
        }
        public string VersionComprobante
        {
            get => _version_comprobante;
            set => _version_comprobante = value;
        }
        public string VersionPago
        {
            get => _version_pago;
            set => _version_pago = value;
        }
        public string VersionNomina
        {
            get => _version_nomina;
            set => _version_nomina = value;
        }
        #endregion

        #region Constructors
        public EmpresaConfigCFDI() : base() { }
        public EmpresaConfigCFDI(int id) : base(id) { }
        public EmpresaConfigCFDI(string sId) : base(sId) { }
        #endregion

        #region Override Methods
        protected override void Init()
        {
            tblName = "tbl_empresa_configcfdi";
            objName = "EmpresaConfigCFDI";
            sqlSelect = "SELECT * FROM " + tblName + " WHERE empresa_id=@id";
            sqlInsert = "INSERT INTO " + tblName + @"(empresa_id, csd_certificado, csd_certificado_serie, csd_fechai, csd_fechaf, csd_cert_path, csd_key_path, 
                    lugar_expedicion, cuenta_beneficiario, rfc_cuenta_beneficiario, version_comprobante, version_pago, version_nomina)
                VALUES (@empresa_id, @csd_certificado, @csd_certificado_serie, @csd_fechai, @csd_fechaf, @csd_cert_path, @csd_key_path,
                    @lugar_expedicion, @cuenta_beneficiario, @rfc_cuenta_beneficiario, @version_comprobante, @version_pago, @version_nomina)";
            sqlUpdate = "UPDATE " + tblName + @" SET csd_certificado=@csd_certificado, csd_certificado_serie=@csd_certificado_serie,
                    csd_fechai=@csd_fechai, csd_fechaf=@csd_fechaf, csd_cert_path=@csd_cert_path, csd_key_path=@csd_key_path,
                    lugar_expedicion=@lugar_expedicion, cuenta_beneficiario=@cuenta_beneficiario, rfc_cuenta_beneficiario=@rfc_cuenta_beneficiario,
                    version_comprobante=@version_comprobante, version_pago=@version_pago, version_nomina=@version_nomina
                WHERE id=@id";
            sqlDelete = "";
        }

        public override void Initialize()
        {
            base.Initialize();
            _empresa_id = -1;
            _csd_certificado = null;
            _csd_certificado_serie = null;
            _csd_fechai = null;
            _csd_fechaf = null;
            _csd_cert_path = null;
            _csd_key_path = null;
            _lugar_expedicion = null;
            _cuenta_beneficiario = null;
            _rfc_cuenta_beneficiario = null;
            _version_comprobante = null;
            _version_pago = null;
            _version_nomina = null;
        }

        protected override void SetRecordForSave(ASDatabase.ASDBRecord record)
        {
            record.AddColumn("empresa_id", _empresa_id);
            record.AddColumn("csd_certificado", _csd_certificado);
            record.AddColumn("csd_certificado_serie", _csd_certificado_serie);
            record.AddColumn("csd_fechai", _csd_fechai);
            record.AddColumn("csd_fechaf", _csd_fechaf);
            record.AddColumn("csd_cert_path", _csd_cert_path);
            record.AddColumn("csd_key_path", _csd_key_path);
            record.AddColumn("lugar_expedicion", _lugar_expedicion);
            record.AddColumn("cuenta_beneficiario", _cuenta_beneficiario);
            record.AddColumn("rfc_cuenta_beneficiario", _rfc_cuenta_beneficiario);
            record.AddColumn("version_comprobante", _version_comprobante);
            record.AddColumn("version_pago", _version_pago);
            record.AddColumn("version_nomina", _version_nomina);
        }

        protected override void ReadFieldsFromRecord(ASDatabase.ASDBRecord record)
        {
            foreach (ASDatabase.ASDBField field in record)
            {
                switch (field.Name)
                {
                    case "empresa_id": _empresa_id = field.ValueInt32(); break;
                    case "csd_certificado": _csd_certificado = field.ValueString(); break;
                    case "csd_certificado_serie": _csd_certificado_serie = field.ValueString(); break;
                    case "csd_fechai": _csd_fechai = field.ValueDateTime(true); break;
                    case "csd_fechaf": _csd_fechaf = field.ValueDateTime(true); break;
                    case "csd_cert_path": _csd_cert_path = field.ValueString(); break;
                    case "csd_key_path": _csd_key_path = field.ValueString(); break;
                    case "lugar_expedicion": _lugar_expedicion = field.ValueString(); break;
                    case "cuenta_beneficiario": _cuenta_beneficiario = field.ValueString(); break;
                    case "rfc_cuenta_beneficiario": _rfc_cuenta_beneficiario = field.ValueString(); break;
                    case "version_comprobante": _version_comprobante = field.ValueString(); break;
                    case "version_pago": _version_pago = field.ValueString(); break;
                    case "version_nomina": _version_nomina = field.ValueString(); break;
                    default: break;
                }
            }
        }
        #endregion

        #region Private Methods
        #endregion

        #region Public Methods
        public static void SetArchivosCSD(int empresaId, string certPath, string keyPath, string clavePrivada)
        {
            CSD csd;
            EmpresaConfigCFDI configCfdi;

            try
            {
                // Abrir CSD y validar
                csd = new CSD(FrameworkUtilities.MapPath(certPath), FrameworkUtilities.MapPath(keyPath));
                if (csd.ValidarCSD(clavePrivada))
                {
                    csd.AbrirCertificado();

                    configCfdi = new EmpresaConfigCFDI(empresaId);
                    if (configCfdi.NotSet)
                    {
                        configCfdi = new EmpresaConfigCFDI();
                        configCfdi.EmpresaID = empresaId;
                    }

                    configCfdi.CSDCertPath = certPath;
                    configCfdi.CSDKeyPath = keyPath;
                    configCfdi.CSDCertificado = Convert.ToBase64String(System.IO.File.ReadAllBytes(FrameworkUtilities.MapPath(certPath)));
                    configCfdi.CSDCertificadoSerie = csd.CertificadoSerie;
                    configCfdi.CSDFechaI = csd.CertificadoFechaI;
                    configCfdi.CSDFechaF = csd.CertificadoFechaF;

                    configCfdi.Save();
                }
            }
            catch (Exception e)
            {
                try
                {
                    if (File.Exists(FrameworkUtilities.MapPath(certPath)))
                        File.Delete(FrameworkUtilities.MapPath(certPath));
                    if (File.Exists(FrameworkUtilities.MapPath(keyPath)))
                        File.Delete(FrameworkUtilities.MapPath(keyPath));
                }
                catch
                { }
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al guardar datos del CSD.");
            }
        }
        public static string GetCSDCertFilePath(int empresa_id)
        {
            string certPath;
            EmpresaConfigCFDI empresaConfigCfdi;

            empresaConfigCfdi = new EmpresaConfigCFDI(empresa_id);
            certPath = empresaConfigCfdi.CSDCertPath;
            if (String.IsNullOrEmpty(certPath))
                return null;
            else
                return FrameworkUtilities.MapPath(certPath);
        }
        public static string GetCSDKeyFilePath(int empresa_id)
        {
            string keyPath;
            EmpresaConfigCFDI empresaConfigCfdi;

            empresaConfigCfdi = new EmpresaConfigCFDI(empresa_id);
            keyPath = empresaConfigCfdi.CSDKeyPath;
            if (String.IsNullOrEmpty(keyPath))
                return null;
            else
                return FrameworkUtilities.MapPath(keyPath);
        }

        public static bool ValidarEmpresaCSD(int empresa_id)
        {
            string error_msg;
            EmpresaConfigCFDI configCfdi;

            try
            {
                error_msg = null;
                configCfdi = new EmpresaConfigCFDI(empresa_id);

                if (configCfdi == null || configCfdi.NotSet)
                    error_msg = "Empresa no encontrada.";
                else
                {
                    if (String.IsNullOrEmpty(configCfdi.CSDCertificadoSerie))
                        error_msg = "El Certfificado de Sello Digital (CSD) no ha sido cargado al sistema.";
                    else if (String.IsNullOrEmpty(Convert.ToString(configCfdi.CSDFechaF)))
                        error_msg = "Error al validar fecha de expiracion del certificado. Verifique y vuelva a cargar el certificado.";
                    else if (configCfdi.CSDFechaF <= DateTime.Now)
                        error_msg = "El CSD ha expirado. Adquiera un nuevo Certificado de Sello Digital y agreguelo en los datos de la empresa.";
                }

                if (error_msg != null)
                    throw new ASSafeMessageException(error_msg);
            }
            catch (ASSafeMessageException e)
            {
                throw e;
            }
            catch (Exception e)
            {
                throw ASUtilities.ThrowASException(e, "Ocurrió un error al intentar validar CSD");
            }
            return true;
        }
        #endregion
    }

    #region Helper
    public static class EmpresaConfigCFDIHelper
    {
        public static EmpresaConfigCFDI ConfigCFDI(this Empresa empresa)
        {
            EmpresaConfigCFDI configCfdi;

            configCfdi = new EmpresaConfigCFDI(empresa.ID);
            if (configCfdi.NotSet)
            {
                configCfdi.EmpresaID = empresa.ID;
                configCfdi.VersionComprobante = ASFacturas._VersionComprobante;
                configCfdi.VersionPago = ASFacturas._VersionPago;
                configCfdi.VersionNomina = ASFacturas._VersionNomina;
                configCfdi.Save();
            }

            return configCfdi;
        }
    }
    #endregion
}
