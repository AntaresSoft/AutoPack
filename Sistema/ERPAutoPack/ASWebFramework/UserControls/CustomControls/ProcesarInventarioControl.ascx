<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ProcesarInventarioControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.ProcesarInventarioControl" %>
<div class="control-procesar-inventario">
    <div class="as-popup-windows">
        <asp:Panel ID="pnlData" runat="server" CssClass="as-data-area" DefaultButton="btnProcesar" Visible="false">
            <div class="as-title">Procesar Inventario</div>
            <div class="as-field almacen">
                <div class="as-label">Almacén:</div>
                <div class="as-value"><asp:DropDownList ID="ddlAlmacen" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList></div>
            </div>
            <div class="as-buttons-area">
                <asp:Button ID="btnProcesar" runat="server" Text="Procesar" CssClass="as-btn-save" OnClick="btnProcesar_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                <div class="as-error-message">
                    <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                </div>
            </div>
        </asp:Panel>
    </div>
</div>