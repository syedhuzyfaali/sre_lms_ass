using sre_lms_ass.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sre_lms_ass.businesslogic.Services
{
    // =====================================================
    // VALIDATION SERVICE
    // =====================================================

    /// <summary>
    /// Centralized validation service.
    /// All input validation rules go here.
    /// Used by services and forms for consistent validation.
    /// </summary>
    public class ValidationService
    {
        /// <summary>
        /// Validate username format.
        /// Rules: 3-50 characters, alphanumeric + underscore
        /// </summary>
        public bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            if (username.Length < 3 || username.Length > 50)
                return false;

            return System.Text.RegularExpressions.Regex.IsMatch(
                username,
                @"^[a-zA-Z0-9_]{3,50}$"
            );
        }

        /// <summary>
        /// Validate password strength.
        /// Minimum: 6 characters
        /// (In production: require uppercase, lowercase, numbers, special chars)
        /// </summary>
        public bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            return password.Length >= 6;
        }

        /// <summary>
        /// Validate semester format.
        /// Format: "Fall 2025", "Spring 2026", etc.
        /// </summary>
        public bool IsValidSemester(string semester)
        {
            if (string.IsNullOrWhiteSpace(semester))
                return false;

            var parts = semester.Split(' ');
            if (parts.Length != 2)
                return false;

            var validSeasons = new[] { "Fall", "Spring", "Summer", "Winter" };
            if (!validSeasons.Contains(parts[0]))
                return false;

            if (!int.TryParse(parts[1], out var year) || year < 2020 || year > 2099)
                return false;

            return true;
        }

        /// <summary>
        /// Validate course code format.
        /// Example: "MATH101", "CS201"
        /// </summary>
        public bool IsValidCourseCode(string courseCode)
        {
            if (string.IsNullOrWhiteSpace(courseCode))
                return false;

            if (courseCode.Length < 2 || courseCode.Length > 20)
                return false;

            return System.Text.RegularExpressions.Regex.IsMatch(
                courseCode,
                @"^[A-Z0-9]{2,20}$"
            );
        }

        /// <summary>
        /// Validate assignment request.
        /// Checks if teacher can be assigned to offering.
        /// </summary>
        public (bool IsValid, string ErrorMessage) ValidateAssignmentRequest(
            CourseOffering offering,
            Teacher teacher)
        {
            if (offering == null)
                return (false, "Offering is null");

            if (teacher == null)
                return (false, "Teacher is null");

            if (!teacher.IsActive)
                return (false, "Teacher is not active");

            if (offering.Status == "Cancelled")
                return (false, "Offering is cancelled");

            return (true, null);
        }
    }
}
