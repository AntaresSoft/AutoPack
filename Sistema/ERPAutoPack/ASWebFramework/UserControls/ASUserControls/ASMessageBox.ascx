<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ASMessageBox.ascx.cs" Inherits="AntaresSoft.ASUserControls.ASMessageBox" %>
<div class="as-usercontrol-display" runat="server" id="divControl" >AntaresSoft.MessageBox</div>
<div class="as-screen-disable" runat="server" id="divDisable" visible="false"></div>
<div class="as-control-messagebox as-control-messagebox-general">
    <asp:HiddenField ID="hfldValue" runat="server" />
    <asp:HiddenField ID="hfldType" runat="server" />
    <div id="divMessageBox" runat="server" visible="false" class="as-messagebox-window">
        <div class="as-messagebox-message-section">
            <div class="as-messagebox-row">
                <div class="as-messagebox-spacer"></div>
                <div class="as-messagebox-content">
                    <div id="divIcon" runat="server" visible="false" class="as-messagebox-icon">
                        <asp:Image ID="imgInformation" runat="server" ImageUrl="~/resources/images/as_usercontrols_images/as-messagebox/msgb-icon-information.png" Visible="false" />
                        <asp:Image ID="imgQuestion" runat="server" ImageUrl="~/resources/images/as_usercontrols_images/as-messagebox/msgb-icon-question.png" Visible="false" />
                        <asp:Image ID="imgWarning" runat="server" ImageUrl="~/resources/images/as_usercontrols_images/as-messagebox/msgb-icon-warning.png" Visible="false" />
                        <asp:Image ID="imgError" runat="server" ImageUrl="~/resources/images/as_usercontrols_images/as-messagebox/msgb-icon-error.png" Visible="false" />
                    </div>
                    <div class="as-messagebox-message">
                        <asp:Label ID="lblMessage" runat="server" ></asp:Label>
                    </div>
                </div>
                <div class="as-messagebox-spacer"></div>
            </div>
        </div>
        <div class="as-buttons-area">
            <div class="as-messagebox-row">
                <div class="as-messagebox-spacer"></div>
                <div class="as-messagebox-content">
                    <asp:Button ID="btnOk" runat="server" Text="OK" CssClass="as-btn-save" Visible="false" CausesValidation="false" OnClick="btnOk_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="DELETE" CssClass="as-btn-cancel" Visible="false" CausesValidation="false" OnClick="btnDelete_Click" />
                    <asp:Button ID="btnYes" runat="server" Text="YES" Visible="false" CssClass="as-btn-save" CausesValidation="false" OnClick="btnYes_Click" />
                    <asp:Button ID="btnNo" runat="server" Text="NO" Visible="false" CssClass="as-btn-cancel" CausesValidation="false" OnClick="btnNo_Click" />
                    <asp:Button ID="btnCancel" runat="server" Text="CANCEL" CssClass="as-btn-cancel" Visible="false" CausesValidation="false" OnClick="btnCancel_Click" />
                </div>
                <div class="as-messagebox-spacer"></div>
            </div>
        </div>
    </div>
</div>