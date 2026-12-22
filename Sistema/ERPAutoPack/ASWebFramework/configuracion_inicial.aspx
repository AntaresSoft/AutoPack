<%@ Page Title="" Language="C#" MasterPageFile="~/masterDefault.master" AutoEventWireup="true" CodeBehind="configuracion_inicial.aspx.cs" Inherits="ASWebFramework.configuracion_inicial" %>
<asp:Content ID="HeadSection" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Main" ContentPlaceHolderID="cphMain" runat="server">
    <div class="page-configuracion-inicial">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox runat="server" ID="ASMessageBox" OnButtonClick="ASMessageBox_ButtonClick" />
                <div class="as-popup-windows">
                    <div class="as-data-area">
                        <div class="as-title">Configuración Inicial</div>
                        <asp:Panel ID="pnlEmpresa" runat="server" DefaultButton="btnGuardar">
                            <div class="as-data-instructions">Datos de la Empresa:</div>
                            <div class="as-data-spacer"></div>
                            <div class="as-field as-required nombre-empresa">
                                <div class="as-label">Nombre:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbNombre" runat="server" MaxLength="100"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txbNombre" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="El nombre es requerido" ValidationGroup="Datos" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="as-field rfc">
                                <div class="as-label">RFC:</div>
                                <div class="as-value"><asp:TextBox ID="txbRFC" runat="server" MaxLength="13"></asp:TextBox></div>
                            </div>
                            <div class="as-field nombre-fiscal">
                                <div class="as-label">Nombre fiscal:</div>
                                <div class="as-value"><asp:TextBox ID="txbNombreFiscal" runat="server" MaxLength="100"></asp:TextBox></div>
                            </div>
                            <div class="as-field direccion">
                                <div class="as-label">Dirección:</div>
                                <div class="as-value"><asp:TextBox ID="txbDireccion" runat="server" MaxLength="255"></asp:TextBox></div>
                            </div>
                            <div class="as-field direccion">
                                <div class="as-label"></div>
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
                                <div class="as-label">Pais:</div>
                                <div class="as-value"><asp:TextBox ID="txbPais" runat="server" MaxLength="30"></asp:TextBox></div>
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
                                <div class="as-value"><asp:TextBox ID="txbCorreo" runat="server" MaxLength="255"></asp:TextBox></div>
                            </div>
                            <div class="as-buttons-area">
                                <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar y continuar" ValidationGroup="Datos" CssClass="as-btn-save" OnClick="btnGuardar_Click" />
                                <div class="as-error-message">
                                    <asp:Label ID="lblErrorMessageEmpresa" runat="server"></asp:Label>
                                </div>
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlFin" runat="server" Visible="false">
                            <div class="as-subtitle">!FELICIDADES!</div>
                            <div class="as-data-instructions">
                                Tu cuenta ya está configurada y lista para utilizarla
                            </div>
                            <div class="as-buttons-area">
                                <asp:Button ID="btnIniciar" runat="server" Text="INICAR" CssClass="as-btn-save" OnClick="btnIniciar_Click" />
                                <asp:Button ID="btnConfiguracion" runat="server" Text="Configuración avanzada" OnClick="btnConfiguracion_Click" />
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Scripts" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
