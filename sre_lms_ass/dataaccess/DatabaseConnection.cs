using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace sre_lms_ass.dataaccess
{
    public class DatabaseConnection
    {
        private readonly string _connectionString;

        /// <summary>
        /// Constructor - reads connection string from app.config
        /// </summary>
        public DatabaseConnection()
        {
            // Get connection string from App.config
            _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString;

            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found in app.config"
                );
            }
        }

        /// <summary>
        /// Gets a new SQL Server connection.
        /// Connection is closed initially - caller must open it.
        /// 
        /// IMPORTANT: ADO.NET automatically pools connections.
        /// This is efficient because connections are reused from pool.
        /// </summary>
        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Gets the connection string (for debugging/logging).
        /// </summary>
        public string GetConnectionString()
        {
            return _connectionString;
        }

        /// <summary>
        /// Execute a non-query SQL command (INSERT, UPDATE, DELETE).
        /// Returns number of rows affected.
        /// Handles opening/closing connection automatically.
        /// </summary>
        public int ExecuteNonQuery(string commandText, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(commandText, connection))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        connection.Open();
                        return command.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Database error: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Execute a query and return a DataTable.
        /// DataTable contains all rows and columns from query result.
        /// Handles opening/closing connection automatically.
        /// </summary>
        public DataTable ExecuteQuery(string commandText, params SqlParameter[] parameters)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(commandText, connection))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                    catch (SqlException ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Database error: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Execute a query and return a single value (scalar).
        /// Example: SELECT COUNT(*) or SELECT TOP 1 ColumnName
        /// Returns null if no result.
        /// </summary>
        public object ExecuteScalar(string commandText, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = GetConnection())
            {
                using (SqlCommand command = new SqlCommand(commandText, connection))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        connection.Open();
                        return command.ExecuteScalar();
                    }
                    catch (SqlException ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Database error: {ex.Message}");
                        throw;
                    }
                }
            }
        }
    }
}



