<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="ASWebFramework.cuentas_pagar._default" %>
<%@ Register Src="~/UserControls/ASUserControls/ASFiltroFechas.ascx" TagPrefix="AntaresSoft" TagName="ASFiltroFechas" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelAbrirBuscar.ascx" TagPrefix="AntaresSoft" TagName="ASPanelAbrirBuscar" %>
<%@ Register Src="~/UserControls/CustomControls/GeneradorReportesControl.ascx" TagPrefix="AntaresSoft" TagName="GeneradorReportesControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/CuentaPagarControl.ascx" TagPrefix="AntaresSoft" TagName="CuentaPagarControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelBotonFiltros.ascx" TagPrefix="AntaresSoft" TagName="ASPanelBotonFiltros" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/cuentas-pagar.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Cuentas por Pagar
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnAdd" runat="server" Text="Agregar" OnClick="btnAdd_Click" />
            <asp:Button ID="btnCanceladas" runat="server" Text="Mostrar canceladas" OnClick="btnCanceladas_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
            <asp:Button ID="btnReporte" runat="server" Text="Reporte" OnClick="btnReporte_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-cuentas-pagar">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <AntaresSoft:GeneradorReportesControl runat="server" ID="GeneradorReportesControl" ShowButtonEnvar="false" OnGenerarReporte="GeneradorReportesControl_GenerarReporte" />
                <AntaresSoft:CuentaPagarControl runat="server" ID="CuentaPagarControl" OnUpdated="CuentaPagarControl_Updated" />
                <AntaresSoft:ASPanelAbrirBuscar runat="server" ID="ASPanelAbrirBuscar" TipoPanel="Buscador" BotonTodos="true"
                    OnBuscar="ASPanelAbrirBuscar_Buscar" OnTodos="ASPanelAbrirBuscar_Todos"/>
                <asp:Panel ID="pnlFiltros" runat="server" CssClass="as-filters-panel" DefaultButton="lbtnAplicarFiltros">
                    <AntaresSoft:ASPanelBotonFiltros runat="server" ID="ASPanelBotonFiltros" TamañoPanel="120" />
                    <div id="SearchFilters" class="as-filters-panel-as-fields">
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter proveedor">
                                    <div class="as-label">Proveedor:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlProveedores" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList>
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
                            <asp:LinkButton ID="lbtnCancelarFiltros" runat="server" Text="Cancelar" OnClick="lbtnCancelarFiltros_Click" CssClass="link" OnClientClick="cerrarFiltros()" />
                        </div>
                    </div>
                </asp:Panel>
                <div class="as-data-area panel-totales">
                    <asp:Panel ID="pnlTipoCambio" runat="server" CssClass="as-field tipo-cambio" DefaultButton="btnActualizarTipoCambio">
                        <div class="as-label">Tipo de cambio:</div>
                        <div class="as-value">
                            <asp:TextBox id="txbTipoCambio" runat="server"></asp:TextBox>
                            <span class="as-buttons-area">
                                <asp:Button ID="btnActualizarTipoCambio" runat="server" Text="Actualizar" ValidationGroup="TipoCambio" OnClick="btnActualizarTipoCambio_Click" />
                            </span>
                            <asp:RegularExpressionValidator ID="revTipoCambio" runat="server" ControlToValidate="txbTipoCambio" Display="Dynamic" ValidationGroup="TipoCambio"
                                ErrorMessage="<br />Valor inválido" SetFocusOnError="True" CssClass="error-message" 
                                ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,6})?$"></asp:RegularExpressionValidator>
                        </div>
                    </asp:Panel>
                    <div class="as-field importe">
                        <div class="as-label">Total por pagar:</div>
                        <div class="as-value"><asp:Label ID="lblTotal" runat="server"></asp:Label> MXN</div>
                    </div>
                </div>
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50"
                    OnPageChanged="ASPageControl_PageChanged" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstCuentasPorPagar" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstCuentasPorPagar_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column nombre">Proveedor</div>
                                <div class="as-grid-column descripcion">Descripción</div>
                                <div class="as-grid-column numero">Factura</div>
                                <div class="as-grid-column fecha">Fecha<br />Emisión</div>
                                <div class="as-grid-column importe">Monto</div>
                                <div class="as-grid-column importe">Pagado</div>
                                <div class="as-grid-column importe">Saldo</div>
                                <div class="as-grid-column moneda">&nbsp;</div>
                                <div class="as-grid-column importe">Saldo MXN</div>
                                <div class="as-grid-column fecha">Programación<br />de Pago</div>
                                <div class="as-grid-column fecha">Fecha<br />Pagado</div>
                                <div class="as-grid-column estatus">Estatus</div>

                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column nombre">
                                        <div class="as-label">Proveedor:</div>
                                        <div class="as-value"><asp:Label ID="lblProveedorNombre" runat="server" Text='<%# Eval("ProveedorNombre") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column descripcion">
                                        <div class="as-label">Descripción:</div>
                                        <div class="as-value"><asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("Descripcion") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column numero">
                                        <div class="as-label">Factura:</div>
                                        <div class="as-value"><asp:Label ID="lblFactura" runat="server" Text='<%# Eval("Factura") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column fecha">
                                        <div class="as-label">Fecha Emisión:</div>
                                        <div class="as-value"><asp:Label ID="lblFechaEmision" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("FechaEmision", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Monto:</div>
                                        <div class="as-value"><asp:Label ID="lblTotal" runat="server" Text='<%# Eval("Total", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Pagado:</div>
                                        <div class="as-value"><asp:Label ID="lblPago" runat="server" Text='<%# Eval("Pago", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Saldo:</div>
                                        <div class="as-value"><asp:Label ID="lblSaldo" runat="server" Text='<%# Eval("Saldo", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column moneda">
                                        <div class="as-label">Moneda:</div>
                                        <div class="as-value"><asp:Label ID="lblMonedaClave" runat="server" Text='<%# Eval("MonedaClave") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Saldo MXN:</div>
                                        <div class="as-value"><asp:Label ID="lblSaldoMXN" runat="server" Text='<%# Eval("SaldoMXN", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column fecha">
                                        <div class="as-label">Programación de Pago:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblFechaProgramadaPago" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("FechaProgramadaPago", "{0:dd/MMM/yyyy}")) %>'
                                                CssClass='<%# Convert.ToBoolean(Eval("PagoVencido")) ? "text-red" : Convert.ToBoolean(Eval("PagoPorVencer")) ? "text-orange" : ""  %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column fecha">
                                        <div class="as-label">Fecha Pagado:</div>
                                        <div class="as-value"><asp:Label ID="lblFechaPagado" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("FechaPagado", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column estatus">
                                        <div class="as-label">Estatus:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblEstatus" runat="server" Text='<%# Eval("Estatus") %>' CssClass='<%# Convert.ToBoolean(Eval("Cancelado")) ? "text-red" : Convert.ToBoolean(Eval("Pagado")) ? "text-green" : "text-yellow" %>'></asp:Label>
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
