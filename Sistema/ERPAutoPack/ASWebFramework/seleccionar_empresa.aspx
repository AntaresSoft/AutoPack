<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="seleccionar_empresa.aspx.cs" Inherits="ASWebFramework.seleccionar_empresa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/empresas.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Seleccionar Empresa
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-seleccionar-empresa">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <asp:Repeater ID="repEmpresas" runat="server" OnItemCommand="repEmpresas_ItemCommand">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbtnEmpresa" runat="server" CommandName="Seleccionar" ClientIDMode="Static">
                            <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>' />
                            <div class="empresa">
                                <div class="as-title"><asp:Label ID="lblNombre" runat="server" Text='<%# Eval("Nombre") %>'></asp:Label></div>
                                <div class="as-subtitle">
                                    <asp:Label ID="lblRFC" runat="server" Text='<%# Eval("RFC") %>'></asp:Label><br />
                                    <asp:Label ID="lblNombreFiscal" runat="server" Text='<%# Eval("NombreFiscal") %>'></asp:Label>
                                </div>
                            </div>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:Repeater>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
