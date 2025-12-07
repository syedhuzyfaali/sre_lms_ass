using sre_lms_ass.models;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sre_lms_ass.dataaccess
{
    /// <summary>
    /// Data Access Layer for Course entity.
    /// Handles all database operations for courses.
    /// </summary>
    public class CourseDataAccessLayer
    {
        private readonly DatabaseConnection _dbConnection;

        public CourseDataAccessLayer(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection ?? throw new ArgumentNullException(nameof(dbConnection));
        }

        /// <summary>
        /// Get course by ID.
        /// 
        /// SQL: SELECT * FROM Course WHERE CourseId = @CourseId
        /// </summary>
        public Course GetCourseById(int courseId)
        {
            if (courseId <= 0)
                throw new ArgumentException("Course ID must be greater than 0", nameof(courseId));

            string sql = @"
                SELECT CourseId, CourseCode, Title, Description, Credits, IsActive, CreatedAt, UpdatedAt
                FROM Course
                WHERE CourseId = @CourseId";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@CourseId", SqlDbType.Int) { Value = courseId }
            };

            try
            {
                DataTable result = _dbConnection.ExecuteQuery(sql, parameters);
                if (result.Rows.Count == 0)
                    return null;

                return MapDataRowToCourse(result.Rows[0]);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetCourseById: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Get course by course code (e.g., "MATH101").
        /// 
        /// SQL: SELECT * FROM Course WHERE CourseCode = @CourseCode
        /// </summary>
        public Course GetCourseByCourseCode(string courseCode)
        {
            if (string.IsNullOrWhiteSpace(courseCode))
                throw new ArgumentException("Course code cannot be empty", nameof(courseCode));

            string sql = @"
                SELECT CourseId, CourseCode, Title, Description, Credits, IsActive, CreatedAt, UpdatedAt
                FROM Course
                WHERE CourseCode = @CourseCode";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@CourseCode", SqlDbType.NVarChar, 20) { Value = courseCode }
            };

            try
            {
                DataTable result = _dbConnection.ExecuteQuery(sql, parameters);
                if (result.Rows.Count == 0)
                    return null;

                return MapDataRowToCourse(result.Rows[0]);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetCourseByCourseCode: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Get all active courses.
        /// Used when displaying available courses to teacher.
        /// 
        /// SQL: SELECT * FROM Course WHERE IsActive = 1 ORDER BY CourseCode
        /// </summary>
        public List<Course> GetAllActiveCourses()
        {
            string sql = @"
                SELECT CourseId, CourseCode, Title, Description, Credits, IsActive, CreatedAt, UpdatedAt
                FROM Course
                WHERE IsActive = 1
                ORDER BY CourseCode";

            try
            {
                DataTable result = _dbConnection.ExecuteQuery(sql);
                List<Course> courses = new List<Course>();

                foreach (DataRow row in result.Rows)
                {
                    courses.Add(MapDataRowToCourse(row));
                }

                return courses;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetAllActiveCourses: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Helper method: Convert DataRow to Course object.
        /// </summary>
        private Course MapDataRowToCourse(DataRow row)
        {
            return new Course
            {
                CourseId = Convert.ToInt32(row["CourseId"]),
                CourseCode = row["CourseCode"].ToString(),
                Title = row["Title"].ToString(),
                Description = row["Description"] != DBNull.Value ? row["Description"].ToString() : null,
                Credits = row["Credits"] != DBNull.Value ? Convert.ToInt32(row["Credits"]) : (int?)null,
                IsActive = Convert.ToBoolean(row["IsActive"]),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                UpdatedAt = Convert.ToDateTime(row["UpdatedAt"])
            };
        }
    }
}

