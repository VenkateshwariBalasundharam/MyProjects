using Microsoft.Data.SqlClient;
using server.Models;

namespace server.Services;

public class DbService
{
    private readonly string _conStr;

    public DbService(IConfiguration config)
    {
        _conStr = config.GetConnectionString("DefaultConnection") ?? "";
    }

    public List<Student2> GetAll()
    {
        List<Student2> list = new();

        using SqlConnection con = new(_conStr);
        con.Open();

        using SqlCommand cmd = new(
            "SELECT S_No, Student_id, Student_Name FROM Student2 ORDER BY S_No", con);

        using SqlDataReader dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            list.Add(new Student2
            {
                S_No = dr.GetInt32(0),
                Student_id = dr.IsDBNull(1) ? "" : dr.GetString(1),
                Student_Name = dr.IsDBNull(2) ? "" : dr.GetString(2)
            });
        }

        return list;
    }

    public void Insert(Student2 s)
    {
        using SqlConnection con = new(_conStr);
        con.Open();

        using SqlCommand cmd = new(
            "INSERT INTO Student2 (S_No, Student_id, Student_Name) VALUES (@sno,@id,@name)", con);

        cmd.Parameters.Add("@sno", System.Data.SqlDbType.Int).Value = s.S_No;
        cmd.Parameters.Add("@id", System.Data.SqlDbType.VarChar, 50).Value = (object?)s.Student_id ?? "";
        cmd.Parameters.Add("@name", System.Data.SqlDbType.VarChar, 50).Value = (object?)s.Student_Name ?? "";

        cmd.ExecuteNonQuery();
    }
    public void Update(Student2 s)
    {
        using SqlConnection con = new(_conStr);
        con.Open();

        using SqlCommand cmd = new(
            "UPDATE Student2 SET Student_id=@id, Student_Name=@name WHERE S_No=@sno", con);

        cmd.Parameters.Add("@sno", System.Data.SqlDbType.Int).Value = s.S_No;
        cmd.Parameters.Add("@id", System.Data.SqlDbType.VarChar, 50).Value = (object?)s.Student_id ?? "";
        cmd.Parameters.Add("@name", System.Data.SqlDbType.VarChar, 50).Value = (object?)s.Student_Name ?? "";

        int rows = cmd.ExecuteNonQuery();
        if (rows == 0)
            throw new Exception($"Update failed: S_No = {s.S_No} not found");
    }

    public void Delete(int sno)
    {
        using SqlConnection con = new(_conStr);
        con.Open();

        using SqlCommand cmd = new("DELETE FROM Student2 WHERE S_No=@sno", con);
        cmd.Parameters.AddWithValue("@sno", sno);

        int rows = cmd.ExecuteNonQuery();
        if (rows == 0)
            throw new Exception($"No rows found for S_No = {sno}");
    }
    public void DeleteAll()
    {
        using SqlConnection con = new(_conStr);
        con.Open();

        using SqlCommand cmd = new("DELETE FROM Student2", con);
        cmd.ExecuteNonQuery();
    }
    public void InsertBulk(List<Student2> students)
    {
        if (students == null || students.Count == 0) return;

        using SqlConnection con = new(_conStr);
        con.Open();

        using var tx = con.BeginTransaction();

        using SqlCommand cmd = new(
            "INSERT INTO Student2 (S_No, Student_id, Student_Name) VALUES (@sno,@id,@name)",
            con, tx);

        cmd.Parameters.Add("@sno", System.Data.SqlDbType.Int);
        cmd.Parameters.Add("@id", System.Data.SqlDbType.VarChar, 50);
        cmd.Parameters.Add("@name", System.Data.SqlDbType.VarChar, 50);

        try
        {
            foreach (var s in students)
            {
                cmd.Parameters["@sno"].Value = s.S_No;
                cmd.Parameters["@id"].Value = (object?)s.Student_id ?? "";
                cmd.Parameters["@name"].Value = (object?)s.Student_Name ?? "";
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}