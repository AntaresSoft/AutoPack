<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="facturas_pago_pendiente.aspx.cs" Inherits="ASWebFramework.facturacion.facturas_pago_pendiente" %>
<%@ Register Src="~/UserControls/CustomControls/GeneradorReportesControl.ascx" TagPrefix="AntaresSoft" TagName="GeneradorReportesControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASFiltroFechas.ascx" TagPrefix="AntaresSoft" TagName="ASFiltroFechas" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelAbrirBuscar.ascx" TagPrefix="AntaresSoft" TagName="ASPanelAbrirBuscar" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelBotonFiltros.ascx" TagPrefix="AntaresSoft" TagName="ASPanelBotonFiltros" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/facturas-reporte.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Cuentas por Cobrar
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
    <div class="page-facturacion page-facturas-pago-pendiente">
        <asp:UpdatePanel ID="upFactura" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnVerFactura" />
            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="pnlFactura" runat="server" CssClass="as-data-area" Visible="false">
                    <div class="as-title">Cuenta por Cobrar</div>
                    <div class="as-field">
                        <div class="as-label">Número:</div>
                        <div class="as-value"><asp:Label ID="lblFacturaNumero" runat="server"></asp:Label></div>
                    </div>
                    <div class="as-field">
                        <div class="as-label">Cliente:</div>
                        <div class="as-value"><asp:Label ID="lblFacturaCliente" runat="server"></asp:Label></div>
                    </div>
                    <div class="as-container-panel as-container-panel-horizontal">
                        <div class="as-field vendedor">
                            <div class="as-label">Vendedor:</div>
                            <div class="as-value"><asp:DropDownList ID="ddlVendedor" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList></div>
                        </div>
                        <div class="as-field orden-compra">
                            <div class="as-label">Orden de Compra:</div>
                            <div class="as-value"><asp:TextBox ID="txbFacturaOrdenCompra" runat="server" MaxLength="100"></asp:TextBox></div>
                        </div>
                    </div>
                    <div class="as-data-spacer"></div>
                    <div class="as-container-panel as-container-panel-horizontal">
                        <div class="as-field">
                            <div class="as-label">Total Factura:</div>
                            <div class="as-value"><asp:Label ID="lblFacturaTotal" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Pagado:</div>
                            <div class="as-value"><asp:Label ID="lblFacturaPago" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Pago por Aplicar:</div>
                            <div class="as-value"><asp:Label ID="lblFacturaPagoPendiente" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Saldo:</div>
                            <div class="as-value"><asp:Label ID="lblFacturaSaldo" runat="server"></asp:Label></div>
                        </div>
                    </div>
                    <div class="as-container-panel as-container-panel-horizontal">
                        <div class="as-field">
                            <div class="as-label">Fecha Factura:</div>
                            <div class="as-value"><asp:Label ID="lblFacturaFecha" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Fecha Timbrado:</div>
                            <div class="as-value"><asp:Label ID="lblFacturaFechaTimbrado" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Programación de Pago:</div>
                            <div class="as-value"><asp:TextBox ID="txbFacturaFechaProgramadaPago" runat="server" TextMode="Date"></asp:TextBox></div>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="Data" OnClick="btnGuardar_Click" />
                        <asp:Button ID="btnVerFactura" runat="server" Text="Ver factura" OnClick="btnVerFactura_Click" />
                        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageFactura" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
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
    <div class="page-facturacion page-facturas-pago-pendiente">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <AntaresSoft:GeneradorReportesControl runat="server" ID="GeneradorReportesControl" ShowButtonEnvar="false" OnGenerarReporte="GeneradorReportesControl_GenerarReporte" />
                <AntaresSoft:ASPanelAbrirBuscar runat="server" ID="ASPanelAbrirBuscar" TipoPanel="Buscador" BotonTodos="true"
                    OnBuscar="ASPanelAbrirBuscar_Buscar" OnTodos="ASPanelAbrirBuscar_Todos"/>
                <asp:Panel ID="pnlFiltros" runat="server" CssClass="as-filters-panel" DefaultButton="lbtnAplicarFiltros">
                    <AntaresSoft:ASPanelBotonFiltros runat="server" ID="ASPanelBotonFiltros" TamañoPanel="180" />
                    <div id="SearchFilters" class="as-filters-panel-as-fields">
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter cliente">
                                    <div class="as-label">Cliente:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlFiltroClientes" runat="server" DataTextField="NombreFiscalOComercial" DataValueField="ID"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter cliente">
                                    <div class="as-label">Vendedor:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlFiltroVendedor" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter orden-compra">
                                    <div class="as-label">Orden Compra:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbFiltroOrdenCompra" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter">
                                    <div class="as-label">Estatus:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rbtnlFiltroEstatus" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Pendientes de pago" Value="0" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Pagados" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Todos" Value="2"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter orden-compra">
                                    <div class="as-label">Fecha:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbFiltroFechaI" runat="server" TextMode="Date"></asp:TextBox> -
                                        <asp:TextBox ID="txbFiltroFechaF" runat="server" TextMode="Date"></asp:TextBox>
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
                <div class="as-data-area panel-totales">
                    <div class="as-field importe">
                        <div class="as-label">Total por cobrar:</div>
                        <div class="as-value"><asp:Label ID="lblTotal" runat="server"></asp:Label> MXN</div>
                    </div>
                </div>
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50" OnPageChanged="ASPageControl_PageChanged" />
                <div class="as-data-content scroll-panel">
                    <asp:DataList ID="dlstFacturas" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstFacturas_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column numero">Número</div>
                                <div class="as-grid-column fecha">Fecha</div>
                                <div class="as-grid-column cliente">Cliente</div>
                                <div class="as-grid-column numero">Orden Compra</div>
                                <div class="as-grid-column importe">Subtotal</div>
                                <div class="as-grid-column importe">Total</div>
                                <div class="as-grid-column importe">Saldo</div>
                                <div class="as-grid-column moneda"></div>
                                <div class="as-grid-column tipo-cambio">Tipo cambio</div>
                                <div class="as-grid-column fecha">Fecha<br />Timbrado</div>
                                <div class="as-grid-column fecha">Programación<br />de Pago</div>
                                <div class="as-grid-column estatus">Estatus</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column numero">
                                        <div class="as-label">Número:</div>
                                        <div class="as-value"><asp:Label ID="lblNumero" runat="server" Text='<%# Eval("SerieNumero") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column fecha">
                                        <div class="as-label">Fecha:</div>
                                        <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("Fecha", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column cliente">
                                        <div class="as-label">Cliente:</div>
                                        <div class="as-value"><asp:Label ID="lblCliente" runat="server" Text='<%# Eval("ClienteNombreFiscal") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column numero">
                                        <div class="as-label">Orden Compra:</div>
                                        <div class="as-value"><asp:Label ID="lblOrdenCompra" runat="server" Text='<%# Eval("OrdenCompra") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Subtotal:</div>
                                        <div class="as-value"><asp:Label ID="lblSubtotal" runat="server" Text='<%# Eval("Subtotal", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Total:</div>
                                        <div class="as-value"><asp:Label ID="lblTotal" runat="server" Text='<%# Eval("Total", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Saldo:</div>
                                        <div class="as-value"><asp:Label ID="lblSaldo" runat="server" Text='<%# Eval("Saldo", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column moneda">
                                        <div class="as-label">Moneda:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblMoneda" runat="server" Text='<%# Eval("MonedaClave") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column tipo-cambio">
                                        <div class="as-label">Tipo cambio:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblTipoCambio" runat="server" Text='<%# Eval("TipoCambio", "{0:#,##0.00####}") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column fecha">
                                        <div class="as-label">Fecha Timbrado:</div>
                                        <div class="as-value"><asp:Label ID="lblFechaTimbrado" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("FechaTimbrado", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column fecha">
                                        <div class="as-label">Programación de Pago:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblFechaProgramadaPago" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("FechaProgramadaPago", "{0:dd/MMM/yyyy}")) %>'
                                                CssClass='<%# Convert.ToBoolean(Eval("PagoVencido")) ? "text-red" : Convert.ToBoolean(Eval("PagoPorVencer")) ? "text-orange" : ""  %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column estatus">
                                        <div class="as-label">Estatus:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblEstatus" runat="server" Text='<%# Eval("EstatusPago") %>' CssClass='<%# Convert.ToBoolean(Eval("Cancelado")) ? "text-red" : Convert.ToBoolean(Eval("Pagada")) ? "text-green" : "text-yellow" %>'></asp:Label>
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
