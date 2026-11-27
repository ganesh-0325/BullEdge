using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using BullEdge.BLL;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Part of the BullEdge project.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge
{
    public partial class Default : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            // Intelligent Start Learning Free: guests register,
            // learners and admins go to their dashboards.
            if (AuthHelper.IsAdmin())
            {
                hypStartLearning.NavigateUrl = "~/Admin/Dashboard.aspx";
                hypStartLearningCta.NavigateUrl = "~/Admin/Dashboard.aspx";
            }
            else if (AuthHelper.IsLearner())
            {
                hypStartLearning.NavigateUrl = "~/Learner/Dashboard.aspx";
                hypStartLearningCta.NavigateUrl = "~/Learner/Dashboard.aspx";
            }
            else
            {
                hypStartLearning.NavigateUrl = "~/Account/Register.aspx";
                hypStartLearningCta.NavigateUrl = "~/Account/Register.aspx";
            }

            if (!IsPostBack)
            {
                BindFeaturedCourses();
            }
        }

        // Featured courses come from the database, same list as Guest/Courses.aspx.
        private void BindFeaturedCourses()
        {
            List<FeaturedCourseItem> items = new List<FeaturedCourseItem>();

            try
            {
                List<Course> published = CourseBLL.GetPublishedCourses();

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

                int visualIndex = 0;
                foreach (Course course in published)
                {
                    if (items.Count >= 3)
                    {
                        break;
                    }

                    string levelName = levelNames.ContainsKey(course.LearnerLevelId) ? levelNames[course.LearnerLevelId] : "General";

                    FeaturedCourseItem item = new FeaturedCourseItem();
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
            }
            catch
            {
                items = new List<FeaturedCourseItem>();
            }

            if (items.Count == 0)
            {
                pnlFeatured.Visible = false;
                litFeaturedEmpty.Text = "<div class='empty-state'><h3>Courses are coming soon.</h3><p>Published courses will appear here as soon as they are available.</p></div>";
                return;
            }

            rptFeatured.DataSource = items;
            rptFeatured.DataBind();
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

        private sealed class FeaturedCourseItem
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
