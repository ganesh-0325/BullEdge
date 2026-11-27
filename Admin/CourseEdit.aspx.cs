using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BullEdge.BLL;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class CourseEdit : Page
    {
        private int CourseId
        {
            get
            {
                int id;
                if (int.TryParse(Request.QueryString["CourseId"], out id))
                {
                    return id;
                }
                return 0;
            }
        }

        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Edit Course";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                BindDropdowns();
                if (CourseId > 0)
                {
                    LoadCourse();
                }
            }
        }

        // Runs when the Save button is clicked.
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int duration = 0;
                int.TryParse(txtDuration.Text, out duration);

                string slug = txtSlug.Text.Trim().ToLowerInvariant();
                if (string.IsNullOrWhiteSpace(slug))
                {
                    slug = CourseBLL.BuildSlug(txtTitle.Text);
                }

                Course course = new Course();
                course.CourseId = CourseId;
                course.Title = txtTitle.Text.Trim();
                course.Slug = slug;
                course.CategoryId = Convert.ToInt32(ddlCategory.SelectedValue);
                course.LearnerLevelId = Convert.ToInt32(ddlLevel.SelectedValue);
                course.ShortDescription = string.IsNullOrWhiteSpace(txtShortDescription.Text) ? null : txtShortDescription.Text.Trim();
                course.Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();
                course.DurationHours = duration;
                course.IsFree = chkIsFree.Checked;
                course.IsActive = chkIsActive.Checked;

                if (CourseId == 0)
                {
                    course.IsPublished = false;
                    course.Thumbnail = UploadThumbnail(null);
                    int newId = CourseBLL.CreateCourse(course);
                    Response.Redirect("~/Admin/CourseEdit.aspx?CourseId=" + newId, false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                Course existing = CourseBLL.GetCourseForAdmin(CourseId);
                if (existing == null)
                {
                    throw new InvalidOperationException("Course not found.");
                }

                course.IsPublished = existing.IsPublished;
                course.Thumbnail = UploadThumbnail(existing.Thumbnail);
                if (fuThumbnail.HasFile && !string.IsNullOrWhiteSpace(existing.Thumbnail) && existing.Thumbnail != course.Thumbnail)
                {
                    MediaFileHelper.DeleteMediaFile(existing.Thumbnail);
                }

                CourseBLL.UpdateCourse(course);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Course saved. Add sections before publishing.";
                LoadCourse();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles bind dropdowns.
        private void BindDropdowns()
        {
            // Only active catalog values are offered for new/changed
            // courses, so a course can never be stuck unpublishable.
            ddlCategory.DataSource = CategoryBLL.GetActiveCategories();
            ddlCategory.DataTextField = "CategoryName";
            ddlCategory.DataValueField = "CategoryId";
            ddlCategory.DataBind();

            ddlLevel.DataSource = LearnerLevelBLL.GetActiveLevels();
            ddlLevel.DataTextField = "LevelName";
            ddlLevel.DataValueField = "LearnerLevelId";
            ddlLevel.DataBind();
        }

        // Gets d course.
        private void LoadCourse()
        {
            Course course = CourseBLL.GetCourseForAdmin(CourseId);
            if (course == null)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = "Course not found.";
                return;
            }

            litHeading.Text = "Edit Course #" + course.CourseId;
            txtTitle.Text = course.Title;
            txtSlug.Text = course.Slug;
            txtShortDescription.Text = course.ShortDescription;
            txtDescription.Text = course.Description;
            txtDuration.Text = course.DurationHours.ToString();
            chkIsFree.Checked = course.IsFree;
            chkIsActive.Checked = course.IsActive;

            SelectDropdown(ddlCategory, course.CategoryId);
            SelectDropdown(ddlLevel, course.LearnerLevelId);
            if (!string.IsNullOrWhiteSpace(course.Thumbnail))
            {
                litThumbnail.Text = "<br />Current: " + Server.HtmlEncode(course.Thumbnail);
            }
        }

        // Handles upload thumbnail.
        private string UploadThumbnail(string existing)
        {
            if (fuThumbnail.HasFile)
            {
                return MediaFileHelper.SaveThumbnail(fuThumbnail.PostedFile);
            }
            return existing;
        }

        // Handles select dropdown.
        private void SelectDropdown(DropDownList list, int value)
        {
            ListItem item = list.Items.FindByValue(value.ToString());
            if (item != null)
            {
                list.ClearSelection();
                item.Selected = true;
                return;
            }

            // Editing an older course whose category/level was since
            // deactivated: keep showing its current value (marked) so
            // saving does not silently switch it to another value.
            string name = null;
            if (list == ddlCategory)
            {
                Category current = CategoryBLL.GetCategoryById(value);
                if (current != null)
                {
                    name = current.CategoryName;
                }
            }
            else
            {
                LearnerLevel current = LearnerLevelBLL.GetLevelById(value);
                if (current != null)
                {
                    name = current.LevelName;
                }
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                list.Items.Insert(0, new ListItem(name + " (inactive)", value.ToString()));
                list.ClearSelection();
                list.Items[0].Selected = true;
            }
        }
    }
}
