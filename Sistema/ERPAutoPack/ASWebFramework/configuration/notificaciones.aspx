<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="notificaciones.aspx.cs" Inherits="ASWebFramework.configuration.notificaciones" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/notificaciones.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Configuración de Notificaciones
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
    <div class="config-notificaciones">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <div class="panel-configuraciones">
                    <div class="as-data-area">
                        <asp:Panel ID="pnlNotificaciones" runat="server" DefaultButton="btnSave" CssClass="as-data-section">
                            <div class="as-subtitle">Configura cuando será generadadas las notificaciones del sistema</div>
                            <div class="as-field numerico">
                                <div class="as-label">Dias Vencimiento Pagos:</div>
                                <div class="as-value">
                                    <asp:TextBox ID="txbDiasVencimientoPago" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revDiasVencimientoPago" runat="server" ControlToValidate="txbDiasVencimientoPago" Display="Dynamic" SetFocusOnError="True" 
                                        ErrorMessage="Valor inválido" CssClass="as-error-message" ValidationGroup="Notificaciones"
                                        ValidationExpression="\d*" ></asp:RegularExpressionValidator>
                                    <div class="as-input-notes">Dias restantes para vencimiento de fecha de pago</div>
                                </div>
                            </div>
                            <div class="as-buttons-area">
                                <asp:Button ID="btnSave" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="Notificaciones" OnClick="btnSave_Click" />
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
