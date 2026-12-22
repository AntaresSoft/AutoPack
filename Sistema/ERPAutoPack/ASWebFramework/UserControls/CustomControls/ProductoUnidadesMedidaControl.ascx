<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ProductoUnidadesMedidaControl.ascx.cs" Inherits="ASWebFramework.UserControls.CustomControls.ProductoUnidadesMedidaControl" %>
<%@ Register Src="~/UserControls/ASUserControls/ASMessageBox.ascx" TagPrefix="uc1" TagName="ASMessageBox" %>
<div class="control-producto-unidades-medida">
    <asp:UpdatePanel ID="upData" runat="server">
        <ContentTemplate>
            <uc1:ASMessageBox runat="server" ID="MessageBox" OnButtonClick="MessageBox_ButtonClick" />
            <div class="as-popup-windows">
                <asp:Panel ID="pnlData" runat="server" DefaultButton="btnSave" CssClass="as-data-area" Visible="false">
                    <div class="as-title">Unidades de Medida del Producto</div>
                    <div class="as-container-panel-horizontal">
                        <div class="as-field factor1">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value">1</div>
                        </div>
                        <div class="as-field unidad-medida">
                            <div class="as-label">UM:</div>
                            <div class="as-value">
                                <asp:Label ID="lblUnidadMedida1" runat="server"></asp:Label>
                                <asp:DropDownList ID="ddlUnidadMedida1" runat="server" DataTextField="Abreviacion" DataValueField="ID"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="as-field igual">
                            <div class="as-label">&nbsp;</div>
                            <div class="as-value"><span class="signo">=</span></div>
                            <div class="as-buttons-area">
                                <asp:Button ID="btnInvertir" runat="server" Text="Invertir" OnClick="btnInvertir_Click" />
                            </div>
                        </div>
                        <div class="as-field factor">
                            <div class="as-label">Convertir:</div>
                            <div class="as-value">
                                <asp:TextBox ID="txbFactor" runat="server"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revFactor" runat="server" 
                                    ControlToValidate="txbFactor" CssClass="as-error-message" Display="Dynamic" 
                                    ValidationExpression="^(\d+|\d{1,3}(,\d{3})*)?(\.\d{1,4})?$" ValidationGroup="Data"
                                    SetFocusOnError="True">Valor inválido</asp:RegularExpressionValidator>
                            </div>
                        </div>
                        <div class="as-field unidad-medida">
                            <div class="as-label">UM:</div>
                            <div class="as-value">
                                <asp:Label ID="lblUnidadMedida2" runat="server"></asp:Label>
                                <asp:DropDownList ID="ddlUnidadMedida2" runat="server" DataTextField="Abreviacion" DataValueField="ID"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvUnidadMedida2" runat="server" ControlToValidate="ddlUnidadMedida2" Display="Dynamic" SetFocusOnError="True"
                                    InitialValue="-1" ErrorMessage="Seleccione la unidad de medida" ValidationGroup="Data" CssClass="as-error-message"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                    </div>
                    <div class="as-container-panel-horizontal">
                        <div class="as-field">
                        </div>
                    </div>
                    <div class="as-field">
                        <div class="as-buttons-area">
                            <asp:Button ID="btnSave" runat="server" Text="Guardar" ValidationGroup="Data" CssClass="as-btn-save" OnClick="btnSave_Click" />
                            <asp:Button ID="btnCancel" runat="server" Text="Cancelar" CssClass="as-btn-cancel" OnClick="btnCancel_Click" />
                            <asp:Button ID="btnDelete" runat="server" Text="Borrar" CssClass="as-btn-delete" OnClick="btnDelete_Click" />
                        </div>
                    </div>
                    <div class="as-error-message">
                        <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                    </div>
                    <div class="as-data-spacer"></div>
                    <div class="as-data-content as-scroll-panel">
                        <asp:DataList ID="dlstProductoUnidadesMedida" runat="server" CssClass="as-data-grid"
                            OnItemCommand="dlstProductoUnidadesMedida_ItemCommand">
                            <HeaderStyle CssClass="as-grid-header" />
                            <ItemStyle CssClass="as-grid-detail as-grid-row-normal" />
                            <AlternatingItemStyle CssClass="as-grid-detail as-grid-row-alternate" />
                            <HeaderTemplate>
                                <div class="as-grid-row">
                                    <div class="as-grid-column unidad-medida">UM</div>
                                    <div class="as-grid-column descripcion">Descripción</div>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Edit">
                                    <div class="as-grid-row">
                                        <asp:HiddenField ID="hfldID" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                        <div class="as-grid-column unidad-medida">
                                            <div class="as-label">UM:</div>
                                            <div class="as-value"><asp:Label ID="lblUnidadMedida" runat="server" Text='<%# Eval("UnidadMedida.Abreviacion") %>'></asp:Label></div>
                                        </div>
                                        <div class="as-grid-column descripcion">
                                            <div class="as-label">Descripción:</div>
                                            <div class="as-value"><asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("Descripcion") %>'></asp:Label></div>
                                        </div>
                                    </div>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:DataList>
                    </div>
                    <div class="as-buttons-area">
                        <asp:Button ID="btnCerrar" runat="server" Text="Cerrar" CssClass="as-btn-cancel" OnClick="btnCerrar_Click" />
                    </div>
                </asp:Panel>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>