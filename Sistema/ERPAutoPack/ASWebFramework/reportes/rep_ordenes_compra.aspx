<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="rep_ordenes_compra.aspx.cs" Inherits="ASWebFramework.reportes.rep_ordenes_compra" %>
<%@ Register Src="~/UserControls/CustomControls/GeneradorReportesControl.ascx" TagPrefix="AntaresSoft" TagName="GeneradorReportesControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelBotonFiltros.ascx" TagPrefix="AntaresSoft" TagName="ASPanelBotonFiltros" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/rep-hist-ventas.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Purchase Orders Report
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
    <div class="page-reportes page-rep-ordenes-compra">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <AntaresSoft:GeneradorReportesControl runat="server" ID="GeneradorReportesControl" ShowButtonEnvar="false" OnGenerarReporte="GeneradorReportesControl_GenerarReporte" />
                <asp:Panel ID="pnlFiltros" runat="server" CssClass="as-filters-panel" DefaultButton="lbtnAplicarFiltros">
                    <AntaresSoft:ASPanelBotonFiltros runat="server" ID="ASPanelBotonFiltros" TamañoPanel="80" />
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
                        <div class="as-filter-buttons">
                            <asp:LinkButton ID="lbtnAplicarFiltros" runat="server" Text="Aplicar" OnClick="lbtnAplicarFiltros_Click" CssClass="link" /> |
                            <asp:LinkButton ID="lbtnResetFiltros" runat="server" Text="Reset" OnClick="lbtnCancelarFiltros_Click" CssClass="link" /> |
                            <asp:LinkButton ID="lbtnCancelarFiltros" runat="server" Text="Cancelar" OnClick="lbtnCancelarFiltros_Click" CssClass="link" OnClientClick="cerrarFiltros()" />
                        </div>
                    </div>
                </asp:Panel>
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50" OnPageChanged="ASPageControl_PageChanged" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstReporte" runat="server" CssClass="as-data-grid" 
                        OnItemCommand="dlstReporte_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column fecha">PO Date</div>
                                <div class="as-grid-column cliente">Customer name</div>
                                <div class="as-grid-column direccion">City</div>
                                <div class="as-grid-column direccion">State</div>
                                <div class="as-grid-column terminos">Payment terms</div>
                                <div class="as-grid-column folio">Customer PO No.</div>
                                <div class="as-grid-column folio">Provider PO No.</div>
                                <div class="as-grid-column folio">Invoice No.</div>
                                <div class="as-grid-column folio">Provider Invoice No.</div>
                                <div class="as-grid-column importe">Provider Invoice Subtotal</div>
                                <div class="as-grid-column importe">Customer PO Subtotal</div>
                                <div class="as-grid-column importe">Customer PO Total</div>
                                <div class="as-grid-column moneda">Currency type</div>
                                <div class="as-grid-column importe">IVA</div>
                                <div class="as-grid-column importe">Revenue BGF</div>
                                <div class="as-grid-column importe">GP %:</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <div class="producto-row">
                                        <div class="as-grid-column fecha">
                                            <div class="as-label">PO Date:</div>
                                            <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("OrdenCompraFecha", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column cliente">
                                            <div class="as-label">Customer name:</div>
                                            <div class="as-value"><asp:Label ID="lblCliente" runat="server" Text='<%# Eval("OrdenCompraCliente") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column direccion">
                                            <div class="as-label">City:</div>
                                            <div class="as-value"><asp:Label ID="lblCiudad" runat="server" Text='<%# Eval("OrdenCompraClienteCiudad") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column direccion">
                                            <div class="as-label">State:</div>
                                            <div class="as-value"><asp:Label ID="lblEstado" runat="server" Text='<%# Eval("OrdenCompraClienteEstado") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column terminos">
                                            <div class="as-label">Payment terms:</div>
                                            <div class="as-value"><asp:Label ID="lblTerminosPago" runat="server" Text='<%# Eval("OrdenCompraTerminosPago") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column folio">
                                            <div class="as-label">Customer PO No.:</div>
                                            <div class="as-value"><asp:Label ID="lblOrdenCompraNumero" runat="server" Text='<%# Eval("OrdenCompraNumero") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column folio">
                                            <div class="as-label">Provider PO No.:</div>
                                            <div class="as-value"><asp:Label ID="lblOrdenCompraRelacionadaNumero" runat="server" Text='<%# Eval("OrdenCompraRelacionadaNumero") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column folio">
                                            <div class="as-label">Invoice No.:</div>
                                            <div class="as-value"><asp:Label ID="lblFacturasCliente" runat="server" Text='<%# Eval("FacturasCliente") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column folio">
                                            <div class="as-label">Provider Invoice No.:</div>
                                            <div class="as-value"><asp:Label ID="lblFacturasProveedor" runat="server" Text='<%# Eval("FacturasProveedor") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">Provider Invoice Subtotal:</div>
                                            <div class="as-value"><asp:Label ID="lblFacturasProveedorSubtotal" runat="server" Text='<%# Eval("FacturasProveedorSubtotal", "{0:#,##0.00}") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">Customer PO Subtotal:</div>
                                            <div class="as-value"><asp:Label ID="lblOrdenCompraSubtotal" runat="server" Text='<%# Eval("OrdenCompraSubtotal", "{0:#,##0.00}") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">Customer PO Total:</div>
                                            <div class="as-value"><asp:Label ID="lblOrdenCompraTotal" runat="server" Text='<%# Eval("OrdenCompraTotal", "{0:#,##0.00}") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column moneda">
                                            <div class="as-label">Currency type:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblMoneda" runat="server" Text='<%# Eval("OrdenCompraMoneda") %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">IVA:</div>
                                            <div class="as-value"><asp:Label ID="lblOrdenCompraImpuesto" runat="server" Text='<%# Eval("OrdenCompraImpuesto", "{0:#,##0.00}") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">Revenue BGF:</div>
                                            <div class="as-value"><asp:Label ID="lblUtilidad" runat="server" Text='<%# Eval("Utilidad", "{0:#,##0.00}") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">GP %:</div>
                                            <div class="as-value"><asp:Label ID="lblPorcentaje" runat="server" Text='<%# Eval("Porcentaje", "{0:P}") %>'></asp:Label></div>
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
