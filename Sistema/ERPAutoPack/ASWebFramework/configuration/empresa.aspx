<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="empresa.aspx.cs" Inherits="ASWebFramework.configuration.empresa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="/resources/images/menu_images/empresas.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Configuración de la Empresa
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
    <div class="page-config-empresas">
        <asp:UpdatePanel ID="upPopupWindows" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSaveImage" />
                <asp:PostBackTrigger ControlID="btnSaveCSD" />
            </Triggers>
            <ContentTemplate>
                <asp:Panel id="pnlNuevaEmpresa" runat="server" visible="false" CssClass="as-data-area" DefaultButton="btnGuardarNuevaEmpresa">
                    <div class="as-title">Crear Nueva Empresa</div>
                    <div class="as-field as-required nombre-empresa">
                        <div class="as-label">Nombre:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbNuevaEmpresaNombre" runat="server" MaxLength="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNuevaEmpresaNombre" runat="server" ControlToValidate="txbNuevaEmpresaNombre" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El nombre es requerido" ValidationGroup="NuevaEmpresa" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field rfc">
                        <div class="as-label">RFC/ID Fiscal:</div>
                        <div class="as-value"><asp:TextBox ID="txbNuevaEmpresaRFC" runat="server" MaxLength="13"></asp:TextBox></div>
                    </div>
                    <div class="as-field nombre-fiscal">
                        <div class="as-label">Nombre fiscal:</div>
                        <div class="as-value"><asp:TextBox ID="txbNuevaEmpresaNombreFiscal" runat="server" MaxLength="100"></asp:TextBox></div>
                    </div>
                    <div class="as-field direccion">
                        <div class="as-label">Dirección:</div>
                        <div class="as-value"><asp:TextBox ID="txbNuevaEmpresaDireccion" runat="server" MaxLength="255"></asp:TextBox></div>
                    </div>
                    <div class="as-field direccion">
                        <div class="as-label"></div>
                        <div class="as-value"><asp:TextBox ID="txbNuevaEmpresaDireccion2" runat="server" MaxLength="255"></asp:TextBox></div>
                    </div>
                    <div class="as-field ciudad">
                        <div class="as-label">Ciudad:</div>
                        <div class="as-value"><asp:TextBox ID="txbNuevaEmpresaCiudad" runat="server" MaxLength="30"></asp:TextBox></div>
                    </div>
                    <div class="as-field estado">
                        <div class="as-label">Estado:</div>
                        <div class="as-value"><asp:TextBox ID="txbNuevaEmpresaEstado" runat="server" MaxLength="30"></asp:TextBox></div>
                    </div>
                    <div class="as-field pais">
                        <div class="as-label">Pais:</div>
                        <div class="as-value"><asp:DropDownList ID="ddlNuevaEmpresaPais" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList></div>
                    </div>
                    <div class="as-field cp">
                        <div class="as-label">C.P.:</div>
                        <div class="as-value"><asp:TextBox ID="txbNuevaEmpresaCP" runat="server" MaxLength="10"></asp:TextBox></div>
                    </div>
                    <div class="as-field telefono">
                        <div class="as-label">Teléfono:</div>
                        <div class="as-value"><asp:TextBox ID="txbNuevaEmpresaTelefono" runat="server" MaxLength="20"></asp:TextBox></div>
                    </div>
                    <div class="as-field correo">
                        <div class="as-label">Correo:</div>
                        <div class="as-value"><asp:TextBox ID="txbNuevaEmpresaCorreo" runat="server" MaxLength="255"></asp:TextBox></div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnGuardarNuevaEmpresa" runat="server" Text="Guardar" ValidationGroup="NuevaEmpresa" CssClass="as-btn-save" OnClick="btnGuardarNuevaEmpresa_Click" />
                        <asp:Button ID="btnCancelarNuevaEmpresa" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageNuevaEmpresa" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
                <div id="divLogo" runat="server" visible="false" class="as-data-area">
                    <div class="as-title">Logotipo</div>
                    <div class="as-field image">
                        <div class="as-label">Imagen:</div>
                        <div class="as-image"><asp:Image ID="imgLogoChange" runat="server" /></div>
                    </div>
                    <div class="as-field file">
                        <div class="as-label">Seleccionar nueva imagen:</div>
                        <div class="as-value"><asp:FileUpload ID="fupImage" runat="server" AllowMultiple="false" Accept=".jpeg, .jpg, .png, .bmp" /></div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnSaveImage" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnSaveImage_Click" />
                        <asp:Button ID="btnCancelImage" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageImage" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
                <div id="divCSD" runat="server" visible="false" class="as-data-area">
                    <div class="as-title">Subir CSD</div>
                    <div class="as-field image">
                        <div class="as-label">Certificado (.cer):</div>
                        <div class="as-value"><asp:FileUpload ID="fupCert" runat="server" AllowMultiple="false" Accept=".cer"/></div>
                    </div>
                    <div class="as-field file">
                        <div class="as-label">Llave (.key):</div>
                        <div class="as-value"><asp:FileUpload ID="fupKey" runat="server" AllowMultiple="false" Accept=".key" /></div>
                    </div>
                <div class="as-field contrasena">
                    <div class="as-label">Clave privada:</div>
                    <div class="as-value"><asp:TextBox ID="txbClavePrivadaCSD" runat="server" TextMode="Password"></asp:TextBox></div>
                </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnSaveCSD" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnSaveCSD_Click" />
                        <asp:Button ID="btnCancelCSD" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageCSD" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <div class="page-config-empresas">
        <asp:UpdatePanel ID="upActions" runat="server">
            <ContentTemplate>
                <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
                <asp:Button ID="btnSave" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancelar Cambios" CausesValidation="false" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                <asp:Button ID="btnNueva" runat="server" Text="Nueva Empresa" CausesValidation="false" CssClass="btn-nueva-empresa" OnClick="btnNueva_Click" />
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-config-empresas">
        <asp:UpdatePanel ID="upContent" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnChangeImagen" />
                <asp:PostBackTrigger ControlID="btnSubirCSD" />
            </Triggers>
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick"/>
                <AntaresSoft:ASTabs ID="ASTabs" runat="server" OnSelected="ASTabs_Selected" />
                <asp:Panel ID="pnlConfiguracion" runat="server" DefaultButton="btnSave2">
                    <div id="divDatosEmpresa" runat="server" class="as-data-area">
                        <div class="as-data-section">
                            <div class="as-field as-required nombre-empresa">
                                <div class="as-label">Nombre:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbNombre" runat="server" MaxLength="100"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txbNombre" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="El nombre es requerido" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="as-field rfc">
                                <div class="as-label"><asp:Label ID="lblRFCLabel" runat="server" Text="RFC"></asp:Label>:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbRFC" runat="server" MaxLength="13"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revRFC" runat="server" ControlToValidate="txbRFC" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="RFC inválido" CssClass="as-error-message" 
                                        ValidationExpression="^([A-ZÑa-zñ]|\&)?[A-ZÑa-zñ]{3}[0-9]{2}(0[1-9]|1[0-2])([12][0-9]|0[1-9]|3[01])[A-Za-z0-9]{3}$" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="as-field nombre-empresa">
                                <div class="as-label">Nombre fiscal:</div>
                                <div class="as-value"><asp:TextBox ID="txbNombreFiscal" runat="server" MaxLength="100"></asp:TextBox></div>
                            </div>
                        </div>
                        <div class="as-data_section">
                            <div class="as-data-spacer"></div>
                            <div class="as-subtitle">Direcciones:</div>
                            <div class="as-field direccion">
                                <div class="as-label">Dirección:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbDireccion" runat="server" MaxLength="255"></asp:TextBox>
                                    <asp:Image ID="imgDireccionPrinvipal" runat="server" ImageUrl="~/resources/images/aswf_images/star-blue-icon.png" ToolTip="Dirección principal" />
                                </div>
                            </div>
                            <div class="as-field direccion">
                                <div class="as-label">&nbsp;</div>
                                <div class="as-value"><asp:TextBox ID="txbDireccion2" runat="server" MaxLength="255"></asp:TextBox></div>
                            </div>
                            <div class="as-field ciudad">
                                <div class="as-label">Ciudad:</div>
                                <div class="as-value"><asp:TextBox ID="txbCiudad" runat="server" MaxLength="30"></asp:TextBox></div>
                            </div>
                            <div class="as-field estado">
                                <div class="as-label">Estado:</div>
                                <div class="as-value"><asp:TextBox ID="txbEstado" runat="server" MaxLength="30"></asp:TextBox></div>
                            </div>
                            <div class="as-field pais">
                                <div class="as-label">País:</div>
                                <div class="as-value"><asp:DropDownList ID="ddlPais" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList></div>
                            </div>
                            <div class="as-field cp">
                                <div class="as-label">C.P.:</div>
                                <div class="as-value"><asp:TextBox ID="txbCP" runat="server" MaxLength="10"></asp:TextBox></div>
                            </div>
                            <div class="as-field telefono">
                                <div class="as-label">Teléfono:</div>
                                <div class="as-value"><asp:TextBox ID="txbTelefono" runat="server" MaxLength="20"></asp:TextBox></div>
                            </div>
                            <div class="as-field correo">
                                <div class="as-label">Correo:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbCorreo" runat="server" MaxLength="255"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revCorreo" runat="server" ControlToValidate="txbCorreo" Display="Dynamic" SetFocusOnError="True" 
                                        ErrorMessage="Dirección de correo inválida" CssClass="as-error-message"
                                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="as-field nombre-empresa">
                                <div class="as-label">Nombre empresa:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbNombreEmpresa" runat="server" MaxLength="255"></asp:TextBox>
                                    <div class="as-input-notes">Ingresa el nombre de la empresa si la dirección corresponde a un nombre de empresa distinto</div>
                                </div>
                            </div>
                            <div class="as-field">
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnAgregarDireccion" runat="server" Text="Agregar dirección" OnClick="btnAgregarDireccion_Click" />
                                    <asp:Button ID="btnSiguienteDireccion" runat="server" Text="Siguiente" OnClick="btnSiguienteDireccion_Click"/>
                                    <asp:Button ID="btnSetPrincipalDireccion" runat="server" Text="Direccion principal" CssClass="as-btn-save" OnClick="btnSetPrincipalDireccion_Click" />
                                    <asp:Button ID="btnGuardarDireccion" runat="server" Text="Guardar Dirección" CssClass="as-btn-save" OnClick="btnGuardarDireccion_Click" />
                                    <asp:Button ID="btnCancelarDireccion" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancelarDireccion_Click" />
                                    <asp:Button ID="btnBorrarDireccion" runat="server" Text="Borrar dirección" CssClass="as-btn-delete" OnClick="btnBorrarDireccion_Click" />
                                    <div class="as-error-message">
                                        <asp:Label ID="lblErrorMessageDireccion" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="divLogotipo" runat="server" visible="false" class="as-data-area">
                        <div class="as-data-section">
                            <div class="as-field imagen">
                                <div class="as-label">Logotipo:</div>
                                <div class="as-value"><asp:Image ID="imgLogo" runat="server" /></div>
                            </div>
                            <div class="as-field">
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnChangeImagen" runat="server" Text="Cambiar" OnClick="btnChangeImagen_Click" />
                                    <asp:Button ID="btnDeleteImage" runat="server" Text="Borrar" CssClass="as-btn-delete" OnClick="btnDeleteImage_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="divDatosFiscales" runat="server" visible="false" class="as-data-area">
                        <div id="divDatosFiscalesMex" runat="server">
                            <div class="as-data-section">
                                <div class="as-subtitle">Datos fiscales:</div>
                                <div class="as-field">
                                    <div class="as-label">Tipo de persona:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rbtnlTipoPersona" runat="server" RepeatDirection="Horizontal"
                                            AutoPostBack="true" OnSelectedIndexChanged="rbtnlTipoPersona_SelectedIndexChanged">
                                            <asp:ListItem Text="Física" Value="F"></asp:ListItem>
                                            <asp:ListItem Text="Moral" Value="M"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="as-field">
                                    <div class="as-label">Régimen fiscal:</div>
                                    <div class="as-value"><asp:DropDownList ID="ddlRegimenFiscal" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList></div>
                                </div>
                            </div>
                            <div class="as-data-section">
                                <div class="as-subtitle">Configuración CFDI:</div>
                                <div class="as-field">
                                    <div class="as-label">Versión comprobante:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rblstVersionComprobante" runat="server" RepeatDirection="Horizontal" 
                                            AutoPostBack="true" OnSelectedIndexChanged="rblstVersionComprobante_SelectedIndexChanged">
                                            <asp:ListItem Text="3.3" Value="3.3"></asp:ListItem>
                                            <asp:ListItem Text="4.0" Value="4.0"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="as-field">
                                    <div class="as-label">Versión comprobante de pago:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rblstVersionPago" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="1.0" Value="1.0"></asp:ListItem>
                                            <asp:ListItem Text="2.0" Value="2.0"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="as-field cp">
                                    <div class="as-label">Lugar de expedición:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbLugarExpedicion" runat="server" MaxLength="5"></asp:TextBox>
                                        <div class="as-input-notes">Código postal</div>
                                    </div>
                                </div>
                                <div class="as-field descripcion">
                                    <div class="as-label">Cuenta beneficiario:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbCuentaBeneficiario" runat="server" MaxLength="50"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="revCuentaBeneficiario" runat="server" ControlToValidate="txbCuentaBeneficiario" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="Cuenta inválida" CssClass="as-error-message" 
                                            ValidationExpression="^[a-zA-Z0-9_]{10,50}$" ></asp:RegularExpressionValidator>
                                        <div class="as-input-notes">Número de cuenta donde se reciben los pagos</div>
                                    </div>
                                </div>
                                <div class="as-field rfc">
                                    <div class="as-label">RFC cuenta beneficiario:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbRfcCuentaBeneficiario" runat="server" MaxLength="13"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="revRfcCuentaBeneficiario" runat="server" ControlToValidate="txbRfcCuentaBeneficiario" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="RFC inválido" CssClass="as-error-message" 
                                            ValidationExpression="^([A-ZÑa-zñ]|\&)?[A-ZÑa-zñ]{3}[0-9]{2}(0[1-9]|1[0-2])([12][0-9]|0[1-9]|3[01])[A-Za-z0-9]{3}$" ></asp:RegularExpressionValidator>
                                        <div class="as-input-notes">RFC de la entidad operadora de la cuenta donde se reciben los pagos.</div>
                                    </div>
                                </div>
                            </div>
                            <div class="as-data-section">
                                <div class="as-subtitle">Impuestos:</div>
                                <div class="as-field porcentaje">
                                    <div class="as-label">Porcentaje IVA:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rdblIVA" runat="server" 
                                            AutoPostBack="true" OnSelectedIndexChanged="rdblIVA_SelectedIndexChanged">
                                            <asp:ListItem Text="16%" Value="16"></asp:ListItem>
                                            <asp:ListItem Text="8% (Estímulo Franja Fronteriza)" Value="8"></asp:ListItem>
                                            <asp:ListItem Text="Otro" Value="0"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div id="divIVA" runat="server" class="as-field porcentaje">
                                    <div class="as-label">&nbsp;</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbIVA" runat="server"></asp:TextBox> %
                                        <asp:RegularExpressionValidator ID="revIVA" runat="server" ControlToValidate="txbIVA" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="Valor inválido" CssClass="as-error-message" 
                                            ValidationExpression="(100|\d\d|\d)(\.\d{1,2})?" ></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="as-field">
                                    <div class="as-label">Retención ISR:</div>
                                    <div class="as-value">
                                        <asp:CheckBox ID="chbRetISR" runat="server" Text="Aplicar retención de ISR"
                                            AutoPostBack="true" OnCheckedChanged="chbRetISR_CheckedChanged"/>
                                    </div>
                                </div>
                                <div id="divRetISREdit" runat="server" class="as-field porcentaje">
                                    <div class="as-label">&nbsp;</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbRetISRPorc" runat="server"></asp:TextBox> %
                                        <asp:RegularExpressionValidator ID="revRetISRPorc" runat="server" ControlToValidate="txbRetISRPorc" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="Valor inválido" CssClass="as-error-message" 
                                            ValidationExpression="(100|\d\d|\d)(\.\d{1,4})?" ></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="as-field">
                                    <div class="as-label">Retención IVA:</div>
                                    <div class="as-value">
                                        <asp:CheckBox ID="chbRetIVA" runat="server" Text="Aplicar retención de IVA" 
                                            AutoPostBack="true" OnCheckedChanged="chbRetIVA_CheckedChanged"/>
                                    </div>
                                </div>
                                <div id="divRetIVAEdit" runat="server" class="as-field">
                                    <div class="as-label">&nbsp;</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rdblRetIVA" runat="server" 
                                            AutoPostBack="true" OnSelectedIndexChanged="rdblRetIVA_SelectedIndexChanged">
                                            <asp:ListItem Text="2/3 partes del IVA" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Porcentaje" Value="2"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div id="divRetIVAPorc" runat="server" class="as-field porcentaje">
                                    <div class="as-label">&nbsp;</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbRetIVAPorc" runat="server"></asp:TextBox> %
                                        <asp:RegularExpressionValidator ID="revRetIVAPorc" runat="server" ControlToValidate="txbRetIVAPorc" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="Valor inválido" CssClass="as-error-message" 
                                            ValidationExpression="(100|\d\d|\d)(\.\d{1,4})?" ></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="divDatosFiscalesExtranjero" runat="server">
                            <div class="as-data-section">
                                <div class="as-subtitle">Impuestos:</div>
                                <div class="as-field porcentaje">
                                    <div class="as-label">TAX:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbTax" runat="server"></asp:TextBox> %
                                        <asp:RegularExpressionValidator ID="revTax" runat="server" ControlToValidate="txbTax" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="Valor inválido" CssClass="as-error-message" 
                                            ValidationExpression="(100|\d\d|\d)(\.\d{1,2})?" ></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="as-field">
                                    <div class="as-label">Moneda local:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlMonedaLocal" runat="server" DataValueField="Clave" DataTextField="Clave"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="divDatosCSD" runat="server" visible="false" class="as-data-area">
                        <div class="as-field">
                            <div class="as-label">Certificado:</div>
                            <div class="as-value"><asp:Label ID="lblCSDCertificado" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Llave:</div>
                            <div class="as-value"><asp:Label ID="lblCSDLlave" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">No. de serie:</div>
                            <div class="as-value"><asp:Label ID="lblCSDNumeroSerie" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Vigencia:</div>
                            <div class="as-value"><asp:Label ID="lblCSDVigencia" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-buttons-area">
                                <asp:Button ID="btnSubirCSD" runat="server" Text="Subir CSD" OnClick="btnSubirCSD_Click" />
                            </div>
                        </div>
                    </div>
                    <div id="divConfiguracionGlobal" runat="server" visible="false" class="as-data-area">
                        <div class="as-data-section">
                            <div class="as-subtitle">TIPO DE CAMBIO</div>
                            <div class="as-field importe">
                                <div class="as-label">Tipo de Cambio USD:</div>
                                <div class="as-value">
                                    <asp:HiddenField ID="hfldTipoCambio" runat="server" />
                                    <asp:TextBox ID="txbTipoCambio" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revTipoCambio" runat="server" ControlToValidate="txbTipoCambio" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Valor inválido" CssClass="as-error-message" 
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,6})?$" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                        <div id="divInfoTimbres" runat="server" class="as-data-section">
                            <div class="as-subtitle">INFO TIMBRES CFDI:</div>
                            <div class="as-field">
                                <div class="as-label">Servicio:</div>
                                <div class="as-value"><asp:Label ID="lblEstatusServicioTimbrado" runat="server"></asp:Label></div>
                            </div>
                            <div id="divModoSaldoTimbres" runat="server" class="as-field">
                                <div class="as-label">Saldo timbres:</div>
                                <div class="as-value"><asp:Label ID="lblSaldoTimbresCfdi" runat="server"></asp:Label></div>
                            </div>
                            <div id="divModoTimbradoMensual" runat="server">
                                <div class="as-field">
                                    <div class="as-label">Timbrados mes actual:</div>
                                    <div class="as-value"><asp:Label ID="lblTimbradosMes" runat="server"></asp:Label></div>
                                </div>
                                <div class="as-field">
                                    <div class="as-label">Timbrados mes anterior:</div>
                                    <div class="as-value"><asp:Label ID="lblTimbradosMesAnt" runat="server"></asp:Label></div>
                                </div>
                            </div>
                            <div id="divTimbradosTotal" runat="server" class="as-field">
                                <div class="as-label">Total timbrados:</div>
                                <div class="as-value"><asp:Label ID="lblTimbradosTotal" runat="server"></asp:Label></div>
                            </div>
                            <div id="divSaldoTimbresAviso" runat="server" class="as-field numerico">
                                <div class="as-label">Saldo para aviso de pocos timbres:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbSaldoTimbresAviso" runat="server"></asp:TextBox>
                                    <div class="as-input-notes">Indica cuando deseas que el sistema de avise que los timbres están por agotarse</div>
                                    <asp:RegularExpressionValidator ID="revSaldoTimbresAviso" runat="server" ControlToValidate="txbSaldoTimbresAviso" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Valor inválido" CssClass="as-error-message" 
                                        ValidationExpression="^\d*" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSave2" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel2" runat="server" Text="Cancelar Cambios" CausesValidation="false" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
