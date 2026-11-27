using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

// BullEdge: Central helper: every database call in the project goes through here.
// Simple guide: this file is part of BullEdge LMS.

namespace BullEdge.Helpers
{
    /// <summary>
    /// Central ADO.NET helper. All database access goes through here.
    /// Connection string is read from Web.config (BullEdgeConnection).
    /// Every query must use SqlParameter values; never concatenate input into SQL.
    /// </summary>
    public static class DbHelper
    {
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["BullEdgeConnection"];
                if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                {
                    throw new InvalidOperationException("Connection string 'BullEdgeConnection' is not configured in Web.config.");
                }
                return settings.ConnectionString;
            }
        }

        // Gets connection.
        public static SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        // Builds param.
        public static SqlParameter MakeParam(string name, object value)
        {
            return new SqlParameter(name, value == null ? DBNull.Value : value);
        }

        // Builds param.
        public static SqlParameter MakeParam(string name, SqlDbType dbType, object value)
        {
            SqlParameter parameter = new SqlParameter(name, dbType);
            parameter.Value = value == null ? DBNull.Value : value;
            return parameter;
        }

        // Creates a new parameters.
        private static void AddParameters(SqlCommand command, SqlParameter[] parameters)
        {
            if (parameters != null)
            {
                for (int i = 0; i < parameters.Length; i++)
                {
                    command.Parameters.Add(parameters[i]);
                }
            }
        }

        // Handles execute non query.
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    return ExecuteNonQuery(connection, null, sql, parameters);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("A database error occurred. Please try again later.", ex);
            }
        }

        // Handles execute non query.
        public static int ExecuteNonQuery(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                AddParameters(command, parameters);
                return command.ExecuteNonQuery();
            }
        }

        // Handles execute scalar.
        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    return ExecuteScalar(connection, null, sql, parameters);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("A database error occurred. Please try again later.", ex);
            }
        }

        // Handles execute scalar.
        public static object ExecuteScalar(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                AddParameters(command, parameters);
                return command.ExecuteScalar();
            }
        }

        /// <summary>
        /// Returns an open reader. The connection closes automatically when the reader is closed.
        /// Caller must close/dispose the reader (prefer using block).
        /// </summary>
        // Handles execute reader.
        public static SqlDataReader ExecuteReader(string sql, params SqlParameter[] parameters)
        {
            try
            {
                SqlConnection connection = GetConnection();
                try
                {
                    SqlCommand command = new SqlCommand(sql, connection);
                    AddParameters(command, parameters);
                    return command.ExecuteReader(CommandBehavior.CloseConnection);
                }
                catch
                {
                    connection.Close();
                    throw;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("A database error occurred. Please try again later.", ex);
            }
        }

        // Handles execute data table.
        public static DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        AddParameters(command, parameters);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            return table;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("A database error occurred. Please try again later.", ex);
            }
        }

        /// <summary>
        /// Runs several operations in one SQL transaction. Rolls back on any failure.
        /// Use for multi-step writes (enrollment, quiz grading, certificates).
        /// </summary>
        // Handles execute in transaction.
        public static void ExecuteInTransaction(Action<SqlConnection, SqlTransaction> action)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            action(connection, transaction);
                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("A database error occurred. Please try again later.", ex);
            }
        }

        // ---- Safe column readers (DBNull aware) ----

        // Gets string.
        public static string GetString(SqlDataReader reader, string column)
        {
            int ordinal = reader.GetOrdinal(column);
            if (reader.IsDBNull(ordinal))
            {
                return null;
            }
            return reader.GetString(ordinal);
        }

        // Gets int32.
        public static int GetInt32(SqlDataReader reader, string column)
        {
            return reader.GetInt32(reader.GetOrdinal(column));
        }

        // Gets nullable int32.
        public static int? GetNullableInt32(SqlDataReader reader, string column)
        {
            int ordinal = reader.GetOrdinal(column);
            if (reader.IsDBNull(ordinal))
            {
                return null;
            }
            return reader.GetInt32(ordinal);
        }

        // Gets boolean.
        public static bool GetBoolean(SqlDataReader reader, string column)
        {
            return reader.GetBoolean(reader.GetOrdinal(column));
        }

        // Gets date time.
        public static DateTime GetDateTime(SqlDataReader reader, string column)
        {
            return reader.GetDateTime(reader.GetOrdinal(column));
        }

        // Gets nullable date time.
        public static DateTime? GetNullableDateTime(SqlDataReader reader, string column)
        {
            int ordinal = reader.GetOrdinal(column);
            if (reader.IsDBNull(ordinal))
            {
                return null;
            }
            return reader.GetDateTime(ordinal);
        }

        // Gets decimal.
        public static decimal GetDecimal(SqlDataReader reader, string column)
        {
            return reader.GetDecimal(reader.GetOrdinal(column));
        }
    }
}
