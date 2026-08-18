using System;
using System.Data;
using System.Globalization;
using System.Web.UI.WebControls;
using EcoRecicla.Models;
using EcoRecicla.Services;

namespace EcoRecicla
{
    public partial class MaterialsPage : System.Web.UI.Page
    {
        private readonly MaterialService materialService = new MaterialService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadMaterials();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            decimal points;
            bool validPoints = decimal.TryParse(txtPoints.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out points)
                || decimal.TryParse(txtPoints.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out points);

            if (!validPoints || points < 0)
            {
                ShowMessage("Los puntos por kilogramo deben ser un numero igual o mayor que cero.", false);
                return;
            }

            try
            {
                RecyclableMaterial material = new RecyclableMaterial
                {
                    Id = Convert.ToInt32(hfMaterialId.Value),
                    Name = txtName.Text.Trim(),
                    Category = ddlCategory.SelectedValue,
                    PointsPerKg = points,
                    IsActive = chkActive.Checked
                };

                materialService.Save(material);
                ResetForm();
                LoadMaterials();
                ShowMessage("Material guardado correctamente.", true);
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, false);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        protected void rptMaterials_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            try
            {
                if (e.CommandName == "EditMaterial")
                {
                    RecyclableMaterial material = materialService.GetById(id);
                    if (material == null) return;

                    hfMaterialId.Value = material.Id.ToString();
                    txtName.Text = material.Name;
                    ddlCategory.SelectedValue = material.Category;
                    txtPoints.Text = material.PointsPerKg.ToString("0.##");
                    chkActive.Checked = material.IsActive;
                    btnSave.Text = "Actualizar material";
                    btnCancel.Visible = true;
                }
                else if (e.CommandName == "DeleteMaterial")
                {
                    bool deleted = materialService.Delete(id);
                    LoadMaterials();
                    ShowMessage(deleted ? "Material eliminado." : "El material ya tiene registros y se dejo inactivo para conservar el historial.", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, false);
            }
        }

        private void LoadMaterials()
        {
            DataTable table = materialService.GetAll();
            rptMaterials.DataSource = table;
            rptMaterials.DataBind();
            phEmpty.Visible = table.Rows.Count == 0;
        }

        private void ResetForm()
        {
            hfMaterialId.Value = "0";
            txtName.Text = string.Empty;
            ddlCategory.SelectedIndex = 0;
            txtPoints.Text = string.Empty;
            chkActive.Checked = true;
            btnSave.Text = "Guardar material";
            btnCancel.Visible = false;
        }

        private void ShowMessage(string message, bool success)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = success ? "alert alert-success" : "alert alert-error";
            lblMessage.Text = Server.HtmlEncode(message);
        }
    }
}
