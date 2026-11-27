using System;
using System.Collections.Generic;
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
    public partial class Certificates : Page
    {
        // Runs when the page first opens.
        protected void Page_Load(object sender, EventArgs e)
        {
            Page.Title = "BullEdge | My Certificates";

            // Require an authenticated Learner before allowing access
            // to learner-specific functionality.
            AuthHelper.RequireLearner();

            if (!IsPostBack)
            {
                LoadCertificates();
            }
        }

        // Gets d certificates.
        private void LoadCertificates()
        {
            // Certificates always belong to the authenticated learner.
            int? currentUserId = SessionHelper.CurrentUserId;
            if (!currentUserId.HasValue)
            {
                AuthHelper.RequireLogin();
                return;
            }

            List<CertificateRow> rows = new List<CertificateRow>();
            foreach (DbCertificate certificate in CertificateBLL.GetUserCertificates(currentUserId.Value))
            {
                Enrollment enrollment = EnrollmentDAL.GetEnrollmentById(certificate.EnrollmentId);
                if (enrollment == null)
                {
                    continue;
                }

                Course course = CourseDAL.GetCourseById(enrollment.CourseId);
                if (course == null)
                {
                    continue;
                }

                DateTime completed = enrollment.CompletedAt.HasValue ? enrollment.CompletedAt.Value : certificate.IssuedAt;

                CertificateRow row = new CertificateRow();
                row.CourseTitle = course.Title;
                row.Initials = GetInitials(course.Title);
                row.CertificateNumber = certificate.CertificateCode;
                row.CompletedDate = completed.ToString("MMMM d, yyyy");
                row.CertificateUrl = "~/Learner/Certificate.aspx?id=" + certificate.CertificateId;
                rows.Add(row);
            }

            if (rows.Count == 0)
            {
                pnlEmpty.Visible = true;
                return;
            }

            pnlList.Visible = true;
            rptCertificates.DataSource = rows;
            rptCertificates.DataBind();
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

        private sealed class CertificateRow
        {
            public string CourseTitle { get; set; }
            public string Initials { get; set; }
            public string CertificateNumber { get; set; }
            public string CompletedDate { get; set; }
            public string CertificateUrl { get; set; }
        }
    }
}
