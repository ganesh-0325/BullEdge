using System;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Helpers;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class ContactMessages : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Contact Messages";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        // Gets status badge.
        protected string GetStatusBadge(object status)
        {
            string value = status == null ? string.Empty : status.ToString();
            if (value == "New")
            {
                return "<span class='badge badge-green'>New</span>";
            }
            if (value == "Replied")
            {
                return "<span class='badge badge-blue'>Replied</span>";
            }
            if (value == "Closed")
            {
                return "<span class='badge badge-gray'>Closed</span>";
            }
            return "<span class='badge badge-gold'>Read</span>";
        }

        // Runs when the Search button is clicked.
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        // Runs when the Clear button is clicked.
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlStatus.ClearSelection();
            BindGrid();
        }

        // Handles bind grid.
        private void BindGrid()
        {
            gvMessages.DataSource = ContactMessageBLL.SearchMessages(txtSearch.Text, ddlStatus.SelectedValue);
            gvMessages.DataBind();
        }
    }
}
