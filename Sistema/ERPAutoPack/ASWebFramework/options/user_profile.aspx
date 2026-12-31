<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="user_profile.aspx.cs" Inherits="ASWebFramework.options.user_profile" %>
<asp:Content ID="HeadSection" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="TitlePageIcon" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <asp:Image ID="imgUserPhoto" runat="server" ImageUrl="/resources/images/menu_images/my-profile.png" />
</asp:Content>
<asp:Content ID="TitlePageName" ContentPlaceHolderID="cphTitlePageName" runat="server">
    Mi Perfil
</asp:Content>
<asp:Content ID="PopupWindows" ContentPlaceHolderID="cphPopupWindows" runat="server">
    <div class="user-profile">
        <asp:UpdatePanel ID="upPopupWindows" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSavePhoto" />
            </Triggers>
            <ContentTemplate>
                <div id="divPhoto" runat="server" visible="false" class="as-data-area">
                    <div class="as-title">Foto del Perfil</div>
                    <div class="as-field image">
                        <div class="as-label">Foto:</div>
                        <div class="as-image"><asp:Image ID="imgPhoto" runat="server" /></div>
                    </div>
                    <div class="as-field file">
                        <div class="as-label">Seleccionar nueva foto:</div>
                        <div class="as-value"><asp:FileUpload ID="fupPhoto" runat="server" AllowMultiple="false" Accept=".jpeg, .jpg, .png, .bmp" /></div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnSavePhoto" runat="server" Text="Guardar" CssClass="as-btn-save" OnClick="btnSavePhoto_Click" />
                        <asp:Button ID="btnCancelPhoto" runat="server" Text="Cancel" CssClass="as-btn-cancel" />
                        <asp:Button ID="btnDeletePhoto" runat="server" Text="Borrar" CssClass="as-btn-delete" OnClick="btnDeletePhoto_Click" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessagePhoto" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
                <asp:Panel ID="pnlPassword" runat="server" Visible="false" DefaultButton="btnSavePassword" class="as-data-area">
                    <div class="as-title">Cambiar Password</div>
                    <div class="as-field password">
                        <div class="as-label">Password actual:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbPassword" runat="server" TextMode="Password"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txbPassword" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="Ingresa tu password actual" ValidationGroup="Password" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field password">
                        <div class="as-label">Nuevo password:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbNewPassword" runat="server" TextMode="Password"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ControlToValidate="txbNewPassword" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="Ingresa nuevo password" ValidationGroup="Password" CssClass="as-error-message"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="as-field password">
                        <div class="as-label">Confirmar password:</div>
                        <div class="as-value">
                            <asp:TextBox ID="txbNewPassword2" runat="server" TextMode="Password"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNewPassword2" runat="server" ControlToValidate="txbNewPassword2" Display="Dynamic" SetFocusOnError="True"
                                ErrorMessage="Vuelve a ingresar el nuevo password" ValidationGroup="Password" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="cmvNewPassord" runat="server" ControlToValidate="txbNewPassword2" ControlToCompare="txbNewPassword" 
                                ValidationGroup="Password" Display="Dynamic"
                                ErrorMessage="Los passwords no coinciden" CssClass="as-error-message" ></asp:CompareValidator>
                        </div>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnSavePassword" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="Password" OnClick="btnSavePassword_Click" />
                        <asp:Button ID="btnCancelPassword" runat="server" Text="Cancelar" CssClass="as-btn-cancel" />
                        <div class="as-error-message">
                            <asp:Label ID="lblErrorMessagePassword" runat="server"></asp:Label>
                        </div>
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Actions" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnPhoto" />
        </Triggers>
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Atras" OnClick="btnBack_Click" />
            <asp:Button ID="btnSave" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="User" OnClick="btnSave_Click" />
            <asp:Button ID="btnPassword" runat="server" Text="Cambiar contraseña" OnClick="btnPassword_Click" />
            <asp:Button ID="btnPhoto" runat="server" Text="Cambiar foto perfil" OnClick="btnPhoto_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="chhContent" runat="server">
    <div class="user-profile">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox runat="server" id="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
                <AntaresSoft:ASTabs runat="server" ID="ASTabs" OnSelected="ASTabs_Selected" />
                <asp:Panel ID="pnlUsuarios" runat="server" DefaultButton="btnSave2">
                    <div id="divUserData" runat="server" class="as-data-area">
                        <div class="as-field as-required user">
                            <div class="as-label">Username:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbUsername" runat="server" MaxLength="20"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txbUsername" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="Username es requerido" ValidationGroup="User" CssClass="as-error-message" ></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field role">
                            <div class="as-label">Perfil:</div>
                            <div class="as-value"><asp:Label ID="lblRole" runat="server"></asp:Label></div>
                        </div>
                        <div class="as-field as-required name">
                            <div class="as-label">Nombre:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbName" runat="server" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txbName" Display="Dynamic" SetFocusOnError="True" 
                                    ErrorMessage="El nombre es requerido" ValidationGroup="User" CssClass="as-error-message" ></asp:RequiredFieldValidator>
                            </div>
                        </div>  
                        <div class="as-field email">
                            <div class="as-label">Email:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbEmail" runat="server" MaxLength="255"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txbEmail" Display="Dynamic" SetFocusOnError="True" 
                                    ErrorMessage="Email inválido" ValidationGroup="User" CssClass="as-error-message"
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ></asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="as-field telefono">
                            <div class="as-label">Teléfono:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbTelefono" runat="server" MaxLength="50"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div id="divPreferences" runat="server" class="as-data-area">
                    </div>
                    <div class="as-buttons-area">
                        <div class="required-fields-note"><span class="indicator">*</span> Campos requeridos</div>
                        <asp:Button ID="btnSave2" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="User" Visible="true" OnClick="btnSave_Click" />
                    </div>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Scripts" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>