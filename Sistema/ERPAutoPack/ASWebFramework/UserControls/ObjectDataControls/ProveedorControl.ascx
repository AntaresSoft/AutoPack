<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ProveedorControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.ProveedorControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<div class="control-proveedor">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnSave" CssClass="as-data-area" Visible="false">
                    <div class="as-title">Proveedor</div>
                    <div id="divNumero" runat="server" class="as-field numero-control">
                        <div class="as-value"># <asp:Label ID="lblNumero" runat="server"></asp:Label></div>
                    </div>
                    <AntaresSoft:ASTabs ID="Tabs" runat="server" OnSelected="Tabs_Selected" />
                    <div id="divGeneral" runat="server" class="as-data-section">
                        <div class="as-field nombre as-required">
                            <div class="as-label">Nombre:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbNombre" runat="server" MaxLength="255"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txbNombre" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="El nombre es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field rfc">
                            <div class="as-label"><asp:Label ID="lblRFCLabel" runat="server" Text="RFC"></asp:Label>:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbRFC" runat="server" MaxLength="13"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revRFC" runat="server" ControlToValidate="txbRFC" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="RFC inválido" ValidationGroup="Data" CssClass="as-error-message" 
                                    ValidationExpression="^([A-ZÑa-zñ]|\&)?[A-ZÑa-zñ]{3}[0-9]{2}(0[1-9]|1[0-2])([12][0-9]|0[1-9]|3[01])[A-Za-z0-9]{3}$" ></asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div id="divEsExtrangero" runat="server" class="as-field select">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value"><asp:CheckBox ID="chbExtranjero" runat="server" Text="Extranjero" CssClass="check" AutoPostBack="true" OnCheckedChanged="chbExtranjero_CheckedChanged" /></div>
                        </div>
                        <div id="divNumRegIdTrib" runat="server" visible="false" class="as-field rfc">
                            <div class="as-label">Id Fiscal:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbNumRegIdTrib" runat="server" MaxLength="13"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revNumRegIdTrib" runat="server" ControlToValidate="txbNumRegIdTrib" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="Id Fiscal inválido" ValidationGroup="Data" CssClass="as-error-message"
                                    ValidationExpression="^[^|]{6,40}$" ></asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="as-field nombre-fiscal">
                            <div class="as-label">Nombre fiscal:</div>
                            <div class="as-value"><asp:TextBox ID="txbNombreFiscal" runat="server" MaxLength="255"></asp:TextBox></div>
                        </div>
                        <div id="divActivo" runat="server" class="as-field">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value"><asp:CheckBox ID="chbActivo" runat="server" Text="Activo" /></div>
                        </div>
                        <div class="as-data-spacer"></div>
                        <asp:Panel ID="pnlContactos" runat="server" DefaultButton="ibtnGuardarContacto">
                            <div class="as-field contacto">
                                <div class="as-label">Contactos:</div>
                                <div class="as-value">
                                    <asp:HiddenField ID="hfldContactoID" runat="server" />
                                    <asp:ListBox ID="lbxContactos" runat="server" DataTextField="Contacto" DataValueField="ID" 
                                        AutoPostBack="true" OnSelectedIndexChanged="lbxContactos_SelectedIndexChanged"></asp:ListBox>
                                </div>
                            </div>
                            <div class="as-field contacto icon-button">
                                <div class="as-label">&nbsp;</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbContacto" runat="server" MaxLength="2555"></asp:TextBox>
                                    <asp:ImageButton ID="ibtnGuardarContacto" runat="server" ImageUrl="~/resources/images/ok-icon.png" ToolTip="Guardar"
                                        OnClick="ibtnGuardarContacto_Click" />
                                    <asp:ImageButton ID="ibtnBorrarContacto" runat="server" ImageUrl="~/resources/images/remove-icon.png" ToolTip="Borrar"
                                        OnClick="ibtnBorrarContacto_Click" />
                                    <asp:ImageButton ID="ibtnCancelarContacto" runat="server" ImageUrl="~/resources/images/cancel-icon.png" ToolTip="Cancelar"
                                        OnClick="ibtnCancelarContacto_Click" />
                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                    <div id="divDirecciones" runat="server" visible="false">
                        <div class="as-field direccion">
                            <div class="as-label">Dirección:</div>
                            <div class="as-value"><asp:TextBox ID="txbDireccion" runat="server" MaxLength="255"></asp:TextBox></div>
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
                            <div class="as-label"><asp:Label ID="lblCPLabel" runat="server" Text="C.P."></asp:Label>:</div>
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
                                    ErrorMessage="Dirección de correo inválida" ValidationGroup="Data" CssClass="as-error-message"
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ></asp:RegularExpressionValidator>
                            </div>
                        </div>
                    </div>
                    <div id="divOtros" runat="server" visible="false">
                        <div class="as-data-section">
                            <div class="as-field periodo-pago">
                                <div class="as-label">Periodo de Pago:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbPeriodoPago" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revPeriodoPago" runat="server" ControlToValidate="txbPeriodoPago" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Número inválido" ValidationGroup="Datos" CssClass="as-error-message" 
                                        ValidationExpression="\d*"></asp:RegularExpressionValidator>
                                    <div class="as-input-notes">Dias para programar pago</div>
                                </div>
                            </div>
                            <div class="as-field periodo-pago">
                                <div class="as-label">Día de Pago:</div>
                                <div class="as-value field">
                                    <asp:DropDownList ID="ddlDiaDePago" runat="server">
                                        <asp:ListItem Text="Seleccionar dia de pago" Value="-1"></asp:ListItem>
                                        <asp:ListItem Text="Domingo" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="Lunes" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Martes" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Miercoles" Value="3"></asp:ListItem>
                                        <asp:ListItem Text="Jueves" Value="4"></asp:ListItem>
                                        <asp:ListItem Text="Viernes" Value="5"></asp:ListItem>
                                        <asp:ListItem Text="Sábado" Value="6"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="as-data-section">
                            <div class="as-field porcentaje">
                                <div class="as-label">Porcentaje <asp:Label ID="lblImpuestoLabel" runat="server"></asp:Label>:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbIVA" runat="server"></asp:TextBox> %
                                    <asp:RegularExpressionValidator ID="revIVA" runat="server" ControlToValidate="txbIVA" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Valor inválido" CssClass="error-message"  ValidationGroup="Data"
                                        ValidationExpression="(100|\d\d|\d)(\.\d{1,2})?" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSave" runat="server" Text="Guardar" ValidationGroup="Data" CssClass="as-btn-save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                        <asp:Button ID="btnDelete" runat="server" Text="Borrar" CssClass="as-btn-delete" OnClick="btnDelete_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>