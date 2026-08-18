<%@ Page Title="Recompensas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Recompensas.aspx.cs" Inherits="EcoRecicla.RewardsPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="section-head page-head"><div><span class="section-tag">Beneficios</span><h1>Recompensas y canjes</h1><p>Convierte la participacion de la comunidad en incentivos utiles y motivadores.</p></div></div>
    <asp:Panel ID="pnlMessage" runat="server" Visible="false"><asp:Label ID="lblMessage" runat="server" /></asp:Panel>

    <div class="two-column">
        <section class="panel">
            <h2>Configurar recompensa</h2>
            <asp:HiddenField ID="hfRewardId" runat="server" Value="0" />
            <div class="form-grid">
                <div class="field full"><label for="<%= txtName.ClientID %>">Nombre</label><asp:TextBox ID="txtName" runat="server" CssClass="input" MaxLength="100" /><asp:RequiredFieldValidator ID="valName" runat="server" ControlToValidate="txtName" ErrorMessage="Ingresa el nombre." CssClass="validation" Display="Dynamic" ValidationGroup="RewardForm" /></div>
                <div class="field full"><label for="<%= txtDescription.ClientID %>">Descripcion</label><asp:TextBox ID="txtDescription" runat="server" CssClass="input" MaxLength="180" /></div>
                <div class="field"><label for="<%= txtRequiredPoints.ClientID %>">Puntos requeridos</label><asp:TextBox ID="txtRequiredPoints" runat="server" CssClass="input" TextMode="Number" /><asp:RequiredFieldValidator ID="valRequiredPoints" runat="server" ControlToValidate="txtRequiredPoints" ErrorMessage="Ingresa los puntos." CssClass="validation" Display="Dynamic" ValidationGroup="RewardForm" /></div>
                <div class="field"><label for="<%= txtStock.ClientID %>">Stock</label><asp:TextBox ID="txtStock" runat="server" CssClass="input" TextMode="Number" /><asp:RequiredFieldValidator ID="valStock" runat="server" ControlToValidate="txtStock" ErrorMessage="Ingresa el stock." CssClass="validation" Display="Dynamic" ValidationGroup="RewardForm" /></div>
                <div class="field"><span class="field-label">Estado</span><div class="check-line"><asp:CheckBox ID="chkActive" runat="server" Text="Recompensa activa" Checked="true" /></div></div>
            </div>
            <div class="actions"><asp:Button ID="btnSave" runat="server" Text="Guardar recompensa" CssClass="btn btn-primary" OnClick="btnSave_Click" ValidationGroup="RewardForm" /><asp:Button ID="btnCancel" runat="server" Text="Cancelar edicion" CssClass="btn btn-secondary" OnClick="btnCancel_Click" CausesValidation="false" Visible="false" /></div>
        </section>

        <section class="panel">
            <h2>Realizar canje</h2>
            <p class="muted small">El saldo se calcula con los puntos ganados menos los puntos ya utilizados.</p>
            <div class="form-grid">
                <div class="field full"><label for="<%= ddlRedeemUser.ClientID %>">Usuario</label><asp:DropDownList ID="ddlRedeemUser" runat="server" CssClass="input" AutoPostBack="true" OnSelectedIndexChanged="ddlRedeemUser_SelectedIndexChanged" /><asp:RequiredFieldValidator ID="valRedeemUser" runat="server" ControlToValidate="ddlRedeemUser" InitialValue="" ErrorMessage="Selecciona un usuario." CssClass="validation" Display="Dynamic" ValidationGroup="RedeemForm" /></div>
                <div class="field full"><div class="points-box"><span class="small muted">Puntos disponibles</span><br /><asp:Label ID="lblAvailablePoints" runat="server" Text="0" /><span> pts</span></div></div>
                <div class="field full"><label for="<%= ddlReward.ClientID %>">Recompensa</label><asp:DropDownList ID="ddlReward" runat="server" CssClass="input" /><asp:RequiredFieldValidator ID="valRedeemReward" runat="server" ControlToValidate="ddlReward" InitialValue="" ErrorMessage="Selecciona una recompensa." CssClass="validation" Display="Dynamic" ValidationGroup="RedeemForm" /></div>
            </div>
            <div class="actions"><asp:Button ID="btnRedeem" runat="server" Text="Canjear puntos" CssClass="btn btn-primary" OnClick="btnRedeem_Click" ValidationGroup="RedeemForm" /></div>
        </section>
    </div>

    <section class="panel" style="margin-top:18px">
        <h2>Catalogo de recompensas</h2>
        <div class="table-wrap"><table class="data-table"><thead><tr><th>Recompensa</th><th>Puntos</th><th>Stock</th><th>Estado</th><th>Acciones</th></tr></thead><tbody>
            <asp:Repeater ID="rptRewards" runat="server" OnItemCommand="rptRewards_ItemCommand"><ItemTemplate><tr><td><strong><%# Eval("Nombre") %></strong><div class="small muted"><%# Eval("Descripcion") %></div></td><td><span class="pill"><%# Eval("PuntosRequeridos") %> pts</span></td><td><span class='<%# Convert.ToInt32(Eval("Stock")) == 0 ? "stock-status stock-none" : Convert.ToInt32(Eval("Stock")) <= 3 ? "stock-status stock-low" : "stock-status stock-ok" %>'><span class="stock-dot" aria-hidden="true"></span><%# Eval("Stock") %> - <%# Convert.ToInt32(Eval("Stock")) == 0 ? "Sin stock" : Convert.ToInt32(Eval("Stock")) <= 3 ? "Stock bajo" : "Disponible" %></span></td><td><span class='<%# Convert.ToBoolean(Eval("Activa")) ? "pill" : "pill pill-off" %>'><%# Convert.ToBoolean(Eval("Activa")) ? "Activa" : "Inactiva" %></span></td><td><div class="inline-actions"><asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-secondary btn-small" CommandName="EditReward" CommandArgument='<%# Eval("IdRecompensa") %>' CausesValidation="false">Editar</asp:LinkButton><asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-danger btn-small" OnClientClick="return confirmDelete('Deseas eliminar esta recompensa?');" CommandName="DeleteReward" CommandArgument='<%# Eval("IdRecompensa") %>' CausesValidation="false">Eliminar</asp:LinkButton></div></td></tr></ItemTemplate></asp:Repeater>
            <asp:PlaceHolder ID="phRewardsEmpty" runat="server" Visible="false"><tr><td colspan="5" class="empty">No hay recompensas configuradas.</td></tr></asp:PlaceHolder>
        </tbody></table></div>
    </section>

    <section class="panel" style="margin-top:18px">
        <h2>Ultimos canjes</h2>
        <div class="table-wrap"><table class="data-table"><thead><tr><th>Usuario</th><th>Recompensa</th><th>Puntos usados</th><th>Fecha</th></tr></thead><tbody>
            <asp:Repeater ID="rptRedemptions" runat="server"><ItemTemplate><tr><td><%# Eval("Usuario") %></td><td><%# Eval("Recompensa") %></td><td><%# Eval("PuntosUsados") %></td><td><%# Eval("FechaCanje", "{0:dd/MM/yyyy HH:mm}") %></td></tr></ItemTemplate></asp:Repeater>
            <asp:PlaceHolder ID="phRedemptionsEmpty" runat="server" Visible="false"><tr><td colspan="4" class="empty">Todavia no se han realizado canjes.</td></tr></asp:PlaceHolder>
        </tbody></table></div>
    </section>
</asp:Content>
