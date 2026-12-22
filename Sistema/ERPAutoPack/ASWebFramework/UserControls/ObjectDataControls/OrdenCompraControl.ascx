<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="OrdenCompraControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.OrdenCompraControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProveedor.ascx" TagPrefix="uc1" TagName="BuscarProveedor" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ProveedorControl.ascx" TagPrefix="uc1" TagName="ProveedorControl" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProveedorContacto.ascx" TagPrefix="uc1" TagName="BuscarProveedorContacto" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarClienteInline.ascx" TagPrefix="uc1" TagName="BuscarClienteInline" %>
<div class="control-orden-compra">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <uc1:ProveedorControl runat="server" ID="ProveedorControl" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" CssClass="as-data-area as-clearfix" Visible="false">
                    <div class="as-title">Crear Nueva Orden de Compra</div>
                    <asp:Panel ID="pnlBuscarProveedor" runat="server" CssClass="as-data-section" DefaultButton="btnBuscarProveedor">
                        <div class="as-field buscar-proveedor">
                            <div class="as-label">Proveedor:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbBuscarProveedor" runat="server"></asp:TextBox>
                                <div class="as-buttons-area">
                                    <asp:Button ID="btnBuscarProveedor" runat="server" Text="Buscar" OnClick="btnBuscarProveedor_Click" />
                                </div>
                                <div id="divNotaBusqueda" runat="server" class="as-input-notes">Busca por nombre, rfc o nombre fiscal</div>
                            </div>
                        </div>
                        <div class="as-field">
                            <uc1:BuscarProveedor runat="server" ID="BuscarProveedor"
                                OnSeleccionado="BuscarProveedor_Seleccionado"
                                OnNuevoCliente="BuscarProveedor_NuevoCliente"
                                OnNoEncontrado="BuscarProveedor_NoEncontrado" />
                        </div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnCancelCrear" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageBuscar" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlCrear" runat="server" CssClass="as-data-section" DefaultButton="btnCrearOrdenCompra">
                        <div class="as-data-section">
                            <div class="as-field">
                                <div class="as-label">Proveedor:</div>
                                <div class="as-value"><asp:Label ID="lblNombre" runat="server"></asp:Label></div>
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
                                        ErrorMessage="Ingresa una descripción para la cotización" CssClass="as-error-message" ValidationGroup="Crear"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="as-field contacto">
                                <div class="as-label">Contacto:</div>
                                <div class="as-value">
                                    <asp:HiddenField ID="hfldProveedorContactoID" runat="server" Value="-1" />
                                    <uc1:BuscarProveedorContacto runat="server" ID="BuscarProveedorContacto" OnSeleccionado="BuscarProveedorContacto_Seleccionado" />
                                </div>
                            </div>
                            <div id="divMoneda" runat="server" class="as-field moneda as-required">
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
                            <div class="as-field porcentaje">
                                <div class="as-label">Porcentaje <asp:Label ID="lblImpuestoLabel" runat="server" Text="IVA"></asp:Label>:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbImpuesto" runat="server"></asp:TextBox> %
                                    <asp:RegularExpressionValidator ID="revImpuesto" runat="server" 
                                        ControlToValidate="txbImpuesto" CssClass="as-error-message" Display="Dynamic" 
                                        ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Crear"
                                        SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="as-field terminos-pago">
                                <div class="as-label">Términos de pago:</div>
                                <div class="as-value"><asp:TextBox ID="txbTerminosPago" runat="server" MaxLength="50"></asp:TextBox></div>
                            </div>
                        </div>
                        <div class="as-data-section">
                            <div class="as-subtitle">Orden de cliente relacionada</div>
                            <div runat="server" class="as-field">
                                <div class="as-label">Cliente:</div>
                                <div class="as-value"><uc1:BuscarClienteInline runat="server" ID="BuscarClienteInline" BotonAgregar="false" /></div>
                            </div>
                            <div class="as-field orden-compra">
                                <div class="as-label">Orden de compra:</div>
                                <div class="as-value"><asp:TextBox ID="txbOrdenCompraRelacionada" runat="server"></asp:TextBox></div>
                            </div>
                        </div>
                        <div class="as-buttons-area">
                            <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                            <asp:Button ID="btnCrearOrdenCompra" runat="server" Text="Crear orden de compra" ValidationGroup="Crear" CssClass="as-btn-save" OnClick="btnCrearOrdenCompra_Click" />
                            <asp:Button ID="btnCambiarProveedor" runat="server" Text="Seleccionar otro proveedor" OnClick="btnCambiarProveedor_Click" />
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