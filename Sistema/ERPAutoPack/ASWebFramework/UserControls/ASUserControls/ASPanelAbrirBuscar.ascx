<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ASPanelAbrirBuscar.ascx.cs" Inherits="ASWebFramework.UserControls.ASUserControls.ASPanelAbrirBuscar" %>
<div class="as-actions-panel as-buttons-area as-control-panelabrirbuscar">
    <asp:Panel id="divAbrir" runat="server" DefaultButton="btnAbrir" CssClass="as-panel as-panel-abrir" visible="false">
        <asp:HiddenField ID="hfldAbrir" runat="server" />
        <asp:TextBox ID="txbAbrir" runat="server"></asp:TextBox>
        <asp:Button ID="btnAbrir" runat="server" Text="Abrir" OnClick="btnAbrir_Click" />
    </asp:Panel>
    <asp:Panel ID="divBuscar" runat="server" DefaultButton="btnBuscar" CssClass="as-panel as-panel-buscar" visible="false">
        <asp:HiddenField ID="hfldBuscar" runat="server" />
        <div>
            <asp:TextBox ID="txbBuscar" runat="server"></asp:TextBox>
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
            <asp:Button ID="btnTodos" runat="server" Text="Todos" Visible="false" OnClick="btnTodos_Click" />
        </div>
        <div id="divBusquedaTexto" runat="server" visible="false">
            Busqueda: <asp:Label ID="lblBusquedaTexto" runat="server" ></asp:Label>
        </div>
    </asp:Panel>
</div>