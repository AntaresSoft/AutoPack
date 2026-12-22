<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UnidadMedidaControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.UnidadMedidaControl" %>
<%@ Register Src="~/UserControls/BuscadoresControls/BuscarUnidadMedidaSAT.ascx" TagPrefix="AntaresSoft" TagName="BuscarUnidadMedidaSAT" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<div class="control-unidad-medida">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnSave" CssClass="as-data-area as-clearfix" Visible="false">
                    <div class="as-title">Unidad de Medida</div>
                    <div class="as-field nombre as-required">
                        <div class="as-label">Nombre:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbNombre" runat="server" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txbNombre" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="El nombre es requerido" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field clave as-required">
                        <div class="as-label">Abreviación:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbAbreviacion" runat="server" MaxLength="5"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvAbreviacion" runat="server" ControlToValidate="txbAbreviacion" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="La abreviación es requerida" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field clave">
                        <div class="as-label">Clave SAT:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbCatClaveUnidad" runat="server" MaxLength="5" Enabled="false"></asp:TextBox>
                            <div class="as-buttons-area">
                                <asp:Button ID="btnBuscarClaveUnidad" runat="server" Text="Buscar" OnClick="btnBuscarClaveUnidad_Click" />
                            </div>
                        </div>
                    </div>
                    <div class="field">
                        <AntaresSoft:BuscarUnidadMedidaSAT runat="server" ID="BuscarUnidadMedidaSAT" OnSeleccionado="BuscarUnidadMedidaSAT_Seleccionado" OnClick="BuscarUnidadMedidaSAT_Click" />
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSave" runat="server" Text="Guardar" ValidationGroup="Data" CssClass="as-btn-save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                        <asp:Button ID="btnDelete" runat="server" Text="Borrar" CssClass="as-btn-delete" OnClick="btnDelete_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>