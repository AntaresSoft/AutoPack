<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="ASWebFramework.facturacion._default" %>
<%@ Register Src="~/UserControls/ASUserControls/ASFiltroFechas.ascx" TagPrefix="AntaresSoft" TagName="ASFiltroFechas" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelAbrirBuscar.ascx" TagPrefix="AntaresSoft" TagName="ASPanelAbrirBuscar" %>
<%@ Register Src="~/UserControls/CustomControls/GeneradorReportesControl.ascx" TagPrefix="AntaresSoft" TagName="GeneradorReportesControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ComprobanteCFDIControl.ascx" TagPrefix="AntaresSoft" TagName="ComprobanteCFDIControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelBotonFiltros.ascx" TagPrefix="AntaresSoft" TagName="ASPanelBotonFiltros" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/facturas.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Facturación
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
            <asp:Button ID="btnAddFactura" runat="server" Text="Nueva Factura" OnClick="btnAddFactura_Click" />
            <asp:Button ID="btnAddNotaCredito" runat="server" Text="Nueva Nota de Crédito" OnClick="btnAddNotaCredito_Click" />
            <asp:Button ID="btnAddComprobantePago" runat="server" Text="Nuevo Comprobante de Pago" OnClick="btnAddComprobantePago_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
            <asp:Button ID="btnReporte" runat="server" Text="Reporte" OnClick="btnReporte_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-facturacion">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <AntaresSoft:ComprobanteCFDIControl runat="server" ID="ComprobanteCFDIControl" OnSaved="ComprobanteCFDIControl_Saved" />
                <AntaresSoft:GeneradorReportesControl runat="server" ID="GeneradorReportesControl" ShowButtonEnvar="false" OnGenerarReporte="GeneradorReportesControl_GenerarReporte" />
                <AntaresSoft:ASPanelAbrirBuscar runat="server" ID="ASPanelAbrirBuscar" TipoPanel="AbrirBuscador" BotonTodos="true"
                    OnAbrir="ASPanelAbrirBuscar_Abrir" OnBuscar="ASPanelAbrirBuscar_Buscar" OnTodos="ASPanelAbrirBuscar_Todos"/>
                <asp:Panel ID="pnlFiltros" runat="server" CssClass="as-filters-panel" DefaultButton="lbtnAplicarFiltros">
                    <AntaresSoft:ASPanelBotonFiltros runat="server" ID="ASPanelBotonFiltros" TamañoPanel="165" />
                    <div id="SearchFilters" class="as-filters-panel-as-fields">
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter">
                                    <div class="as-label">Forma de pago:</div>
                                    <div class="as-value"><asp:DropDownList ID="ddlFiltroFormaPago" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList></div>
                                </div>
                                <div class="as-field as-filter">
                                    <div class="as-label">Método de pago:</div>
                                    <div class="as-value"><asp:DropDownList ID="ddlFiltroMetodoPago" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList></div>
                                </div>
                                <div class="as-field as-filter">
                                    <div class="as-label">&nbsp;</div>
                                    <div class="as-value"><asp:CheckBox ID="chbFiltroFacturasPendientePago" Text="Facturas pendientes de comprobante de pago" runat="server" /></div>
                                </div>
                            </div>
                            <div class="as-filter-column">
                                <div class="as-field as-filter">
                                    <div class="as-label">Estatus:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rbtnlFiltroVigenteCancelado" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Todos" Value="0" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Activos" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Cancelados" Value="2"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="as-field as-filter">
                                    <div class="as-label">Timbrado:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rbtnlFiltroTrimbrado" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Todos" Value="0" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Timbrados" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Sin Timbrar" Value="2"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter orden-compra">
                                    <div class="as-label">Orden Compra:</div>
                                    <div class="as-value"><asp:TextBox ID="txbFiltroOrdenCompra" runat="server"></asp:TextBox></div>
                                </div>
                            </div>
                        </div>
                        <div class="as-filter-row" runat="server" visible="false">
                            <div class="as-filter-column">
                                <div class="as-field as-filter">
                                    <div class="as-label">&nbsp;</div>
                                    <div class="as-value"><asp:CheckBox ID="chbFiltroInventarioPendiente" Text="Inventario pendiente" runat="server" /></div>
                                </div>
                            </div>
                        </div>
                        <div class="as-filter-buttons">
                            <asp:LinkButton ID="lbtnAplicarFiltros" runat="server" Text="Aplicar" OnClick="lbtnAplicarFiltros_Click" CssClass="link" /> |
                            <asp:LinkButton ID="lbtnCancelarFiltros" runat="server" Text="Cancelar" OnClick="lbtnCancelarFiltros_Click" CssClass="link" OnClientClick="cerrarFiltros()" />
                        </div>
                    </div>
                </asp:Panel>
                <AntaresSoft:ASFiltroFechas runat="server" ID="ASFiltroFechas" EnableDia="false"
                    OnFechaSeleccionada="ASFiltroFechas_FechaSeleccionada" />
                <div class="as-data-area panel-totales">
                    <div class="as-field importe">
                        <div class="as-label">Total:</div>
                        <div class="as-value"><asp:Label ID="lblTotal" runat="server"></asp:Label> <asp:Label ID="lblMonedaLabel" runat="server" Text="MXN"></asp:Label></div>
                    </div>
                </div>
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50"
                    OnPageChanged="ASPageControl_PageChanged" />
                <AntaresSoft:ASTabs ID="ASTabs" runat="server" OnSelected="ASTabs_Selected" />
                <div class="as-data-content">
                    <asp:Panel ID="pnlFacturas" runat="server">
                        <asp:DataList ID="dlstFacturas" runat="server" CssClass="as-data-grid"
                            OnItemCommand="dlstFacturas_ItemCommand">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column numero">Número</div>
                                    <div class="as-grid-column fecha">Fecha</div>
                                    <div class="as-grid-column nombre">Cliente</div>
                                    <div class="as-grid-column rfc">RFC</div>
                                    <div class="as-grid-column importe">Subtotal</div>
                                    <div class="as-grid-column importe">Descuento</div>
                                    <div class="as-grid-column importe">IVA</div>
                                    <div class="as-grid-column importe">Total</div>
                                    <div class="as-grid-column moneda"></div>
                                    <div class="as-grid-column tipo-cambio">Tipo cambio</div>
                                    <div class="as-grid-column estatus"></div>
                                    <div class="as-grid-column estatus-inv"></div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                    <div class='as-grid-row <%# !Convert.ToBoolean(Eval("Guardado")) && !Convert.ToBoolean(Eval("Cancelado")) ? "text-yellow" : "" %>'>
                                        <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                        <div class="as-grid-column numero">
                                            <div class="as-label">Número:</div>
                                            <div class="as-value"><asp:Label ID="lblNumero" runat="server" Text='<%# Eval("SerieNumero") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column fecha">
                                            <div class="as-label">Fecha:</div>
                                            <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("Fecha", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column nombre">
                                            <div class="as-label">Cliente:</div>
                                            <div class="as-value"><asp:Label ID="lblCliente" runat="server" Text='<%# Eval("ClienteNombreFiscal") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column rfc">
                                            <div class="as-label">RFC:</div>
                                            <div class="as-value"><asp:Label ID="lblClienteRFC" runat="server" Text='<%# Eval("ClienteRFC") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">Subtotal:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblSubtotal" runat="server" Text='<%# Eval("Subtotal", "{0:#,##0.00}") %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">Descuento:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblDescuento" runat="server" Text='<%# Eval("Descuento", "{0:#,##0.00}") %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">IVA:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblIVA" runat="server" Text='<%# Eval("IVA", "{0:#,##0.00}") %>'></asp:Label>
                                            </div>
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
                                        <div class="as-grid-column tipo-cambio">
                                            <div class="as-label">Tipo cambio:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblTipoCambio" runat="server" Text='<%# Eval("TipoCambio", "{0:#,##0.00####}") %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column estatus">
                                            <div class="as-label"></div>
                                            <div class="as-value">
                                                <asp:Image ID="imgGenerada" runat="server" ImageUrl="~/resources/images/aswf_images/active-icon.png" Visible='<%# Eval("Timbrado") %>' ToolTip="Comprobante Timbrado" />
                                                <asp:Image ID="imgCancelado" runat="server" ImageUrl="~/resources/images/aswf_images/inactive-icon.png" ToolTip="Cancelado" Visible='<%# Convert.ToBoolean(Eval("Cancelado")) && !Convert.ToBoolean(Eval("CancelacionPendiente")) %>' />
                                                <asp:Image ID="imgCancelacionPendiente" runat="server" ImageUrl="~/resources/images/cancel-pend-small.png" Visible='<%# Convert.ToBoolean(Eval("Cancelado")) && Convert.ToBoolean(Eval("CancelacionPendiente")) %>' ToolTip="Cancelación pendiente" />
                                                <asp:Image ID="imgCancelacionRechazada" runat="server" ImageUrl="~/resources/images/cancel-rech-small.png" Visible='<%# !Convert.ToBoolean(Eval("Cancelado")) && Convert.ToBoolean(Eval("CancelacionPendiente")) %>' ToolTip="Cancelación rechazada por el receptor" />
                                            </div>
                                        </div>
                                        <div class="as-grid-column estatus-inv">
                                            <div class="as-label"></div>
                                            <div class="as-value">
                                                <asp:Image ID="imgAplicarInventario" runat="server" ImageUrl="~/resources/images/inv-no-procesado.png" 
                                                    Visible='<%# Convert.ToBoolean(Eval("AplicarInventario")) && !Convert.ToBoolean(Eval("InventarioProcesado")) %>' ToolTip="Inventario Pendiente" />
                                                <asp:Image ID="imgInventarioProcesado" runat="server" ImageUrl="~/resources/images/inv-procesado.png" Visible='<%# Eval("InventarioProcesado") %>' ToolTip="Inventario Procesado" />
                                            </div>
                                        </div>
                                    </div>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:DataList>
                    </asp:Panel>
                    <asp:Panel id="pnlNotasCredito" runat="server">
                        <asp:DataList ID="dlstNotasCredito" runat="server" CssClass="as-data-grid"
                            OnItemCommand="dlstNotasCredito_ItemCommand">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column numero">Número</div>
                                    <div class="as-grid-column fecha">Fecha</div>
                                    <div class="as-grid-column nombre">Cliente</div>
                                    <div class="as-grid-column rfc">RFC</div>
                                    <div class="as-grid-column importe">Subtotal</div>
                                    <div class="as-grid-column importe">Descuento</div>
                                    <div class="as-grid-column importe">IVA</div>
                                    <div class="as-grid-column importe">Total</div>
                                    <div class="as-grid-column moneda"></div>
                                    <div class="as-grid-column tipo-cambio">Tipo cambio</div>
                                    <div class="as-grid-column timbrado-por">Timbrado por</div>
                                    <div class="as-grid-column estatus"></div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                    <div class='as-grid-row <%# !Convert.ToBoolean(Eval("Guardado")) && !Convert.ToBoolean(Eval("Cancelado")) ? "text-yellow" : "" %>'>
                                        <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                        <div class="as-grid-column numero">
                                            <div class="as-label">Número:</div>
                                            <div class="as-value"><asp:Label ID="lblNumero" runat="server" Text='<%# Eval("SerieNumero") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column fecha">
                                            <div class="as-label">Fecha:</div>
                                            <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("Fecha", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column nombre">
                                            <div class="as-label">Cliente:</div>
                                            <div class="as-value"><asp:Label ID="lblCliente" runat="server" Text='<%# Eval("ClienteNombreFiscal") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column rfc">
                                            <div class="as-label">RFC:</div>
                                            <div class="as-value"><asp:Label ID="lblRFC" runat="server" Text='<%# Eval("ClienteRFC") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">Subtotal:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblSubtotal" runat="server" Text='<%# Eval("Subtotal", "{0:#,##0.00}") %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">Descuento:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblDescuento" runat="server" Text='<%# Eval("Descuento", "{0:#,##0.00}") %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">IVA:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblIVA" runat="server" Text='<%# Eval("IVA", "{0:#,##0.00}") %>'></asp:Label>
                                            </div>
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
                                        <div class="as-grid-column tipo-cambio">
                                            <div class="as-label">Tipo cambio:</div>
                                            <div class="as-value">
                                                <asp:Label ID="lblTipoCambio" runat="server" Text='<%# Eval("TipoCambio", "{0:#,##0.00####}") %>'></asp:Label>
                                            </div>
                                        </div>
                                        <div class="as-grid-column timbrado-por">
                                            <div class="as-label">Timbrado por:</div>
                                            <div class="as-value"><asp:Label ID="lblTimbradoPor" runat="server" Text='<%# Eval("TimbradoPor") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column estatus">
                                            <div class="as-label"></div>
                                            <div class="as-value">
                                                <asp:Image ID="imgGenerada" runat="server" ImageUrl="~/resources/images/aswf_images/active-icon.png" Visible='<%# Eval("Timbrado") %>' ToolTip="Comprobante Timbrado" />
                                                <asp:Image ID="imgCancelado" runat="server" ImageUrl="~/resources/images/aswf_images/inactive-icon.png" ToolTip="Cancelado" Visible='<%# Convert.ToBoolean(Eval("Cancelado")) && !Convert.ToBoolean(Eval("CancelacionPendiente")) %>' />
                                                <asp:Image ID="imgCancelacionPendiente" runat="server" ImageUrl="~/resources/images/cancel-pend-small.png" Visible='<%# Convert.ToBoolean(Eval("Cancelado")) && Convert.ToBoolean(Eval("CancelacionPendiente")) %>' ToolTip="Cancelación pendiente" />
                                                <asp:Image ID="imgCancelacionRechazada" runat="server" ImageUrl="~/resources/images/cancel-rech-small.png" Visible='<%# !Convert.ToBoolean(Eval("Cancelado")) && Convert.ToBoolean(Eval("CancelacionPendiente")) %>' ToolTip="Cancelación rechazada por el receptor" />
                                            </div>
                                        </div>
                                    </div>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:DataList>
                    </asp:Panel>
                    <asp:Panel ID="pnlComprobantesPago" runat="server">
                        <asp:DataList ID="dlstComprobantesPago" runat="server" CssClass="as-data-grid"
                            OnItemCommand="dlstComprobantesPago_ItemCommand">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column numero">Número</div>
                                    <div class="as-grid-column fecha">Fecha</div>
                                    <div class="as-grid-column nombre">Cliente</div>
                                    <div class="as-grid-column rfc">RFC</div>
                                    <div class="as-grid-column importe">Total</div>
                                    <div class="as-grid-column moneda"></div>
                                    <div class="as-grid-column timbrado-por">Timbrado por</div>
                                    <div class="as-grid-column estatus"></div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                    <div class='as-grid-row <%# !Convert.ToBoolean(Eval("Guardado")) && !Convert.ToBoolean(Eval("Cancelado")) ? "text-yellow" : "" %>'>
                                        <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                        <div class="as-grid-column numero">
                                            <div class="as-label">Número:</div>
                                            <div class="as-value"><asp:Label ID="lblNumero" runat="server" Text='<%# Eval("SerieNumero") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column fecha">
                                            <div class="as-label">Fecha:</div>
                                            <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("Fecha", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column nombre">
                                            <div class="as-label">Cliente:</div>
                                            <div class="as-value"><asp:Label ID="lblCliente" runat="server" Text='<%# Eval("ClienteNombreFiscal") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column rfc">
                                            <div class="as-label">RFC:</div>
                                            <div class="as-value"><asp:Label ID="lblRFC" runat="server" Text='<%# Eval("ClienteRFC") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column importe">
                                            <div class="as-label">Total:</div>
                                            <div class="as-value"><asp:Label ID="lblTotal" runat="server" Text='<%# Eval("Total", "{0:#,##0.00}") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column moneda">
                                            <div class="as-label">Moneda:</div>
                                            <div class="as-value">MXN</div>
                                        </div>
                                        <div class="as-grid-column timbrado-por">
                                            <div class="as-label">Timbrado por:</div>
                                            <div class="as-value"><asp:Label ID="lblTimbradoPor" runat="server" Text='<%# Eval("TimbradoPor") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column estatus">
                                            <div class="as-label"></div>
                                            <div class="as-value">
                                                <asp:Image ID="imgGenerada" runat="server" ImageUrl="~/resources/images/aswf_images/active-icon.png" Visible='<%# Eval("Timbrado") %>' ToolTip="Comprobante Timbrado" />
                                                <asp:Image ID="imgCancelado" runat="server" ImageUrl="~/resources/images/aswf_images/inactive-icon.png" ToolTip="Cancelado" Visible='<%# Convert.ToBoolean(Eval("Cancelado")) && !Convert.ToBoolean(Eval("CancelacionPendiente")) %>' />
                                                <asp:Image ID="imgCancelacionPendiente" runat="server" ImageUrl="~/resources/images/cancel-pend-small.png" Visible='<%# Convert.ToBoolean(Eval("Cancelado")) && Convert.ToBoolean(Eval("CancelacionPendiente")) %>' ToolTip="Cancelación pendiente" />
                                                <asp:Image ID="imgCancelacionRechazada" runat="server" ImageUrl="~/resources/images/cancel-rech-small.png" Visible='<%# !Convert.ToBoolean(Eval("Cancelado")) && Convert.ToBoolean(Eval("CancelacionPendiente")) %>' ToolTip="Cancelación rechazada por el receptor" />
                                            </div>
                                        </div>
                                    </div>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:DataList>
                    </asp:Panel>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
