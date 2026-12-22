<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="rep_hist_ventas.aspx.cs" Inherits="ASWebFramework.reportes.rep_hist_ventas" %>
<%@ Register Src="~/UserControls/CustomControls/GeneradorReportesControl.ascx" TagPrefix="AntaresSoft" TagName="GeneradorReportesControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASFiltroFechas.ascx" TagPrefix="AntaresSoft" TagName="ASFiltroFechas" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelAbrirBuscar.ascx" TagPrefix="AntaresSoft" TagName="ASPanelAbrirBuscar" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelBotonFiltros.ascx" TagPrefix="AntaresSoft" TagName="ASPanelBotonFiltros" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/rep-hist-ventas.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Reporte de Historial de Ventas
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnReporte" />
        </Triggers>
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
            <asp:Button ID="btnReporte" runat="server" Text="Reporte" OnClick="btnReporte_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-reportes page-rep-hist-ventas">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <AntaresSoft:GeneradorReportesControl runat="server" ID="GeneradorReportesControl" ShowButtonEnvar="false" OnGenerarReporte="GeneradorReportesControl_GenerarReporte" />
                <AntaresSoft:ASPanelAbrirBuscar runat="server" ID="ASPanelAbrirBuscar" TipoPanel="Buscador" BotonTodos="true"
                    OnBuscar="ASPanelAbrirBuscar_Buscar" OnTodos="ASPanelAbrirBuscar_Todos"/>
                <asp:Panel ID="pnlFiltros" runat="server" CssClass="as-filters-panel" DefaultButton="lbtnAplicarFiltros">
                    <AntaresSoft:ASPanelBotonFiltros runat="server" ID="ASPanelBotonFiltros" TamañoPanel="120" />
                    <div id="SearchFilters" class="as-filters-panel-as-fields">
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter cliente">
                                    <div class="as-label">Cliente:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlFiltroClientes" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter folio">
                                    <div class="as-label">Factura:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbFiltroFactura" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter folio">
                                    <div class="as-label">Orden Compra:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbFiltroOrdenCompra" runat="server"></asp:TextBox>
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
                <AntaresSoft:ASFiltroFechas runat="server" ID="ASFiltroFechas" EnableDia="false"
                    OnFechaSeleccionada="ASFiltroFechas_FechaSeleccionada" />
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50" OnPageChanged="ASPageControl_PageChanged" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstReporte" runat="server" CssClass="as-data-grid" 
                        OnItemCommand="dlstReporte_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column fecha <%# OrderByFecha %>"><asp:LinkButton ID="lbtnSortFecha" runat="server" CommandName="Sort" CommandArgument="Fecha" CssClass="link">Fecha</asp:LinkButton></div>
                                <div class="as-grid-column folio <%# OrderByFactura %>"><asp:LinkButton ID="lbtnSortFactura" runat="server" CommandName="Sort" CommandArgument="Factura" CssClass="link">Factura</asp:LinkButton></div>
                                <div class="as-grid-column cliente">Cliente</div>
                                <div class="as-grid-column numero">Num. Parte</div>
                                <div class="as-grid-column descripcion">Descripción</div>
                                <div class="as-grid-column folio">Orden Compra</div>
                                <div class="as-grid-column importe">Costo Unitario</div>
                                <div class="as-grid-column numerico">Cantidad</div>
                                <div class="as-grid-column importe">Venta</div>
                                <div class="as-grid-column importe">Inversión</div>
                                <div class="as-grid-column importe">Ganancia</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:Repeater ID="repDetalle" runat="server" DataSource='<%# Eval("Detalle") %>'>
                                        <ItemTemplate>
                                            <div class="producto-row">
                                                <div class="as-grid-column fecha">
                                                    <div class="as-label">Fecha:</div>
                                                    <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("Fecha", "{0:dd/MMM/yyyy}")) %>'
                                                         Visible='<%# Eval("First") %>'></asp:Label></div>
                                                </div>
                                                <div class="as-grid-column folio">
                                                    <div class="as-label">Factura:</div>
                                                    <div class="as-value"><asp:Label ID="lblFactura" runat="server" Text='<%# Eval("Factura") %>' Visible='<%# Eval("First") %>'></asp:Label></div>
                                                </div>
                                                <div class="as-grid-column cliente">
                                                    <div class="as-label">Cliente:</div>
                                                    <div class="as-value"><asp:Label ID="lblCliente" runat="server" Text='<%# Eval("Cliente") %>' Visible='<%# Eval("First") %>'></asp:Label></div>
                                                </div>
                                                <div class="as-grid-column numero borde-bottom">
                                                    <div class="as-label">Num. Parte:</div>
                                                    <div class="as-value"><asp:Label ID="lblNumParte" runat="server" Text='<%# Eval("NumParte") %>'></asp:Label></div>
                                                </div>
                                                <div class="as-grid-column descripcion borde-bottom">
                                                    <div class="as-label">Descripción:</div>
                                                    <div class="as-value"><asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("Descripcion") %>'></asp:Label></div>
                                                </div>
                                                <div class="as-grid-column folio borde-bottom">
                                                    <div class="as-label">Orden Compra:</div>
                                                    <div class="as-value"><asp:Label ID="lblOrdenCompra" runat="server" Text='<%# Eval("OrdenCompra") %>'></asp:Label></div>
                                                </div>
                                                <div class="as-grid-column importe borde-bottom">
                                                    <div class="as-label">Costo Unitario:</div>
                                                    <div class="as-value">
                                                        <asp:Repeater ID="repCostosUnitarios" runat="server" DataSource='<%# Eval("CostosUnitarios") %>'>
                                                            <ItemTemplate>
                                                                <div class="costos-unitarios"><asp:Label ID="lblCostoUnitario" runat="server" Text='<%# Eval("CostoUnitario", "{0:#,###.00}") %>'></asp:Label></div>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <div class="as-grid-column numerico borde-bottom">
                                                    <div class="as-label">Cantidad:</div>
                                                    <div class="as-value">
                                                        <asp:Repeater ID="repCostosUnitariosCantidad" runat="server" DataSource='<%# Eval("CostosUnitarios") %>'>
                                                            <ItemTemplate>
                                                                <div class="costos-unitarios"><asp:Label ID="lblCantidad" runat="server" Text='<%# Eval("Cantidad", "{0:#,###.####}") %>'></asp:Label></div>
                                                            </ItemTemplate>
                                                        </asp:Repeater>
                                                    </div>
                                                </div>
                                                <div class="as-grid-column importe">
                                                    <div class="as-label">Venta:</div>
                                                    <div class="as-value"><asp:Label ID="lblVenta" runat="server" Text='<%# Eval("Venta", "{0:#,##0.00}") %>'></asp:Label></div>
                                                </div>
                                                <div class="as-grid-column importe">
                                                    <div class="as-label">Inversión:</div>
                                                    <div class="as-value"><asp:Label ID="lblInversion" runat="server" Text='<%# Eval("Inversion", "{0:#,##0.00}") %>'></asp:Label></div>
                                                </div>
                                                <div class="as-grid-column importe">
                                                    <div class="as-label">Ganancia:</div>
                                                    <div class="as-value"><asp:Label ID="lblGanancia" runat="server" Text='<%# Eval("Ganancia", "{0:#,##0.00}") %>'></asp:Label></div>
                                                </div>
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <div id="divTotales" runat="server" visible='<%# Eval("MostrarTotales") %>' class="total-row">
                                        <div class="as-grid-column fecha">&nbsp;</div>
                                        <div class="as-grid-column folio">&nbsp;</div>
                                        <div class="as-grid-column cliente">&nbsp;</div>
                                        <div class="as-grid-column numero">&nbsp;</div>
                                        <div class="as-grid-column descripcion">&nbsp;</div>
                                        <div class="as-grid-column folio">&nbsp;</div>
                                        <div class="as-grid-column importe">&nbsp;</div>
                                        <div class="as-grid-column numerico">&nbsp;</div>
                                        <div class="as-grid-column importe total">
                                            <div class="as-label">Venta total:</div>
                                            <div class="as-value"><asp:Label ID="lblVentaTotal" runat="server" Text='<%# Eval("VentaTotal", "{0:#,##0.00}") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column importe total">
                                            <div class="as-label">Inversión total:</div>
                                            <div class="as-value"><asp:Label ID="lblInversionTotal" runat="server" Text='<%# Eval("InversionTotal", "{0:#,##0.00}") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column importe total">
                                            <div class="as-label">Ganancia total:</div>
                                            <div class="as-value"><asp:Label ID="lblGananciaTotal" runat="server" Text='<%# Eval("GananciaTotal", "{0:#,##0.00}") %>'></asp:Label></div>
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
