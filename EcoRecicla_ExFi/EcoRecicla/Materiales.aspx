<%@ Page Title="Materiales" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Materiales.aspx.cs" Inherits="EcoRecicla.MaterialsPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="section-head page-head"><div><span class="section-tag">Recursos</span><h1>Materiales reciclables</h1><p>Configura los materiales que recibe la comunidad y los puntos que genera cada kilogramo.</p></div></div>
    <asp:Panel ID="pnlMessage" runat="server" Visible="false"><asp:Label ID="lblMessage" runat="server" /></asp:Panel>

    <div class="two-column">
        <section class="panel">
            <h2>Datos del material</h2>
            <asp:HiddenField ID="hfMaterialId" runat="server" Value="0" />
            <div class="form-grid">
                <div class="field full"><label for="<%= txtName.ClientID %>">Nombre</label><asp:TextBox ID="txtName" runat="server" CssClass="input" MaxLength="80" /><asp:RequiredFieldValidator ID="valName" runat="server" ControlToValidate="txtName" ErrorMessage="Ingresa el nombre." CssClass="validation" Display="Dynamic" ValidationGroup="MaterialForm" /></div>
                <div class="field"><label for="<%= ddlCategory.ClientID %>">Categoria</label><asp:DropDownList ID="ddlCategory" runat="server" CssClass="input"><asp:ListItem>Plastico</asp:ListItem><asp:ListItem>Papel y carton</asp:ListItem><asp:ListItem>Vidrio</asp:ListItem><asp:ListItem>Metal</asp:ListItem><asp:ListItem>Electronico</asp:ListItem><asp:ListItem>Otro</asp:ListItem></asp:DropDownList></div>
                <div class="field"><label for="<%= txtPoints.ClientID %>">Puntos por kg</label><asp:TextBox ID="txtPoints" runat="server" CssClass="input" TextMode="Number" step="0.01" min="0" /><asp:RequiredFieldValidator ID="valPoints" runat="server" ControlToValidate="txtPoints" ErrorMessage="Ingresa los puntos." CssClass="validation" Display="Dynamic" ValidationGroup="MaterialForm" /></div>
                <div class="field"><span class="field-label">Estado</span><div class="check-line"><asp:CheckBox ID="chkActive" runat="server" Text="Material activo" Checked="true" /></div></div>
            </div>
            <div class="actions"><asp:Button ID="btnSave" runat="server" Text="Guardar material" CssClass="btn btn-primary" OnClick="btnSave_Click" ValidationGroup="MaterialForm" /><asp:Button ID="btnCancel" runat="server" Text="Cancelar edicion" CssClass="btn btn-secondary" OnClick="btnCancel_Click" CausesValidation="false" Visible="false" /></div>
        </section>

        <section class="panel">
            <h2>Catalogo ambiental</h2>
            <div class="table-wrap"><table class="data-table"><thead><tr><th>Material</th><th>Categoria</th><th>Puntos/kg</th><th>Estado</th><th>Acciones</th></tr></thead><tbody>
                <asp:Repeater ID="rptMaterials" runat="server" OnItemCommand="rptMaterials_ItemCommand"><ItemTemplate><tr><td><strong><%# Eval("Nombre") %></strong></td><td><%# Eval("Categoria") %></td><td><span class="pill"><%# Eval("PuntosPorKg", "{0:N0}") %></span></td><td><span class='<%# Convert.ToBoolean(Eval("Activo")) ? "pill" : "pill pill-off" %>'><%# Convert.ToBoolean(Eval("Activo")) ? "Activo" : "Inactivo" %></span></td><td><div class="inline-actions"><asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-secondary btn-small" CommandName="EditMaterial" CommandArgument='<%# Eval("IdMaterial") %>' CausesValidation="false">Editar</asp:LinkButton><asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger btn-small" OnClientClick="return confirmDelete('Deseas eliminar este material?');" CommandName="DeleteMaterial" CommandArgument='<%# Eval("IdMaterial") %>' CausesValidation="false">Eliminar</asp:LinkButton></div></td></tr></ItemTemplate></asp:Repeater>
                <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false"><tr><td colspan="5" class="empty">No hay materiales configurados.</td></tr></asp:PlaceHolder>
            </tbody></table></div>
        </section>
    </div>
</asp:Content>
