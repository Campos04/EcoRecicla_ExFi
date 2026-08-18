using System;
using System.Data;
using System.Globalization;
using System.Web.UI.WebControls;
using EcoRecicla.Models;
using EcoRecicla.Services;

namespace EcoRecicla
{
    public partial class RecyclingPage : System.Web.UI.Page
    {
        private readonly RecyclingService recyclingService = new RecyclingService();
        private readonly UserService userService = new UserService();
        private readonly MaterialService materialService = new MaterialService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSelectors();
                LoadRecords();
                txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            decimal weight;
            DateTime date;
            bool validWeight = decimal.TryParse(txtWeight.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out weight)
                || decimal.TryParse(txtWeight.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out weight);

            if (!validWeight || weight <= 0)
            {
                ShowMessage("El peso debe ser mayor que cero.", false);
                return;
            }
            if (!DateTime.TryParse(txtDate.Text, out date))
            {
                ShowMessage("La fecha no es valida.", false);
                return;
            }

            try
            {
                RecyclingRecord record = new RecyclingRecord
                {
                    Id = Convert.ToInt32(hfRecordId.Value),
                    UserId = Convert.ToInt32(ddlUser.SelectedValue),
                    MaterialId = Convert.ToInt32(ddlMaterial.SelectedValue),
                    WeightKg = weight,
                    RecordDate = date
                };

                int points = recyclingService.Save(record);
                ResetForm();
                LoadRecords();
                ShowMessage("Entrega guardada. El usuario obtuvo " + points + " puntos.", true);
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

        protected void rptRecords_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            try
            {
                if (e.CommandName == "EditRecord")
                {
                    RecyclingRecord record = recyclingService.GetById(id);
                    if (record == null) return;

                    hfRecordId.Value = record.Id.ToString();
                    SelectValue(ddlUser, record.UserId.ToString());
                    SelectValue(ddlMaterial, record.MaterialId.ToString());
                    txtWeight.Text = record.WeightKg.ToString("0.##");
                    txtDate.Text = record.RecordDate.ToString("yyyy-MM-dd");
                    btnSave.Text = "Actualizar entrega";
                    btnCancel.Visible = true;
                }
                else if (e.CommandName == "DeleteRecord")
                {
                    recyclingService.Delete(id);
                    LoadRecords();
                    ShowMessage("Registro eliminado.", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, false);
            }
        }

        private void LoadSelectors()
        {
            ddlUser.DataSource = userService.GetActive();
            ddlUser.DataTextField = "Nombre";
            ddlUser.DataValueField = "IdUsuario";
            ddlUser.DataBind();
            ddlUser.Items.Insert(0, new ListItem("Selecciona un usuario", ""));

            ddlMaterial.DataSource = materialService.GetActive();
            ddlMaterial.DataTextField = "Descripcion";
            ddlMaterial.DataValueField = "IdMaterial";
            ddlMaterial.DataBind();
            ddlMaterial.Items.Insert(0, new ListItem("Selecciona un material", ""));
        }

        private void LoadRecords()
        {
            DataTable table = recyclingService.GetAll();
            rptRecords.DataSource = table;
            rptRecords.DataBind();
            phEmpty.Visible = table.Rows.Count == 0;
        }

        private void ResetForm()
        {
            hfRecordId.Value = "0";
            ddlUser.SelectedIndex = 0;
            ddlMaterial.SelectedIndex = 0;
            txtWeight.Text = string.Empty;
            txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            btnSave.Text = "Registrar entrega";
            btnCancel.Visible = false;
        }

        private void SelectValue(DropDownList list, string value)
        {
            if (list.Items.FindByValue(value) != null)
                list.SelectedValue = value;
        }

        private void ShowMessage(string message, bool success)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = success ? "alert alert-success" : "alert alert-error";
            lblMessage.Text = Server.HtmlEncode(message);
        }
    }
}
