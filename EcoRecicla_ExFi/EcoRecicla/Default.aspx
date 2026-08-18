<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="EcoRecicla.HomePage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-error">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <section class="hero dashboard-hero">
        <div class="hero-copy">
            <p class="eyebrow">Impacto ambiental medible</p>
            <h1>Convierte cada entrega en progreso visible.</h1>
            <p>Administra usuarios, materiales, puntos y recompensas desde un panel pensado para una comunidad que recicla.</p>
            <div class="hero-actions">
                <a href="Reciclaje.aspx" class="btn btn-light">Registrar entrega</a>
                <a href="Estadisticas.aspx" class="btn btn-ghost">Ver estadisticas</a>
            </div>
        </div>
        <div class="hero-visual">
            <div class="hero-image-wrap"><img src="Content/Images/hero-eco.svg" alt="Ilustracion ambiental" class="hero-image" /></div>
            <span class="hero-tag hero-tag-one">Reciclaje</span>
            <span class="hero-tag hero-tag-two">Comunidad</span>
        </div>
    </section>

    <section class="impact-banner" aria-labelledby="impactTitle">
        <div class="impact-icon"><img src="Content/Images/icon-recycle.svg" alt="Icono de reciclaje" /></div>
        <div class="impact-copy">
            <span class="impact-label">Impacto de la comunidad</span>
            <h2 id="impactTitle"><%= ImpactMessage %></h2>
            <p><%= ImpactDetail %></p>
        </div>
        <a href="Estadisticas.aspx" class="impact-link">Ver resultados</a>
    </section>

    <section aria-labelledby="resumenTitle">
        <div class="section-head compact-head">
            <div><span class="section-tag">Resumen</span><h2 id="resumenTitle">Actividad del programa</h2><p>Indicadores principales registrados en EcoRecicla.</p></div>
        </div>
        <div class="stats-grid">
            <article class="stat-card stat-green"><div class="stat-icon"><img src="Content/Images/stat-weight.svg" alt="" /></div><div><span class="stat-label">Material recuperado</span><asp:Label ID="lblTotalKg" runat="server" CssClass="stat-value" /><span class="stat-note">kilogramos acumulados</span></div></article>
            <article class="stat-card stat-blue"><div class="stat-icon"><img src="Content/Images/stat-users.svg" alt="" /></div><div><span class="stat-label">Usuarios activos</span><asp:Label ID="lblUsers" runat="server" CssClass="stat-value" /><span class="stat-note">personas participando</span></div></article>
            <article class="stat-card stat-orange"><div class="stat-icon"><img src="Content/Images/stat-records.svg" alt="" /></div><div><span class="stat-label">Registros</span><asp:Label ID="lblRecords" runat="server" CssClass="stat-value" /><span class="stat-note">entregas recibidas</span></div></article>
            <article class="stat-card stat-yellow"><div class="stat-icon"><img src="Content/Images/stat-points.svg" alt="" /></div><div><span class="stat-label">Puntos generados</span><asp:Label ID="lblPoints" runat="server" CssClass="stat-value" /><span class="stat-note">incentivos acumulados</span></div></article>
        </div>
    </section>

    <section aria-labelledby="accionesTitle">
        <div class="section-head compact-head"><div><span class="section-tag">Accesos</span><h2 id="accionesTitle">Acciones principales</h2><p>Atajos para las tareas mas utilizadas del programa.</p></div></div>
        <div class="feature-grid">
            <a class="feature-card feature-green" href="Reciclaje.aspx"><span class="feature-icon"><img src="Content/Images/icon-recycle.svg" alt="Icono de reciclaje" /></span><div><span class="feature-kicker">Registro</span><h3>Nueva entrega</h3><p>Selecciona el usuario, el material y el peso para calcular los puntos.</p></div><span class="feature-arrow">›</span></a>
            <a class="feature-card feature-gold" href="Recompensas.aspx"><span class="feature-icon"><img src="Content/Images/icon-reward.svg" alt="Icono de recompensa" /></span><div><span class="feature-kicker">Beneficios</span><h3>Canjear puntos</h3><p>Consulta el saldo disponible y registra una recompensa de forma segura.</p></div><span class="feature-arrow">›</span></a>
            <a class="feature-card feature-blue" href="Estadisticas.aspx"><span class="feature-icon"><img src="Content/Images/icon-stats.svg" alt="Icono de estadisticas" /></span><div><span class="feature-kicker">Analisis</span><h3>Revisar resultados</h3><p>Compara materiales recuperados y la participacion de los usuarios.</p></div><span class="feature-arrow">›</span></a>
        </div>
    </section>

    <section aria-labelledby="recentTitle">
        <div class="section-head compact-head"><div><span class="section-tag">Historial</span><h2 id="recentTitle">Movimiento reciente</h2><p>Ultimas entregas registradas en el sistema.</p></div><a class="section-link" href="Reciclaje.aspx">Abrir historial</a></div>
        <div class="panel panel-table table-wrap">
            <table class="data-table">
                <thead><tr><th>Usuario</th><th>Material</th><th>Kg</th><th>Puntos</th><th>Fecha</th></tr></thead>
                <tbody>
                    <asp:Repeater ID="rptRecent" runat="server">
                        <ItemTemplate><tr><td><strong><%# Eval("Usuario") %></strong></td><td><%# Eval("Material") %></td><td><%# Eval("CantidadKg", "{0:N2}") %></td><td><span class="pill">+<%# Eval("PuntosObtenidos") %></span></td><td><%# Eval("FechaRegistro", "{0:dd/MM/yyyy}") %></td></tr></ItemTemplate>
                    </asp:Repeater>
                    <asp:PlaceHolder ID="phRecentEmpty" runat="server" Visible="false"><tr><td colspan="5" class="empty">Todavia no hay registros de reciclaje.</td></tr></asp:PlaceHolder>
                </tbody>
            </table>
        </div>
    </section>
</asp:Content>
