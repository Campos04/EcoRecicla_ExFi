using System;
using System.Data;
using System.Web.UI.WebControls;
using EcoRecicla.Models;
using EcoRecicla.Services;

namespace EcoRecicla
{
    public partial class RewardsPage : System.Web.UI.Page
    {
        private readonly RewardService rewardService = new RewardService();
        private readonly UserService userService = new UserService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAll();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int points;
            int stock;
            if (!int.TryParse(txtRequiredPoints.Text, out points) || points <= 0 || !int.TryParse(txtStock.Text, out stock) || stock < 0)
            {
                ShowMessage("Revisa los puntos requeridos y el stock.", false);
                return;
            }

            try
            {
                Reward reward = new Reward
                {
                    Id = Convert.ToInt32(hfRewardId.Value),
                    Name = txtName.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    RequiredPoints = points,
                    Stock = stock,
                    IsActive = chkActive.Checked
                };

                rewardService.Save(reward);
                ResetRewardForm();
                LoadAll();
                ShowMessage("Recompensa guardada correctamente.", true);
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, false);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetRewardForm();
        }

        protected void btnRedeem_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int userId = Convert.ToInt32(ddlRedeemUser.SelectedValue);
                int rewardId = Convert.ToInt32(ddlReward.SelectedValue);
                string result = rewardService.Redeem(userId, rewardId);
                LoadAll();
                SelectValue(ddlRedeemUser, userId.ToString());
                UpdateAvailablePoints();
                ShowMessage(result, true);
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, false);
            }
        }

        protected void ddlRedeemUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAvailablePoints();
        }

        protected void rptRewards_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            try
            {
                if (e.CommandName == "EditReward")
                {
                    Reward reward = rewardService.GetById(id);
                    if (reward == null) return;

                    hfRewardId.Value = reward.Id.ToString();
                    txtName.Text = reward.Name;
                    txtDescription.Text = reward.Description;
                    txtRequiredPoints.Text = reward.RequiredPoints.ToString();
                    txtStock.Text = reward.Stock.ToString();
                    chkActive.Checked = reward.IsActive;
                    btnSave.Text = "Actualizar recompensa";
                    btnCancel.Visible = true;
                }
                else if (e.CommandName == "DeleteReward")
                {
                    bool deleted = rewardService.Delete(id);
                    LoadAll();
                    ShowMessage(deleted ? "Recompensa eliminada." : "La recompensa tiene canjes asociados y se dejo inactiva.", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, false);
            }
        }

        private void LoadAll()
        {
            DataTable rewards = rewardService.GetAll();
            rptRewards.DataSource = rewards;
            rptRewards.DataBind();
            phRewardsEmpty.Visible = rewards.Rows.Count == 0;

            DataTable redemptions = rewardService.GetRedemptions();
            rptRedemptions.DataSource = redemptions;
            rptRedemptions.DataBind();
            phRedemptionsEmpty.Visible = redemptions.Rows.Count == 0;

            LoadSelectors();
            UpdateAvailablePoints();
        }

        private void LoadSelectors()
        {
            ddlRedeemUser.DataSource = userService.GetActive();
            ddlRedeemUser.DataTextField = "Nombre";
            ddlRedeemUser.DataValueField = "IdUsuario";
            ddlRedeemUser.DataBind();
            ddlRedeemUser.Items.Insert(0, new ListItem("Selecciona un usuario", ""));

            ddlReward.DataSource = rewardService.GetAvailable();
            ddlReward.DataTextField = "Descripcion";
            ddlReward.DataValueField = "IdRecompensa";
            ddlReward.DataBind();
            ddlReward.Items.Insert(0, new ListItem("Selecciona una recompensa", ""));
        }

        private void UpdateAvailablePoints()
        {
            if (string.IsNullOrEmpty(ddlRedeemUser.SelectedValue))
            {
                lblAvailablePoints.Text = "0";
                return;
            }

            try
            {
                lblAvailablePoints.Text = userService.GetAvailablePoints(Convert.ToInt32(ddlRedeemUser.SelectedValue)).ToString("N0");
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, false);
            }
        }

        private void ResetRewardForm()
        {
            hfRewardId.Value = "0";
            txtName.Text = string.Empty;
            txtDescription.Text = string.Empty;
            txtRequiredPoints.Text = string.Empty;
            txtStock.Text = string.Empty;
            chkActive.Checked = true;
            btnSave.Text = "Guardar recompensa";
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
