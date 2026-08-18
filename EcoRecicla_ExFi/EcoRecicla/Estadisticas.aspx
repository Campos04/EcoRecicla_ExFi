<%@ Page Title="Estadisticas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Estadisticas.aspx.cs" Inherits="EcoRecicla.StatsPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="section-head page-head"><div><span class="section-tag">Resultados</span><h1>Estadisticas</h1><p>Resultados del programa generados a partir de los registros almacenados.</p></div></div>
    <asp:Panel ID="pnlMessage" runat="server" Visible="false"><asp:Label ID="lblMessage" runat="server" /></asp:Panel>

    <div class="stats-grid">
        <article class="stat-card"><span class="stat-label">Total recuperado</span><asp:Label ID="lblTotalKg" runat="server" CssClass="stat-value" /><span class="stat-note">kg de materiales</span></article>
        <article class="stat-card"><span class="stat-label">Entregas</span><asp:Label ID="lblTotalRecords" runat="server" CssClass="stat-value" /><span class="stat-note">registros acumulados</span></article>
        <article class="stat-card"><span class="stat-label">Puntos generados</span><asp:Label ID="lblTotalPoints" runat="server" CssClass="stat-value" /><span class="stat-note">por reciclaje</span></article>
        <article class="stat-card"><span class="stat-label">Material lider</span><asp:Label ID="lblTopMaterial" runat="server" CssClass="stat-value" /><span class="stat-note">mayor peso acumulado</span></article>
    </div>

    <div class="two-column" style="margin-top:18px">
        <section class="panel">
            <h2>Aporte por material</h2>
            <asp:Repeater ID="rptMaterialStats" runat="server"><ItemTemplate>
                <div class="metric-row"><div><strong><%# Eval("Nombre") %></strong><div class="small muted"><%# Eval("Categoria") %></div></div><div class="bar"><div class="bar-fill" style='<%# "width:" + Eval("BarWidth") %>'></div></div><div class="small"><%# Eval("Porcentaje", "{0:N1}") %>%</div></div>
            </ItemTemplate></asp:Repeater>
            <asp:Label ID="lblMaterialEmpty" runat="server" CssClass="muted small" Visible="false" Text="No hay datos para comparar." />
        </section>

        <section class="panel">
            <h2>Participacion por usuario</h2>
            <div class="table-wrap"><table class="data-table"><thead><tr><th>Usuario</th><th>Kg</th><th>Ganados</th><th>Usados</th><th>Saldo</th></tr></thead><tbody>
                <asp:Repeater ID="rptUserStats" runat="server"><ItemTemplate><tr><td><strong><%# Eval("Nombre") %></strong></td><td><%# Eval("TotalKg", "{0:N2}") %></td><td><%# Eval("PuntosGanados") %></td><td><%# Eval("PuntosUsados") %></td><td><span class="pill"><%# Eval("Saldo") %></span></td></tr></ItemTemplate></asp:Repeater>
                <asp:PlaceHolder ID="phUsersEmpty" runat="server" Visible="false"><tr><td colspan="5" class="empty">No hay datos de usuarios.</td></tr></asp:PlaceHolder>
            </tbody></table></div>
        </section>
    </div>
</asp:Content>
