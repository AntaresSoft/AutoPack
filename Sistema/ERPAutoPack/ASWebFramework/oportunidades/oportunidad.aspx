<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="oportunidad.aspx.cs" Inherits="ASWebFramework.oportunidades.oportunidad" %>
<%@ Register Src="~/UserControls/CustomControls/SeleccionarClienteControl.ascx" TagPrefix="uc1" TagName="SeleccionarClienteControl" %>
<%@ Register Src="~/UserControls/ObjectDataControls/ClienteControl.ascx" TagPrefix="uc1" TagName="ClienteControl" %>
<%@ Register Src="~/UserControls/CustomControls/BarraProgresoControl.ascx" TagPrefix="AntaresSoft" TagName="BarraProgresoControl" %>
<%@ Register Src="~/UserControls/CustomControls/AdjuntarArchivosControl.ascx" TagPrefix="AntaresSoft" TagName="AdjuntarArchivosControl" %>
<%@ Register Src="~/UserControls/CustomControls/PanelComentariosControl.ascx" TagPrefix="AntaresSoft" TagName="PanelComentariosControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/oportunidades.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Oportunidades  - <span class="titulo-numero-folios">#<asp:Label ID="lblTituloOportunidadNumero" runat="server"></asp:Label></span>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" ValidationGroup="Header" CssClass="as-btn-save" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar oportunidad" CssClass="as-btn-delete" OnClick="btnCancelar_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-oportunidades">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <uc1:SeleccionarClienteControl runat="server" ID="SeleccionarClienteControl" OnClienteSeleccionado="SeleccionarClienteControl_ClienteSeleccionado" 
                    OnNuevoCliente="SeleccionarClienteControl_NuevoCliente" />
                <uc1:ClienteControl runat="server" ID="ClienteControl" OnSaved="ClienteControl_Saved" OnCanceled="ClienteControl_Canceled" />
                <AntaresSoft:AdjuntarArchivosControl runat="server" ID="AdjuntarArchivosControl"
                    OnArchivoAdjuntado="AdjuntarArchivosControl_ArchivoAdjuntado" OnMessageReturned="AdjuntarArchivosControl_MessageReturned" />
                <asp:Panel ID="pnlHeader" runat="server" CssClass="as-data-header" DefaultButton="btnGuardar2">
                    <div class="as-data-area">
                        <div class="as-container-panel-horizontal">
                            <div class="as-field tipo-proyecto as-required">
                                <div class="as-label">Tipo de Proyecto:</div>
                                <div class="as-value">
                                    <asp:RadioButtonList ID="rbtnlTipoProyecto" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="Maquinado" Value="Q" />
                                        <asp:ListItem Text="MRO" Value="M" />
                                    </asp:RadioButtonList>
                                    <asp:RequiredFieldValidator ID="rfvTipoProyecto" runat="server" ControlToValidate="rbtnlTipoProyecto" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Seleccione el tipo de proyecto" ValidationGroup="Header" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>
                        <div id="divGeneral" runat="server" class="panel-seccion">
                            <div class="as-container-panel-horizontal">
                                <div class="as-field cliente nombre-empresa">
                                    <div class="as-label">Cliente:</div>
                                    <div class="as-value"><asp:Label ID="lblCliente" runat="server"></asp:Label></div>
                                    <div id="divCambiarCliente" runat="server" class="as-buttons-area">
                                        <asp:LinkButton ID="lbtnCambiarCliente" runat="server" Text="Cambiar cliente" CssClass="link"
                                            OnClick="lbtnCambiarCliente_Click"></asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                            <div class="as-container-panel-horizontal">
                                <div class="as-field planta as-required">
                                    <div class="as-label">Planta:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbPlanta" runat="server" MaxLength="100"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvPlanta" runat="server" ControlToValidate="txbPlanta" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="La planta es requerida" ValidationGroup="Header" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="as-field date as-required">
                                    <div class="as-label">Fecha Creación:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbFechaCreacion" runat="server" TextMode="Date"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvFechaCreacion" runat="server" ControlToValidate="txbFechaCreacion" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="La fecha de creación es requerida" ValidationGroup="Header" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="as-container-panel-horizontal">
                                <div class="as-field proyecto as-required">
                                    <div class="as-label">Nombre del Proyecto:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbProyecto" runat="server" MaxLength="255"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvProyecto" runat="server" ControlToValidate="txbProyecto" Display="Dynamic" SetFocusOnError="True"
                                            ErrorMessage="El nombre del proyecto es requerido" ValidationGroup="Header" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="as-field date">
                                    <div class="as-label">Fecha Conclusión:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbFechaConclusion" runat="server" TextMode="Date"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="as-container-panel-horizontal">
                                <div class="as-field importe">
                                    <div class="as-label">Monto Oportunidad:</div>
                                    <div class="as-value">
                                        <asp:TextBox ID="txbMonto" runat="server"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="revMonto" runat="server" 
                                            ControlToValidate="txbMonto" CssClass="as-error-message" Display="Dynamic" 
                                            ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Header"
                                            SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="as-field moneda as-required">
                                    <div class="as-label">Moneda:</div>
                                    <div class="as-value">
                                        <asp:DropDownList ID="ddlMoneda" runat="server" DataValueField="ID" DataTextField="Clave"></asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvMoneda" runat="server" ControlToValidate="ddlMoneda" Display="Dynamic" SetFocusOnError="True" InitialValue="-1"
                                            ErrorMessage="Selecciona la moneda" CssClass="as-error-message" ValidationGroup="Header"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="as-field prioridad">
                                <div class="as-label">Prioridad:</div>
                                <div class="as-value">
                                    <asp:RadioButtonList ID="rbtnlPrioridad" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="Baja" Value="1" />
                                        <asp:ListItem Text="Media" Value="2" />
                                        <asp:ListItem Text="Alta" Value="3" />
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                            <div class="as-data-spacer"></div>
                            <div class="as-field responsables">
                                <div class="as-label">Vendedor Responsable:</div>
                                <div class="as-value">
                                    <asp:CheckBoxList ID="chbVendedores" runat="server" DataTextField="Nombre" DataValueField="ID"></asp:CheckBoxList>
                                </div>
                            </div>
                        </div>
                        <div id="divEstatus" runat="server" class="panel-seccion seccion-estatus">
                            <div class="as-field estatus-label">
                                <div class="as-label">Estatus:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblEstatus" runat="server"></asp:Label>
                                    <asp:RadioButtonList ID="rbtnlEstatus" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="En Proceso" Value="EnProceso" />
                                        <asp:ListItem Text="Ganada" Value="Ganada" />
                                        <asp:ListItem Text="Perdida" Value="Perdida" />
                                        <asp:ListItem Text="Stand By" Value="StandBy" />
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                            <div class="as-data-space"></div>
                            <div id="divAvance" runat="server" class="as-field estatus">
                                <div class="as-label">Avance:</div>
                                <div class="as-value">
                                    <AntaresSoft:BarraProgresoControl runat="server" ID="bprgAvance" OnAvanzar="bprgAvance_Avanzar" OnRegresar="bprgAvance_Regresar" />
                                </div>
                            </div>
                            <div class="as-field estatus">
                                <div class="as-label">Oportunidad:</div>
                                <div class="as-value">
                                    <AntaresSoft:BarraProgresoControl runat="server" ID="bprgOportunidad" OnAvanzar="bprgOportunidad_Avanzar" OnRegresar="bprgOportunidad_Regresar" />
                                </div>
                            </div>
                        </div>
                        <div class="hidden-panel">
                            <asp:Button ID="btnGuardar2" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="Header" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </asp:Panel>
                <div class="page-header-detail">
                    <div class="as-container-panel">
                        <div class="as-container-panel panel-comentarios">
                            <AntaresSoft:PanelComentariosControl runat="server" ID="PanelComentariosControl" MostRecentOnTop="true" Multiline="true" ShowDate="true" />
                        </div>
                    </div>
                    <div id="divArchivos" runat="server" class="as-data-area archivos">
                        <div class="as-content-section-title-bar">Archivos</div>
                        <div class="as-field add">
                            <div class="as-buttons-area">
                                <asp:Button ID="btnAdjuntarArchivo" runat="server" Text="Adjuntar archivo" OnClick="btnAdjuntarArchivo_Click" />
                            </div>
                        </div>
                        <div class="as-data-content">
                            <asp:DataList ID="dlstArchivos" runat="server" CssClass="as-data-grid"
                                OnItemCommand="dlstArchivos_ItemCommand" OnItemCreated="dlstArchivos_ItemCreated">
                                <HeaderStyle CssClass="as-grid-header" />
                                <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                                <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                                <HeaderTemplate>
                                    <div class="as-grid-row">
                                        <div class="as-grid-column fecha">Fecha adjuntado</div>
                                        <div class="as-grid-column nombre">Archivo</div>
                                        <div class="as-grid-column estatus">Tipo</div>
                                        <div class="as-grid-column as-buttons-area"></div>
                                    </div>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                        <div class="as-grid-row">
                                            <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                            <div class="as-grid-column fecha">
                                                <div class="as-label">Fecha:</div>
                                                <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Convert.ToDateTime(Eval("Fecha"))) %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column nombre">
                                                <div class="as-label">Archivo:</div>
                                                <div class="as-value"><asp:Label ID="lblArchivo" runat="server" Text='<%# Eval("Nombre") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column estatus">
                                                <div class="as-label">Tipo:</div>
                                                <div class="as-value"><asp:Label ID="lblTipo" runat="server" Text='<%# Eval("Tipo") %>'></asp:Label></div>
                                            </div>
                                            <div class="as-grid-column as-buttons-area">
                                                <asp:Button ID="btnDelete" runat="server" Text="Borrar" CommandName="Delete" CssClass="as-btn-delete" />
                                            </div>
                                        </div>
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:DataList>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>