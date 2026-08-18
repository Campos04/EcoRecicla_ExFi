using System;
using System.Data;
using EcoRecicla.Services;

namespace EcoRecicla
{
    public partial class StatsPage : System.Web.UI.Page
    {
        private readonly RecyclingService recyclingService = new RecyclingService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadStats();
        }

        private void LoadStats()
        {
            try
            {
                lblTotalKg.Text = recyclingService.GetTotalKg().ToString("N2");
                lblTotalRecords.Text = recyclingService.GetTotalRecords().ToString("N0");
                lblTotalPoints.Text = recyclingService.GetTotalPoints().ToString("N0");

                DataTable materials = recyclingService.GetMaterialStats();
                rptMaterialStats.DataSource = materials;
                rptMaterialStats.DataBind();
                lblMaterialEmpty.Visible = materials.Rows.Count == 0;
                lblTopMaterial.Text = materials.Rows.Count == 0 ? "-" : materials.Rows[0]["Nombre"].ToString();

                DataTable users = recyclingService.GetUserStats();
                rptUserStats.DataSource = users;
                rptUserStats.DataBind();
                phUsersEmpty.Visible = users.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                pnlMessage.Visible = true;
                pnlMessage.CssClass = "alert alert-error";
                lblMessage.Text = Server.HtmlEncode(ex.Message);
            }
        }
    }
}
