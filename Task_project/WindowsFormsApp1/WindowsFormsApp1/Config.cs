using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Myproject
{
    internal class Config
    {

        public static string BaseDir =
            AppDomain.CurrentDomain.BaseDirectory;

        public static string InputFolder =
            Path.Combine(BaseDir, "Inputfile");


        public static string SuccessFolder =
            Path.Combine(BaseDir, "Success");

        public static string CopyFolder =
            Path.Combine(BaseDir, "Copy");

        public static string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;
              Database=Student;
              Trusted_Connection=True;";
    }
}

