using AngularApp2.Server.Models;
using Microsoft.Data.SqlClient;

namespace AngularApp2.Server.Services;

public class DbService
{
    private readonly string _cs;

    public DbService(IConfiguration cfg)
    {
        _cs = cfg.GetConnectionString("DefaultConnection")!;
    }

    public List<StudentDto> GetAll()
    {
        var list = new List<StudentDto>();

        using var con = new SqlConnection(_cs);
        con.Open();

        using var cmd = new SqlCommand(
            "SELECT S_No, Student_id, Student_Name FROM Student2 ORDER BY S_No", con);

        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            list.Add(new StudentDto
            {
                S_No = dr.GetInt32(0),
                Student_id = dr.GetString(1),
                Student_Name = dr.GetString(2)
            });
        }

        return list;
    }

    public int InsertOne(StudentDto s)
    {
        using var con = new SqlConnection(_cs);
        con.Open();

        using var cmd = new SqlCommand(
            "INSERT INTO Student2 (S_No, Student_id, Student_Name) VALUES (@sno,@id,@name)", con);

        cmd.Parameters.AddWithValue("@sno", s.S_No);
        cmd.Parameters.AddWithValue("@id", s.Student_id ?? "");
        cmd.Parameters.AddWithValue("@name", s.Student_Name ?? "");

        return cmd.ExecuteNonQuery();
    }

    public int DeleteBySno(int sno)
    {
        using var con = new SqlConnection(_cs);
        con.Open();

        using var cmd = new SqlCommand("DELETE FROM Student2 WHERE S_No=@sno", con);
        cmd.Parameters.AddWithValue("@sno", sno);

        return cmd.ExecuteNonQuery();
    }

    public int InsertMany(List<StudentDto> students)
    {
        using var con = new SqlConnection(_cs);
        con.Open();

        int inserted = 0;

        foreach (var s in students)
        {
            using var cmd = new SqlCommand(
                "INSERT INTO Student2 (S_No, Student_id, Student_Name) VALUES (@sno,@id,@name)", con);

            cmd.Parameters.AddWithValue("@sno", s.S_No);
            cmd.Parameters.AddWithValue("@id", s.Student_id ?? "");
            cmd.Parameters.AddWithValue("@name", s.Student_Name ?? "");

            inserted += cmd.ExecuteNonQuery();
        }

        return inserted;
    }
}