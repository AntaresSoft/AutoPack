<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DireccionControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.DireccionControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<div class="control-direccion">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnSave" CssClass="as-data-area" Visible="false">
                    <div class="as-title">Direcciones</div>
                    <div class="as-field direccion as-required">
                        <div class="as-label">Dirección:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbDireccion" runat="server" MaxLength="255"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvDireccion" runat="server" ControlToValidate="txbDireccion" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="La dirección es requerida" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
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
                                ErrorMessage="Dirección de correo inválida" CssClass="as-error-message" ValidationGroup="Data"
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
                    <div class="as-field contacto">
                        <div class="as-label">Contacto:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbContacto" runat="server" MaxLength="255"></asp:TextBox>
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