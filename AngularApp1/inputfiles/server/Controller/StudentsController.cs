using Microsoft.AspNetCore.Mvc;
using server.Models;
using server.Services;

namespace server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly DbService _db;

    public StudentsController(DbService db)
    {
        _db = db;
    }

    [HttpGet]
    public ActionResult<List<Student2>> GetAll()
    {
        return Ok(_db.GetAll());
    }

    [HttpPost]
    public IActionResult Insert(Student2 s)
    {
        _db.Insert(s);
        return Ok(new { message = "Inserted" });
    }

    [HttpPut]
    public IActionResult Update(Student2 s)
    {
        _db.Update(s);
        return Ok(new { message = "Updated" });
    }

    [HttpDelete("{sno:int}")]
    public IActionResult Delete(int sno)
    {
        _db.Delete(sno);
        return Ok(new { message = "Deleted" });
    }
}