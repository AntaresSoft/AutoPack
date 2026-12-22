<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" ValidateRequest="false" CodeBehind="system_log.aspx.cs" Inherits="ASWebFramework.admin.system_log" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/log.png" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cphTitlePageName" runat="server">
    System Log
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExport" />
        </Triggers>
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />
            <asp:Button ID="btnClearLog" runat="server" Text="Clear system messages" CssClass="as-btn-cancel" OnClick="btnClearLog_Click" />
            <asp:Button ID="btnClearLogError" runat="server" Text="Clear error messages" CssClass="as-btn-cancel" OnClick="btnClearLogError_Click" />
            <asp:Button ID="btnExport" runat="server" Text="Export to file" OnClick="btnExport_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content6" ContentPlaceHolderID="chhContent" runat="server">
    <div class="page-system-log">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <AntaresSoft:ASTabs ID="ASTabs" runat="server" OnSelected="ASTabs_Selected" />
                <asp:Panel ID="pnlLog" runat="server" CssClass="as-data-header" DefaultButton="btnSearch">
                    <div class="as-data-area">
                        <div class="as-field date">
                            <div class="as-label">Start Date:</div>
                            <div class="as-value"><asp:TextBox ID="txbSDate" runat="server" TextMode="Date"></asp:TextBox></div>
                        </div>
                        <div class="as-field date">
                            <div class="as-label">End Date:</div>
                            <div class="as-value"><asp:TextBox ID="txbEDate" runat="server" TextMode="Date"></asp:TextBox></div>
                        </div>
                        <div class="as-field search">
                            <div class="as-label">Search:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbSearch" runat="server"></asp:TextBox>
                                <div class="as-input-notes">Filter search by this matching words</div>
                            </div>
                        </div>
                        <div id="divErrorType" runat="server" visible="false" class="as-field">
                            <div class="as-label">Type of error:</div>
                            <div class="as-value">
                                <asp:RadioButtonList ID="rbtnlErrorType" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem Text="All" Value="0" Selected="True" />
                                    <asp:ListItem Text="Handled" Value="1" />
                                    <asp:ListItem Text="Unhandled" Value="2" />
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnSearch" runat="server" Text="Get logs" CssClass="as-btn-save" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnClearSelected" runat="server" Text="Clear filtered messages" CssClass="as-btn-cancel" Visible="false" OnClick="btnClearSelected_Click" />
                        </div>
                    </div>
                </asp:Panel>
                <AntaresSoft:ASPageControl runat="server" ID="ASPageControl" OnPageChanged="ASPageControl_PageChanged" PageSize="50" />
                <div class="as-data-content">
                    <div id="divLog" runat="server" visible="true">
                        <asp:DataList ID="dlstSysLog" runat="server" CssClass="as-data-grid">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column date">Date</div>
                                    <div class="as-grid-column message">Message</div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column date">
                                        <div class="as-label">Date:</div>
                                        <div class="as-value"><asp:Label ID="lblDate" runat="server" Text='<%# Eval("Date", "{0:yyyy-MM-dd HH:mm:ss}") %>'></asp:Label></div>
                                    </div>
                                    <div class="as-grid-column message">
                                        <div class="as-label">Message:</div>
                                        <div class="as-value"><asp:Label ID="lblMessage" runat="server" Text='<%# FixPaths(Convert.ToString(Eval("Message"))) %>'></asp:Label></div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:DataList>
                    </div>
                    <div id="divLogError" runat="server" visible="false">
                        <asp:DataList ID="dlstSysLogError" runat="server" CssClass="as-data-grid">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column date">Date</div>
                                    <div class="as-grid-column message">Message</div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div class="as-grid-row">
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                    <div class="as-grid-column date">
                                        <div class="as-label">Date:</div>
                                        <div class="as-value">
                                            <asp:Label ID="lblDate" runat="server" Text='<%# Eval("Date", "{0:yyyy-MM-dd HH:mm:ss}") %>'></asp:Label>
                                            <asp:Label ID="lblUnhandled" runat="server" Text="(Unhandled error)" ForeColor="Red" Visible='<%# Eval("Unhandled") %>'></asp:Label>
                                        </div>
                                    </div>
                                    <div class="as-grid-column message">
                                        <div class="as-label">Message:</div>
                                        <div class="as-value"><asp:Label ID="lblMessage" runat="server" Text='<%# FixPaths(Convert.ToString(Eval("Message"))) %>'></asp:Label></div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:DataList>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content7" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
