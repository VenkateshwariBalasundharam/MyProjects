using System.Data;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using ExcelDataReader;
using Microsoft.VisualBasic.FileIO;
using server.Models;

namespace server.Services;

public class FileProcessor
{
    public List<Student2> ReadStudents(string filePath)
    {
        string ext = Path.GetExtension(filePath).ToLower();

        return ext switch
        {
            ".csv" => ReadCsv(filePath),
            ".json" => ReadJson(filePath),
            ".xml" => ReadXml(filePath),
            ".xlsx" => ReadExcel(filePath),
            _ => throw new Exception("Unsupported file type")
        };
    }

    private List<Student2> ReadCsv(string path)
    {
        var list = new List<Student2>();

        using var parser = new TextFieldParser(path);
        parser.TextFieldType = FieldType.Delimited;
        parser.SetDelimiters(",");
        parser.HasFieldsEnclosedInQuotes = true;

        bool headerSkipped = false;

        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields();
            if (fields == null || fields.Length < 3) continue;

            if (!headerSkipped)
            {
                headerSkipped = true; 
                continue;
            }

            list.Add(new Student2
            {
                S_No = int.Parse(fields[0]),
                Student_id = fields[1],
                Student_Name = fields[2]
            });
        }

        return list;
    }

    private List<Student2> ReadJson(string path)
    {
        string json = File.ReadAllText(path);
        using var doc = JsonDocument.Parse(json);

        JsonElement arr = doc.RootElement.ValueKind == JsonValueKind.Array
            ? doc.RootElement
            : doc.RootElement.GetProperty("Students");

        var list = new List<Student2>();

        foreach (var item in arr.EnumerateArray())
        {
            list.Add(new Student2
            {
                S_No = item.GetProperty("S_No").GetInt32(),
                Student_id = item.GetProperty("Student_id").ToString(),
                Student_Name = item.GetProperty("Student_Name").GetString() ?? ""
            });
        }

        return list;
    }

    private List<Student2> ReadXml(string path)
    {
        var xdoc = XDocument.Load(path);

        return xdoc.Descendants("Student")
            .Select(x => new Student2
            {
                S_No = int.Parse(x.Element("S_No")?.Value ?? "0"),
                Student_id = x.Element("Student_id")?.Value ?? "",
                Student_Name = x.Element("Student_Name")?.Value ?? ""
            })
            .ToList();
    }

    private List<Student2> ReadExcel(string path)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        using var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = ExcelReaderFactory.CreateReader(stream);

        var ds = reader.AsDataSet();
        DataTable table = ds.Tables[0];

        var list = new List<Student2>();

        for (int i = 1; i < table.Rows.Count; i++) 
        {
            list.Add(new Student2
            {
                S_No = Convert.ToInt32(table.Rows[i][0]),
                Student_id = table.Rows[i][1].ToString() ?? "",
                Student_Name = table.Rows[i][2].ToString() ?? ""
            });
        }

        return list;
    }
}