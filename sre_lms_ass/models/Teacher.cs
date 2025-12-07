using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sre_lms_ass.models
{
    /// <summary>
    /// Represents a Teacher.
    /// Contains teacher information from database.
    /// No database logic - just data holding.
    /// </summary>
    public class Teacher
    {
        public int TeacherId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public override string ToString()
        {
            return $"{FullName} ({Username})";
        }
    }
}
