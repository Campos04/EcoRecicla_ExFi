<%@ Page Title="Usuarios" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="EcoRecicla.UsersPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="section-head page-head"><div><span class="section-tag">Personas</span><h1>Usuarios</h1><p>Gestiona a las personas que participan en el programa comunitario de reciclaje.</p></div></div>
    <asp:Panel ID="pnlMessage" runat="server" Visible="false"><asp:Label ID="lblMessage" runat="server" /></asp:Panel>

    <div class="two-column">
        <section class="panel" aria-labelledby="userFormTitle">
            <h2 id="userFormTitle">Datos del usuario</h2>
            <asp:HiddenField ID="hfUserId" runat="server" Value="0" />
            <div class="form-grid">
                <div class="field full">
                    <label for="<%= txtName.ClientID %>">Nombre completo</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="input" MaxLength="100" />
                    <asp:RequiredFieldValidator ID="valName" runat="server" ControlToValidate="txtName" ErrorMessage="Ingresa el nombre." CssClass="validation" Display="Dynamic" ValidationGroup="UserForm" />
                </div>
                <div class="field full">
                    <label for="<%= txtEmail.ClientID %>">Correo</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="input" TextMode="Email" MaxLength="120" />
                    <asp:RequiredFieldValidator ID="valEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Ingresa el correo." CssClass="validation" Display="Dynamic" ValidationGroup="UserForm" />
                    <asp:RegularExpressionValidator ID="valEmailFormat" runat="server" ControlToValidate="txtEmail" ValidationExpression="^[^\s@]+@[^\s@]+\.[^\s@]+$" ErrorMessage="El correo no tiene un formato valido." CssClass="validation" Display="Dynamic" ValidationGroup="UserForm" />
                </div>
                <div class="field">
                    <label for="<%= txtCommunity.ClientID %>">Comunidad</label>
                    <asp:TextBox ID="txtCommunity" runat="server" CssClass="input" MaxLength="80" />
                </div>
                <div class="field">
                    <span class="field-label">Estado</span>
                    <div class="check-line"><asp:CheckBox ID="chkActive" runat="server" Text="Usuario activo" Checked="true" /></div>
                </div>
            </div>
            <div class="actions">
                <asp:Button ID="btnSave" runat="server" Text="Guardar usuario" CssClass="btn btn-primary" OnClick="btnSave_Click" ValidationGroup="UserForm" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancelar edicion" CssClass="btn btn-secondary" OnClick="btnCancel_Click" CausesValidation="false" Visible="false" />
            </div>
        </section>

        <section class="panel" aria-labelledby="userListTitle">
            <h2 id="userListTitle">Usuarios registrados</h2>
            <div class="table-wrap">
                <table class="data-table">
                    <thead><tr><th>Nombre</th><th>Comunidad</th><th>Puntos</th><th>Estado</th><th>Acciones</th></tr></thead>
                    <tbody>
                        <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
                            <ItemTemplate>
                                <tr>
                                    <td><strong><%# Eval("Nombre") %></strong><div class="small muted"><%# Eval("Correo") %></div></td>
                                    <td><%# Eval("Comunidad") %></td>
                                    <td><span class="pill"><%# Eval("PuntosDisponibles") %> pts</span></td>
                                    <td><span class='<%# Convert.ToBoolean(Eval("Activo")) ? "pill" : "pill pill-off" %>'><%# Convert.ToBoolean(Eval("Activo")) ? "Activo" : "Inactivo" %></span></td>
                                    <td><div class="inline-actions"><asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-secondary btn-small" CommandName="EditUser" CommandArgument='<%# Eval("IdUsuario") %>' CausesValidation="false">Editar</asp:LinkButton><asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger btn-small" OnClientClick="return confirmDelete('Deseas eliminar este usuario?');" CommandName="DeleteUser" CommandArgument='<%# Eval("IdUsuario") %>' CausesValidation="false">Eliminar</asp:LinkButton></div></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                        <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false"><tr><td colspan="5" class="empty">No hay usuarios registrados.</td></tr></asp:PlaceHolder>
                    </tbody>
                </table>
            </div>
        </section>
    </div>
</asp:Content>
