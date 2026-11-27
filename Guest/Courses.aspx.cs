using System;
using System.Collections.Generic;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Guest
{
    public partial class Courses : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Courses";

            if (!IsPostBack)
            {
                BindFilters();
                LoadCourses();
            }
        }

        // Runs when the Search button is clicked.
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadCourses();
        }

        // Handles filter_ changed.
        protected void Filter_Changed(object sender, EventArgs e)
        {
            LoadCourses();
        }

        // Handles bind filters.
        private void BindFilters()
        {
            ddlLevel.DataSource = LearnerLevelBLL.GetActiveLevels();
            ddlLevel.DataTextField = "LevelName";
            ddlLevel.DataValueField = "LearnerLevelId";
            ddlLevel.DataBind();
            ddlLevel.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All Levels", "0"));

            ddlCategory.DataSource = CategoryBLL.GetActiveCategories();
            ddlCategory.DataTextField = "CategoryName";
            ddlCategory.DataValueField = "CategoryId";
            ddlCategory.DataBind();
            ddlCategory.Items.Insert(0, new System.Web.UI.WebControls.ListItem("All Categories", "0"));

            // The pill row mirrors the dropdown, so both come from the Categories table.
            var pillSource = CategoryBLL.GetActiveCategories();
            rptCategoryPills.DataSource = pillSource;
            rptCategoryPills.DataBind();
        }

        // Gets d courses.
        private void LoadCourses()
        {
            List<Course> published = new List<Course>();
            try
            {
                // Real courses always come from the database.
                published = CourseBLL.GetPublishedCourses();
            }
            catch
            {
                published = new List<Course>();
            }

            if (published == null)
            {
                published = new List<Course>();
            }

            Dictionary<int, string> levelNames = new Dictionary<int, string>();
            foreach (LearnerLevel level in LearnerLevelBLL.GetAllLevels())
            {
                levelNames[level.LearnerLevelId] = level.LevelName;
            }

            Dictionary<int, string> categoryNames = new Dictionary<int, string>();
            foreach (Category category in CategoryBLL.GetAllCategories())
            {
                categoryNames[category.CategoryId] = category.CategoryName;
            }

            List<CourseListItem> items = new List<CourseListItem>();
            int visualIndex = 0;
            string keyword = txtSearch.Text == null ? string.Empty : txtSearch.Text.Trim().ToLowerInvariant();
            int levelId = ParseId(ddlLevel.SelectedValue);
            int categoryId = ParseId(ddlCategory.SelectedValue);
            foreach (Course course in published)
            {
                if (levelId > 0 && course.LearnerLevelId != levelId)
                {
                    continue;
                }
                if (categoryId > 0 && course.CategoryId != categoryId)
                {
                    continue;
                }
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    string title = course.Title == null ? string.Empty : course.Title.ToLowerInvariant();
                    string shortDescription = course.ShortDescription == null ? string.Empty : course.ShortDescription.ToLowerInvariant();
                    if (title.IndexOf(keyword) < 0 && shortDescription.IndexOf(keyword) < 0)
                    {
                        continue;
                    }
                }

                string levelName = levelNames.ContainsKey(course.LearnerLevelId) ? levelNames[course.LearnerLevelId] : "General";

                CourseListItem item = new CourseListItem();
                item.Title = course.Title;
                item.Initials = GetInitials(course.Title);
            item.ThumbUrl = MediaFileHelper.ResolveClientUrl(course.Thumbnail);
                item.VisualCss = GetVisualCss(visualIndex);
                visualIndex++;
                item.LevelName = levelName;
                item.LevelCss = GetLevelCss(levelName);
                item.CategoryName = categoryNames.ContainsKey(course.CategoryId) ? categoryNames[course.CategoryId] : "General";
                item.ShortDescription = course.ShortDescription;
                item.LessonCount = SectionBLL.CountSections(course.CourseId);
                item.DurationHours = course.DurationHours;
                item.DetailsUrl = "~/Guest/CourseDetails.aspx?id=" + course.CourseId;
                items.Add(item);
            }

            pnlDynamic.Visible = true;
            if (items.Count == 0)
            {
                if (published.Count == 0)
                {
                    litNoResults.Text = "<div class='empty-state'><h3>Courses are coming soon.</h3><p>Published courses will appear here as soon as they are available.</p></div>";
                }
                else
                {
                    litNoResults.Text = "<div class='empty-state'><h3>No courses match your filters.</h3><p>Try a different search term or filter.</p></div>";
                }
            }
            else
            {
                litNoResults.Text = string.Empty;
            }
            rptCourses.DataSource = items;
            rptCourses.DataBind();
        }

        // Handles parse id.
        private static int ParseId(string value)
        {
            int id;
            if (int.TryParse(value, out id) && id > 0)
            {
                return id;
            }
            return 0;
        }

        // Gets initials.
        private static string GetInitials(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return "B";
            }
            string[] words = title.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 1)
            {
                return words[0].Substring(0, 1).ToUpperInvariant();
            }
            return (words[0].Substring(0, 1) + words[1].Substring(0, 1)).ToUpperInvariant();
        }

        // Gets visual css.
        private static string GetVisualCss(int index)
        {
            string[] visuals = new string[] { "course-visual navy", "course-visual blue", "course-visual gold", "course-visual green" };
            return visuals[index % visuals.Length];
        }

        // Gets the card visual: the uploaded thumbnail when there is one,
        // otherwise the coloured gradient with the course initials.
        protected string GetCourseVisual(object thumbUrl, object title, object initials)
        {
            return MediaFileHelper.BuildCourseVisual(thumbUrl as string, title as string, initials as string);
        }

        // Gets level css.
        private static string GetLevelCss(string levelName)
        {
            if (levelName == "Beginner")
            {
                return "badge badge-green";
            }
            if (levelName == "Advanced")
            {
                return "badge badge-gold";
            }
            if (levelName == "Intermediate")
            {
                return "badge badge-blue";
            }
            return "badge badge-gray";
        }

        private sealed class CourseListItem
        {
            public string Title { get; set; }
            public string Initials { get; set; }
            public string ThumbUrl { get; set; }
            public string VisualCss { get; set; }
            public string LevelName { get; set; }
            public string LevelCss { get; set; }
            public string CategoryName { get; set; }
            public string ShortDescription { get; set; }
            public int LessonCount { get; set; }
            public int DurationHours { get; set; }
            public string DetailsUrl { get; set; }

            public string LessonText
            {
                get { return LessonCount == 1 ? "Lesson" : "Lessons"; }
            }
            public string HourText
            {
                get { return DurationHours == 1 ? "Hour" : "Hours"; }
            }
        }
    }
}
