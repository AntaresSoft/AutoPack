<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GeneradorReportesControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.GeneradorReportesControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBoxSendEmail.ascx" TagPrefix="AntaresSoft" TagName="ASMessageBoxSendEmail" %>
<div class="control-generador-reportes">
    <asp:UpdatePanel ID="upData" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGenerar" />
        </Triggers>
        <ContentTemplate>
            <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlGeneradorReportes" runat="server" Visible="false" CssClass="as-data-area">
                    <div class="as-title">Generar Reporte</div>
                    <div class="as-field select">
                        <div class="as-label">Tipo Reporte:</div>
                        <div class="as-value">
                            <asp:RadioButtonList ID="rbtnlTipoDocumento" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem Text="Excel" Value="Excel"></asp:ListItem>
                                <asp:ListItem Text="PDF" Value="PDF"></asp:ListItem>
                                <asp:ListItem Text="CVS" Value="CVS"></asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <div id="divColumnas" runat="server" class="lista-columnas">
                        <div class="as-data-spacer"></div>
                        <asp:Panel id="pnlReportesDefinidos" runat="server" CssClass="as-field select icon-button" DefaultButton="ibtnGuardarReporteDefinido">
                            <div class="as-label">Reportes Definidos:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlReportesDefinidos" runat="server" DataTextField="NombreDefinido" DataValueField="NombreDefinido"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlReportesDefinidos_SelectedIndexChanged"></asp:DropDownList>
                                <asp:TextBox ID="txbNombreReporteDefinido" runat="server" MaxLength="20"></asp:TextBox>
                                <asp:ImageButton ID="ibtnAgregarReporteDefinido" runat="server" ImageUrl="~/resources/images/add-icon.png" ToolTip="Agregar Nuevo" OnClick="ibtnAgregarReporteDefinido_Click"/>
                                <asp:ImageButton ID="ibtnGuardarReporteDefinido" runat="server" ImageUrl="~/resources/images/ok-icon.png" ToolTip="Guardar" OnClick="ibtnGuardarReporteDefinido_Click"/>
                                <asp:ImageButton ID="ibtnCancelarReporteDefinido" runat="server" ImageUrl="~/resources/images/cancel-icon.png" ToolTip="Cancelar" OnClick="ibtnCancelarReporteDefinido_Click"/>
                                <asp:ImageButton ID="ibtnBorrarReporteDefinido" runat="server" ImageUrl="~/resources/images/remove-icon.png" ToolTip="Borrar" OnClick="ibtnBorrarReporteDefinido_Click"/>
                                <asp:ImageButton ID="ibtnEditarReporteDefinido" runat="server" ImageUrl="~/resources/images/open-window-icon.png" ToolTip="Editar" OnClick="ibtnEditarReporteDefinido_Click"/>
                            </div>
                        </asp:Panel>
                        <div class="as-field">
                            <div class="as-label">Selecciona las columnas del reporte:</div>
                        </div>
                        <div class="as-field">
                            <div class="as-value"><asp:CheckBoxList ID="chblColumnasReporte" runat="server" RepeatDirection="Vertical" RepeatColumns="5"></asp:CheckBoxList></div>
                        </div>
                        <div class="as-field">
                            <div class="as-buttons-area">
                                <asp:Button ID="btnColumnasTodos" runat="server" Text="Todas" CssClass="as-btn-save" OnClick="btnColumnasTodos_Click" />
                                <asp:Button ID="btnColumnasQuitar" runat="server" Text="Quitar" CssClass="as-btn-cancel" OnClick="btnColumnasQuitar_Click" />
                            </div>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnGenerar" runat="server" Text="Generar" CssClass="as-btn-save" OnClick="btnGenerar_Click" />
                        <asp:Button ID="btnEnviar" runat="server" Text="Enviar" OnClick="btnEnviar_Click" />
                        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancelar_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblMessageError" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </div>
            <AntaresSoft:ASMessageBoxSendEmail runat="server" id="ASMessageBoxSendEmail" ShowFrom="false" ShowSubject="false" ShowBodyMessage="true" SendToType="DistributionList"
                OnSend="ASMessageBoxSendEmail_Send" />
        </ContentTemplate>
    </asp:UpdatePanel>
</div>