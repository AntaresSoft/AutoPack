<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CancelarComprobanteCfdiControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.CancelarComprobanteCfdiControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBoxSendEmail.ascx" TagPrefix="AntaresSoft" TagName="ASMessageBoxSendEmail" %>
<div class="control-cancelar-comprobante-cfdi">
    <asp:UpdatePanel ID="upDatos" runat="server">
        <ContentTemplate>
            <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" Visible="false" CssClass="as-data-area as-clearfix">
                    <div class="as-title">Cancelar Comprobante</div>
                        <div class="as-field select">
                            <div class="as-label">Motivo cancelación:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlClaveMotivoCancelacion" runat="server" DataValueField="Clave" DataTextField="Descripcion" 
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlClaveMotivoCancelacion_SelectedIndexChanged"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvClaveMotivoCancelacion" runat="server" ControlToValidate="ddlClaveMotivoCancelacion" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="Selecciona el motivo de cancelación" ValidationGroup="Cancelar" CssClass="as-error-message" InitialValue=""></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div id="divFolioRelacionado" runat="server" class="as-field uuid">
                            <div class="as-label">UUID relacionado:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbUUID" runat="server" MaxLength="36"></asp:TextBox>
                                <div class="as-input-notes">Folio fiscal del comprobante que sustituye al cancelado</div>
                                <asp:RequiredFieldValidator ID="rfvUUID" runat="server" ControlToValidate="txbUUID" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="Ingresa el UUID relacionado" ValidationGroup="Cancelar" CssClass="as-error-message"></asp:RequiredFieldValidator>
                                <asp:CustomValidator ID="cvUUID" runat="server" ControlToValidate="txbUUID" Display="Dynamic" SetFocusOnError="true"
                                    ErrorMessage="UUID inválido" ValidationGroup="Cancelar" CssClass="as-error-message" OnServerValidate="cvUUID_ServerValidate"></asp:CustomValidator>
                            </div>
                        </div>
                        <div class="as-field nota">
                            <div class="as-label">Nota:</div>
                            <div class="as-value"><asp:TextBox ID="txbMotivoCancelacion" runat="server" TextMode="MultiLine"></asp:TextBox></div>
                        </div>
                    <div class="as-buttons-area" style="position: relative">
                        <asp:UpdatePanel ID="upCancelar" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnCancelarComprobante" runat="server" Text="Cancelar" CssClass="as-btn-save" ValidationGroup="Cancelar" OnClick="btnCancelarComprobante_Click" />
                                <asp:Button ID="btnCancelarComprobanteCancelar" runat="server" Text="Cerrar" CssClass="as-btn-cancel" OnClick="btnCancelarComprobanteCancelar_Click" />
                                <div class="as-error-message">
                                    <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </asp:Panel>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>