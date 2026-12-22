<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="entradas.aspx.cs" Inherits="ASWebFramework.inventario.entradas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/entradas.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Entradas
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnAdd" runat="server" Text="Agregar" OnClick="btnAdd_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-inventarios page-entradas-salidas">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" PageSize="50" OnPageChanged="ASPageControl_PageChanged" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstDataList" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstDataList_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column numero">Número</div>
                                <div class="as-grid-column fecha">Fecha</div>
                                <div class="as-grid-column referencia">Referencia</div>
                                <div class="as-grid-column origen">Origen</div>
                                <div class="as-grid-column estatus">Estatus</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column numero">
                                        <div class="as-label">Número:</div>
                                        <div class="as-value"><asp:Label ID="lblNumero" runat="server" Text='<%# Eval("Numero") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column fecha">
                                        <div class="as-label">Fecha:</div>
                                        <div class="as-value"><asp:Label ID="lblFecha" runat="server" Text='<%# AntaresSoft.AppUtilities.GetFechaEspanol(Eval("Fecha", "{0:dd/MMM/yyyy}")) %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column referencia">
                                        <div class="as-label">Referencia:</div>
                                        <div class="as-value"><asp:Label ID="lblReferencia" runat="server" Text='<%# Eval("Referencia") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column origen">
                                        <div class="as-label">Origen:</div>
                                        <div class="as-value"><asp:Label ID="lblOrigen" runat="server" Text='<%# Eval("Origen") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column estatus">
                                        <div class="as-label">Estatus:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblEstatus" runat="server" Text='<%# Eval("Estatus") %>'
                                                CssClass='<%# Convert.ToBoolean(Eval("Cancelado")) ? "red-status" : Convert.ToBoolean(Eval("Procesado")) ? "green-status" : "yellow-status" %>'></asp:Label>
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
