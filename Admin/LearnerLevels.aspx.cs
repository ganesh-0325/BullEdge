using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BullEdge.BLL;
using BullEdge.Helpers;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class LearnerLevels : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Manage Learner Levels";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        // Runs when the Add button is clicked.
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                LearnerLevelBLL.CreateLevel(txtName.Text, txtDescription.Text);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Level added.";
                txtName.Text = string.Empty;
                txtDescription.Text = string.Empty;
                BindGrid();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles gv levels_ row editing.
        protected void gvLevels_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvLevels.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        // Handles gv levels_ row canceling edit.
        protected void gvLevels_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvLevels.EditIndex = -1;
            BindGrid();
        }

        // Handles gv levels_ row updating.
        protected void gvLevels_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvLevels.DataKeys[e.RowIndex].Value);
                GridViewRow row = gvLevels.Rows[e.RowIndex];
                string name = ((TextBox)row.Cells[1].Controls[0]).Text;
                string description = ((TextBox)row.Cells[2].Controls[0]).Text;
                LearnerLevelBLL.UpdateLevel(id, name, description);
                gvLevels.EditIndex = -1;
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Level updated.";
                BindGrid();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles gv levels_ row command.
        protected void gvLevels_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ToggleActive")
            {
                return;
            }

            try
            {
                int id = Convert.ToInt32(e.CommandArgument);
                var current = LearnerLevelBLL.GetLevelById(id);
                if (current == null)
                {
                    throw new InvalidOperationException("Level not found.");
                }
                LearnerLevelBLL.SetLevelActiveStatus(id, !current.IsActive);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = current.IsActive ? "Level deactivated." : "Level activated.";
                BindGrid();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles bind grid.
        private void BindGrid()
        {
            gvLevels.DataSource = LearnerLevelBLL.GetAllLevels();
            gvLevels.DataBind();
        }
    }
}
