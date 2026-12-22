<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="terminos_condiciones.aspx.cs" Inherits="ASWebFramework.configuration.terminos_condiciones" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/terminos-condiciones.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Términos y Condiciones
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-terminos-condiciones">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <div class="as-data-area">
                    <div class="as-field area">
                        <div class="as-label">Area:</div>
                        <div class="as-value">
                            <asp:DropDownList ID="ddlAreas" runat="server" DataTextField="Value" DataValueField="Key"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlAreas_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="as-data-content">
                    <asp:Panel ID="pnlDetail" runat="server" CssClass="as-data-area" DefaultButton="btnSaveDetail">
                        <div class="as-field area-label">
                            <div class="as-label">Area:</div>
                            <div class="as-value"><asp:Label ID="lblArea" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field termino-condicion as-required">
                            <div class="as-label">Descripción:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbTerminoCondicionDescripcion" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvTerminoCondicionDescripcion" runat="server" ControlToValidate="txbTerminoCondicionDescripcion" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="Ingresa el término o condición" CssClass="as-error-message" ValidationGroup="Detail"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnSaveDetail" runat="server" Text="Agregar" CssClass="as-btn-save" ValidationGroup="Detail" OnClick="btnSaveDetail_Click"></asp:Button>
                            <asp:Button ID="btnCancelDetail" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancelDetail_Click" />
                            <div class="as-error-message">
                                <asp:Label ID="lblErrorMessageDetail" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:DataList ID="dlstTerminosCondiciones" runat="server" CssClass="as-data-grid"
                        OnItemCommand="dlstTerminosCondiciones_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column termino-condicion">Descripción</div>
                                <div class="as-grid-column as-buttons-area">&nbsp;</div>
                                <div class="as-grid-column sort">&nbsp;</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column termino-condicion">
                                        <div class="as-label">Descripción:</div>
                                        <div class="as-value"><asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("Descripcion") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column as-buttons-area">
                                        <asp:Button ID="btnDelete" runat="server" Text="Borrar" CommandName="Delete" CssClass="as-btn-delete" />
                                    </div>
                                    <div class="as-grid-column sort">
                                        <asp:ImageButton ID="ibtnSubir" runat="server" ImageUrl="~/resources/images/move_up.png" AlternateText="Subir" CommandName="Subir" />
                                        <asp:ImageButton ID="ibtnBajar" runat="server" ImageUrl="~/resources/images/move_down.png" AlternateText="Bajar" CommandName="Bajar" />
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
