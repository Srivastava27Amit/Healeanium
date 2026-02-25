using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace WebUIFramework.DataBase
{
    public class Sql
    {
        public SqlConnection CreateConnection(string connectionstring)
        {
            SqlConnection connection = new SqlConnection(connectionstring);
            try
            {
                // Open the connection
                connection.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return connection;
        }

        /// <summary>
        /// returns the number of rows affected for the DML query
        /// </summary>
        /// <param name="connectionString"></param>
        /// <param name="query"></param>
        /// <returns></returns>
        public int ExecuteSQL(string query, string connectionString)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = CreateConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                rowsAffected = command.ExecuteNonQuery();
                connection.Close();
                connection.Dispose();
            }
            return rowsAffected;
        }

        /// <summary>
        /// returns the number of rows affected for the DML query
        /// </summary>
        /// <param name="connectionString"></param>
        /// <param name="query"></param>
        /// <returns></returns>
        public int ExecuteSQL(List<string> listQuery, string connectionString)
        {
            int rowsAffected = 0;
            using (SqlConnection connection = CreateConnection(connectionString))
            {
                foreach (string query in listQuery)
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    rowsAffected = command.ExecuteNonQuery();
                }

                connection.Close();
                connection.Dispose();
            }
            return rowsAffected;
        }

        /// <summary>
        /// Execute and return scalar object
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public string ExecuteAndReturnScalarObject(string query, string connectionString)
        {
            using (SqlConnection connection = CreateConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                var sqlValue = command.ExecuteScalar();
                connection.Close();
                connection.Dispose();
                return Convert.ToString(sqlValue);
            }
        }
    }
}