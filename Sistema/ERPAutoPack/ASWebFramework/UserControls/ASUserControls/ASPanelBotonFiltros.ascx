<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ASPanelBotonFiltros.ascx.cs" Inherits="ASWebFramework.UserControls.ASUserControls.ASPanelBotonFiltros" %>
<div class="as-filters-panel-tabs">
    <div class="as-filters-panel-tab as-filters-panel-btn-open">
        <a href="#" onclick='abrirCerrarFiltros("<%= TamañoPanel %>px")' class="link">
            <%= BotonTexto %>
            <span class="boton">
                <svg width="10" height="10">
                    <path id="btnFiltrosLn1" d="M0,1 5,6" stroke="#444" stroke-width="2" />
                    <path id="btnFiltrosLn2" d="M5,6 10,1" stroke="#444" stroke-width="2" />
                </svg>
            </span>
        </a>
    </div>
    <div class="as-filters-panel-tab as-filters-panel-tags">
        <asp:Repeater ID="repFiltrosTags" runat="server">
            <ItemTemplate>
                <span class="value"><asp:Label ID="lblFiltrosTag" runat="server" Text='<%# Container.DataItem %>'></asp:Label></span>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>