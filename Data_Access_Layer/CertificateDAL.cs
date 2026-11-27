using System.Collections.Generic;
using System.Data.SqlClient;
using BullEdge.Helpers;
using BullEdge.Models;

// BullEdge: Database code for certificate (reads and writes SQL Server safely).
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Data_Access_Layer
{
    public static class CertificateDAL
    {
        private const string CertificateColumns = "CertificateId, EnrollmentId, CertificateCode, IssuedAt";

        // Builds certificate.
        private static Certificate MapCertificate(SqlDataReader reader)
        {
            Certificate certificate = new Certificate();
            certificate.CertificateId = DbHelper.GetInt32(reader, "CertificateId");
            certificate.EnrollmentId = DbHelper.GetInt32(reader, "EnrollmentId");
            certificate.CertificateCode = DbHelper.GetString(reader, "CertificateCode");
            certificate.IssuedAt = DbHelper.GetDateTime(reader, "IssuedAt");
            return certificate;
        }

        // Handles certificate exists.
        public static bool CertificateExists(int enrollmentId)
        {
            return ExistsForEnrollment(enrollmentId);
        }

        // Checks exists for enrollment (yes/no answer).
        public static bool ExistsForEnrollment(int enrollmentId)
        {
            object result = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Certificates WHERE EnrollmentId = @EnrollmentId",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId));
            return System.Convert.ToInt32(result) > 0;
        }

        // Creates a new certificate.
        public static int GenerateCertificate(Certificate certificate)
        {
            object result = DbHelper.ExecuteScalar(
                "INSERT INTO Certificates (EnrollmentId, CertificateCode, IssuedAt) " +
                "VALUES (@EnrollmentId, @CertificateCode, GETUTCDATE()); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@EnrollmentId", certificate.EnrollmentId),
                DbHelper.MakeParam("@CertificateCode", certificate.CertificateCode));
            return System.Convert.ToInt32(result);
        }

        // Kept for existing callers.
        // Creates a new insert.
        public static int Insert(Certificate certificate)
        {
            return GenerateCertificate(certificate);
        }

        // Creates a new certificate.
        public static int GenerateCertificate(SqlConnection connection, SqlTransaction transaction, Certificate certificate)
        {
            object result = DbHelper.ExecuteScalar(connection, transaction,
                "INSERT INTO Certificates (EnrollmentId, CertificateCode, IssuedAt) " +
                "VALUES (@EnrollmentId, @CertificateCode, GETUTCDATE()); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.MakeParam("@EnrollmentId", certificate.EnrollmentId),
                DbHelper.MakeParam("@CertificateCode", certificate.CertificateCode));
            return System.Convert.ToInt32(result);
        }

        // Gets certificate by id.
        public static Certificate GetCertificateById(int certificateId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + CertificateColumns + " FROM Certificates WHERE CertificateId = @CertificateId",
                DbHelper.MakeParam("@CertificateId", certificateId)))
            {
                if (reader.Read())
                {
                    return MapCertificate(reader);
                }
                return null;
            }
        }

        // Gets certificate by enrollment.
        public static Certificate GetCertificateByEnrollment(int enrollmentId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + CertificateColumns + " FROM Certificates WHERE EnrollmentId = @EnrollmentId",
                DbHelper.MakeParam("@EnrollmentId", enrollmentId)))
            {
                if (reader.Read())
                {
                    return MapCertificate(reader);
                }
                return null;
            }
        }

        // Kept for existing callers.
        // Gets by enrollment.
        public static Certificate GetByEnrollment(int enrollmentId)
        {
            return GetCertificateByEnrollment(enrollmentId);
        }

        // Gets certificate by user and course.
        public static Certificate GetCertificateByUserAndCourse(int userId, int courseId)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT C." + CertificateColumns.Replace(", ", ", C.") + " FROM Certificates C " +
                "INNER JOIN Enrollments E ON C.EnrollmentId = E.EnrollmentId " +
                "WHERE E.UserId = @UserId AND E.CourseId = @CourseId",
                DbHelper.MakeParam("@UserId", userId),
                DbHelper.MakeParam("@CourseId", courseId)))
            {
                if (reader.Read())
                {
                    return MapCertificate(reader);
                }
                return null;
            }
        }

        // Gets user certificates.
        public static List<Certificate> GetUserCertificates(int userId)
        {
            List<Certificate> certificates = new List<Certificate>();
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT C." + CertificateColumns.Replace(", ", ", C.") + " FROM Certificates C " +
                "INNER JOIN Enrollments E ON C.EnrollmentId = E.EnrollmentId " +
                "WHERE E.UserId = @UserId ORDER BY C.IssuedAt DESC",
                DbHelper.MakeParam("@UserId", userId)))
            {
                while (reader.Read())
                {
                    certificates.Add(MapCertificate(reader));
                }
            }
            return certificates;
        }

        // Gets certificate by code.
        public static Certificate GetCertificateByCode(string certificateCode)
        {
            using (SqlDataReader reader = DbHelper.ExecuteReader(
                "SELECT " + CertificateColumns + " FROM Certificates WHERE CertificateCode = @CertificateCode",
                DbHelper.MakeParam("@CertificateCode", certificateCode)))
            {
                if (reader.Read())
                {
                    return MapCertificate(reader);
                }
                return null;
            }
        }

        // Kept for existing callers.
        // Gets by code.
        public static Certificate GetByCode(string certificateCode)
        {
            return GetCertificateByCode(certificateCode);
        }
    }
}
