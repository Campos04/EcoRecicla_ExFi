using System;
using System.Data;
using EcoRecicla.Data;
using EcoRecicla.Services;

namespace EcoRecicla
{
    public partial class HomePage : System.Web.UI.Page
    {
        private readonly RecyclingService recyclingService = new RecyclingService();
        private readonly Database database = new Database();

        protected string ImpactMessage { get; private set; } = "La comunidad esta lista para comenzar.";
        protected string ImpactDetail { get; private set; } = "Registra la primera entrega para empezar a medir el impacto ambiental.";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                decimal totalKg = recyclingService.GetTotalKg();
                int totalRecords = recyclingService.GetTotalRecords();
                int totalPoints = recyclingService.GetTotalPoints();
                int activeUsers = Convert.ToInt32(database.Scalar("SELECT COUNT(*) FROM Usuarios WHERE Activo = 1;"));

                lblTotalKg.Text = totalKg.ToString("N2");
                lblRecords.Text = totalRecords.ToString();
                lblPoints.Text = totalPoints.ToString("N0");
                lblUsers.Text = activeUsers.ToString();

                object topMaterialValue = database.Scalar(@"
                    SELECT TOP 1 M.Nombre
                    FROM RegistrosReciclaje R
                    INNER JOIN MaterialesReciclables M ON M.IdMaterial = R.IdMaterial
                    GROUP BY M.Nombre
                    ORDER BY SUM(R.CantidadKg) DESC, M.Nombre;");

                if (totalRecords > 0)
                {
                    string topMaterial = topMaterialValue == null ? "Sin dato" : topMaterialValue.ToString();
                    ImpactMessage = "Ya se recuperaron " + totalKg.ToString("N2") + " kg de material.";
                    ImpactDetail = "El material con mayor aporte es " + topMaterial + " y la comunidad ha generado " + totalPoints.ToString("N0") + " puntos.";
                }

                DataTable recent = recyclingService.GetRecent(6);
                rptRecent.DataSource = recent;
                rptRecent.DataBind();
                phRecentEmpty.Visible = recent.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                ShowError("No se pudo cargar el resumen. Verifica que la base EcoReciclaDB este creada. " + ex.Message);
            }
        }

        private void ShowError(string message)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = Server.HtmlEncode(message);
        }
    }
}
