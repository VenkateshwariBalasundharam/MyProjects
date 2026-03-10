using AngularApp2.Server.Models;

namespace AngularApp2.Server.Services;

public class CsvReader
{
    public List<StudentDto> ReadStudent2(string path)
    {
        var list = new List<StudentDto>();

        var lines = File.ReadAllLines(path);
        if (lines.Length <= 1) return list;

        var header = lines[0].Split(',').Select(x => x.Trim()).ToArray();

        int idxSno = Array.IndexOf(header, "S_No");
        int idxId = Array.IndexOf(header, "Student_id");
        int idxName = Array.IndexOf(header, "Student_Name");

        if (idxSno < 0 || idxId < 0 || idxName < 0)
            throw new Exception("CSV header must be: S_No,Student_id,Student_Name");

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            var cols = lines[i].Split(',').Select(x => x.Trim()).ToArray();
            if (cols.Length < header.Length) continue;

            list.Add(new StudentDto
            {
                S_No = int.Parse(cols[idxSno]),
                Student_id = cols[idxId],
                Student_Name = cols[idxName]
            });
        }

        return list;
    }
}
