<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="RemisionControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.RemisionControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarCliente.ascx" TagPrefix="uc1" TagName="BuscarCliente" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ClienteControl.ascx" TagPrefix="uc1" TagName="ClienteControl" %>
<div class="control-remision">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <uc1:ClienteControl runat="server" ID="ClienteControl" OnCanceled="ClienteControl_Canceled" OnSaved="ClienteControl_Saved" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" CssClass="as-data-area as-clearfix" Visible="false">
                    <div class="as-title">Crear Nueva Remisión</div>
                    <asp:Panel ID="pnlBuscarCliente" runat="server" CssClass="as-data-section" DefaultButton="btnBuscarCliente">
                        <div class="as-field buscar-cliente">
                            <div class="as-label">Cliente:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbBuscarCliente" runat="server"></asp:TextBox>
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnBuscarCliente" runat="server" Text="Buscar" OnClick="btnBuscarCliente_Click" />
                                </div>
                                <div id="divNotaBusqueda" runat="server" class="as-input-notes">Busca por nombre, rfc o nombre fiscal</div>
                            </div>
                        </div>
                        <div class="as-field">
                            <uc1:BuscarCliente runat="server" ID="BuscarCliente"
                                OnSeleccionado="BuscarCliente_Seleccionado"
                                OnNuevoCliente="BuscarCliente_NuevoCliente"
                                OnNoEncontrado="BuscarCliente_NoEncontrado" />
                        </div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnCancelCrear" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageBuscar" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlCrear" runat="server" CssClass="as-data-section" DefaultButton="btnCrearRemision">
                        <div class="as-data-section">
                            <div class="as-field">
                                <div class="as-label">Cliente:</div>
                                <div class="as-value"><asp:Label ID="lblNombre" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label"><asp:Label ID="lblRFCLabel" runat="server" Text="RFC"></asp:Label>:</div>
                                <div class="as-value"><asp:Label ID="lblRFC" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Nombre fiscal:</div>
                                <div class="as-value"><asp:Label ID="lblNombreFiscal" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Teléfono:</div>
                                <div class="as-value"><asp:Label ID="lblTelefono" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Correo:</div>
                                <div class="as-value"><asp:Label ID="lblCorreo" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div class="as-data-section">
                            <div class="as-field">
                                <div class="as-label">Creado por:</div>
                                <div class="as-value"><asp:Label ID="lblCreadoPor" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field descripcion as-required">
                                <div class="as-label">Breve descripción:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbDescripcion" runat="server" MaxLength="255"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvDescripcion" runat="server" ControlToValidate="txbDescripcion" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Ingresa una descripción para la remisión" CssClass="as-error-message" ValidationGroup="Crear"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="as-field moneda as-required">
                                <div class="as-label">Moneda:</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlMoneda" runat="server" DataValueField="ID" DataTextField="Clave"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvMoneda" runat="server" ControlToValidate="ddlMoneda" Display="Dynamic" SetFocusOnError="True" InitialValue="-1"
                                        ErrorMessage="Selecciona la moneda" CssClass="as-error-message" ValidationGroup="Crear"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div id="divTipoCambio" runat="server" class="as-field tipo-cambio">
                                <div class="as-label">Tipo de cambio:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbTipoCambio" runat="server" Text="1" Enabled="false"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revTipoCambio" runat="server" ControlToValidate="txbTipoCambio" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Valor inválido" ValidationGroup="Crear" CssClass="as-error-message"
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,6})?$" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="as-field vendedor">
                                <div class="as-label">Vendedor:</div>
                                <div class="as-value"><asp:DropDownList ID="ddlVendedor" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList></div>
                            </div>
                            <div class="as-field orden-compra">
                                <div class="as-data-spacer"></div>
                                <div class="as-label">Orden de compra:</div>
                                <div class="as-value"><asp:TextBox ID="txbOrdenCompra" runat="server" MaxLength="100"></asp:TextBox></div>
                            </div>
                        </div>
                        <div class="as-buttons-area">
                            <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                            <asp:Button ID="btnCrearRemision" runat="server" Text="Crear remisión" ValidationGroup="Crear" CssClass="as-btn-save" OnClick="btnCrearRemision_Click" />
                            <asp:Button ID="btnCambiarCliente" runat="server" Text="Seleccionar otro cliente" OnClick="btnCambiarCliente_Click" />
                            <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageCrear" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                </asp:Panel>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>