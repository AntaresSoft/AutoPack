<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="OrdenCompraRecibidaControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.OrdenCompraRecibidaControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarClienteInline.ascx" TagPrefix="uc1" TagName="BuscarClienteInline" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ClienteControl.ascx" TagPrefix="uc1" TagName="ClienteControl" %>
<div class="control-orden-compra">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <uc1:ClienteControl runat="server" ID="ClienteControl" OnCanceled="ClienteControl_Canceled" OnSaved="ClienteControl_Saved" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" CssClass="as-data-area as-clearfix" DefaultButton="btnSave" Visible="false">
                    <div class="as-title">Orden de Compra</div>
                    <div runat="server" class="as-field">
                        <div class="as-label">Cliente:</div>
                        <div class="as-value">
                            <uc1:BuscarClienteInline runat="server" ID="BuscarClienteInline" BotonAgregar="true"
                                OnSeleccionado="BuscarClienteInline_Seleccionado" OnNuevoCliente="BuscarClienteInline_NuevoCliente" OnClick="BuscarClienteInline_Click" />
                            <asp:CustomValidator ID="cvBuscarClienteInline" runat="server" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El cliente es requerido" CssClass="as-error-message" ValidationGroup="Data" OnServerValidate="cvBuscarClienteInline_ServerValidate"></asp:CustomValidator>
                        </div>
                    </div>
                    <div class="as-field numero as-required">
                        <div class="as-label">Número:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbNumero" runat="server" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNumero" runat="server" ControlToValidate="txbNumero" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El número de la órden de compra es requerido" CssClass="as-error-message" ValidationGroup="Data"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field terminos-pago">
                        <div class="as-label">Términos de pago:</div>
                        <div class="as-value"><asp:TextBox ID="txbTerminosPago" runat="server" MaxLength="50"></asp:TextBox></div>
                    </div>
                    <div class="as-field importe as-required">
                        <div class="as-label">Subtotal:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbSubtotal" runat="server" AutoPostBack="true" OnTextChanged="CalcularTotal"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvSubtotal" runat="server" ControlToValidate="txbSubtotal" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El subtotal es requerido" CssClass="as-error-message" ValidationGroup="Data"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revSubtotal" runat="server" ControlToValidate="txbSubtotal" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="Valor inválido" ValidationGroup="Data" CssClass="as-error-message"
                                ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)(\.\d{1,4})?$" ></asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="as-field porcentaje">
                        <div class="as-label">Porcentaje <asp:Label ID="lblImpuestoLabel" runat="server" Text="IVA" OnTextChanged="CalcularTotal"></asp:Label>:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbImpuesto" runat="server"></asp:TextBox> %
                            <asp:RegularExpressionValidator ID="revImpuesto" runat="server" 
                                ControlToValidate="txbImpuesto" CssClass="as-error-message" Display="Dynamic" 
                                ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Data"
                                SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="as-field importe">
                        <div class="as-label">Total:</div>
                        <div class="as-value"><asp:TextBox ID="txbTotal" runat="server" ReadOnly="true"></asp:TextBox></div>
                    </div>
                    <div id="divMoneda" runat="server" class="as-field moneda as-required">
                        <div class="as-label">Moneda:</div>
                        <div class="as-value">
                            <asp:DropDownList ID="ddlMoneda" runat="server" DataValueField="ID" DataTextField="Clave"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvMoneda" runat="server" ControlToValidate="ddlMoneda" Display="Dynamic" SetFocusOnError="True" InitialValue="-1"
                                ErrorMessage="Selecciona la moneda" CssClass="as-error-message" ValidationGroup="Data"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div id="divTipoCambio" runat="server" class="as-field tipo-cambio">
                        <div class="as-label">Tipo de cambio:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbTipoCambio" runat="server" Text="1" Enabled="false"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revTipoCambio" runat="server" ControlToValidate="txbTipoCambio" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="Valor inválido" ValidationGroup="Data" CssClass="as-error-message"
                                ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,6})?$" ></asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="as-data-spacer"></div>
                    <div class="as-field">
                        <div class="as-label">Creado por:</div>
                        <div class="as-value"><asp:Label ID="lblCreadoPor" runat="server"></asp:Label></div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSave" runat="server" Text="Guardar" ValidationGroup="Data" CssClass="as-btn-save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                        <asp:Button ID="btnCancelarOrdenCompra" runat="server" Text="Cancelar" CssClass="as-btn-delete" OnClick="btnCancelarOrdenCompra_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>