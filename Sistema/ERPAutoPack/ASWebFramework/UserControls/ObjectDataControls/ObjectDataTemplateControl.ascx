<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ObjectDataTemplateControl.ascx.cs" Inherits="ASWebFramework.UserControls.ObjectDataControls.ObjectDataTemplateControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<div class="control-object">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnSave" CssClass="as-data-area" Visible="false">
                    <div class="as-title">Window Title</div>
                    <div class="as-field field-name as-required">
                        <div class="as-label">Field:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbField" runat="server"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvField" runat="server" ControlToValidate="txbField" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="This field is required" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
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