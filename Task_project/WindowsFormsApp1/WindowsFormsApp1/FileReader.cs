using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Xml;

namespace Myproject
{
    internal class Filereader
    {
        public static List<Record> ReadJson(string path)
        {
            string json = File.ReadAllText(path);

            if (string.IsNullOrWhiteSpace(json))
                return new List<Record>();

            return JsonSerializer.Deserialize<List<Record>>(json);
        }
        public static List<Record> ReadCsv(string path)
        {
            var list = new List<Record>();

            foreach (var line in File.ReadAllLines(path).Skip(1))
            {
                var p = line.Split(',');

                list.Add(new Record
                {
                    S_No = int.Parse(p[0]),
                    Student_id = p[1],
                    Student_Name = p[2],
                    
                });
            }

            return list;
        }
        public static List<Record> ReadXml(string path)
        {
            var list = new List<Record>();

            var doc = new XmlDocument();
            doc.Load(path);

            foreach (XmlNode n in doc.SelectNodes("//Student"))
            {
                list.Add(new Record
                {
                    S_No = int.Parse(n["S_No"].InnerText),
                    Student_id = n["Student_id"].InnerText,
                    Student_Name = n["Student_Name"].InnerText,
                    
                });
            }

            return list;
        }
        public static List<Record> ReadExcel(string path)
        {
            var list = new List<Record>();

            Encoding.RegisterProvider(
                System.Text.CodePagesEncodingProvider.Instance);

            var reader =
                ExcelReaderFactory.CreateReader(
                    File.Open(path, FileMode.Open));

            var table = reader.AsDataSet().Tables[0];

            bool first = true;

            foreach (DataRow row in table.Rows)
            {
                if (first)
                {
                    first = false;
                    continue;
                }

                list.Add(new Record
                {
                    S_No = int.Parse(row[0].ToString()),
                    Student_id = row[1].ToString(),
                    Student_Name = row[2].ToString(),
                    
                });
            }

            return list;
        }
    }
}