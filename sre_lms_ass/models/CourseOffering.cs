using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sre_lms_ass.models
{
    /// <summary>
    /// Represents a CourseOffering.
    /// A specific instance of a course in a specific semester.
    /// Example: MATH101 Fall 2025 Section A
    /// </summary>
    public class CourseOffering
    {
        public int OfferingId { get; set; }
        public int CourseId { get; set; }
        public string Semester { get; set; }
        public string Section { get; set; }
        public int? TeacherId { get; set; }
        public int? Capacity { get; set; }
        public string Schedule { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; } // "Unassigned", "Assigned", "Cancelled"
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? AssignedOn { get; set; }

        // For display purposes (not from database, set by application)
        public string CourseCode { get; set; }
        public string CourseTitle { get; set; }
        public string TeacherName { get; set; }

        public override string ToString()
        {
            return $"{CourseCode} - Section {Section} ({Semester})";
        }
    }
}


