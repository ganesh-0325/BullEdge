using System;
using System.Web.UI;
using BullEdge.BLL;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Code behind this page: handles clicks and shows results (no SQL here).
// Simple guide: this file is part of BullEdge LMS.
using DbCertificate = BullEdge.Models.Certificate;

namespace BullEdge.Learner
{
    public partial class Certificate : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | Certificate";

            // Require an authenticated Learner before allowing access
            // to learner-specific functionality.
            AuthHelper.RequireLearner();

            if (!IsPostBack)
            {
                LoadCertificate();
            }
        }

        // Gets d certificate.
        private void LoadCertificate()
        {
            int certificateId;
            if (!int.TryParse(Request.QueryString["id"], out certificateId))
            {
                Response.Redirect("~/Learner/Certificates.aspx", true);
                return;
            }

            int? currentUserId = SessionHelper.CurrentUserId;
            if (!currentUserId.HasValue)
            {
                AuthHelper.RequireLogin();
                return;
            }

            // Ownership: the certificate must belong to an enrollment owned
            // by the authenticated learner. Anything else is denied.
            DbCertificate certificate = CertificateDAL.GetCertificateById(certificateId);
            if (certificate == null)
            {
                Response.Redirect("~/Learner/Certificates.aspx", true);
                return;
            }

            Enrollment enrollment = EnrollmentDAL.GetEnrollmentById(certificate.EnrollmentId);
            if (enrollment == null || enrollment.UserId != currentUserId.Value)
            {
                Response.Redirect("~/Error/AccessDenied.aspx", true);
                return;
            }

            User user = UserDAL.GetUserById(enrollment.UserId);
            Course course = CourseDAL.GetCourseById(enrollment.CourseId);
            if (user == null || course == null)
            {
                Response.Redirect("~/Learner/Certificates.aspx", true);
                return;
            }

            // Every value below comes from the database, never the browser.
            litLearnerName.Text = user.FullName;
            litCourseTitle.Text = course.Title;
            litCertNumber.Text = certificate.CertificateCode;

            DateTime completed = enrollment.CompletedAt.HasValue ? enrollment.CompletedAt.Value : certificate.IssuedAt;
            litCompletionDate.Text = completed.ToString("MMMM d, yyyy");
        }
    }
}
