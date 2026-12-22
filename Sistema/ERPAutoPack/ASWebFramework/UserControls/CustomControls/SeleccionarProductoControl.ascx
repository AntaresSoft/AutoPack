<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SeleccionarProductoControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.SeleccionarProductoControl" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarProducto.ascx" TagPrefix="AntaresSoft" TagName="BuscarProducto" %>
<div class="control-seleccionar-producto">
    <div class="as-popup-windows">
        <asp:Panel ID="pnlData" runat="server" CssClass="as-data-area as-clearfix" DefaultButton="btnBuscarProducto" Visible="false">
            <div class="as-data-section">
                <div class="as-field buscar-producto">
                    <div class="as-label">Buscar producto:</div>
                    <div class="as-value">
                        <asp:TextBox ID="txbBuscarProducto" runat="server"></asp:TextBox>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnBuscarProducto" runat="server" Text="Buscar" OnClick="btnBuscarProducto_Click" />
                            <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                        </div>
                        <AntaresSoft:BuscarProducto runat="server" ID="BuscarProducto" OnClick="BuscarProducto_Click" OnSeleccionado="BuscarProducto_Seleccionado" />
                        <div id="divNotaBusqueda" runat="server" class="as-input-notes">Buscar por código o nombre</div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</div>