<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="productos.aspx.cs" Inherits="ASWebFramework.catalogos.productos" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ProductoControl.ascx" TagPrefix="AntaresSoft" TagName="ProductoControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelAbrirBuscar.ascx" TagPrefix="AntaresSoft" TagName="ASPanelAbrirBuscar" %>
<%@ Register Src="~/UserControls/CustomControls/GeneradorReportesControl.ascx" TagPrefix="AntaresSoft" TagName="GeneradorReportesControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelBotonFiltros.ascx" TagPrefix="AntaresSoft" TagName="ASPanelBotonFiltros" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/productos.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Productos/Servicios
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
            <asp:Button ID="btnReporte" runat="server" Text="Reporte" OnClick="btnReporte_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-productos">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <AntaresSoft:GeneradorReportesControl runat="server" ID="GeneradorReportesControl" ShowButtonEnvar="false" OnGenerarReporte="GeneradorReportesControl_GenerarReporte" />
                <AntaresSoft:ProductoControl runat="server" ID="ProductoControl" OnUpdated="ProductoControl_Updated" />
                <AntaresSoft:ASPanelAbrirBuscar runat="server" ID="ASPanelAbrirBuscar" TipoPanel="AbrirBuscador" BotonTodos="true"
                    OnAbrir="ASPanelAbrirBuscar_Abrir" OnBuscar="ASPanelAbrirBuscar_Buscar" />
                <asp:Panel ID="pnlFiltros" runat="server" CssClass="as-filters-panel" DefaultButton="lbtnAplicarFiltros" Visible="false">
                    <AntaresSoft:ASPanelBotonFiltros runat="server" ID="ASPanelBotonFiltros" TamañoPanel="80" />
                    <div id="SearchFilters" class="as-filters-panel-as-fields">
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter cliente">
                                    <div class="as-label">Inventario:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rbtnlFiltroInventario" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Todos" Value="Todos" Selected="True" />
                                            <asp:ListItem Text="Con Inventario" Value="Inventario" />
                                            <asp:ListItem Text="Sin Inventario" Value="NoInventario" />
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="as-filter-buttons">
                            <asp:LinkButton ID="lbtnAplicarFiltros" runat="server" Text="Aplicar" OnClick="lbtnAplicarFiltros_Click" CssClass="link" /> |
                            <asp:LinkButton ID="lbtnResetFiltros" runat="server" Text="Reset" OnClick="lbtnCancelarFiltros_Click" CssClass="link" /> |
                            <asp:LinkButton ID="lbtnCancelarFiltros" runat="server" Text="Cancelar" OnClick="lbtnCancelarFiltros_Click" CssClass="link" OnClientClick="cerrarFiltros()" />
                        </div>
                    </div>
                </asp:Panel>
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50" OnPageChanged="ASPageControl_PageChanged" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstProductos" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstProductos_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column icon"></div>
                                <div class="as-grid-column nombre">Nombre</div>
                                <div class="as-grid-column codigo">Código</div>
                                <div class="as-grid-column unidad-medida">UM</div>
                                <div class="as-grid-column importe">Precio Unit</div>
                                <div class="as-grid-column moneda"></div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column icon">
                                        <div class="as-label">&nbsp;</div>
                                        <div class="as-value">
                                            <asp:Image ID="imgInactive" runat="server" ImageUrl="~/resources/images/aswf_images/disabled-icon.png" 
                                                ToolTip="Inactivo" Visible='<%# !Convert.ToBoolean(Eval("Activo")) %>' />
                                        </div>
                                    </div>
                                    <div class="as-grid-column nombre">
                                        <div class="as-label">Nombre:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblNombre" runat="server" Text='<%# Eval("Nombre") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column codigo">
                                        <div class="as-label">Código:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblCodigo" runat="server" Text='<%# Eval("Codigo") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column unidad-medida">
                                        <div class="as-label">UM:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblUnidadMedidaSalida" runat="server" Text='<%# Eval("UMSalida") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Precio Unit:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblPrecioUnitario" runat="server" Text='<%# Eval("PrecioUnitario", "{0:#,##0.00##}") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column moneda">
                                        <div class="as-label">&nbsp;</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblMoneda" runat="server" Text='<%# Eval("MonedaPrecioClave") %>'></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:DataList>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
