<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SeleccionarProveedorControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.SeleccionarProveedorControl" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProveedor.ascx" TagPrefix="uc1" TagName="BuscarProveedor" %>
<div class="control-seleccionar-proveedor">
    <div class="as-popup-windows">
        <asp:Panel ID="pnlData" runat="server" CssClass="as-data-area as-clearfix" DefaultButton="btnBuscarProveedor" Visible="false">
            <div class="as-data-section">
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
                        OnSeleccionado="BuscarProveedor_Seleccionado" OnNuevoProveedor="BuscarProveedor_NuevoProveedor" />
                </div>
                <div class="as-buttons-area">
                    <asp:Button ID="btnNuevoProveedor" runat="server" Text="Nuevo proveedor" OnClick="btnNuevoProveedor_Click" />
                    <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                    <div class="as-error-message">
                        <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</div>