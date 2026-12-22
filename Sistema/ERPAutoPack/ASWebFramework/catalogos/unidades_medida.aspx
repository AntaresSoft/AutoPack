<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="unidades_medida.aspx.cs" Inherits="ASWebFramework.catalogos.unidades_medida" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarUnidadMedidaSAT.ascx" TagPrefix="AntaresSoft" TagName="BuscarUnidadMedidaSAT" %>
<%@ Register Src="~/UserControls/ObjectDataControls/UnidadMedidaControl.ascx" TagPrefix="AntaresSoft" TagName="UnidadMedidaControl" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/unidades-medida.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Unidades de Medida
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-unidadesmedida">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:UnidadMedidaControl runat="server" ID="UnidadMedidaControl" OnUpdated="UnidadMedidaControl_Updated" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstUnidadesMedida" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstUnidadesMedida_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column nombre">Nombre</div>
                                <div class="as-grid-column clave">Abreviación</div>
                                <div class="as-grid-column clave">Clave SAT</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column nombre">
                                        <div class="as-label">Nombre:</div>
                                        <div class="as-value"><asp:Label ID="lblNombre" runat="server" Text='<%# Eval("Nombre") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column clave">
                                        <div class="as-label">Abreviación:</div>
                                        <div class="as-value"><asp:Label ID="lblAbreviacion" runat="server" Text='<%# Eval("Abreviacion") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column clave">
                                        <div class="as-label">Clave SAT:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblCatClaveUnidad" runat="server" Text='<%# Eval("CatClaveUnidad") %>'></asp:Label>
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
