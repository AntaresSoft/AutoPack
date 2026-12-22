<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="monedas.aspx.cs" Inherits="ASWebFramework.configuration.monedas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/monedas.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Monedas
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
    <div class="page-monedas">
        <asp:UpdatePanel ID="upPopupWindows" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlMoneda" runat="server" DefaultButton="btnSaveMoneda" Visible="false" CssClass="as-data-area">
                    <div class="as-title">Moneda</div>
                    <div class="as-field clave as-required">
                        <div class="as-label">Seleccionar:</div>
                        <div class="as-value">
                            <asp:DropDownList ID="ddlMoneda" runat="server" DataTextField="Descripcion" DataValueField="Clave" AutoPostBack="true" OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvMoneda" runat="server" ControlToValidate="ddlMoneda" Display="Dynamic" SetFocusOnError="True" InitialValue=""
                                ErrorMessage="Seleccionar la moneda" ValidationGroup="Moneda" CssClass="error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field clave as-required">
                        <div class="as-label">Clave:</div>
                        <div class="as-value"><asp:Label ID="lblClave" runat="server"></asp:Label></div>
                    </div>
                    <div class="as-field nombre as-required">
                        <div class="as-label">Nombre:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbDescripcion" runat="server" MaxLength="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvDescripcion" runat="server" ControlToValidate="txbDescripcion" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El nombre es requerido" ValidationGroup="Moneda" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSaveMoneda" runat="server" Text="Guardar" ValidationGroup="Moneda" CssClass="as-btn-save" OnClick="btnSaveMoneda_Click" />
                        <asp:Button ID="btnCancelMoneda" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <asp:Button ID="btnDeleteMoneda" runat="server" Text="Borrar" Visible="false" CssClass="as-btn-delete" OnClick="btnDeleteMoneda_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageMoneda" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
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
    <div class="page-monedas">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstMonedas" runat="server" CssClass="as-data-grid" 
                        OnItemCommand="dlstMonedas_ItemCommand">
                        <HeaderStyle CssClass="as-grid-header" />
                        <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                        <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                        <HeaderTemplate>
                            <div class="as-grid-row">
                                <div class="as-grid-column moneda">Clave</div>
                                <div class="as-grid-column nombre">Nombre</div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column moneda">
                                        <div class="as-label">Clave:</div>
                                        <div class="as-value"><asp:Label ID="lblClave" runat="server" Text='<%# Eval("Clave") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column nombre">
                                        <div class="as-label">Nombre:</div>
                                        <div class="as-value"><asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("Descripcion") %>'></asp:Label></div>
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
