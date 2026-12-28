using AntaresSoft;
using AntaresSoft.ASWebFrameworkLib;
using ERPAutoPack.DataObjects.ASEntities;
using AntaresSoft.CatalogosSAT;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AntaresSoft.ASWebFrameworkLib.WebFrameworkDataObjects;
using AntaresSoft.Modulos;

namespace ASWebFramework.configuration
{
    public partial class empresa : System.Web.UI.Page
    {
        #region Private Properties
        private int EmpresaID
        {
            get => (int)(ViewState["EmpresaID"] ?? -1);
            set => ViewState.Add("EmpresaID", value);
        }
        private int EmpresaDireccionID
        {
            get => (int)(ViewState["EmpresaDireccionID"] ?? -1);
            set => ViewState.Add("EmpresaDireccionID", value);
        }
        private int DireccionID
        {
            get => (int)(ViewState["DireccionID"] ?? -1);
            set => ViewState.Add("DireccionID", value);
        }
        #endregion

        #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            Security.GetPermission();

            ClearMessages();
            HidePanels();
            if (!IsPostBack)
            {
                EmpresaID = EmpresaInfo.GetEmpresaSeleccionadaID(true);
                if (!string.IsNullOrEmpty(Request.QueryString["id"]))
                    EmpresaID = Convert.ToInt32(Request.QueryString["id"]);

                ReadDataSources();
                ReadConfiguracion();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void ASTabs_Selected(object sender, EventArgs e)
        {
            SeleccionarPanel(ASTabs.SelectedLabel);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveConfiguracion())
                if (string.IsNullOrEmpty(Request.QueryString["id"]))
                    MessageBox.ShowDialog("Los cambios han sido guardados");
                else
                    Navigation.RedirectToFrameworkModule(FrameworkModules.Modules.SectionHome);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ReadConfiguracion();
        }

        protected void btnNueva_Click(object sender, EventArgs e)
        {
            ClearFieldsNuevaEmpresa();
            pnlNuevaEmpresa.Visible = true;
            txbNuevaEmpresaNombre.Focus();
        }

        protected void btnAgregarDireccion_Click(object sender, EventArgs e)
        {
            ClearFieldsDireccion();
            txbDireccion.Focus();
        }

        protected void btnSiguienteDireccion_Click(object sender, EventArgs e)
        {
            GetSiguienteDireccion();
        }

        protected void btnBorrarDireccion_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("DeleteDireccion", "¿Deseas borrar esta dirección de la empresa?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
        }

        protected void btnGuardarDireccion_Click(object sender, EventArgs e)
        {
            if (GuardarDireccion())
            {

                btnAgregarDireccion.Visible = true;
                btnSiguienteDireccion.Visible = true;
                btnSiguienteDireccion.Enabled = true;
                btnBorrarDireccion.Visible = true;
                btnGuardarDireccion.Visible = false;
                btnCancelarDireccion.Visible = false;

                btnBorrarDireccion.Enabled = EmpresaDireccionID != DireccionID;

                MessageBox.ShowDialog("Nueva dirección guardada");
            }
        }

        protected void btnCancelarDireccion_Click(object sender, EventArgs e)
        {
            ReadConfiguracion();
        }

        protected void btnSetPrincipalDireccion_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog(
                "DireccionPrincipal",
                "¿Deseas configurar esta dirección como la dirección principal de la empresa?",
                AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.YesNo);
        }

        protected void btnChangeImagen_Click(object sender, EventArgs e)
        {
            divLogo.Visible = true;
        }

        protected void btnDeleteImage_Click(object sender, EventArgs e)
        {
            MessageBox.ShowDialog("DeleteLogo", "¿Deseas borrar la imagen actual del logotipo?", AntaresSoft.ASUserControls.ASMessageBox.DialogBoxType.DeleteCancel);
        }

        protected void btnSaveImage_Click(object sender, EventArgs e)
        {
            if (SaveImage())
                ReadConfiguracion();
            else
                divLogo.Visible = true;
        }

        protected void rbtnlTipoPersona_SelectedIndexChanged(object sender, EventArgs e)
        {
            LeerRegimenesFiscales();
        }

        protected void rblstVersionComprobante_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblstVersionComprobante.SelectedValue == "3.3")
                rblstVersionPago.SelectedValue = "1.0";
            else if (rblstVersionComprobante.SelectedValue == "4.0")
                rblstVersionPago.SelectedValue = "2.0";
        }

        protected void rdblIVA_SelectedIndexChanged(object sender, EventArgs e)
        {
            divIVA.Visible = rdblIVA.SelectedValue == "0";
        }

        protected void chbRetISR_CheckedChanged(object sender, EventArgs e)
        {
            divRetISREdit.Visible = chbRetISR.Checked;
            if (divRetISREdit.Visible)
                txbRetISRPorc.Text = "10";
        }

        protected void chbRetIVA_CheckedChanged(object sender, EventArgs e)
        {
            divRetIVAEdit.Visible = chbRetIVA.Checked;
            rdblRetIVA.SelectedIndex = 0;
            divRetIVAPorc.Visible = false;
        }

        protected void rdblRetIVA_SelectedIndexChanged(object sender, EventArgs e)
        {
            divRetIVAPorc.Visible = rdblRetIVA.SelectedValue == "2";
            if (rdblRetIVA.SelectedValue == "2")
                txbRetIVAPorc.Text = (Convert.ToDouble(rdblIVA.SelectedValue == "0" || string.IsNullOrEmpty(rdblIVA.SelectedValue) ? (txbIVA.Text.Trim() == "" ? "0" : txbIVA.Text) : rdblIVA.SelectedValue) * 2 / 3).ToString("0.##");
        }

        protected void btnSubirCSD_Click(object sender, EventArgs e)
        {
            divCSD.Visible = true;
        }

        protected void btnSaveCSD_Click(object sender, EventArgs e)
        {
            if (SaveCSD())
                ReadConfiguracion();
            else
                divCSD.Visible = true;
        }

        #region Nueva Empresa
        protected void btnGuardarNuevaEmpresa_Click(object sender, EventArgs e)
        {
            Empresa nuevaEmpresa;

            if (GuardarNuevaEmpresa(out nuevaEmpresa))
            {
                EmpresaInfo.SetEmpresaSessionValues(nuevaEmpresa);
                EmpresaID = EmpresaInfo.GetEmpresaSeleccionadaID(false);
                ReadConfiguracion();
            }
            else
                pnlNuevaEmpresa.Visible = true;
        }
        #endregion

        protected void MessageBox_ButtonClick(object sender, EventArgs e)
        {
            if (MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Ok ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Yes ||
                MessageBox.ButtonResponse == AntaresSoft.ASUserControls.ASMessageBox.ButtonResponses.Delete)
            {
                switch (MessageBox.Type)
                {
                    case "DireccionPrincipal":
                        if (SetDireccionPrincipal(DireccionID))
                            ReadConfiguracion();
                        break;
                    case "DeleteDireccion":
                        BorrarDireccion();
                        break;
                    case "DeleteLogo":
                        if (DeleteImage())
                            ReadConfiguracion();
                        break;
                }
            }
        }
        #endregion

        #region Private Methods
        private void ClearMessages()
        {
            lblErrorMessageNuevaEmpresa.Text = "";
            lblErrorMessageImage.Text = "";
            lblErrorMessageCSD.Text = "";
            lblErrorMessageDireccion.Text = "";
        }

        private void HidePanels()
        {
            if (IsPostBack)
            {
                pnlNuevaEmpresa.Visible = false;
                divLogo.Visible = false;
                divCSD.Visible = false;
            }
        }

        private void ReadDataSources()
        {
            try
            {
                ASTabs.AddTabs("Datos de la Empresa", "Logotipo", "Datos Fiscales", "Certificado de Sello Digital", "Configuración Global");

                LeerRegimenesFiscales();

                ddlNuevaEmpresaPais.DataSource = CatPais.GetCatalogo(true).OrderBy(p => p.Descripcion);
                ddlNuevaEmpresaPais.DataBind();
                ddlPais.DataSource = CatPais.GetCatalogo(true).OrderBy(p => p.Descripcion);
                ddlPais.DataBind();

                ddlMonedaLocal.DataSource = Moneda.GetList(true).OrderBy(m => m.Clave);
                ddlMonedaLocal.DataBind();
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(FrameworkUtilities.HandleExceptionMessage(e, "An error occurred when trying to read data sources"));
            }
        }

        private void LeerRegimenesFiscales()
        {
            if (rbtnlTipoPersona.SelectedValue == "F")
                ddlRegimenFiscal.DataSource = CatRegimenFiscal.GetCatalogo(true).FindAll(c => ((CatRegimenFiscal)c).Fisica);
            else if (rbtnlTipoPersona.SelectedValue == "M")
                ddlRegimenFiscal.DataSource = CatRegimenFiscal.GetCatalogo(true).FindAll(c => ((CatRegimenFiscal)c).Moral);
            else
                ddlRegimenFiscal.DataSource = CatRegimenFiscal.GetCatalogo(true);
            ddlRegimenFiscal.DataBind();
        }

        private void ReadConfiguracion()
        {
            Empresa empresa;
            SysConfig sysConfig;
            SysSetting setting;
            EmpresaDatosFiscales empresaDatosFiscales;
            EmpresaConfigCFDI configCFDI;

            try
            {
                sysConfig = new SysConfig();
                setting = new SysSetting();

                // Datos de la empresa
                empresa = new Empresa(EmpresaID);
                empresaDatosFiscales = empresa.DatosFiscales();
                configCFDI = empresa.ConfigCFDI();

                if (empresa.ID != -1)
                {
                    txbNombre.Text = empresa.Nombre;
                    txbRFC.Text = empresa.RFC;
                    txbNombreFiscal.Text = empresa.NombreFiscal;
                    EmpresaDireccionID = empresa.DireccionID;
                    ReadDireccion(empresa.DireccionID);
                    btnSiguienteDireccion.Enabled = empresa.Direcciones.Count > 1;
                    btnAgregarDireccion.Visible = true;
                    btnSiguienteDireccion.Visible = true;
                    btnBorrarDireccion.Visible = true;
                    btnGuardarDireccion.Visible = false;
                    btnCancelarDireccion.Visible = false;

                    imgLogo.ImageUrl = empresa.LogoPath;
                    imgLogoChange.ImageUrl = empresa.LogoPath;
                    btnDeleteImage.Enabled = !string.IsNullOrEmpty(empresa.LogoPath);
                }

                // Datos fiscales
                if (!string.IsNullOrEmpty(empresaDatosFiscales.TipoPersona))
                    rbtnlTipoPersona.SelectedValue = empresaDatosFiscales.TipoPersona;
                else
                    rbtnlTipoPersona.SelectedIndex = -1;
                LeerRegimenesFiscales();
                if (!string.IsNullOrEmpty(empresaDatosFiscales.RegimenFiscal))
                    ddlRegimenFiscal.SelectedValue = empresaDatosFiscales.RegimenFiscal;
                else
                    ddlRegimenFiscal.SelectedIndex = 0;

                // Impuestos
                divIVA.Visible = false;
                txbIVA.Text = (empresaDatosFiscales.IVAPorc * 100).ToString("0.######");
                if (!empresaDatosFiscales.EstimuloFronterizo)
                    if ((empresaDatosFiscales.IVA * 100).ToString() == rdblIVA.Items[0].Value)
                        rdblIVA.SelectedIndex = 0;
                    else
                    {
                        rdblIVA.SelectedIndex = 2;
                        divIVA.Visible = true;
                    }
                else
                    rdblIVA.SelectedIndex = 1;
                chbRetISR.Checked = empresaDatosFiscales.RetISR;
                divRetISREdit.Visible = empresaDatosFiscales.RetISR;
                txbRetISRPorc.Text = (empresaDatosFiscales.RetISRPorc * 100).ToString("0.######");
                chbRetIVA.Checked = empresaDatosFiscales.RetIVA;
                divRetIVAEdit.Visible = empresaDatosFiscales.RetIVA;
                txbRetIVAPorc.Text = (empresaDatosFiscales.RetIVAPorc * 100).ToString("0.######");
                divRetIVAPorc.Visible = false;
                if (empresaDatosFiscales.RetIVA && empresaDatosFiscales.RetIVAPorc != 0)
                {
                    rdblRetIVA.SelectedValue = "2";
                    divRetIVAPorc.Visible = true;
                }
                else
                    rdblRetIVA.SelectedValue = "1";

                txbTax.Text = (empresaDatosFiscales.IVAPorc * 100).ToString("0.######");    // Empresa extranjera
                if (!empresa.EsEmpresaMexicana() && !string.IsNullOrEmpty(empresa.MonedaLocal) && ddlMonedaLocal.Items.FindByValue(empresa.MonedaLocal) != null)
                    ddlMonedaLocal.SelectedValue = empresa.MonedaLocal;
                else
                    ddlMonedaLocal.SelectedIndex = 0;

                // Config CFDI
                if (string.IsNullOrEmpty(configCFDI.VersionComprobante) || rblstVersionComprobante.Items.FindByValue(configCFDI.VersionComprobante) == null)
                    rblstVersionComprobante.SelectedIndex = 0;
                else
                    rblstVersionComprobante.SelectedValue = configCFDI.VersionComprobante;
                if (string.IsNullOrEmpty(configCFDI.VersionPago) || rblstVersionPago.Items.FindByValue(configCFDI.VersionPago) == null)
                    rblstVersionPago.SelectedIndex = 0;
                else
                    rblstVersionPago.SelectedValue = configCFDI.VersionPago;
                txbLugarExpedicion.Text = configCFDI.LugarExpedicion;
                txbCuentaBeneficiario.Text = configCFDI.CuentaBeneficiario;
                txbRfcCuentaBeneficiario.Text = configCFDI.RFCCuentaBeneficiario;

                // CSD
                lblCSDCertificado.Text = Path.GetFileName(configCFDI.CSDCertPath);
                lblCSDLlave.Text = Path.GetFileName(configCFDI.CSDKeyPath);
                lblCSDNumeroSerie.Text = configCFDI.CSDCertificadoSerie;
                lblCSDVigencia.Text = configCFDI.CSDFechaI == null && configCFDI.CSDFechaF == null ? "" : string.Format("Del {0} al {1}",
                    AppUtilities.GetFechaEspanol(configCFDI.CSDFechaI.Value),
                    AppUtilities.GetFechaEspanol(configCFDI.CSDFechaF.Value));
                if (configCFDI.CSDFechaF <= DateTime.Now)
                    lblCSDVigencia.ForeColor = System.Drawing.Color.Red;

                // Tipo de cambio
                hfldTipoCambio.Value = TipoCambio.GetTipoCambio().Tipocambio.ToString();
                txbTipoCambio.Text = TipoCambio.GetTipoCambio().Tipocambio.ToString("0.00####");

                // Timbrados
                divModoSaldoTimbres.Visible = false;
                divModoTimbradoMensual.Visible = false;
                divTimbradosTotal.Visible = false;
                divSaldoTimbresAviso.Visible = false;
                if (sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.PermitirTimbrarCfdi))
                {
                    if (sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.ServicioTimbradoCfdiActivo))
                    {
                        lblEstatusServicioTimbrado.Text = "Activo";
                        lblEstatusServicioTimbrado.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        lblEstatusServicioTimbrado.Text = "Suspendido";
                        lblEstatusServicioTimbrado.ForeColor = System.Drawing.Color.Red;
                    }

                    if (sysConfig.GetConfigValue<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.UsarSaldoTimbresCfdi))
                    {
                        divModoSaldoTimbres.Visible = true;
                        divSaldoTimbresAviso.Visible = true;
                    }
                    else
                    {
                        divModoTimbradoMensual.Visible = true;
                        divSaldoTimbresAviso.Visible = false;
                    }
                    lblSaldoTimbresCfdi.Text = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.SaldoTimbresCfdi, 0).ToString();
                    lblTimbradosMes.Text = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosMes, 0).ToString();
                    lblTimbradosMesAnt.Text = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosMesAnt, 0).ToString();
                    lblTimbradosTotal.Text = sysConfig.GetConfigValue(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.TimbradosTotal, 0).ToString();
                    divTimbradosTotal.Visible = true;

                    txbSaldoTimbresAviso.Text = setting.GetSettingValue(LocalConstants.SettingsKeys.TimbradoCfdi.SaldoTimbresAviso, 10).ToString();
                }
                else
                {
                    lblEstatusServicioTimbrado.Text = "No configurado";
                    lblEstatusServicioTimbrado.ForeColor = System.Drawing.Color.Red;
                }

                #region Empresa extranjera
                lblRFCLabel.Text = empresa.EsEmpresaMexicana() ? "RFC" : "ID Fiscal";
                revRFC.Enabled = empresa.EsEmpresaMexicana();
                divDatosFiscalesMex.Visible = empresa.EsEmpresaMexicana();
                divDatosFiscalesExtranjero.Visible = !empresa.EsEmpresaMexicana();
                divInfoTimbres.Visible = empresa.EsEmpresaMexicana();
                if (!empresa.EsEmpresaMexicana())
                    ASTabs.HideTab("Certificado de Sello Digital");
                #endregion
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al tratar de leer los datos de la empresa"));
            }
        }

        private bool SaveConfiguracion()
        {
            double tipocambio;
            Empresa empresa;
            SysSetting setting;
            EmpresaDatosFiscales empresaDatosFiscales;
            EmpresaConfigCFDI configCFDI;

            try
            {
                setting = new SysSetting();

                // Datos de la empresa
                empresa = new Empresa(EmpresaID);
                empresaDatosFiscales = empresa.DatosFiscales();
                configCFDI = empresa.ConfigCFDI();

                if (empresa.ID != -1)
                {
                    empresa.Nombre = txbNombre.Text;
                    empresa.RFC = txbRFC.Text;
                    empresa.NombreFiscal = txbNombreFiscal.Text;
                    empresa.Save();
                    if (empresa.DireccionID == -1)
                    {
                        empresa.CrearDireccion();
                        DireccionID = empresa.DireccionID;
                    }
                    GuardarDireccion();
                }

                if (empresa.EsEmpresaMexicana())
                {
                    // Datos fiscales ( Empresa mexicana)
                    if (rbtnlTipoPersona.SelectedIndex >= 0)
                        empresaDatosFiscales.TipoPersona = rbtnlTipoPersona.SelectedValue;
                    if (ddlRegimenFiscal.SelectedIndex >= 0)
                        empresaDatosFiscales.RegimenFiscal = ddlRegimenFiscal.SelectedValue;

                    // Impuestos
                    switch (rdblIVA.SelectedIndex)
                    {
                        case 0:
                            empresaDatosFiscales.IVA = Convert.ToDouble(rdblIVA.Items[0].Value) / 100;
                            empresaDatosFiscales.IVAEstimulo = 0;
                            empresaDatosFiscales.EstimuloFronterizo = false;
                            break;
                        case 1:
                            empresaDatosFiscales.IVA = Convert.ToDouble(rdblIVA.Items[0].Value) / 100;
                            empresaDatosFiscales.IVAEstimulo = Convert.ToDouble(rdblIVA.Items[1].Value) / 100;
                            empresaDatosFiscales.EstimuloFronterizo = true;
                            break;
                        case 2:
                            empresaDatosFiscales.IVA = txbIVA.Text.Trim() == "" ? 0 : Convert.ToDouble(txbIVA.Text) / 100;
                            empresaDatosFiscales.IVAEstimulo = 0;
                            empresaDatosFiscales.EstimuloFronterizo = false;
                            break;
                    }
                    empresaDatosFiscales.RetISR = chbRetISR.Checked;
                    if (empresaDatosFiscales.RetISR) empresaDatosFiscales.RetISRPorc = txbRetISRPorc.Text.Trim() == "" ? 0 : Convert.ToDouble(txbRetISRPorc.Text) / 100;
                    else empresaDatosFiscales.RetISRPorc = 0;
                    empresaDatosFiscales.RetIVA = chbRetIVA.Checked;
                    if (!empresaDatosFiscales.RetIVA || empresaDatosFiscales.RetIVA && rdblRetIVA.SelectedValue == "1")
                        empresaDatosFiscales.RetIVAPorc = 0;
                    else
                        empresaDatosFiscales.RetIVAPorc = txbRetIVAPorc.Text.Trim() == "" ? 0 : Convert.ToDouble(txbRetIVAPorc.Text) / 100;
                    empresaDatosFiscales.Save();

                    empresa.MonedaLocal = null;
                    empresa.Save();

                    // Config CFDI
                    configCFDI.VersionComprobante = rblstVersionComprobante.SelectedValue;
                    configCFDI.VersionPago = rblstVersionPago.SelectedValue;
                    configCFDI.LugarExpedicion = txbLugarExpedicion.Text;
                    configCFDI.CuentaBeneficiario = txbCuentaBeneficiario.Text;
                    configCFDI.RFCCuentaBeneficiario = txbRfcCuentaBeneficiario.Text;
                    configCFDI.Save();
                }
                else
                {
                    // Tax (empresa extranjera)
                    empresaDatosFiscales.IVA = txbTax.Text.Trim() == "" ? 0 : Convert.ToDouble(txbTax.Text) / 100;
                    empresaDatosFiscales.IVAEstimulo = 0;
                    empresaDatosFiscales.EstimuloFronterizo = false;
                    empresaDatosFiscales.Save();

                    empresa.MonedaLocal = ddlMonedaLocal.SelectedValue;
                    empresa.Save();
                }

                // Tipo de cambio
                tipocambio = txbTipoCambio.Text == "" ? 1 : Convert.ToDouble(txbTipoCambio.Text);
                if (Convert.ToDouble(hfldTipoCambio.Value) != tipocambio)
                    TipoCambio.SetTipoCambio(tipocambio);

                // Timbres
                if (SysConfig.GetConfigValueByKey<bool>(ASFacturas.Constants.SysConfigKeys.TimbradoCfdi.UsarSaldoTimbresCfdi))
                    setting.SetSettingValueByKey(LocalConstants.SettingsKeys.TimbradoCfdi.SaldoTimbresAviso, txbSaldoTimbresAviso.Text);

                // Guardar cambios en Settings
                setting.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                this.SetPageErrorMessage(AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar los datos de la empresa"));
            }

            return false;
        }

        private void ClearFieldsDireccion()
        {
            DireccionID = -1;
            txbDireccion.Text = "";
            txbDireccion2.Text = "";
            txbCiudad.Text = "";
            txbEstado.Text = "";
            if (ddlPais.Items.FindByValue(LocalConstants.PaisesClaves.Mexico) != null)
                ddlPais.SelectedValue = LocalConstants.PaisesClaves.Mexico;
            else
                ddlPais.SelectedIndex = 0;
            txbCP.Text = "";
            txbTelefono.Text = "";
            txbCorreo.Text = "";
            txbNombreEmpresa.Text = "";

            btnAgregarDireccion.Visible = false;
            btnSiguienteDireccion.Visible = false;
            btnBorrarDireccion.Visible = false;
            btnGuardarDireccion.Visible = true;
            btnCancelarDireccion.Visible = true;
        }

        private void ReadDireccion(int direccionId)
        {
            Direccion direccion;

            try
            {
                direccion = new Direccion(direccionId);
                DireccionID = direccion.ID;
                txbDireccion.Text = direccion.Direcciones;
                txbDireccion2.Text = direccion.Direcciones2;
                txbCiudad.Text = direccion.Ciudad;
                txbEstado.Text = direccion.Estado;
                if (ddlPais.Items.FindByValue(direccion.ClavePais) != null)
                    ddlPais.SelectedValue = direccion.ClavePais;
                txbCP.Text = direccion.CP;
                txbTelefono.Text = direccion.Telefono;
                txbCorreo.Text = direccion.Correo;
                txbNombreEmpresa.Text = direccion.NombreEmpresa;

                imgDireccionPrinvipal.Visible = EmpresaDireccionID == DireccionID;
                btnSetPrincipalDireccion.Enabled = EmpresaDireccionID != DireccionID;
                btnBorrarDireccion.Enabled = EmpresaDireccionID != DireccionID;
            }
            catch (Exception e)
            {
                lblErrorMessageDireccion.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos de la dirección");
            }
        }

        private bool GuardarDireccion()
        {
            bool nueva;
            Direccion direccion;
            EmpresaDireccion empresaDireccion;

            direccion = new Direccion();

            try
            {
                nueva = false;
                if (DireccionID == -1)
                    nueva = true;
                else
                    direccion = new Direccion(DireccionID);

                direccion.Direcciones = txbDireccion.Text;
                direccion.Direcciones2 = txbDireccion2.Text;
                direccion.Ciudad = txbCiudad.Text;
                direccion.Estado = txbEstado.Text;
                direccion.ClavePais = ddlPais.SelectedValue;
                direccion.Pais = ddlPais.SelectedItem.Text;
                direccion.CP = txbCP.Text;
                direccion.Telefono = txbTelefono.Text;
                direccion.Correo = txbCorreo.Text;
                direccion.NombreEmpresa = txbNombreEmpresa.Text;
                direccion.Save();

                if (nueva)
                {
                    empresaDireccion = new EmpresaDireccion();
                    empresaDireccion.EmpresaID = EmpresaID;
                    empresaDireccion.DireccionID = direccion.ID;
                    empresaDireccion.Save();
                    DireccionID = direccion.ID;
                }

                return true;
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                lblErrorMessageDireccion.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar dirección");
            }

            return false;
        }

        private void BorrarDireccion()
        {
            try
            {
                EmpresaDireccion.Delete(DireccionID);
                ReadConfiguracion();
            }
            catch (Exception e)
            {
                lblErrorMessageDireccion.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar la dirección");
            }
        }

        private void GetSiguienteDireccion()
        {
            int pos;
            Empresa empresa;
            List<Direccion> direcciones;

            try
            {
                empresa = new Empresa(EmpresaID);
                direcciones = empresa.Direcciones;
                if (direcciones.Count > 1 && direcciones.Exists(d => d.ID == DireccionID))
                {
                    pos = direcciones.IndexOf(direcciones.Find(d => d.ID == DireccionID));
                    if (pos == direcciones.Count - 1)
                        ReadDireccion(direcciones[0].ID);
                    else
                        ReadDireccion(direcciones[pos + 1].ID);
                }
            }
            catch (Exception e)
            {
                lblErrorMessageDireccion.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar leer los datos de la dirección");
            }
        }

        private bool SetDireccionPrincipal(int direccionId)
        {
            Empresa empresa;

            try
            {
                empresa = new Empresa(EmpresaID);
                empresa.DireccionID = direccionId;
                empresa.Save();

                return true;
            }
            catch (ASSafeMessageException e)
            {
                MessageBox.ShowDialog(e.Message, icon: AntaresSoft.ASUserControls.ASMessageBox.IconDialogBox.Error);
            }
            catch (Exception e)
            {
                lblErrorMessageDireccion.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar guardar dirección principal");
            }

            return false;
        }

        private bool SaveImage()
        {
            string fileName, path;
            Empresa empresa;

            try
            {
                empresa = new Empresa(EmpresaID);

                // Save photo
                if (fupImage.HasFile)
                {
                    if (!FrameworkUtilities.ValidateImageExtension(fupImage.FileName))
                        throw new ASSafeMessageException("Tipo de archivo incorrecto. Seleccione un archivo de imagen (*.jpg, *.jpeg, *.png, *.bmp)");

                    fileName = string.Format("logo-{0}-{1}{2}", empresa.ID, DateTime.Now.ToString("yyyyMMddHHmmss"), Path.GetExtension(fupImage.FileName).ToLower());
                    fupImage.SaveAs(FrameworkUtilities.GetSaveFilePath("logos", fileName, out path, true));

                    empresa.LogoPath = path;
                    empresa.Save();

                    return true;
                }
                else
                    throw new ASSafeMessageException("Selecciona el archivo del logotipo");
            }
            catch (Exception e)
            {
                lblErrorMessageImage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar cambiar la imagen del logotipo");
                return false;
            }
        }

        private bool DeleteImage()
        {
            Empresa empresa;

            try
            {
                empresa = new Empresa(EmpresaID);

                // Borrar foto
                if (File.Exists(FrameworkUtilities.MapPath(empresa.LogoPath)))
                    File.Delete(FrameworkUtilities.MapPath(empresa.LogoPath));

                empresa.LogoPath = "";
                empresa.Save();

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageImage.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar borrar la imagen");

                return false;
            }
        }

        private bool SaveCSD()
        {
            string fileName, pathCert, pathKey;
            Empresa empresa;

            try
            {
                empresa = new Empresa(EmpresaID);

                // Guardar archivos .cer y .key
                if (fupCert.HasFile && fupKey.HasFile)
                {
                    if (Path.GetExtension(fupCert.FileName).ToLower() != ".cer")
                        throw new ASSafeMessageException("El archivo del certificado seleccionado es del tipo incorrecto. Seleccione un archivo de .cer");
                    if (Path.GetExtension(fupKey.FileName).ToLower() != ".key")
                        throw new ASSafeMessageException("El archivo de la llave seleccionado es del tipo incorrecto. Seleccione un archivo de .key");

                    fileName = string.Format("CSD_{0}_{1}.cer", empresa.RFC, DateTime.Now.ToString("yyMMdd"));
                    fupCert.SaveAs(FrameworkUtilities.GetSaveFilePath("certificados", fileName, out pathCert, true));
                    fileName = string.Format("CSD_{0}_{1}.key", empresa.RFC, DateTime.Now.ToString("yyMMdd"));
                    fupKey.SaveAs(FrameworkUtilities.GetSaveFilePath("certificados", fileName, out pathKey, true));

                    EmpresaConfigCFDI.SetArchivosCSD(empresa.ID, pathCert, pathKey, txbClavePrivadaCSD.Text);

                    return true;
                }
                else
                    throw new ASSafeMessageException("Seleccione los archivos .cer y .key del CSD");
            }
            catch (Exception e)
            {
                lblErrorMessageCSD.Text = FrameworkUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar subir CSD");
                return false;
            }
        }

        private void SeleccionarPanel(string panel)
        {
            divDatosEmpresa.Visible = false;
            divLogotipo.Visible = false;
            divDatosFiscales.Visible = false;
            divDatosCSD.Visible = false;
            divConfiguracionGlobal.Visible = false;

            switch (panel)
            {
                case "Datos de la Empresa":
                    divDatosEmpresa.Visible = true;
                    break;
                case "Logotipo":
                    divLogotipo.Visible = true;
                    break;
                case "Datos Fiscales":
                    divDatosFiscales.Visible = true;
                    break;
                case "Certificado de Sello Digital":
                    divDatosCSD.Visible = true;
                    break;
                case "Configuración Global":
                    divConfiguracionGlobal.Visible = true;
                    break;
            }
        }

        #region Nueva Empresa
        private void ClearFieldsNuevaEmpresa()
        {
            txbNuevaEmpresaNombre.Text = "";
            txbNuevaEmpresaRFC.Text = "";
            txbNuevaEmpresaNombreFiscal.Text = "";
            txbNuevaEmpresaDireccion.Text = "";
            txbNuevaEmpresaDireccion2.Text = "";
            txbNuevaEmpresaCiudad.Text = "";
            txbNuevaEmpresaEstado.Text = "";
            if (ddlNuevaEmpresaPais.Items.FindByValue(LocalConstants.PaisesClaves.Mexico) != null)
                ddlNuevaEmpresaPais.SelectedValue = LocalConstants.PaisesClaves.Mexico;
            else
                ddlNuevaEmpresaPais.SelectedIndex = 0;
            txbNuevaEmpresaCP.Text = "";
            txbNuevaEmpresaTelefono.Text = "";
            txbNuevaEmpresaCorreo.Text = "";
        }

        private bool GuardarNuevaEmpresa(out Empresa nuevaEmpresa)
        {
            try
            {
                nuevaEmpresa = new Empresa();
                nuevaEmpresa.Nombre = txbNuevaEmpresaNombre.Text;
                nuevaEmpresa.RFC = txbNuevaEmpresaRFC.Text;
                nuevaEmpresa.NombreFiscal = txbNuevaEmpresaNombreFiscal.Text;
                nuevaEmpresa.Save();

                nuevaEmpresa.CrearDireccion();
                nuevaEmpresa.Direccion.Direcciones = txbNuevaEmpresaDireccion.Text;
                nuevaEmpresa.Direccion.Direcciones2 = txbNuevaEmpresaDireccion2.Text;
                nuevaEmpresa.Direccion.Ciudad = txbNuevaEmpresaCiudad.Text;
                nuevaEmpresa.Direccion.Estado = txbNuevaEmpresaEstado.Text;
                nuevaEmpresa.Direccion.ClavePais = ddlNuevaEmpresaPais.SelectedValue;
                nuevaEmpresa.Direccion.Pais = ddlNuevaEmpresaPais.SelectedItem.Text;
                nuevaEmpresa.Direccion.CP = txbNuevaEmpresaCP.Text;
                nuevaEmpresa.Direccion.Telefono = txbNuevaEmpresaTelefono.Text;
                nuevaEmpresa.Direccion.Correo = txbNuevaEmpresaCorreo.Text;
                nuevaEmpresa.Direccion.Save();

                UnidadMedida um = new UnidadMedida()
                {
                    EmpresaID = nuevaEmpresa.ID,
                    Nombre = "Actividad",
                    Abreviacion = "ACT",
                    CatClaveUnidad = "ACT"
                };
                um.Save();

                return true;
            }
            catch (Exception e)
            {
                lblErrorMessageNuevaEmpresa.Text = AppUtilities.HandleExceptionMessage(e, "Ocurrió un error al intentar crear datos de la nueva empresa inicial");
            }

            nuevaEmpresa = null;
            return false;
        }
        #endregion

        #endregion
    }
}