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
    /// Data Access Layer for CourseOffering entity.
    /// This is the most complex DAL because it handles:
    /// - Querying offerings
    /// - Filtering by course, semester, teacher
    /// - Assigning teachers to offerings
    /// </summary>
    public class CourseOfferingDataAccessLayer
    {
        private readonly DatabaseConnection _dbConnection;

        public CourseOfferingDataAccessLayer(DatabaseConnection dbConnection)
        {
            _dbConnection = dbConnection ?? throw new ArgumentNullException(nameof(dbConnection));
        }

        /// <summary>
        /// Get offering by ID.
        /// Includes course information for display.
        /// 
        /// SQL: SELECT co.*, c.CourseCode, c.Title, t.FullName
        ///      FROM CourseOffering co
        ///      INNER JOIN Course c ON co.CourseId = c.CourseId
        ///      LEFT JOIN Teacher t ON co.TeacherId = t.TeacherId
        ///      WHERE co.OfferingId = @OfferingId
        /// </summary>
        public CourseOffering GetOfferingById(int offeringId)
        {
            if (offeringId <= 0)
                throw new ArgumentException("Offering ID must be greater than 0", nameof(offeringId));

            string sql = @"
                SELECT 
                    co.OfferingId, co.CourseId, co.Semester, co.Section, co.TeacherId,
                    co.Capacity, co.Schedule, co.StartDate, co.EndDate, co.Status,
                    co.CreatedAt, co.UpdatedAt, co.AssignedOn,
                    c.CourseCode, c.Title AS CourseTitle,
                    ISNULL(t.FullName, '') AS TeacherName
                FROM CourseOffering co
                INNER JOIN Course c ON co.CourseId = c.CourseId
                LEFT JOIN Teacher t ON co.TeacherId = t.TeacherId
                WHERE co.OfferingId = @OfferingId";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@OfferingId", SqlDbType.Int) { Value = offeringId }
            };

            try
            {
                DataTable result = _dbConnection.ExecuteQuery(sql, parameters);
                if (result.Rows.Count == 0)
                    return null;

                return MapDataRowToCourseOffering(result.Rows[0]);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetOfferingById: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Get offerings for a specific course and semester.
        /// Called when teacher selects a course.
        /// 
        /// SQL: SELECT ... FROM CourseOffering
        ///      WHERE CourseId = @CourseId AND Semester = @Semester
        ///      ORDER BY Section
        /// </summary>
        public List<CourseOffering> GetOfferingsByCourseAndSemester(int courseId, string semester)
        {
            if (courseId <= 0)
                throw new ArgumentException("Course ID must be greater than 0", nameof(courseId));

            if (string.IsNullOrWhiteSpace(semester))
                throw new ArgumentException("Semester cannot be empty", nameof(semester));

            string sql = @"
                SELECT 
                    co.OfferingId, co.CourseId, co.Semester, co.Section, co.TeacherId,
                    co.Capacity, co.Schedule, co.StartDate, co.EndDate, co.Status,
                    co.CreatedAt, co.UpdatedAt, co.AssignedOn,
                    c.CourseCode, c.Title AS CourseTitle,
                    ISNULL(t.FullName, '') AS TeacherName
                FROM CourseOffering co
                INNER JOIN Course c ON co.CourseId = c.CourseId
                LEFT JOIN Teacher t ON co.TeacherId = t.TeacherId
                WHERE co.CourseId = @CourseId AND co.Semester = @Semester
                ORDER BY co.Section";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@CourseId", SqlDbType.Int) { Value = courseId },
                new SqlParameter("@Semester", SqlDbType.NVarChar, 20) { Value = semester }
            };

            try
            {
                DataTable result = _dbConnection.ExecuteQuery(sql, parameters);
                List<CourseOffering> offerings = new List<CourseOffering>();

                foreach (DataRow row in result.Rows)
                {
                    offerings.Add(MapDataRowToCourseOffering(row));
                }

                return offerings;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetOfferingsByCourseAndSemester: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Get all offerings assigned to a specific teacher in a semester.
        /// Shows teacher's schedule.
        /// 
        /// SQL: SELECT ... FROM CourseOffering
        ///      WHERE TeacherId = @TeacherId AND Semester = @Semester
        /// </summary>
        public List<CourseOffering> GetOfferingsByTeacherAndSemester(int teacherId, string semester)
        {
            if (teacherId <= 0)
                throw new ArgumentException("Teacher ID must be greater than 0", nameof(teacherId));

            if (string.IsNullOrWhiteSpace(semester))
                throw new ArgumentException("Semester cannot be empty", nameof(semester));

            string sql = @"
                SELECT 
                    co.OfferingId, co.CourseId, co.Semester, co.Section, co.TeacherId,
                    co.Capacity, co.Schedule, co.StartDate, co.EndDate, co.Status,
                    co.CreatedAt, co.UpdatedAt, co.AssignedOn,
                    c.CourseCode, c.Title AS CourseTitle,
                    ISNULL(t.FullName, '') AS TeacherName
                FROM CourseOffering co
                INNER JOIN Course c ON co.CourseId = c.CourseId
                LEFT JOIN Teacher t ON co.TeacherId = t.TeacherId
                WHERE co.TeacherId = @TeacherId AND co.Semester = @Semester
                ORDER BY c.CourseCode, co.Section";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@TeacherId", SqlDbType.Int) { Value = teacherId },
                new SqlParameter("@Semester", SqlDbType.NVarChar, 20) { Value = semester }
            };

            try
            {
                DataTable result = _dbConnection.ExecuteQuery(sql, parameters);
                List<CourseOffering> offerings = new List<CourseOffering>();

                foreach (DataRow row in result.Rows)
                {
                    offerings.Add(MapDataRowToCourseOffering(row));
                }

                return offerings;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetOfferingsByTeacherAndSemester: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Get all available semesters (distinct semesters from CourseOffering).
        /// Used to populate semester dropdown.
        /// 
        /// SQL: SELECT DISTINCT Semester FROM CourseOffering ORDER BY Semester DESC
        /// </summary>
        public List<string> GetAvailableSemesters()
        {
            string sql = @"
                SELECT DISTINCT Semester
                FROM CourseOffering
                ORDER BY Semester DESC";

            try
            {
                DataTable result = _dbConnection.ExecuteQuery(sql);
                List<string> semesters = new List<string>();

                foreach (DataRow row in result.Rows)
                {
                    semesters.Add(row["Semester"].ToString());
                }

                return semesters;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetAvailableSemesters: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Assign a teacher to a course offering.
        /// Updates the CourseOffering record in database.
        /// 
        /// SQL: UPDATE CourseOffering
        ///      SET TeacherId = @TeacherId, Status = 'Assigned', AssignedOn = @AssignedOn, UpdatedAt = @UpdatedAt
        ///      WHERE OfferingId = @OfferingId
        /// </summary>
        public bool AssignTeacherToOffering(int offeringId, int teacherId)
        {
            if (offeringId <= 0)
                throw new ArgumentException("Offering ID must be greater than 0", nameof(offeringId));

            if (teacherId <= 0)
                throw new ArgumentException("Teacher ID must be greater than 0", nameof(teacherId));

            string sql = @"
                UPDATE CourseOffering
                SET 
                    TeacherId = @TeacherId,
                    Status = 'Assigned',
                    AssignedOn = @AssignedOn,
                    UpdatedAt = @UpdatedAt
                WHERE OfferingId = @OfferingId";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@OfferingId", SqlDbType.Int) { Value = offeringId },
                new SqlParameter("@TeacherId", SqlDbType.Int) { Value = teacherId },
                new SqlParameter("@AssignedOn", SqlDbType.DateTime) { Value = DateTime.UtcNow },
                new SqlParameter("@UpdatedAt", SqlDbType.DateTime) { Value = DateTime.UtcNow }
            };

            try
            {
                int rowsAffected = _dbConnection.ExecuteNonQuery(sql, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in AssignTeacherToOffering: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Unassign a teacher from an offering.
        /// Sets TeacherId to NULL and Status to 'Unassigned'.
        /// 
        /// SQL: UPDATE CourseOffering
        ///      SET TeacherId = NULL, Status = 'Unassigned', AssignedOn = NULL, UpdatedAt = @UpdatedAt
        ///      WHERE OfferingId = @OfferingId
        /// </summary>
        public bool UnassignTeacherFromOffering(int offeringId)
        {
            if (offeringId <= 0)
                throw new ArgumentException("Offering ID must be greater than 0", nameof(offeringId));

            string sql = @"
                UPDATE CourseOffering
                SET 
                    TeacherId = NULL,
                    Status = 'Unassigned',
                    AssignedOn = NULL,
                    UpdatedAt = @UpdatedAt
                WHERE OfferingId = @OfferingId";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@UpdatedAt", SqlDbType.DateTime) { Value = DateTime.UtcNow }
            };

            try
            {
                int rowsAffected = _dbConnection.ExecuteNonQuery(sql, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in UnassignTeacherFromOffering: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Helper method: Convert DataRow to CourseOffering object.
        /// Maps all columns including joined course and teacher data.
        /// </summary>
        private CourseOffering MapDataRowToCourseOffering(DataRow row)
        {
            return new CourseOffering
            {
                OfferingId = Convert.ToInt32(row["OfferingId"]),
                CourseId = Convert.ToInt32(row["CourseId"]),
                Semester = row["Semester"].ToString(),
                Section = row["Section"] != DBNull.Value ? row["Section"].ToString() : null,
                TeacherId = row["TeacherId"] != DBNull.Value ? Convert.ToInt32(row["TeacherId"]) : (int?)null,
                Capacity = row["Capacity"] != DBNull.Value ? Convert.ToInt32(row["Capacity"]) : (int?)null,
                Schedule = row["Schedule"] != DBNull.Value ? row["Schedule"].ToString() : null,
                StartDate = row["StartDate"] != DBNull.Value ? Convert.ToDateTime(row["StartDate"]) : (DateTime?)null,
                EndDate = row["EndDate"] != DBNull.Value ? Convert.ToDateTime(row["EndDate"]) : (DateTime?)null,
                Status = row["Status"].ToString(),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                UpdatedAt = Convert.ToDateTime(row["UpdatedAt"]),
                AssignedOn = row["AssignedOn"] != DBNull.Value ? Convert.ToDateTime(row["AssignedOn"]) : (DateTime?)null,
                CourseCode = row["CourseCode"].ToString(),
                CourseTitle = row["CourseTitle"].ToString(),
                TeacherName = row["TeacherName"].ToString()
            };
        }
    }
}

