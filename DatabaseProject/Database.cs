using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Security.Cryptography.X509Certificates;

namespace DatabaseProject
{
    internal class Database
    {
        static string ConnectionString = "Server=localhost;Database=StarWarsDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true";

        // For INSERT, UPDATE, DELETE
        public static void QueryDataManipulation(string statement)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(statement, conn);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("DB Error: " + e.Message);
            }
        }

        // For SELECT (returns SqlDataReader to the menu)
        public static SqlDataReader QueryDataReader(string statement)
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();

            SqlCommand cmd = new SqlCommand(statement, conn);
            return cmd.ExecuteReader();
        }
    }
}
