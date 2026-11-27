using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BullEdge.BLL;
using BullEdge.Helpers;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class PDFResources : Page
    {
        private int SelectedSectionId
        {
            get
            {
                int id;
                if (int.TryParse(ddlSection.SelectedValue, out id))
                {
                    return id;
                }
                return 0;
            }
        }

        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Manage PDF Resources";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                ddlCourse.DataSource = CourseBLL.GetAllCourses();
                ddlCourse.DataTextField = "Title";
                ddlCourse.DataValueField = "CourseId";
                ddlCourse.DataBind();

                int preselectSection;
                if (int.TryParse(Request.QueryString["SectionId"], out preselectSection))
                {
                    var section = SectionBLL.GetSectionById(preselectSection);
                    if (section != null)
                    {
                        ListItem courseItem = ddlCourse.Items.FindByValue(section.CourseId.ToString());
                        if (courseItem != null)
                        {
                            ddlCourse.ClearSelection();
                            courseItem.Selected = true;
                        }
                    }
                }

                BindSections();

                if (int.TryParse(Request.QueryString["SectionId"], out preselectSection))
                {
                    ListItem sectionItem = ddlSection.Items.FindByValue(preselectSection.ToString());
                    if (sectionItem != null)
                    {
                        ddlSection.ClearSelection();
                        sectionItem.Selected = true;
                    }
                }

                BindGrid();
            }
        }

        // Handles ddl course_ selected index changed.
        protected void ddlCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindSections();
            BindGrid();
        }

        // Handles ddl section_ selected index changed.
        protected void ddlSection_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        // Runs when the Add button is clicked.
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedSectionId <= 0)
                {
                    throw new InvalidOperationException("Select a section first.");
                }

                string path = txtPath.Text.Trim();
                if (fuPdf.HasFile)
                {
                    path = MediaFileHelper.SavePdf(fuPdf.PostedFile);
                }

                if (string.IsNullOrWhiteSpace(path))
                {
                    throw new ArgumentException("Upload a PDF file or paste a PDF URL.");
                }

                int order = 0;
                int.TryParse(txtOrder.Text, out order);
                if (order < 0)
                {
                    order = 0;
                }

                PDFResourceBLL.CreatePDFResource(SelectedSectionId, txtTitle.Text, txtDescription.Text, path, order);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "PDF added.";
                txtTitle.Text = string.Empty;
                txtDescription.Text = string.Empty;
                txtPath.Text = string.Empty;
                BindGrid();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles gv pdfs_ row command.
        protected void gvPdfs_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(e.CommandArgument);
                var resource = PDFResourceBLL.GetPDFResourceById(id);
                if (resource == null || resource.SectionId != SelectedSectionId)
                {
                    throw new InvalidOperationException("PDF does not belong to the selected section.");
                }

                if (e.CommandName == "ToggleActive")
                {
                    PDFResourceBLL.SetPDFResourceActiveStatus(id, !resource.IsActive);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = resource.IsActive ? "PDF deactivated." : "PDF activated.";
                }
                else if (e.CommandName == "DeletePdf")
                {
                    PDFResourceBLL.DeletePDFResource(id);
                    MediaFileHelper.DeleteMediaFile(resource.FilePath);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = "PDF deleted.";
                }
                else
                {
                    return;
                }

                BindGrid();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles bind sections.
        private void BindSections()
        {
            int courseId;
            if (int.TryParse(ddlCourse.SelectedValue, out courseId) && courseId > 0)
            {
                ddlSection.DataSource = SectionBLL.GetAllSectionsByCourse(courseId);
                ddlSection.DataTextField = "Title";
                ddlSection.DataValueField = "SectionId";
                ddlSection.DataBind();
            }
            else
            {
                ddlSection.Items.Clear();
            }
        }

        // Handles bind grid.
        private void BindGrid()
        {
            if (SelectedSectionId > 0)
            {
                gvPdfs.DataSource = PDFResourceBLL.GetAllPDFResourcesBySection(SelectedSectionId);
            }
            else
            {
                gvPdfs.DataSource = null;
            }
            gvPdfs.DataBind();
        }
    }
}
