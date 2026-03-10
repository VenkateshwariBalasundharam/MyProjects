using Microsoft.Data.SqlClient;
using AngularApp1.Server.Models;

namespace AngularApp1.Server.Services;

public class DbService
{
    private readonly string _cs;

    public DbService(IConfiguration config)
    {
        _cs = config.GetConnectionString("DefaultConnection")!;
        if (string.IsNullOrWhiteSpace(_cs))
            throw new Exception("DefaultConnection missing in appsettings.json");
    }

    public List<Student> GetAll()
    {
        var list = new List<Student>();

        using var con = new SqlConnection(_cs);
        con.Open();

        using var cmd = new SqlCommand(
            "SELECT S_no, Student_id, Student_name, Contact_No FROM Student_info ORDER BY S_no",
            con);

        using var dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            list.Add(new Student
            {
                S_no = dr.GetInt32(0),
                Student_id = dr.IsDBNull(1) ? 0 : dr.GetInt32(1),
                Student_name = dr.IsDBNull(2) ? "" : dr.GetString(2),
                Contact_No = dr.IsDBNull(3) ? "" : dr.GetString(3)
            });
        }

        return list;
    }

    public Student? GetBySno(int sno)
    {
        using var con = new SqlConnection(_cs);
        con.Open();

        using var cmd = new SqlCommand(
            "SELECT S_no, Student_id, Student_name, Contact_No FROM Student_info WHERE S_no=@sno",
            con);

        cmd.Parameters.AddWithValue("@sno", sno);

        using var dr = cmd.ExecuteReader();
        if (!dr.Read()) return null;

        return new Student
        {
            S_no = dr.GetInt32(0),
            Student_id = dr.IsDBNull(1) ? 0 : dr.GetInt32(1),
            Student_name = dr.IsDBNull(2) ? "" : dr.GetString(2),
            Contact_No = dr.IsDBNull(3) ? "" : dr.GetString(3)
        };
    }

    public void Insert(Student s)
    {
        using var con = new SqlConnection(_cs);
        con.Open();

        using var cmd = new SqlCommand(
            "INSERT INTO Student_info (S_no, Student_id, Student_name, Contact_No) VALUES (@sno,@id,@name,@contact)",
            con);

        cmd.Parameters.AddWithValue("@sno", s.S_no);
        cmd.Parameters.AddWithValue("@id", s.Student_id);
        cmd.Parameters.AddWithValue("@name", s.Student_name);
        cmd.Parameters.AddWithValue("@contact", s.Contact_No);

        cmd.ExecuteNonQuery();
    }

    public void Update(Student s)
    {
        using var con = new SqlConnection(_cs);
        con.Open();

        using var cmd = new SqlCommand(
            "UPDATE Student_info SET Student_id=@id, Student_name=@name, Contact_No=@contact WHERE S_no=@sno",
            con);

        cmd.Parameters.AddWithValue("@id", s.Student_id);
        cmd.Parameters.AddWithValue("@name", s.Student_name);
        cmd.Parameters.AddWithValue("@contact", s.Contact_No);
        cmd.Parameters.AddWithValue("@sno", s.S_no);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int sno)
    {
        using var con = new SqlConnection(_cs);
        con.Open();

        using var cmd = new SqlCommand(
            "DELETE FROM Student_info WHERE S_no=@sno",
            con);

        cmd.Parameters.AddWithValue("@sno", sno);
        cmd.ExecuteNonQuery();
    }
}