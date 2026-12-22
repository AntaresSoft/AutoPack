<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AdjuntarArchivosControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.AdjuntarArchivosControl" %>
<div class="control-adjuntar-archivos">
    <div class="as-popup-windows">
        <asp:UpdatePanel ID="upAdjuntarArchivos" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnArchivoGuardar" />
            </Triggers>
            <ContentTemplate>
                <asp:Panel ID="pnlAdjuntarArchivos" runat="server" Visible="false" CssClass="as-data-area">
                    <div class="as-title">Adjuntar archivos</div>
                    <div class="as-field imagen">
                        <div class="as-label">Selecciona el archivo:</div>
                        <div class="as-value"><asp:FileUpload ID="fupArchivos" runat="server" AllowMultiple="false" /></div>
                    </div>
                    <div id="divFilename" runat="server" visible="false" class="as-field filename">
                        <div class="as-label">Nombre:</div>
                        <div class="as-value"><asp:TextBox ID="txbNombre" runat="server" MaxLength="255"></asp:TextBox></div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnArchivoGuardar" runat="server" Text="Adjuntar" CssClass="as-btn-save" OnClick="btnArchivoGuardar_Click" />
                        <asp:Button ID="btnArchivoCancelar" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnArchivoCancelar_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblMessageError" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</div>