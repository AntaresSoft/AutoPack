<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="RecibirOrdenCompraConFacturaControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.RecibirOrdenCompraConFacturaControl" %>
<div class="control-recibir-oc-factura">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <AntaresSoft:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows as-data-area">
                <asp:Panel ID="pnlData" runat="server" CssClass="as-data-area" DefaultButton="btnRecibir" Visible="false">
                    <div class="as-title">Recibir Orden de Compra</div>
                    <div class="as-field numero">
                        <div class="as-label">Orden de Compra:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbOrdenCompra" runat="server" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvOrdenCompra" runat="server" ControlToValidate="txbOrdenCompra" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El número de orden de compra es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field numero">
                        <div class="as-label">Factura:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbFacturaNumero" runat="server" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvFacturaNumero" runat="server" ControlToValidate="txbFacturaNumero" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El número de factura es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field importe">
                        <div class="as-label">Total:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbTotal" runat="server"></asp:TextBox>
                            <asp:Label ID="lblMoneda" runat="server"></asp:Label>
                            <asp:RequiredFieldValidator ID="rfvTotal" runat="server" ControlToValidate="txbTotal" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El total de la factura es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revTotal" runat="server" 
                                ControlToValidate="txbTotal" CssClass="as-error-message" Display="Dynamic" 
                                ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Data"
                                SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnRecibir" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnRecibir_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>