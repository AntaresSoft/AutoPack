<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ClavePrivadaCSDControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.ClavePrivadaCSDControl" %>
<div class="as-usercontrol-display" runat="server" id="divControl" >ClavePrivadaCSD</div>
<div class="as-control-messagebox control-messagebox-claveprivadacsd">
    <asp:UpdatePanel ID="upClavePrivadaCSD" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSellarPrueba" />
        </Triggers>
        <ContentTemplate>
            <div class="as-screen-disable" runat="server" id="divDisable" visible="false"></div>
            <asp:Panel ID="pnlClavePrivada" runat="server" DefaultButton="btnSellar" Visible="false" CssClass="as-messagebox-window">
                <AntaresSoft:ASLoading ID="LoadingEnviarCorreo" runat="server" AssociatedUpdatePanelID="upClavePrivadaCSD" Message="Procesando. Espere por favor..." Disable="false" />
                <asp:Timer ID="tmrClavePrivadaCSD" runat="server" Interval="500" Enabled="False" OnTick="tmrClavePrivadaCSD_Tick"></asp:Timer>
                <div class="as-messagebox-message-section">
                    <div class="clave-privada">
                        <div class="as-label">Clave privada del CSD:</div>
                        <div class="as-value"><asp:TextBox ID="txbClavePrivada" runat="server" TextMode="Password"  AutoComplete="Off"></asp:TextBox></div>
                    </div>
                    <div class="as-error-message">
                        <asp:Label ID="lblMensajeError" runat="server"></asp:Label>
                    </div>
                </div>
                <div class="as-buttons-area">
                    <asp:Button ID="btnSellar" runat="server" Text="Aceptar" CssClass="as-btn-save" CausesValidation="false" OnClick="btnSellar_Click" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="as-btn-cancel" CausesValidation="false" OnClick="btnCancelar_Click" />
                    <asp:Button ID="btnSellarPrueba" runat="server" Text="Sellar (Prueba)" CausesValidation="false" Visible="false" OnClick="btnSellarPrueba_Click" />
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>