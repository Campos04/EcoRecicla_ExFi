using System;
using System.Data;
using System.Web.UI.WebControls;
using EcoRecicla.Models;
using EcoRecicla.Services;

namespace EcoRecicla
{
    public partial class UsersPage : System.Web.UI.Page
    {
        private readonly UserService userService = new UserService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadUsers();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                User user = new User
                {
                    Id = Convert.ToInt32(hfUserId.Value),
                    Name = txtName.Text,
                    Email = txtEmail.Text,
                    Community = txtCommunity.Text.Trim(),
                    IsActive = chkActive.Checked
                };

                userService.Save(user);
                ResetForm();
                LoadUsers();
                ShowMessage("Usuario guardado correctamente.", true);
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

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            try
            {
                if (e.CommandName == "EditUser")
                {
                    User user = userService.GetById(id);
                    if (user == null) return;

                    hfUserId.Value = user.Id.ToString();
                    txtName.Text = user.Name;
                    txtEmail.Text = user.Email;
                    txtCommunity.Text = user.Community;
                    chkActive.Checked = user.IsActive;
                    btnCancel.Visible = true;
                    btnSave.Text = "Actualizar usuario";
                }
                else if (e.CommandName == "DeleteUser")
                {
                    bool deleted = userService.Delete(id);
                    LoadUsers();
                    ShowMessage(deleted ? "Usuario eliminado." : "El usuario tiene movimientos y se dejo inactivo para conservar el historial.", true);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(ex.Message, false);
            }
        }

        private void LoadUsers()
        {
            DataTable table = userService.GetAll();
            rptUsers.DataSource = table;
            rptUsers.DataBind();
            phEmpty.Visible = table.Rows.Count == 0;
        }

        private void ResetForm()
        {
            hfUserId.Value = "0";
            txtName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtCommunity.Text = string.Empty;
            chkActive.Checked = true;
            btnCancel.Visible = false;
            btnSave.Text = "Guardar usuario";
        }

        private void ShowMessage(string message, bool success)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = success ? "alert alert-success" : "alert alert-error";
            lblMessage.Text = Server.HtmlEncode(message);
        }
    }
}
