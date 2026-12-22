<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ASTabs.ascx.cs" Inherits="ASWebFramework.UserControls.ASUserControls.ASTabs" %>
<div class="as-control-tabs">
    <asp:UpdatePanel ID="upTabs" runat="server">
        <ContentTemplate>
            <asp:Repeater ID="repTabs" runat="server" OnItemCommand="repTabs_ItemCommand">
                <ItemTemplate>
                    <asp:HiddenField ID="hfldTabID" runat="server" Value='<%# Eval("Key") %>' />
                    <asp:HiddenField ID="hfldTabLabel" runat="server" Value='<%# Eval("Value") %>' />
                    <div id="divButton" runat="server" class="as-control-tabs-btn">
                        <div id="divNotifications" runat="server" visible="false" class="as-newitem-notification"><asp:Label ID="lblNotifications" runat="server"></asp:Label></div>
                        <asp:LinkButton ID="lbtnSelect" runat="server" ClientIDMode="AutoID" CommandName="Select">
                            <div id="divTab" runat="server" visible='<%# SelectedID != Convert.ToInt32(Eval("Key")) %>' class="as-control-tabs-tab">
                                <asp:Label ID="lblName" runat="server" Text='<%# Eval("Value") %>'></asp:Label>
                            </div>
                        </asp:LinkButton>
                        <div id="divTabSelect" runat="server" visible='<%# SelectedID == Convert.ToInt32(Eval("Key")) %>' class="as-control-tabs-tab-select">
                            <asp:Label ID="lblNameSelect" runat="server" Text='<%# Eval("Value") %>'></asp:Label>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <div id="divAddButton" runat="server" class="as-control-tabs-btn" visible="false">
                <asp:LinkButton ID="lbtnAdd" runat="server" ToolTip="Add" OnClick="lbtnAdd_Click">
                    <div class="as-control-tabs-tab as-control-tabs-icon">
                        <img src="../resources/images/as_usercontrols_images/as-tabs/add-icon.png" alt="Add" />
                    </div>
                </asp:LinkButton>
            </div>
            <div id="divOptionsButton" runat="server" class="as-control-tabs-btn" visible="false">
                <asp:LinkButton ID="lbtnOptions" runat="server" ToolTip="Options" OnClick="lbtnOptions_Click">
                    <div class="as-control-tabs-tab as-control-tabs-icon">
                        <img src="../resources/images/as_usercontrols_images/as-tabs/options-icon.png" alt="Options" />
                    </div>
                </asp:LinkButton>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>