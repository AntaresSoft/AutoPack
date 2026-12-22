<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ASMessageBoxSendEmail.ascx.cs" Inherits="ASWebFramework.UserControls.ASUserControls.ASMessageBoxSendEmail" %>
<%@ Register Src="~/UserControls/ASUserControls/ASLoading.ascx" TagPrefix="AntaresSoft" TagName="ASLoading" %>
<div class="as-usercontrol-display" runat="server" id="divControl" >AntaresSoft.MessageBoxSendEmail</div>
<div class="as-control-messagebox as-control-messagebox-sendemail">
    <asp:HiddenField ID="hfldType" runat="server" />
    <asp:UpdatePanel ID="upSendEmail" runat="server">
        <ContentTemplate>
            <div class="as-screen-disable" runat="server" id="divDisable" visible="false"></div>
            <asp:Panel ID="pnlSendEmail" runat="server" DefaultButton="btnSend" Visible="false" CssClass="as-messagebox-window">
                <AntaresSoft:ASLoading ID="LoadingEnviarCorreo" runat="server" AssociatedUpdatePanelID="upSendEmail" Message="Enviando correo. Espere por favor..." Disable="true" />
                <div class="as-messagebox-message-section">
                    <div class="as-messagebox-row">
                        <div class="as-title">Enviar Correo Electrónico</div>
                        <div id="divShowFrom" runat="server" class="as-field">
                            <div class="as-label">De:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbFromName" runat="server"></asp:TextBox>
                                <div class="as-input-notes">Nombre que se mostrará como remitente</div>
                            </div>
                        </div>
                        <div id="divShowReplyTo" runat="server" class="as-field" visible="false">
                            <AntaresSoft:ASLoading ID="LoadingResponderACheck" runat="server" AssociatedUpdatePanelID="upReplyToCheck" Message="Procesando..." />
                            <div class="as-label">
                                <asp:UpdatePanel ID="upReplyToCheck" runat="server">
                                    <ContentTemplate>
                                        <asp:CheckBox ID="chbReplyTo" runat="server" Text="Responder a:" TextAlign="Left" AutoPostBack="true" OnCheckedChanged="chbReplyTo_CheckedChanged" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="as-value">
                                <asp:HiddenField ID="hfldReplyTo" runat="server" />
                                <asp:TextBox ID="txbReplyTo" runat="server"></asp:TextBox>
                                <div class="as-input-notes">Dirección de correo a quien se responderá</div>
                                <asp:RegularExpressionValidator ID="revReplyTo" runat="server" ControlToValidate="txbReplyTo" Display="Dynamic" SetFocusOnError="True" 
                                    ErrorMessage="Dirección de correo inválida" ValidationGroup="SendEmail" CssClass="as-error-message"
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ></asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="as-field correo-to">
                            <div class="as-label">Para:</div>
                            <div class="as-value">
                                <asp:RadioButtonList ID="rbtnlSendToType" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rbtnlSendToType_SelectedIndexChanged">
                                    <asp:ListItem Text="Texto" Value="Text" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Lista Distribución" Value="DistributionList"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <div class="as-field correo-to">
                            <div class="as-label">&nbsp;</div>
                            <div id="divParaCorreos" runat="server" class="as-value">
                                <asp:TextBox ID="txbTo" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvTo" runat="server" ControlToValidate="txbTo" Display="Dynamic" SetFocusOnError="True"
                                    ErrorMessage="<br />Ingresa la dirección de correo del destinatario" CssClass="as-error-message" ValidationGroup="SendEmail"></asp:RequiredFieldValidator>
                            </div>
                            <div id="divParaListaDistribucion" runat="server" class="as-value">
                                <asp:DropDownList ID="ddlListaDistribucion" runat="server" DataValueField="ID" DataTextField="Nombre"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvListaDistribucion" runat="server" ControlToValidate="ddlListaDistribucion" Display="Dynamic" SetFocusOnError="True"
                                    InitialValue="-1" ErrorMessage="<br />Selecciona a quien se enviará el correo" CssClass="as-error-message" ValidationGroup="SendEmail"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="as-field">
                            <div id="divSendCopy" runat="server" visible="false" class="as-label"><asp:CheckBox ID="chbSendCopy" runat="server" Text="Enviar copia a mi correo" /></div>
                        </div>
                        <div id="divShowSubject" runat="server" class="as-field">
                            <div class="as-label">Título:</div>
                            <div class="as-value"><asp:TextBox ID="txbSubject" runat="server"></asp:TextBox></div>
                        </div>
                        <div id="divShowBodyMessage" runat="server" visible="false" class="as-field mensaje-correo">
                            <div class="as-label">Mensaje:</div>
                            <div class="as-value"><asp:TextBox ID="txbBodyMessage" runat="server" TextMode="MultiLine"></asp:TextBox></div>
                        </div>
                    </div>
                    <div class="as-messagebox-row as-error-message">
                        <asp:Label ID="lblMessageError" runat="server"></asp:Label>
                    </div>
                </div>
                <div class="as-buttons-area">
                    <asp:Button ID="btnSend" runat="server" Text="Enviar" CssClass="as-btn-save" ValidationGroup="SendEmail" OnClick="btnSend_Click"/>
                    <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" CausesValidation="false" OnClick="btnCancel_Click" />
                </div>
            </asp:Panel>
            <div id="divEmailSentMessage" runat="server" visible="false" class="as-messagebox-window">
                <div class="as-messagebox-message-section">
                    <div class="info-message">
                        <div>El correo ha sido enviado</div>
                        <div><img src="../../resources/images/as_usercontrols_images/as-messabox-sendemail/email-sent.png" alt="Correo enviado" /></div>
                    </div>
                </div>
                <div class="as-buttons-area">
                    <asp:Button ID="btnOk" runat="server" Text="Aceptar" CssClass="as-btn-save" CausesValidation="false" OnClick="btnOk_Click"/>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>