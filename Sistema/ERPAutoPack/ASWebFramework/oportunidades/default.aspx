<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="default.aspx.cs" Inherits="ASWebFramework.oportunidades._default" %>
<%@ Register Src="~/UserControls/ASUserControls/ASFiltroFechas.ascx" TagPrefix="AntaresSoft" TagName="ASFiltroFechas" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelAbrirBuscar.ascx" TagPrefix="AntaresSoft" TagName="ASPanelAbrirBuscar" %>
<%@ Register Src="~/UserControls/ObjectDataControls/OportunidadControl.ascx" TagPrefix="AntaresSoft" TagName="OportunidadControl" %>
<%@ Register Src="~/UserControls/CustomControls/GeneradorReportesControl.ascx" TagPrefix="AntaresSoft" TagName="GeneradorReportesControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASPanelBotonFiltros.ascx" TagPrefix="AntaresSoft" TagName="ASPanelBotonFiltros" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/oportunidades.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Oportunidades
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
            <asp:Button ID="btnCanceladas" runat="server" Text="Mostrar canceladas" OnClick="btnCanceladas_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
            <asp:Button ID="btnReporte" runat="server" Text="Reporte" OnClick="btnReporte_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-oportunidades">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <AntaresSoft:GeneradorReportesControl runat="server" ID="GeneradorReportesControl" ShowButtonEnvar="false" OnGenerarReporte="GeneradorReportesControl_GenerarReporte" />
                <AntaresSoft:OportunidadControl runat="server" ID="OportunidadControl" OnSaved="OportunidadControl_Saved" />
                <AntaresSoft:ASPanelAbrirBuscar runat="server" ID="ASPanelAbrirBuscar" TipoPanel="AbrirBuscador" BotonTodos="true"
                    OnAbrir="ASPanelAbrirBuscar_Abrir" OnBuscar="ASPanelAbrirBuscar_Buscar" OnTodos="ASPanelAbrirBuscar_Todos"/>
                <asp:Panel ID="pnlFiltros" runat="server" CssClass="as-filters-panel" DefaultButton="lbtnAplicarFiltros">
                    <AntaresSoft:ASPanelBotonFiltros runat="server" ID="ASPanelBotonFiltros" TamañoPanel="235" />
                    <div id="SearchFilters" class="as-filters-panel-as-fields">
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter">
                                    <div class="as-label">Tipo:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rbtnlFiltroTipo" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Todos" Value="" Selected="True" />
                                            <asp:ListItem Text="Maquinado" Value="Q" />
                                            <asp:ListItem Text="MRO" Value="M" />
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="as-field as-filter">
                                    <div class="as-label">Estatus:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rbtnlFiltroEstatus" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Activas" Value="" Selected="True" />
                                            <asp:ListItem Text="En Proceso" Value="I" />
                                            <asp:ListItem Text="Ganada" Value="G" />
                                            <asp:ListItem Text="Perdida" Value="P" />
                                            <asp:ListItem Text="Stand By" Value="S" />
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                            <div class="as-filter-column">
                                <div class="as-field as-filter">
                                    <div class="as-label">Prioridad:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rbtnlFiltroPrioridad" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Todos" Value="0" Selected="True" />
                                            <asp:ListItem Text="Baja" Value="1" />
                                            <asp:ListItem Text="Media" Value="2" />
                                            <asp:ListItem Text="Alta" Value="3" />
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="as-field as-filter">
                                    <div class="as-label">Fecha Conclusión:</div>
                                    <div class="as-value">
                                        <asp:RadioButtonList ID="rbtnlFiltroFechaConclusion" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Todos" Value="0" Selected="True"/>
                                            <asp:ListItem Text="En tiempo" Value="1" />
                                            <asp:ListItem Text="Por vencer" Value="2" />
                                            <asp:ListItem Text="Vencido" Value="3" />
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter moneda">
                                    <div class="as-label">Moneda:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlFiltroMonedas" runat="server" DataValueField="ID" DataTextField="Clave"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter planta">
                                    <div class="as-label">Planta:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlFiltroPlantas" runat="server"></asp:DropDownList>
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
                        <div class="as-filter-row">
                            <div class="as-filter-column">
                                <div class="as-field as-filter vendedor">
                                    <div class="as-label">Vendedor:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlFiltroVendedor" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:DropDownList>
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
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50"
                    OnPageChanged="ASPageControl_PageChanged" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstOportunidades" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstOportunidades_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column numero <%# OrderByFolio %>"><asp:LinkButton ID="lbtnSortFolio" runat="server" CommandName="Sort" CommandArgument="Folio" CssClass="link">Folio</asp:LinkButton></div>
                                <div class="as-grid-column fecha <%# OrderByFechaCreado %>"><asp:LinkButton ID="lbtnSortFechaCreado" runat="server" CommandName="Sort" CommandArgument="FechaCreado" CssClass="link">Fecha Creado</asp:LinkButton></div>
                                <div class="as-grid-column tipo-proyecto">Tipo</div>
                                <div class="as-grid-column planta <%# OrderByPlanta %>"><asp:LinkButton ID="lbtnSortPlanta" runat="server" CommandName="Sort" CommandArgument="Planta" CssClass="link">Planta</asp:LinkButton></div>
                                <div class="as-grid-column cliente <%# OrderByCliente %>"><asp:LinkButton ID="lbtnSortCliente" runat="server" CommandName="Sort" CommandArgument="Cliente" CssClass="link">Cliente</asp:LinkButton></div>
                                <div class="as-grid-column proyecto <%# OrderByProyecto %>"><asp:LinkButton ID="lbtnSortProyecto" runat="server" CommandName="Sort" CommandArgument="Proyecto" CssClass="link">Nombre del<br />Proyecto</asp:LinkButton></div>
                                <div class="as-grid-column importe <%# OrderByMonto %>"><asp:LinkButton ID="lbtnSortMonto" runat="server" CommandName="Sort" CommandArgument="Monto" CssClass="link">Monto</asp:LinkButton></div>
                                <div class="as-grid-column moneda">&nbsp;</div>
                                <div class="as-grid-column prioridad <%# OrderByPrioridad %>"><asp:LinkButton ID="lbtnSortPrioridad" runat="server" CommandName="Sort" CommandArgument="Prioridad" CssClass="link">Prioridad</asp:LinkButton></div>
                                <div class="as-grid-column responsable">Responsable</div>
                                <div class="as-grid-column estatus">Estatus</div>
                                <div class="as-grid-column porcentaje">Avance</div>
                                <div class="as-grid-column porcentaje">Oportunidad</div>
                                <div class="as-grid-column fecha <%# OrderByFechaTerminado %>"><asp:LinkButton ID="lbtnSortFechaTerminado" runat="server" CommandName="Sort" CommandArgument="FechaTerminado" CssClass="link">Fecha Conclusión</asp:LinkButton></div>
                                <div class="as-grid-column icon"></div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column numero">
                                        <div class="as-label">Folio:</div>
                                        <div class="as-value"><asp:Label ID="lblNumero" runat="server" Text='<%# Eval("Numero") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column fecha">
                                        <div class="as-label">Fecha Creado:</div>
                                        <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("FechaCreado", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column tipo-proyecto">
                                        <div class="as-label">Tipo:</div>
                                        <div class="as-value"><asp:Label ID="lblTipoProyecto" runat="server" Text='<%# Eval("TipoProyecto") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column planta">
                                        <div class="as-label">Planta:</div>
                                        <div class="as-value"><asp:Label ID="lblPlanta" runat="server" Text='<%# Eval("Planta") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column cliente">
                                        <div class="as-label">Cliente:</div>
                                        <div class="as-value"><asp:Label ID="lblCliente" runat="server" Text='<%# Eval("Cliente") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column proyecto">
                                        <div class="as-label">Nombre del Proyecto:</div>
                                        <div class="as-value"><asp:Label ID="lblProyecto" runat="server" Text='<%# Eval("Proyecto") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column importe">
                                        <div class="as-label">Monto:</div>
                                        <div class="as-value"><asp:Label ID="lblMonto" runat="server" Text='<%# Eval("Monto", "{0:#,##0.00}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column moneda">
                                        <div class="as-label">Moneda:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblMoneda" runat="server" Text='<%# Eval("MonedaClave") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column prioridad">
                                        <div class="as-label">Prioridad:</div>
                                        <div class="as-value">
                                            <asp:Image ID="imgPrAlta" runat="server" ImageUrl="~/resources/images/prioridad-alta-icon.png" 
                                                ToolTip="Alta" Visible='<%# ((int)Eval("Prioridad")) == 3 %>' />
                                            <asp:Image ID="imgPrMedia" runat="server" ImageUrl="~/resources/images/prioridad-media-icon.png" 
                                                ToolTip="Media" Visible='<%# ((int)Eval("Prioridad")) == 2 %>' />
                                            <asp:Image ID="imgPrBaja" runat="server" ImageUrl="~/resources/images/prioridad-baja-icon.png" 
                                                ToolTip="Baja" Visible='<%# ((int)Eval("Prioridad")) == 1 %>' />
                                        </div>
                                    </div>
                                    <div class="as-grid-column responsable">
                                        <div class="as-label">Responsable:</div>
                                        <div class="as-value"><asp:Label ID="lblResponsables" runat="server" Text='<%# Eval("Responsables") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column estatus">
                                        <div class="as-label">Estatus:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblEstatus" runat="server" Text='<%# Eval("Estatus") %>'
                                                CssClass='<%# Convert.ToBoolean(Eval("EnProceso")) ? "text-yellow" :
                                                Convert.ToBoolean(Eval("Ganada")) ? "text-green" :
                                                Convert.ToBoolean(Eval("Perdida")) || Convert.ToBoolean(Eval("Cancelado")) ? "text-red" : "" %>'></asp:Label>

                                        </div>
                                    </div>
                                    <div class="as-grid-column porcentaje">
                                        <div class="as-label">Avance:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblAvancePorc" runat="server" Text='<%# Eval("AvancePorc", "{0:P0}") %>'
                                                CssClass='<%# Convert.ToDouble(Eval("AvancePorc")) == 0 ? "text-red" :
                                                    Convert.ToDouble(Eval("AvancePorc")) < 1 ? "text-yellow" : "text-green" %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column porcentaje">
                                        <div class="as-label">Oportunidad:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblOportunidad" runat="server" Text='<%# Eval("OportunidadPorc", "{0:P0}") %>'
                                                CssClass='<%# Convert.ToDouble(Eval("OportunidadPorc")) == 0 ? "text-red" :
                                                    Convert.ToDouble(Eval("OportunidadPorc")) < 1 ? "text-yellow" : "text-green" %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column fecha">
                                        <div class="as-label">Fecha Conclusión:</div>
                                        <div class="as-value"><asp:Label ID="lblFechaTerminado" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("FechaConclusion", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column icon">
                                        <div class="as-label">&nbsp;</div>
                                        <div class="as-value">
                                            <asp:Image ID="imgFechaPorVencer" runat="server" ImageUrl="~/resources/images/yellow-flag-icon.png" 
                                                ToolTip="Fecha de conclusión está cerca de vencer" Visible='<%# Convert.ToBoolean(Eval("FechaPorVencer")) %>' />
                                            <asp:Image ID="imgFechaVencida" runat="server" ImageUrl="~/resources/images/red-flag-icon.png" 
                                                ToolTip="Fecha de conclusión vencida" Visible='<%# Convert.ToBoolean(Eval("FechaVencida")) %>' />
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