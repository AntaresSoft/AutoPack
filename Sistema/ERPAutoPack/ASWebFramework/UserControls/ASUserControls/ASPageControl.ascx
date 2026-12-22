<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ASPageControl.ascx.cs" Inherits="ASWebFramework.UserControls.ASUserControls.ASPageControl" %>
<div class="as-control-pagecontrol">
    <div class="as-navigation-buttons">
        <div class="as-nav-first">
            <asp:Button ID="btnFirst" runat="server" Text="|&lt;" OnClick="btnFirst_Click" />
        </div>
        <div class="as-nav-prev">
            <asp:Button ID="btnPrev" runat="server" Text="&lt;" OnClick="btnPrev_Click"/>
        </div>
        <div class="as-nav-next">
            <asp:Button ID="btnNext" runat="server" Text="&gt;" OnClick="btnNext_Click" />
        </div>
        <div class="as-nav-last">
            <asp:Button ID="btnLast" runat="server" Text="&gt;|" OnClick="btnLast_Click" />
        </div>
    </div>
    <div class="as-pages-display">
        <span class="as-page-label">Page: </span><asp:Label ID="lblCurrentPage" runat="server" Text="1" CssClass="as-page-number"></asp:Label> / <asp:Label ID="lblTotalPages" runat="server" Text="1" CssClass="as-page-number"></asp:Label>
    </div>
    <div class="as-pages-display">
        <asp:Panel ID="pnlGoto" runat="server" DefaultButton="btnGoto">
            <span class="as-page-label">Go to page:</span>
            <asp:TextBox ID="txbGoto" runat="server" CssClass="as-page-goto"></asp:TextBox>
            <asp:Button ID="btnGoto" runat="server" Text="Go" OnClick="btnGoto_Click" />
        </asp:Panel>
    </div>
</div>