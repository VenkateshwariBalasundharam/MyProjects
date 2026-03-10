using Microsoft.AspNetCore.Mvc;
using server.Models;
using server.Services;

namespace server.Controllers;

[ApiController]
[Route("api/students")] public class StudentsController : ControllerBase
{
    private readonly DbService _db;
    private readonly FileProcessor _fp = new();

    private readonly string inputFolder = @"D:\c_sharp\StudentApp\input";
    private readonly string successFolder = @"D:\c_sharp\StudentApp\success";
    private readonly string errorFolder = @"D:\c_sharp\StudentApp\error";

    public StudentsController(DbService db)
    {
        _db = db;
    }
    [HttpGet]
    public ActionResult<List<Student2>> GetAll()
    {
        return Ok(_db.GetAll());
    }
    [HttpPost("manual")]
    public IActionResult ManualInsert([FromBody] Student2 s)
    {
        _db.Insert(s);
        return Ok(new { message = "Inserted" });
    }
    [HttpPut]
    public IActionResult Update([FromBody] Student2 s)
    {
        try
        {
            _db.Update(s);
            return Ok(new { message = "Updated" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
    [HttpDelete("{sno:int}")]
    [HttpDelete("delete/{sno:int}")]
    public IActionResult Delete(int sno)
    {
        try
    {
        _db.Delete(sno);
        return Ok(new { message = "Deleted" });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new { message = ex.Message });
    }
    }
    [HttpDelete("delete-all")]
    public IActionResult DeleteAll()
    {
        _db.DeleteAll();
        return Ok(new { message = "DB Cleared Successfully" });
    }

    [HttpPost("upload-insert")]
    public IActionResult UploadInsert(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "File not selected" });

        Directory.CreateDirectory(inputFolder);
        Directory.CreateDirectory(successFolder);
        Directory.CreateDirectory(errorFolder);

        string uniqueName =
            $"{Path.GetFileNameWithoutExtension(file.FileName)}_{DateTime.Now:yyyyMMdd_HHmmssfff}{Path.GetExtension(file.FileName)}";

        string savedPath = Path.Combine(inputFolder, uniqueName);

        try
        {
            using (var stream = new FileStream(savedPath, FileMode.Create, FileAccess.Write, FileShare.Read))
            {
                file.CopyTo(stream);
            }

            var students = _fp.ReadStudents(savedPath);
            _db.InsertBulk(students);

            string dest = Path.Combine(successFolder, uniqueName);
            SafeMove(savedPath, dest);

            return Ok(new { message = "Inserted successfully", count = students.Count, fileName = uniqueName });
        }
        catch (Exception ex)
        {
            try
            {
                string dest = Path.Combine(errorFolder, uniqueName);
                if (System.IO.File.Exists(savedPath))
                    SafeMove(savedPath, dest);
            }
            catch { }

            return BadRequest(new { message = ex.Message });
        }
    }
    [HttpPost("move/{fileName}")]
    public IActionResult MoveFile(string fileName)
    {
        Directory.CreateDirectory(inputFolder);
        Directory.CreateDirectory(successFolder);

        string src = Path.Combine(inputFolder, fileName);
        if (!System.IO.File.Exists(src))
            return NotFound(new { message = "File not found in input" });

        string dest = Path.Combine(successFolder, fileName);
        SafeMove(src, dest);

        return Ok(new { message = "Moved to success" });
    }
    [HttpPost("copy/{fileName}")]
    public IActionResult CopyFile(string fileName)
    {
        Directory.CreateDirectory(inputFolder);
        Directory.CreateDirectory(successFolder);

        string src = Path.Combine(inputFolder, fileName);
        if (!System.IO.File.Exists(src))
            return NotFound(new { message = "File not found in input" });

        string dest = Path.Combine(successFolder, fileName);
        System.IO.File.Copy(src, dest, true);

        return Ok(new { message = "Copied to success" });
    }

    private static void SafeMove(string src, string dest)
    {
        if (System.IO.File.Exists(dest))
            System.IO.File.Delete(dest);

        for (int i = 0; i < 8; i++)
        {
            try
            {
                System.IO.File.Move(src, dest);
                return;
            }
            catch (IOException)
            {
                Thread.Sleep(250);
            }
        }

        System.IO.File.Move(src, dest);
    }
}