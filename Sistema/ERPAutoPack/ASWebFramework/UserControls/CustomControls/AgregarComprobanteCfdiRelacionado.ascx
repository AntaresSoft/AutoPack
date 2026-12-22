<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AgregarComprobanteCfdiRelacionado.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.AgregarComprobanteCfdiRelacionado" %>
<div class="control-comprobante-relacionado">
    <asp:UpdatePanel ID="upDatos" runat="server">
        <ContentTemplate>
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnGuardarCompRel" Visible="false" CssClass="as-data-area as-clearfix">
                    <div class="as-title">Agregar Comprobante Relacionado</div>
                    <div class="as-field select">
                        <div class="as-label">Tipo de Relación:</div>
                        <div class="as-value">
                            <asp:Label ID="lblTipoRelacion" runat="server"></asp:Label>
                            <asp:DropDownList ID="ddlTipoRelacion" runat="server" DataTextField="Descripcion" DataValueField="Clave"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvTipoRelacion" runat="server" ControlToValidate="ddlTipoRelacion" Display="Dynamic" SetFocusOnError="True" InitialValue=""
                                ErrorMessage="Selecciona el tipo de relación" CssClass="as-error-message" ValidationGroup="Agregar"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field uuid">
                        <div class="as-label">UUID:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbUUIDCompRel" runat="server" MaxLength="36"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvUUIDCompRel" runat="server" ControlToValidate="txbUUIDCompRel" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="Ingresa el UUID del comprobante relacionado" CssClass="as-error-message" ValidationGroup="Agregar"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnGuardarCompRel" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="Agregar" OnClick="btnGuardarCompRel_Click" />
                        <asp:Button ID="btnCancelarCompRel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>