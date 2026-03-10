using System.Collections.Generic;
using System.Data.SqlClient;

namespace Myproject
{
    public static class Database
    {
        internal static void InsertBulk(List<Record> records)
        {
            using (SqlConnection con =
                new SqlConnection(Config.ConnectionString))
            {
                con.Open();

                foreach (var r in records)
                {
                    SqlCommand cmd =
                    new SqlCommand(
                    @"INSERT INTO Student1
                    (S_No,Student_id,Student_Name)
                    VALUES (@r,@n,@d)", con);

                    cmd.Parameters.AddWithValue("@r", r.S_No);
                    cmd.Parameters.AddWithValue("@n", r.Student_id);
                    cmd.Parameters.AddWithValue("@d", r.Student_Name);
                    

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}