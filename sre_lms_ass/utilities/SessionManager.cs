using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sre_lms_ass.utilities
{
    public static class SessionManager
    {
        public static int TeacherId { get; set; }
        public static string TeacherName { get; set; }
        public static bool IsLoggedIn => TeacherId > 0;

        public static void Clear()
        {
            TeacherId = 0;
            TeacherName = null;
        }
    }

}
