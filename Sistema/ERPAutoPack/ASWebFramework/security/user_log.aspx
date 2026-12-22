<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="user_log.aspx.cs" Inherits="ASWebFramework.security.user_log" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/user-log.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    User Log
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-user-log">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <div class="as-data-area">
                    <div class="as-field">
                        <div class="as-label">Usuario:</div>
                        <div class="as-value">
                            <asp:DropDownList ID="ddlUsuarios" runat="server" DataTextField="Name" DataValueField="SysUserID"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlUsuarios_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="as-data-spacer"></div>
                </div>
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50" OnPageChanged="ASPageControl_PageChanged" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstUserLog" runat="server" CssClass="as-data-grid">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column fecha">Fecha</div>
                                <div class="as-grid-column descripcion">Descripción</div>
                                <div class="as-grid-column tipo">Tipo</div>
                                <div class="as-grid-column referencia">Referencia</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column fecha">
                                    <div class="as-label">Fecha:</div>
                                    <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("Fecha", "{0:dd/MMM/yyyy HH:mm}")) %>'></asp:Label></div>
                                </div>
                                <div class="as-grid-column descripcion">
                                    <div class="as-label">Descripción:</div>
                                    <div class="as-value"><asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("Descripcion") %>'></asp:Label></div>
                                </div>
                                <div class="as-grid-column tipo">
                                    <div class="as-label">Tipo:</div>
                                    <div class="as-value"><asp:Label ID="lblTipo" runat="server" Text='<%# Eval("Tipo") %>'></asp:Label></div>
                                </div>
                                <div class="as-grid-column referencia">
                                    <div class="as-label">Referencia:</div>
                                    <div class="as-value"><asp:Label ID="lblReferencia" runat="server" Text='<%# Eval("Referencia") %>'></asp:Label></div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:DataList>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
