using System;
using System.Collections.Generic;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Admin
{
    public partial class EnrollmentDetails : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Enrollment Details";
            AuthHelper.RequireAdmin();

            if (!IsPostBack)
            {
                LoadEnrollment();
            }
        }

        // Gets d enrollment.
        private void LoadEnrollment()
        {
            int enrollmentId;
            if (!int.TryParse(Request.QueryString["enrollmentId"], out enrollmentId) || enrollmentId <= 0)
            {
                ShowNotFound();
                return;
            }

            EnrollmentAdminRow row = EnrollmentBLL.GetEnrollmentRow(enrollmentId);
            if (row == null)
            {
                ShowNotFound();
                return;
            }

            User learner = UserBLL.GetUserById(row.UserId);
            Course course = CourseBLL.GetCourseForAdmin(row.CourseId);
            if (learner == null || course == null)
            {
                ShowNotFound();
                return;
            }

            pnlDetails.Visible = true;
            lnkLearner.NavigateUrl = "~/Admin/UserDetails.aspx?userId=" + row.UserId;

            litLearner.Text = row.LearnerName + " (" + row.LearnerEmail + ")";
            litCourse.Text = row.CourseTitle;
            litEnrolled.Text = row.EnrolledAt.ToString("MMMM d, yyyy");
            litProgress.Text = row.ProgressPercent + "%";
            litSections.Text = row.CompletedSections + " / " + row.TotalSections + " completed";

            if (row.Status == "Completed")
            {
                litStatus.Text = "<span class='badge badge-green'>Completed</span>";
            }
            else if (row.Status == "In Progress")
            {
                litStatus.Text = "<span class='badge badge-blue'>In Progress</span>";
            }
            else
            {
                litStatus.Text = "<span class='badge badge-gray'>Not Started</span>";
            }

            LoadQuizSummary(row);
            LoadCertificate(row);
        }

        // Gets d quiz summary.
        private void LoadQuizSummary(EnrollmentAdminRow row)
        {
            int quizTotal = 0;
            int quizDone = 0;
            foreach (Section section in SectionBLL.GetAllSectionsByCourse(row.CourseId))
            {
                Quiz quiz = QuizBLL.GetSectionQuizAnyStatus(section.SectionId);
                if (quiz == null)
                {
                    continue;
                }
                quizTotal++;
                QuizResult best = QuizResultBLL.GetBestQuizResult(row.UserId, quiz.QuizId);
                if (best != null)
                {
                    quizDone++;
                }
            }
            litSectionQuizzes.Text = quizDone + " / " + quizTotal;

            Quiz final = QuizBLL.GetFinalAssessmentByCourse(row.CourseId);
            if (final == null)
            {
                litFinal.Text = "No final assessment for this course.";
                return;
            }

            QuizResult finalBest = QuizResultBLL.GetBestQuizResult(row.UserId, final.QuizId);
            if (finalBest == null)
            {
                litFinal.Text = "Not Attempted";
                return;
            }

            int percent = finalBest.MaxScore == 0 ? 0 : (finalBest.Score * 100) / finalBest.MaxScore;
            litFinal.Text = (finalBest.IsPassed ? "Passed" : "Not Passed") + " - " + percent + "%";
        }

        // Gets d certificate.
        private void LoadCertificate(EnrollmentAdminRow row)
        {
            Certificate certificate = CertificateBLL.GetCertificateByUserAndCourse(row.UserId, row.CourseId);
            if (certificate == null)
            {
                litCertificate.Text = "Not Issued";
                litCertificateNo.Text = "-";
            }
            else
            {
                litCertificate.Text = "Issued";
                litCertificateNo.Text = certificate.CertificateCode;
            }

            if (row.CompletedAt.HasValue)
            {
                litCompletion.Text = row.CompletedAt.Value.ToString("MMMM d, yyyy");
            }
            else
            {
                litCompletion.Text = "-";
            }
        }

        // Handles show not found.
        private void ShowNotFound()
        {
            lblMessage.CssClass = "form-error";
            lblMessage.Text = "Enrollment not found.";
        }
    }
}
