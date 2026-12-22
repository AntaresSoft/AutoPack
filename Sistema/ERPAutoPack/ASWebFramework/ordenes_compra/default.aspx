<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="ASWebFramework.ordenes_compra._default" %>
<%@ Register Src="~/UserControls/ASUserControls/ASFiltroFechas.ascx" TagPrefix="AntaresSoft" TagName="ASFiltroFechas" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelAbrirBuscar.ascx" TagPrefix="AntaresSoft" TagName="ASPanelAbrirBuscar" %>
<%@ Register Src="~/UserControls/ObjectDataControls/OrdenCompraControl.ascx" TagPrefix="AntaresSoft" TagName="OrdenCompraControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/OrdenCompraRecibidaControl.ascx" TagPrefix="AntaresSoft" TagName="OrdenCompraRecibidaControl" %>
<%@ Register Src="~/UserControls/CustomControls/GeneradorReportesControl.ascx" TagPrefix="AntaresSoft" TagName="GeneradorReportesControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelBotonFiltros.ascx" TagPrefix="AntaresSoft" TagName="ASPanelBotonFiltros" %>
<%@ Register Src="~/UserControls/CustomControls/RecibirOrdenCompraConFacturaControl.ascx" TagPrefix="AntaresSoft" TagName="RecibirOrdenCompraConFacturaControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/compras.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Ordenes de Compra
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
            <asp:Button ID="btnAdd" runat="server" Text="Agregar" OnClick="btnAdd_Click" />
            <asp:Button ID="btnAddRecibida" runat="server" Text="Capturar orden de cliente" OnClick="btnAddRecibida_Click" />
            <div class="separator"></div>
            <asp:Button ID="btnRecibir" runat="server" Text="Recibir con factura" CssClass="as-btn-save" OnClick="btnRecibir_Click" />
            <div class="separator"></div>
            <asp:Button ID="btnCanceladas" runat="server" Text="Mostrar canceladas" OnClick="btnCanceladas_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
            <div class="separator"></div>
            <asp:Button ID="btnReporte" runat="server" Text="Reporte" OnClick="btnReporte_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-ordenes-compra">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <AntaresSoft:GeneradorReportesControl runat="server" ID="GeneradorReportesControl" ShowButtonEnvar="false" OnGenerarReporte="GeneradorReportesControl_GenerarReporte" />
                <AntaresSoft:OrdenCompraControl runat="server" id="OrdenCompraControl" OnCreated="OrdenCompraControl_Created" />
                <AntaresSoft:OrdenCompraRecibidaControl runat="server" ID="OrdenCompraRecibidaControl" 
                    OnCreated="OrdenCompraRecibidaControl_Created" OnOrdenCancelada="OrdenCompraRecibidaControl_OrdenCancelada" />
                <AntaresSoft:RecibirOrdenCompraConFacturaControl runat="server" ID="RecibirOrdenCompraConFacturaControl" OnRecibido="RecibirOrdenCompraConFacturaControl_Recibido" />
                <AntaresSoft:ASPanelAbrirBuscar runat="server" ID="ASPanelAbrirBuscar" TipoPanel="AbrirBuscador" BotonTodos="true"
                    OnAbrir="ASPanelAbrirBuscar_Abrir" OnBuscar="ASPanelAbrirBuscar_Buscar" OnTodos="ASPanelAbrirBuscar_Todos"/>
                <asp:Panel ID="pnlFiltros" runat="server" CssClass="as-filters-panel" DefaultButton="lbtnAplicarFiltros">
                    <AntaresSoft:ASPanelBotonFiltros runat="server" ID="ASPanelBotonFiltros" TamañoPanel="100" />
                    <div id="SearchFilters" class="as-filters-panel-as-fields">
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter proveedor">
                                    <div class="as-label">Proveedor:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlFiltroProveedores" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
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
                <AntaresSoft:ASFiltroFechas runat="server" ID="ASFiltroFechas" EnableDia="false"
                    OnFechaSeleccionada="ASFiltroFechas_FechaSeleccionada" />
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50"
                    OnPageChanged="ASPageControl_PageChanged" />
                <AntaresSoft:ASTabs ID="ASTabs" runat="server" OnSelected="ASTabs_Selected" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstOrdenesCompra" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstOrdenesCompra_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column icon"></div>
                                <div class="as-grid-column numero">Número</div>
                                <div class="as-grid-column fecha">Fecha</div>
                                <div id="divColHdrProveedores" runat="server" visible="<%# VerEmitidas %>" class="as-grid-column nombre">Proveedor</div>
                                <div id="divColHdrClientes" runat="server" visible="<%# !VerEmitidas %>" class="as-grid-column nombre">Cliente</div>
                                <div id="divColDtlDescripcion" runat="server" visible="<%# VerEmitidas %>" class="as-grid-column descripcion">Descripción</div>
                                <div class="as-grid-column importe">Total</div>
                                <div class="as-grid-column moneda">&nbsp;</div>
                                <div class="as-grid-column estatus">Estatus</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class='as-grid-row <%# !Convert.ToBoolean(Eval("Guardado")) && !Convert.ToBoolean(Eval("Cancelado")) ? "text-yellow" : "" %>'>
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column icon">
                                        <div class="as-label">&nbsp;</div>
                                        <div class="as-value">
                                            <asp:Image ID="imgCancelado" runat="server" ImageUrl="~/resources/images/aswf_images/inactive-icon.png" 
                                                ToolTip="Cancelado" Visible='<%# Convert.ToBoolean(Eval("Cancelado")) %>' />
                                        </div>
                                    </div>
                                    <div class="as-grid-column numero">
                                        <div class="as-label">Número:</div>
                                        <div class="as-value"><asp:Label ID="lblNumero" runat="server" Text='<%# Eval("SerieNumero") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column fecha">
                                        <div class="as-label">Fecha:</div>
                                        <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("Fecha", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                    </div>
                                    <div id="divColDtlProveedores" runat="server" visible="<%# VerEmitidas %>" class="as-grid-colum nombre">
                                        <div class="as-label">Proveedor:</div>
                                        <div class="as-value"><asp:Label ID="lblProveedor" runat="server" Text='<%# Eval("ProveedorNombre") %>'></asp:Label></div>
                                    </div>
                                    <div id="divColDtlClientes" runat="server" visible="<%# !VerEmitidas %>" class="as-grid-colum nombre">
                                        <div class="as-label">Cliente:</div>
                                        <div class="as-value"><asp:Label ID="lblCliente" runat="server" Text='<%# Eval("ClienteNombre") %>'></asp:Label></div>
                                    </div>
                                    <div id="divColDtlDescripcion" runat="server" visible="<%# VerEmitidas %>" class="as-grid-column descripcion">
                                        <div class="as-label">Descripción:</div>
                                        <div class="as-value"><asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("Descripcion") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Total:</div>
                                        <div class="as-value"><asp:Label ID="lblTotal" runat="server" Text='<%# Eval("Total", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column moneda">
                                        <div class="as-label">Moneda:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblMoneda" runat="server" Text='<%# Eval("MonedaClave") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column estatus">
                                        <div class='as-label'>Estatus:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblEstatus" runat="server" Text='<%# Eval("Estatus") %>'
                                                CssClass='<%# Convert.ToBoolean(Eval("Cancelado")) ? "text-red" : Convert.ToBoolean(Eval("Recibido")) ? "text-green" : Convert.ToBoolean(Eval("RecibidoParcial")) ? "text-yellow" : "" %>'></asp:Label>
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
