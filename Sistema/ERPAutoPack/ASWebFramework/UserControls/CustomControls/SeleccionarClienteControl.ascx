<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SeleccionarClienteControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.SeleccionarClienteControl" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarCliente.ascx" TagPrefix="uc1" TagName="BuscarCliente" %>
<div class="control-seleccionar-cliente">
    <div class="as-popup-windows">
        <asp:Panel ID="pnlData" runat="server" CssClass="as-data-area as-clearfix" DefaultButton="btnBuscarCliente" Visible="false">
            <div class="as-data-section">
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
                        OnSeleccionado="BuscarCliente_Seleccionado" OnNuevoCliente="BuscarCliente_NuevoCliente" />
                </div>
                <div class="as-buttons-area">
                    <asp:Button ID="btnNuevoCliente" runat="server" Text="Nuevo cliente" OnClick="btnNuevoCliente_Click" />
                    <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                    <div class="as-error-message">
                        <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</div>