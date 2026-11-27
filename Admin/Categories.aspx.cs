using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BullEdge.BLL;
using BullEdge.Helpers;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class Categories : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Manage Categories";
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
                CategoryBLL.CreateCategory(txtName.Text, txtDescription.Text);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Category added.";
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

        // Handles gv categories_ row editing.
        protected void gvCategories_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvCategories.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        // Handles gv categories_ row canceling edit.
        protected void gvCategories_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvCategories.EditIndex = -1;
            BindGrid();
        }

        // Handles gv categories_ row updating.
        protected void gvCategories_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvCategories.DataKeys[e.RowIndex].Value);
                GridViewRow row = gvCategories.Rows[e.RowIndex];
                string name = ((TextBox)row.Cells[1].Controls[0]).Text;
                string description = ((TextBox)row.Cells[2].Controls[0]).Text;
                CategoryBLL.UpdateCategory(id, name, description);
                gvCategories.EditIndex = -1;
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Category updated.";
                BindGrid();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles gv categories_ row command.
        protected void gvCategories_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ToggleActive")
            {
                return;
            }

            try
            {
                int id = Convert.ToInt32(e.CommandArgument);
                var current = CategoryBLL.GetCategoryById(id);
                if (current == null)
                {
                    throw new InvalidOperationException("Category not found.");
                }
                CategoryBLL.SetCategoryActiveStatus(id, !current.IsActive);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = current.IsActive ? "Category deactivated." : "Category activated.";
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
            gvCategories.DataSource = CategoryBLL.GetAllCategories();
            gvCategories.DataBind();
        }
    }
}
