<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ClienteControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.ClienteControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<%@ Register Src="~/UserControls/ObjectDataControls/DireccionControl.ascx" TagPrefix="uc1" TagName="DireccionControl" %>
<div class="control-cliente">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnSave" CssClass="as-data-area" Visible="false">
                    <div class="as-title">Cliente</div>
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
                    </div>
                    <div id="divDirecciones" runat="server" visible="false">
                        <div id="divDireccion" runat="server" class="as-data-section">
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
                            <div id="divPanelDirecciones" runat="server" class="as-field">
                                <div class="as-value">
                                    <asp:LinkButton ID="lbtnAgregarDireccion" runat="server" Text="Agregar dirección" CssClass="link"
                                        OnClick="lbtnAgregarDireccion_Click"></asp:LinkButton> |
                                    <asp:LinkButton ID="lbtnVerListaDirecciones" runat="server" Text="Ver lista de direcciones" CssClass="link"
                                        OnClick="lbtnVerListaDirecciones_Click"></asp:LinkButton>
                                </div>
                            </div>
                        </div>
                        <div id="divListaDirecciones" runat="server" class="lista-direcciones as-data-section">
                            <div class="as-field">
                                <div class="as-label">Lista de direcciones:</div>
                            </div>
                            <div class="as-data-content as-scroll-panel">
                                <asp:DataList ID="dlstListaDirecciones" runat="server" CssClass="as-data-grid"
                                    OnItemCommand="dlstListaDirecciones_ItemCommand">
                                    <HeaderStyle CssClass="as-grid-header" />
                                    <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                                    <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                                    <HeaderTemplate>
                                        <div class="as-grid-row">
                                            <div class="as-grid-column direccion">Dirección</div>
                                        </div>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                            <div class="as-grid-row">
                                                <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                                <div class="as-grid-column direccion">
                                                    <div class="as-label">Dirección:</div>
                                                    <div class="as-value"><asp:Label ID="lblDireccion" runat="server" Text='<%# Eval("DireccionCompleta") %>'></asp:Label></div>
                                                </div>
                                            </div>
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:DataList>
                            </div>
                            <div class="as-field">
                                <div class="as-value">
                                    <asp:LinkButton ID="lbtnAgregarDireccion2" runat="server" Text="Agregar dirección" CssClass="link"
                                        OnClick="lbtnAgregarDireccion_Click"></asp:LinkButton> |
                                    <asp:LinkButton ID="lbtnVerListaDireccionesRegresar" runat="server" Text="Regresar" CssClass="link"
                                        OnClick="lbtnVerListaDireccionesRegresar_Click"></asp:LinkButton>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="divContactos" runat="server" visible="false" class="as-data-section">
                        <asp:Panel ID="pnlContacto" runat="server" DefaultButton="btnSaveContacto">
                            <div id="divDatosContacto" runat="server">
                                <div class="as-container-panel-horizontal">
                                    <div class="as-field contacto as-required">
                                        <div class="as-label">Nombre:</div>
                                        <div class="as-value">
                                            <asp:TextBox ID="txbContactoNombre" runat="server" MaxLength="255"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvContactoNombre" runat="server" ControlToValidate="txbContactoNombre" Display="Dynamic" SetFocusOnError="True"
                                                ErrorMessage="El nombre del contacto es requerido" ValidationGroup="Contacto" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="as-container-panel-horizontal">
                                    <div class="as-field telefono">
                                        <div class="as-label">Teléfono:</div>
                                        <div class="as-value">
                                            <asp:TextBox ID="txbContactoTelefono" runat="server" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="as-field correo">
                                        <div class="as-label">Correo:</div>
                                        <div class="as-value">
                                            <asp:TextBox ID="txbContactoCorreo" runat="server" MaxLength="255"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="revContactoCorreo" runat="server" ControlToValidate="txbContactoCorreo" Display="Dynamic" SetFocusOnError="True" 
                                                ErrorMessage="Dirección de correo inválida" CssClass="as-error-message" ValidationGroup="Contacto"
                                                ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                    <div class="as-field contacto-departamento">
                                        <div class="as-label">Departamento:</div>
                                        <div class="as-value">
                                            <asp:TextBox ID="txbContactoDepartamento" runat="server" MaxLength="100"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="as-field contacto-puesto">
                                        <div class="as-label">Puesto:</div>
                                        <div class="as-value">
                                            <asp:TextBox ID="txbContactoPuesto" runat="server" MaxLength="100"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div id="divContactoButtonsPanel" runat="server" class="as-field">
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnAddContacto" runat="server" Text="Agregar contacto" OnClick="btnAddContacto_Click" />
                                    <asp:Button ID="btnSaveContacto" runat="server" Text="Guardar" ValidationGroup="Contacto" CssClass="as-btn-save" OnClick="btnSaveContacto_Click" />
                                    <asp:Button ID="btnCancelContacto" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancelContacto_Click" />
                                    <asp:Button ID="btnDeleteContacto" runat="server" Text="Borrar" CssClass="as-btn-delete" OnClick="btnDeleteContacto_Click" />
                                    <div class="as-error-message">
                                        <asp:Label ID="lblErrorMessageContacto" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                        <div class="as-data-content as-scroll-panel">
                            <asp:DataList ID="dlstContactos" runat="server" CssClass="as-data-grid"
                                OnItemCommand="dlstContactos_ItemCommand">
                                <HeaderStyle CssClass="as-grid-header" />
                                <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                                <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                                <HeaderTemplate>
                                    <div class="as-grid-row">
                                        <div class="as-grid-column contacto">Nombre</div>
                                        <div class="as-grid-column telefono">Teléfono</div>
                                        <div class="as-grid-column correo">Correo</div>
                                    </div>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                        <div class="as-grid-row">
                                            <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                            <div class="as-grid-column contacto">
                                                <div class="as-label">Nombre:</div>
                                                <div class="as-value"><asp:Label ID="lblNombre" runat="server" Text='<%# Eval("Nombre") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column telefono">
                                                <div class="as-label">Teléfono:</div>
                                                <div class="as-value"><asp:Label ID="lblTelefono" runat="server" Text='<%# Eval("Telefono") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column correo">
                                                <div class="as-label">Correo:</div>
                                                <div class="as-value"><asp:Label ID="lblCorreo" runat="server" Text='<%# Eval("Correo") %>'></asp:Label></div>
                                            </div>
                                        </div>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:DataList>
                        </div>
                    </div>
                    <div id="divProgramacionPago" runat="server" visible="false" class="as-data-section">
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
                    <div id="divDatosFiscales" runat="server" visible="false" class="as-data-section">
                        <div id="divTipoPersona" runat="server" class="as-field select">
                            <div class="as-label">Tipo de persona:</div>
                            <div class="as-value">
                                <asp:RadioButtonList ID="rbtnlTipoPersona" runat="server" RepeatDirection="Horizontal"
                                    AutoPostBack="true" OnSelectedIndexChanged="rbtnlTipoPersona_SelectedIndexChanged">
                                    <asp:ListItem Text="Física" Value="F"></asp:ListItem>
                                    <asp:ListItem Text="Moral" Value="M"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div class="as-field regimen">
                            <div class="as-label">Régimen fiscal:</div>
                            <div class="as-value"><asp:DropDownList ID="ddlRegimenFiscal" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList></div>
                        </div>
                        <div class="as-field usocfdi">
                            <div class="as-label">Uso del CFDI:</div>
                            <div class="as-value"><asp:DropDownList ID="ddlUsoCFDI" runat="server" DataValueField="Clave" DataTextField="Descripcion"></asp:DropDownList></div>
                        </div>
                        <div class="as-field select">
                            <div class="as-label">Aplicar IVA:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlIVAAplicar" runat="server">
                                    <asp:ListItem Text="Si aplicar IVA" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="IVA Gravado (0%)" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="IVA Exento" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="No aplicar IVA" Value="3"></asp:ListItem>
                                </asp:DropDownList>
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
            <uc1:DireccionControl runat="server" ID="DireccionControl" 
                OnClick="DireccionControl_Click" OnSaved="DireccionControl_Saved" OnDeleted="DireccionControl_Deleted" />
        </ContentTemplate>
    </asp:UpdatePanel>
</div>