using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sre_lms_ass.models
{
    /// <summary>
    /// Represents a Course.
    /// Contains course information.
    /// </summary>
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseCode { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int? Credits { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public override string ToString()
        {
            return $"{CourseCode} - {Title}";
        }
    }
}
