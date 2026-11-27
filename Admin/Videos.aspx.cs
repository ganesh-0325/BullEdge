using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BullEdge.BLL;
using BullEdge.Helpers;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class Videos : Page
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
            Page.Title = "BullEdge | Manage Videos";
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

                string path = txtUrl.Text.Trim();
                if (fuVideo.HasFile)
                {
                    path = MediaFileHelper.SaveVideo(fuVideo.PostedFile);
                }

                if (string.IsNullOrWhiteSpace(path))
                {
                    throw new ArgumentException("Upload a video file or paste a video URL.");
                }

                int duration = 0;
                int.TryParse(txtDuration.Text, out duration);
                int order = 0;
                int.TryParse(txtOrder.Text, out order);

                int? minutes = duration <= 0 ? (int?)null : duration;
                if (order < 0)
                {
                    order = 0;
                }

                VideoBLL.CreateVideo(SelectedSectionId, txtTitle.Text, txtDescription.Text, path, minutes, order);
                lblMessage.CssClass = "form-success";
                lblMessage.Text = "Video added.";
                txtTitle.Text = string.Empty;
                txtDescription.Text = string.Empty;
                txtUrl.Text = string.Empty;
                BindGrid();
            }
            catch (Exception ex)
            {
                lblMessage.CssClass = "form-error";
                lblMessage.Text = ex.Message;
            }
        }

        // Handles gv videos_ row command.
        protected void gvVideos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int videoId = Convert.ToInt32(e.CommandArgument);
                var video = VideoBLL.GetVideoById(videoId);
                if (video == null || video.SectionId != SelectedSectionId)
                {
                    throw new InvalidOperationException("Video does not belong to the selected section.");
                }

                if (e.CommandName == "ToggleActive")
                {
                    VideoBLL.SetVideoActiveStatus(videoId, !video.IsActive);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = video.IsActive ? "Video deactivated." : "Video activated.";
                }
                else if (e.CommandName == "DeleteVideo")
                {
                    VideoBLL.DeleteVideo(videoId);
                    MediaFileHelper.DeleteMediaFile(video.VideoUrl);
                    lblMessage.CssClass = "form-success";
                    lblMessage.Text = "Video deleted.";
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
                gvVideos.DataSource = VideoBLL.GetAllVideosBySection(SelectedSectionId);
            }
            else
            {
                gvVideos.DataSource = null;
            }
            gvVideos.DataBind();
        }
    }
}
