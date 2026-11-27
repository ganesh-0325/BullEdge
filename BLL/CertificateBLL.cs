using System;
using System.Collections.Generic;
using BullEdge.Data_Access_Layer;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Issues certificates only after full completion.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.BLL
{
    public static class CertificateBLL
    {
        // Creates a new certificate.
        public static Certificate GenerateCertificate(int userId, int courseId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid user.");
            }

            if (courseId <= 0)
            {
                throw new ArgumentException("Invalid course.");
            }

            // Ownership: resolve the enrollment from the caller's user id.
            Enrollment enrollment = EnrollmentDAL.GetUserEnrollment(userId, courseId);
            if (enrollment == null)
            {
                throw new InvalidOperationException("You are not enrolled in this course.");
            }

            if (ProgressBLL.GetCompletionPercentage(userId, courseId) < 100)
            {
                throw new InvalidOperationException("Complete all sections before receiving a certificate.");
            }

            if (!HasPassedFinalAssessment(enrollment.EnrollmentId, courseId))
            {
                throw new InvalidOperationException("Pass the final assessment before receiving a certificate.");
            }

            Certificate existing = CertificateDAL.GetCertificateByEnrollment(enrollment.EnrollmentId);
            if (existing != null)
            {
                return existing;
            }

            Certificate certificate = new Certificate();
            certificate.EnrollmentId = enrollment.EnrollmentId;
            certificate.CertificateCode = GenerateCode();

            int certificateId = 0;
            DbHelper.ExecuteInTransaction(delegate(System.Data.SqlClient.SqlConnection connection, System.Data.SqlClient.SqlTransaction transaction)
            {
                certificateId = CertificateDAL.GenerateCertificate(connection, transaction, certificate);
                EnrollmentDAL.MarkEnrollmentCompleted(connection, transaction, enrollment.EnrollmentId);
            });
            certificate.CertificateId = certificateId;

            return certificate;
        }

        // Kept for existing callers.
        // Creates a new certificate.
        public static Certificate IssueCertificate(int enrollmentId)
        {
            Enrollment enrollment = EnrollmentDAL.GetEnrollmentById(enrollmentId);
            if (enrollment == null)
            {
                throw new InvalidOperationException("Enrollment not found.");
            }
            return GenerateCertificate(enrollment.UserId, enrollment.CourseId);
        }

        // Gets certificate by id.
        public static Certificate GetCertificateById(int certificateId)
        {
            if (certificateId <= 0)
            {
                return null;
            }
            return CertificateDAL.GetCertificateById(certificateId);
        }

        // Gets certificate by user and course.
        public static Certificate GetCertificateByUserAndCourse(int userId, int courseId)
        {
            if (userId <= 0 || courseId <= 0)
            {
                return null;
            }
            return CertificateDAL.GetCertificateByUserAndCourse(userId, courseId);
        }

        // Gets user certificates.
        public static List<Certificate> GetUserCertificates(int userId)
        {
            if (userId <= 0)
            {
                return new List<Certificate>();
            }
            return CertificateDAL.GetUserCertificates(userId);
        }

        // Handles certificate exists.
        public static bool CertificateExists(int enrollmentId)
        {
            if (enrollmentId <= 0)
            {
                return false;
            }
            return CertificateDAL.CertificateExists(enrollmentId);
        }

        // Makes sure code is valid.
        public static Certificate ValidateCode(string certificateCode)
        {
            string code = certificateCode == null ? string.Empty : certificateCode.Trim();
            if (string.IsNullOrWhiteSpace(code))
            {
                return null;
            }
            return CertificateDAL.GetCertificateByCode(code);
        }

        // Checks has passed final assessment (yes/no answer).
        private static bool HasPassedFinalAssessment(int enrollmentId, int courseId)
        {
            List<Section> sections = SectionDAL.GetSectionsByCourse(courseId);
            bool hasQuiz = false;
            foreach (Section section in sections)
            {
                Quiz quiz = QuizDAL.GetQuizBySection(section.SectionId);
                if (quiz == null)
                {
                    continue;
                }
                hasQuiz = true;
                QuizResult best = QuizResultDAL.GetBestResultForEnrollment(enrollmentId, quiz.QuizId);
                if (best == null || !best.IsPassed)
                {
                    return false;
                }
            }
            return hasQuiz;
        }

        // Creates a new code.
        private static string GenerateCode()
        {
            return "BE-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();
        }
    }
}
