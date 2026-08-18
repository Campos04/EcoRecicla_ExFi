<%@ Page Title="Reciclaje" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reciclaje.aspx.cs" Inherits="EcoRecicla.RecyclingPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="section-head page-head"><div><span class="section-tag">Entregas</span><h1>Registro de reciclaje</h1><p>Cada entrega suma puntos segun el material y el peso ingresado.</p></div></div>
    <asp:Panel ID="pnlMessage" runat="server" Visible="false"><asp:Label ID="lblMessage" runat="server" /></asp:Panel>

    <div class="two-column">
        <section class="panel">
            <h2>Nueva entrega</h2>
            <asp:HiddenField ID="hfRecordId" runat="server" Value="0" />
            <div class="form-grid">
                <div class="field full"><label for="<%= ddlUser.ClientID %>">Usuario</label><asp:DropDownList ID="ddlUser" runat="server" CssClass="input" /><asp:RequiredFieldValidator ID="valUser" runat="server" ControlToValidate="ddlUser" InitialValue="" ErrorMessage="Selecciona un usuario." CssClass="validation" Display="Dynamic" ValidationGroup="RecycleForm" /></div>
                <div class="field full"><label for="<%= ddlMaterial.ClientID %>">Material</label><asp:DropDownList ID="ddlMaterial" runat="server" CssClass="input" /><asp:RequiredFieldValidator ID="valMaterial" runat="server" ControlToValidate="ddlMaterial" InitialValue="" ErrorMessage="Selecciona un material." CssClass="validation" Display="Dynamic" ValidationGroup="RecycleForm" /></div>
                <div class="field"><label for="<%= txtWeight.ClientID %>">Peso en kg</label><asp:TextBox ID="txtWeight" runat="server" CssClass="input" TextMode="Number" step="0.01" min="0.01" /><asp:RequiredFieldValidator ID="valWeight" runat="server" ControlToValidate="txtWeight" ErrorMessage="Ingresa el peso." CssClass="validation" Display="Dynamic" ValidationGroup="RecycleForm" /></div>
                <div class="field"><label for="<%= txtDate.ClientID %>">Fecha</label><asp:TextBox ID="txtDate" runat="server" CssClass="input" TextMode="Date" /><asp:RequiredFieldValidator ID="valDate" runat="server" ControlToValidate="txtDate" ErrorMessage="Ingresa la fecha." CssClass="validation" Display="Dynamic" ValidationGroup="RecycleForm" /></div>
            </div>
            <div class="actions"><asp:Button ID="btnSave" runat="server" Text="Registrar entrega" CssClass="btn btn-primary" OnClick="btnSave_Click" ValidationGroup="RecycleForm" /><asp:Button ID="btnCancel" runat="server" Text="Cancelar edicion" CssClass="btn btn-secondary" OnClick="btnCancel_Click" CausesValidation="false" Visible="false" /></div>
        </section>

        <section class="panel">
            <h2>Historial verde de entregas</h2>
            <div class="table-wrap"><table class="data-table"><thead><tr><th>Usuario</th><th>Material</th><th>Kg</th><th>Puntos</th><th>Fecha</th><th>Acciones</th></tr></thead><tbody>
                <asp:Repeater ID="rptRecords" runat="server" OnItemCommand="rptRecords_ItemCommand"><ItemTemplate><tr><td><strong><%# Eval("Usuario") %></strong></td><td><%# Eval("Material") %></td><td><%# Eval("CantidadKg", "{0:N2}") %></td><td><span class="pill">+<%# Eval("PuntosObtenidos") %></span></td><td><%# Eval("FechaRegistro", "{0:dd/MM/yyyy}") %></td><td><div class="inline-actions"><asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-secondary btn-small" CommandName="EditRecord" CommandArgument='<%# Eval("IdRegistro") %>' CausesValidation="false">Editar</asp:LinkButton><asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger btn-small" OnClientClick="return confirmDelete('Deseas eliminar este registro?');" CommandName="DeleteRecord" CommandArgument='<%# Eval("IdRegistro") %>' CausesValidation="false">Eliminar</asp:LinkButton></div></td></tr></ItemTemplate></asp:Repeater>
                <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false"><tr><td colspan="6" class="empty">No hay entregas registradas.</td></tr></asp:PlaceHolder>
            </tbody></table></div>
        </section>
    </div>
</asp:Content>
