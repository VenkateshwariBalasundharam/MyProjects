using AngularApp2.Server.Models;
using AngularApp2.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace AngularApp2.Server.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly DbService _db;

    public StudentsController(DbService db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_db.GetAll());
    }

    [HttpPost]
    public IActionResult Add([FromBody] StudentDto s)
    {
        _db.InsertOne(s);
        return Ok(new { status = "Success" });
    }

    [HttpDelete("{sno:int}")]
    public IActionResult Delete(int sno)
    {
        var deleted = _db.DeleteBySno(sno);
        return Ok(new { deleted });
    }
}