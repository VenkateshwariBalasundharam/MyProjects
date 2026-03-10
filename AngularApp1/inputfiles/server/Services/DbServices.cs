using Microsoft.Data.SqlClient;
using server.Models;
using System.Data;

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

        using SqlCommand cmd = new("SELECT S_No, Student_id, Student_Name FROM Student2", con);
        using SqlDataReader dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            list.Add(new Student2
            {
                S_No = dr.GetInt32(0),
                Student_id = dr.GetString(1),
                Student_Name = dr.GetString(2)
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

        cmd.Parameters.AddWithValue("@sno", s.S_No);
        cmd.Parameters.AddWithValue("@id", s.Student_id);
        cmd.Parameters.AddWithValue("@name", s.Student_Name);

        cmd.ExecuteNonQuery();
    }

    public void Update(Student2 s)
    {
        using SqlConnection con = new(_conStr);
        con.Open();

        using SqlCommand cmd = new(
            "UPDATE Student2 SET Student_id=@id, Student_Name=@name WHERE S_No=@sno", con);

        cmd.Parameters.AddWithValue("@sno", s.S_No);
        cmd.Parameters.AddWithValue("@id", s.Student_id);
        cmd.Parameters.AddWithValue("@name", s.Student_Name);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int sno)
    {
        using SqlConnection con = new(_conStr);
        con.Open();

        using SqlCommand cmd = new("DELETE FROM Student2 WHERE S_No=@sno", con);
        cmd.Parameters.AddWithValue("@sno", sno);
        cmd.ExecuteNonQuery();
    }
}