using sre_lms_ass.models;
using sre_lms_ass.dataaccess;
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
        /// Data Access Layer for Teacher entity.
        /// ALL database operations for teachers go through this class.
        /// 
        /// KEY PRINCIPLE: Parameterized queries to prevent SQL injection.
        /// NEVER concatenate user input into SQL strings.
        /// 
        /// Pattern for every method:
        /// 1. Create SQL command with parameters (@ParameterName)
        /// 2. Add parameter values
        /// 3. Execute query
        /// 4. Convert DataRow to Teacher object
        /// 5. Return Teacher object
        /// </summary>
        public class TeacherDataAccessLayer
        {
            private readonly DatabaseConnection _dbConnection;

            public TeacherDataAccessLayer(DatabaseConnection dbConnection)
            {
                _dbConnection = dbConnection ?? throw new ArgumentNullException(nameof(dbConnection));
            }

            /// <summary>
            /// Get teacher by ID.
            /// 
            /// SQL: SELECT * FROM Teacher WHERE TeacherId = @TeacherId
            /// 
            /// Returns: Teacher object or null if not found
            /// </summary>
            public Teacher GetTeacherById(int teacherId)
            {
                if (teacherId <= 0)
                    throw new ArgumentException("Teacher ID must be greater than 0", nameof(teacherId));

                string sql = @"
                SELECT TeacherId, Username, PasswordHash, FullName, Email, IsActive, CreatedAt, UpdatedAt
                FROM Teacher
                WHERE TeacherId = @TeacherId";

                SqlParameter[] parameters = new[]
                {
                new SqlParameter("@TeacherId", SqlDbType.Int) { Value = teacherId }
            };

                try
                {
                    DataTable result = _dbConnection.ExecuteQuery(sql, parameters);

                    if (result.Rows.Count == 0)
                        return null;

                    return MapDataRowToTeacher(result.Rows[0]);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error in GetTeacherById: {ex.Message}");
                    throw;
                }
            }

            /// <summary>
            /// Get teacher by username.
            /// Used during login: find teacher by username, then verify password.
            /// 
            /// SQL: SELECT * FROM Teacher WHERE Username = @Username
            /// 
            /// Returns: Teacher object or null if not found
            /// </summary>
            public Teacher GetTeacherByUsername(string username)
            {
                if (string.IsNullOrWhiteSpace(username))
                    throw new ArgumentException("Username cannot be empty", nameof(username));

                string sql = @"
                SELECT ProfessorId, Username, PasswordHash, FullName, Email, IsActive, CreatedAt, UpdatedAt
                FROM Professor
                WHERE Username = @Username";

                SqlParameter[] parameters = new[]
                {
                new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username }
            };

                try
                {
                    DataTable result = _dbConnection.ExecuteQuery(sql, parameters);

                    if (result.Rows.Count == 0)
                        return null;

                    return MapDataRowToTeacher(result.Rows[0]);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error in GetTeacherByUsername: {ex.Message}");
                    throw;
                }
            }

            /// <summary>
            /// Get all active teachers.
            /// 
            /// SQL: SELECT * FROM Teacher WHERE IsActive = 1 ORDER BY FullName
            /// 
            /// Returns: List of Teacher objects
            /// </summary>
            public List<Teacher> GetAllActiveTeachers()
            {
                string sql = @"
                SELECT ProfessorId, Username, PasswordHash, FullName, Email, IsActive, CreatedAt, UpdatedAt
                FROM Professor
                WHERE IsActive = 1
                ORDER BY FullName";

                try
                {
                    DataTable result = _dbConnection.ExecuteQuery(sql);
                    List<Teacher> teachers = new List<Teacher>();

                    foreach (DataRow row in result.Rows)
                    {
                        teachers.Add(MapDataRowToTeacher(row));
                    }

                    return teachers;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error in GetAllActiveTeachers: {ex.Message}");
                    throw;
                }
            }

            /// <summary>
            /// Update teacher record in database.
            /// 
            /// SQL: UPDATE Teacher SET ... WHERE TeacherId = @TeacherId
            /// 
            /// Returns: number of rows affected (should be 1 if successful)
            /// </summary>
            public bool UpdateTeacher(Teacher teacher)
            {
                if (teacher == null)
                    throw new ArgumentNullException(nameof(teacher));

                if (teacher.TeacherId <= 0)
                    throw new ArgumentException("Teacher ID must be greater than 0");

                string sql = @"
                UPDATE Professor
                SET 
                    FullName = @FullName,
                    Email = @Email,
                    IsActive = @IsActive,
                    UpdatedAt = @UpdatedAt
                WHERE ProfessorId = @ProfessorId";

                SqlParameter[] parameters = new[]
                {
                new SqlParameter("@ProfessorId", SqlDbType.Int) { Value = teacher.TeacherId },
                new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = teacher.FullName ?? (object)DBNull.Value },
                new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = teacher.Email ?? (object)DBNull.Value },
                new SqlParameter("@IsActive", SqlDbType.Bit) { Value = teacher.IsActive },
                new SqlParameter("@UpdatedAt", SqlDbType.DateTime) { Value = DateTime.UtcNow }
            };

                try
                {
                    int rowsAffected = _dbConnection.ExecuteNonQuery(sql, parameters);
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error in UpdateTeacher: {ex.Message}");
                    throw;
                }
            }

            /// <summary>
            /// Helper method: Convert DataRow to Teacher object.
            /// Maps database columns to Teacher properties.
            /// Called by every method that returns Teacher.
            /// </summary>
            private Teacher MapDataRowToTeacher(DataRow row)
            {
                return new Teacher
                {
                    TeacherId = Convert.ToInt32(row["ProfessorId"]),
                    Username = row["Username"].ToString(),
                    PasswordHash = row["PasswordHash"].ToString(),
                    FullName = row["FullName"].ToString(),
                    Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : null,
                    IsActive = Convert.ToBoolean(row["IsActive"]),
                    CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                    UpdatedAt = Convert.ToDateTime(row["UpdatedAt"])
                };
            }
        }

    }





