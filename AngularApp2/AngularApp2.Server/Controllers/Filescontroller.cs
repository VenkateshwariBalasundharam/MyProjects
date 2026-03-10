using AngularApp2.Server.Models;
using AngularApp2.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace AngularApp2.Server.Controllers;

[ApiController]
[Route("api/files")]
public class FilesController : ControllerBase
{
    private readonly FileStorage _store;
    private readonly CsvReader _csv;
    private readonly DbService _db;

    public FilesController(FileStorage store, CsvReader csv, DbService db)
    {
        _store = store;
        _csv = csv;
        _db = db;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file");

        var fullPath = await _store.SaveIncomingAsync(file);

        return Ok(new
        {
            fileName = Path.GetFileName(fullPath)
        });
    }

    [HttpPost("process")]
    public IActionResult Process([FromQuery] string fileName)
    {
        var incomingPath = Path.Combine(_store.IncomingDir, fileName);

        if (!System.IO.File.Exists(incomingPath))
            return NotFound("File not found in Incoming folder");

        var result = new ProcessResult { FileName = fileName };

        try
        {
            var students = _csv.ReadStudent2(incomingPath);
            if (students.Count == 0) throw new Exception("No data rows found");

            var inserted = _db.InsertMany(students);

            result.Status = "Success";
            result.InsertedCount = inserted;
            result.MovedTo = _store.MoveTo(incomingPath, success: true);

            return Ok(result);
        }
        catch (Exception ex)
        {
            result.Status = "Error";
            result.Errors.Add(ex.Message);
            result.MovedTo = _store.MoveTo(incomingPath, success: false);

            return Ok(result);
        }
    }
}