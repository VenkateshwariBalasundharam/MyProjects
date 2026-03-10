using Myproject;
using System.IO;

namespace Myproject
{
    public static class Manage
    {
        public static void MoveFile(string path)
        {
            Directory.CreateDirectory(
                Config.SuccessFolder);

            string dest =
                Path.Combine(
                Config.SuccessFolder,
                Path.GetFileName(path));

            if (File.Exists(dest))
                File.Delete(dest);

            File.Move(path, dest);
        }

        public static void CopyFile(string path)
        {
            Directory.CreateDirectory(
                Config.CopyFolder);

            string dest =
                Path.Combine(
                Config.CopyFolder,
                Path.GetFileName(path));

            if (File.Exists(dest))
                File.Delete(dest);

            File.Copy(path, dest);
        }
    }
}