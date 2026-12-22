<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="menu.aspx.cs" Inherits="ASWebFramework.admin.menu" %>
<asp:Content ID="HeadSection" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="TitlePageIcon" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/menu.png" />
</asp:Content>
<asp:Content ID="TitlePageName" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Menu Management
</asp:Content>
<asp:Content ID="PopupWindows" ContentPlaceHolderID="cphPopupWindows" runat="server">
    <div class="admin-panel admin-menu">
        <asp:UpdatePanel ID="upPopupWindows" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlMenuData" runat="server" Visible="false" DefaultButton="btnSave" CssClass="as-data-area">
                    <div class="as-title"><asp:Label ID="lblDataTitle" runat="server"></asp:Label></div>
                    <div id="divSectionName" runat="server">
                        <div class="as-field name">
                            <div class="as-label">Section:</div>
                            <div class="as-value"><asp:LinkButton ID="lbtnParentSection" runat="server" CssClass="link" OnClick="lbtnParentSection_Click"></asp:LinkButton></div>
                        </div>
                        <div class="as-data-spacer"></div>
                    </div>
                    <div class="as-field as-required name">
                        <div class="as-label">Name:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbName" runat="server" MaxLength="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txbName" Display="Dynamic" SetFocusOnError="true"
                                ErrorMessage="The name is required" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field as-required name">
                        <div class="as-label">Label:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbLabel" runat="server" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvLabel" runat="server" ControlToValidate="txbLabel" Display="Dynamic" SetFocusOnError="true"
                                ErrorMessage="The label is required" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field description">
                        <div class="as-label">Descripcion:</div>
                        <div class="as-value"><asp:TextBox ID="txbDescription" runat="server" MaxLength="255"></asp:TextBox></div>
                    </div>
                    <div class="as-field url">
                        <div class="as-label">URL:</div>
                        <div class="as-value"><asp:TextBox ID="txbUrl" runat="server" MaxLength="255"></asp:TextBox></div>
                    </div>
                    <div class="as-field url">
                        <div class="as-label">Image Path:</div>
                        <div class="as-value"><asp:TextBox ID="txbImagePath" runat="server" MaxLength="255"></asp:TextBox></div>
                    </div>
                    <div class="as-field image">
                        <div class="as-label">&nbsp;</div>
                        <div class="as-value"><asp:Image ID="imgImage" runat="server" /></div>
                    </div>
                    <div class="as-field">
                        <div class="as-label">Options:</div>
                        <div class="as-value">
                            <asp:CheckBox ID="chbVisible" runat="server" Text="Visible" />
                            <asp:CheckBox ID="chbModule" runat="server" Text="Module" />
                            <asp:CheckBox ID="chbAdmin" runat="server" Text="Admin" />
                        </div>
                    </div>
                    <div id="divSectionOptions" runat="server">
                        <div class="as-subtitle">
                            Menu options:
                        </div>
                        <div class="as-field">
                            <div class="as-buttons-area">
                                <asp:Button ID="btnAddOption" runat="server" Text="Add option" OnClick="btnAddOption_Click" />
                                <asp:Button ID="btnAddSubsection" runat="server" Text="Add sub-section" OnClick="btnAddSubsection_Click" />
                                <asp:Button ID="btnSectionMoveTo" runat="server" Text="Move to section" OnClick="btnMoveToSection_Click" />
                            </div>
                        </div>
                    </div>
                    <div id="divOptionOptions" runat="server">
                        <div class="as-subtitle">
                            Menu options:
                        </div>
                        <div class="as-field">
                            <div class="as-buttons-area">
                                <asp:Button ID="btnOptionMoveTo" runat="server" Text="Move to section" OnClick="btnMoveToSection_Click" />
                            </div>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Required fields</div>
                        <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Data" CssClass="as-btn-save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="as-btn-delete" OnClick="btnDelete_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageData" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlMoveToSection" runat="server" Visible="false" CssClass="as-data-area">
                    <div class="as-title">Move to Section</div>
                    <div class="as-field">
                        <div class="as-label">Move to section:</div>
                        <div class="as-value"><asp:DropDownList ID="ddlMoveToSections" runat="server" DataTextField="Name" DataValueField="ID"></asp:DropDownList></div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnMoveTo" runat="server" Text="Move" CssClass="as-btn-save" OnClick="btnMoveTo_Click" />
                        <asp:Button ID="btnMoveToCancel" runat="server" Text="Cancel" CssClass="as-btn-cancel" OnClick="btnMoveToCancel_Click" />
                    </div>
                </asp:Panel>
                <asp:Panel ID="pnlScript" runat="server" Visible="false" CssClass="as-data-area">
                    <div class="as-title">SQL Script to Create Menu in Database</div>
                    <div class="as-field menu-script">
                        <div class="value">
                            <asp:TextBox ID="txbScriptDB" runat="server" TextMode="MultiLine" ReadOnly="true" ClientIDMode="Static"></asp:TextBox>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <input type="button" value="Copy" onclick="copyToClipboard('txbScriptDB')" />
                        <asp:Button ID="btnCloseScript" runat="server" Text="Close" CssClass="as-btn-cancel" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessageScript" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Actions" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />
            <asp:Button ID="btnAddSection" runat="server" Text="Add section" OnClick="btnAddSection_Click" />
            <asp:Button ID="btnGenerateScript" runat="server" Text="Generate DB script" OnClick="btnGenerateScript_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="chhContent" runat="server">
    <div class="admin-panel admin-menu">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" OnButtonClick="MessageBox_ButtonClick" />
                <div class="as-data-content">
                    <asp:DataList ID="dlstSections" runat="server" CssClass="menu-sections"
                        OnItemCommand="dlstMenuItem_ItemCommand">
                        <ItemTemplate>
                            <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>' />
                            <div class="as-buttons-area">
                                <asp:ImageButton ID="ibtnUp" runat="server" ImageUrl="~/resources/images/aswf_images/moveUp.png" ToolTip="Move up" CommandName="Up" CommandArgument="Section" />
                                <asp:ImageButton ID="ibtnDown" runat="server" ImageUrl="~/resources/images/aswf_images/moveDown.png" ToolTip="Move down" CommandName="Down" CommandArgument="Section" />
                            </div>
                            <asp:LinkButton ID="lbtnSectionLabel" runat="server" Text='<%# Eval("Label") %>' CommandName="Select" CommandArgument="Section" CssClass="as-title"></asp:LinkButton>
                            <asp:DataList ID="dlstOptions" runat="server" DataSource='<%# Eval("MenuItems") %>' CssClass="menu-options"
                                OnItemCommand="dlstMenuItem_ItemCommand">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>' />
                                    <div class="as-buttons-area">
                                        <asp:ImageButton ID="ibtnUp" runat="server" ImageUrl="~/resources/images/aswf_images/moveUp.png" ToolTip="Move up" CommandName="Up"
                                            CommandArgument='<%# !Convert.ToBoolean(Eval("HasOptions")) ? "Option" : "Section"%>' />
                                        <asp:ImageButton ID="ibtnDown" runat="server" ImageUrl="~/resources/images/aswf_images/moveDown.png" ToolTip="Move down" CommandName="Down"
                                            CommandArgument='<%# !Convert.ToBoolean(Eval("HasOptions")) ? "Option" : "Section"%>' />
                                    </div>
                                    <asp:LinkButton ID="lbtnOptionLabel" runat="server" Text='<%# Eval("Label") %>' CommandName="Select"
                                        CommandArgument='<%# !Convert.ToBoolean(Eval("HasOptions")) ? "Option" : "Section"%>'
                                        CssClass='<%# Convert.ToBoolean(Eval("HasOptions")) ? "as-title" : ""%>'></asp:LinkButton>
                                    <asp:DataList ID="dlstSubSectionOptions" runat="server" DataSource='<%# Eval("SubOptions") %>' CssClass="menu-sub-sections"
                                        OnItemCommand="dlstMenuItem_ItemCommand">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>' />
                                            <div class="as-buttons-area">
                                                <asp:ImageButton ID="ibtnUp" runat="server" ImageUrl="~/resources/images/aswf_images/moveUp.png" ToolTip="Move up" CommandName="Up" CommandArgument="Option" />
                                                <asp:ImageButton ID="ibtnDown" runat="server" ImageUrl="~/resources/images/aswf_images/moveDown.png" ToolTip="Move down" CommandName="Down" CommandArgument="Option" />
                                            </div>
                                            <asp:LinkButton ID="lbtnOptionLabel" runat="server" Text='<%# Eval("Label") %>' CommandName="Select" CommandArgument="Option"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:DataList>
                                </ItemTemplate>
                            </asp:DataList>
                        </ItemTemplate>
                    </asp:DataList>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Scripts" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
