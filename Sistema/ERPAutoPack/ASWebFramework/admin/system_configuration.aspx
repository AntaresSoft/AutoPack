<%@ Page Title="" Language="C#" MasterPageFile="~/masterPages.master" AutoEventWireup="true" CodeBehind="system_configuration.aspx.cs" Inherits="ASWebFramework.admin.system_configuration" %>
<asp:Content ID="HeadSection" ContentPlaceHolderID="cphHeadSection" runat="server">
</asp:Content>
<asp:Content ID="TitlePageIcon" ContentPlaceHolderID="cphTitlePageIcon" runat="server">
    <img src="../resources/images/menu_images/configuration.png" />
</asp:Content>
<asp:Content ID="TitlePageName" ContentPlaceHolderID="cphTitlePageName" runat="server">
    System Configuration
</asp:Content>
<asp:Content ID="PopupWindows" ContentPlaceHolderID="cphPopupWindows" runat="server">
</asp:Content>
<asp:Content ID="Actions" ContentPlaceHolderID="cphActions" runat="server">
    <asp:UpdatePanel ID="upActions" runat="server">
        <ContentTemplate>
            <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="as-btn-save" OnClick="btnSave_Click" />
            <asp:Button ID="btnReload" runat="server" Text="Reload values" OnClick="btnReload_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="chhContent" runat="server">
    <div class="admin-panel admin-system-configuration">
        <asp:UpdatePanel ID="upContent" runat="server">
            <ContentTemplate>
                <AntaresSoft:ASMessageBox ID="MessageBox" runat="server" />
                <asp:Panel ID="pnlSysConfig" runat="server" DefaultButton="btnHiddenSave" CssClass="as-data-area">
                    <AntaresSoft:ASTabs runat="server" ID="Tabs" OnSelected="Tabs_Selected" />
                    <div class="as-data-spacer"></div>
                    <div id="divConfigOptions" runat="server" class="config-options">
                        <div class="as-field as-options-header">
                            <div class="as-label">OPTION</div>
                            <div class="as-value">VALUE</div>
                        </div>
                        <div class="as-data-section">
                            <div class="as-field">
                                <div class="as-label">Date Time Format</div>
                                <div class="as-value"><asp:TextBox ID="txbDateTimeFormat" runat="server"></asp:TextBox></div>
                                <div class="as-input-notes">Format used for dates</div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Multiple App Admins</div>
                                <div class="as-value"><asp:CheckBox ID="chbAllowMultiAppAdmin" runat="server" Text="Allow" /></div>
                                <div class="as-input-notes">Allow to have more then on user as Application Administrator</div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Administrators can force users to log out</div>
                                <div class="as-value"><asp:CheckBox ID="chbEnableKillUsersSession" runat="server" Text="Enable" /></div>
                                <div class="as-input-notes">Enable administrators to kill other user's session</div>
                            </div>
                        </div>
                        <div class="as-data-section">
                            <div class="as-input-notes">* Disabled options need to be set up on the application configuration file</div>
                            <div class="as-field">
                                <div class="as-label">Files Path</div>
                                <div class="as-value"><asp:TextBox ID="txbFilesPath" runat="server"></asp:TextBox></div>
                                <div class="as-input-notes">Files storage location</div>
                            </div>
                            <div class="as-data-spacer"></div>
                            <div class="as-field">
                                <div class="as-label">Log Path</div>
                                <div class="as-value"><asp:TextBox ID="txbLogPath" runat="server"></asp:TextBox></div>
                                <div class="as-input-notes">Log file location</div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Log Enabled</div>
                                <div class="as-value"><asp:CheckBox ID="chbLogEnabled" runat="server" Text="Enable" /></div>
                                <div class="as-input-notes">Enable application to log messages</div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Log Mode</div>
                                <div class="as-value">
                                    <asp:DropDownList ID="ddlLogMode" runat="server">
                                        <asp:ListItem Text="None" Value="None" />
                                        <asp:ListItem Text="To File" Value="ToFile" />
                                        <asp:ListItem Text="To DataBase" Value="ToDb" />
                                        <asp:ListItem Text="Both" Value="Both" />
                                    </asp:DropDownList>
                                </div>
                                <div class="as-input-notes">Enable application to log messages</div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Show Full Error Message</div>
                                <div class="as-value"><asp:CheckBox ID="chbShowFullErrorMessage" runat="server" Text="Enable" /></div>
                                <div class="as-input-notes">On error, show to user full error message</div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Show Inner Exceptions</div>
                                <div class="as-value"><asp:CheckBox ID="chbShowInnerExceptions" runat="server" Text="Enable" /></div>
                                <div class="as-input-notes">On error, show inner exceptions messages</div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Log Query Trace</div>
                                <div class="as-value"><asp:CheckBox ID="chbLogQueryTraceEnabled" runat="server" Text="Enable" /></div>
                                <div class="as-input-notes">Enable log for sql queries executed</div>
                            </div>
                        </div>
                    </div>
                    <div id="SysMessage" runat="server">
                        <div class="as-field">
                            <div class="as-label">Show system message</div>
                            <div class="as-value"><asp:CheckBox ID="chbShowSystemMessage" runat="server" Text="Enable" 
                                AutoPostBack="true" OnCheckedChanged="chbShowSystemMessage_CheckedChanged" /></div>
                            <div class="as-input-notes">Enables the system message that will be displayed for all users in the home page</div>
                        </div>
                        <div class="as-data-spacer"></div>
                        <div class="as-field sys-message-title">
                            <div class="as-label">Title:</div>
                            <div class="as-value"><asp:TextBox ID="txbSystemMsgTitle" runat="server"></asp:TextBox></div>
                        </div>
                        <div class="as-field sys-message">
                            <div class="as-label">System message:</div>
                            <div class="as-value"><asp:TextBox ID="txbSystemMsg" runat="server" TextMode="MultiLine"></asp:TextBox></div>
                        </div>
                    </div>
                    <asp:Panel id="divEncryption" runat="server" DefaultButton="btnSaveEncryptConfig">
                        <div class="as-field">
                            <div class="as-label">Encryption Algorithm:</div>
                            <div class="as-value">
                                <asp:DropDownList ID="ddlEncryptionAlgorithm" runat="server">
                                    <asp:ListItem Text="DES3" />
                                    <asp:ListItem Text="AES" />
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="as-field encrypt-keys">
                            <div class="as-label">Encryption Key:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbEncryptionKey" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="as-field encrypt-keys">
                            <div class="as-label">Encryption IV:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbEncryptionIV" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="as-buttons-area">
                            <asp:Button ID="btnSaveEncryptConfig" runat="server" Text="Save encryption configuration" OnClick="btnSaveEncryptConfig_Click" />
                            <asp:Button ID="btnGenerateEncryptKeys" runat="server" Text="Generate new keys" OnClick="btnGenerateEncryptKeys_Click" />
                        </div>
                    </asp:Panel>
                    <div id="divTimbrados" runat="server">
                        <div class="as-subtitle">Configuración</div>
                        <div class="as-field">
                            <div class="as-label">Empresa en Modo Prueba:</div>
                            <div class="as-value"><asp:CheckBox ID="chbTestMode" runat="server" Text="Activado"
                                AutoPostBack="true" OnCheckedChanged="chbTestMode_CheckedChanged"/></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Timbrado CFDI:</div>
                            <div class="as-value"><asp:CheckBox ID="chbNoGenerarTimbre" runat="server" Text="No generar timbre"/></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value"><asp:CheckBox ID="chbTimbrarWSPrueba" runat="server" Text="Obtener timbre con web service de prueba"/></div>
                        </div>
                        <div class="as-data-spacer"></div>
                        <div class="as-subtitle">Servicio de timbrado</div>
                        <div class="as-field">
                            <div class="as-label">Servicio Timbrado CFDI:</div>
                            <div class="as-value">
                                <asp:CheckBox ID="chbPermitirTimbrarCfdi" runat="server" Text="Configurado" 
                                    AutoPostBack="true" OnCheckedChanged="chbPermitirTimbrarCfdi_CheckedChanged" />
                            </div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value"><asp:CheckBox ID="chbServicioTimbradoCfdiActivo" runat="server" Text="Activo" /></div>
                        </div>
                        <div class="as-field">
                            <div class="as-label">Modo servicio timbrado:</div>
                            <div class="as-value">
                                <asp:RadioButtonList ID="rbtnlUsarSaldoTimbresCfdi" runat="server" 
                                    AutoPostBack="true" OnSelectedIndexChanged="rbtnlUsarSaldoTimbresCfdi_SelectedIndexChanged">
                                    <asp:ListItem Text="Timbrado mensual" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Saldo de timbres" Value="1"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>
                        <asp:Panel ID="pnlModoSaldoTimbres" runat="server" DefaultButton="btnGuardarSaldoTimbresCfdi">
                            <div class="as-field numerico">
                                <div class="as-label">Saldo timbres:</div>
                                <div class="as-value">
                                    <asp:Label ID="lblSaldoTimbresCfdi" runat="server"></asp:Label>
                                    <asp:TextBox ID="txbSaldoTimbresCfdi" runat="server"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revSaldoTimbresCfdi" runat="server" ControlToValidate="txbSaldoTimbresCfdi" Display="Dynamic" SetFocusOnError="True"
                                        ErrorMessage="Valor inválido" CssClass="as-error-message"  ValidationGroup="Saldo"
                                        ValidationExpression="^-?\d*" ></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">&nbsp;</div>
                                <div class="as-value">
                                    <div class="as-buttons-area">
                                        <asp:Button ID="btnAgregarSaldoTimbresCfdi" runat="server" Text="Agregar saldo" OnClick="btnAgregarSaldoTimbresCfdi_Click" />
                                        <asp:Button ID="btnGuardarSaldoTimbresCfdi" runat="server" Text="Guardar" CssClass="as-btn-save" ValidationGroup="Saldo" OnClick="btnGuardarSaldoTimbresCfdi_Click" />
                                        <asp:Button ID="btnCancelarSaldoTimbresCfdi" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancelarSaldoTimbresCfdi_Click" />
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                        <div id="divModoTimbradoMensual" runat="server">
                            <div class="as-field">
                                <div class="as-label">Timbrados mes actual:</div>
                                <div class="as-value"><asp:Label ID="lblTimbradosMes" runat="server"></asp:Label></div>
                            </div>
                            <div class="as-field">
                                <div class="as-label">Timbrados mes anterior:</div>
                                <div class="as-value"><asp:Label ID="lblTimbradosMesAnt" runat="server"></asp:Label></div>
                            </div>
                        </div>
                        <div id="divTotalTimbrados" runat="server" class="as-field">
                            <div class="as-label">Total timbrados:</div>
                            <div class="as-value"><asp:Label ID="lblTimbradosTotal" runat="server"></asp:Label></div>
                        </div>
                    </div>
                    <asp:Button ID="btnHiddenSave" runat="server" Visible="false" OnClick="btnSave_Click" />
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Scripts" ContentPlaceHolderID="cphScripts" runat="server">
</asp:Content>
