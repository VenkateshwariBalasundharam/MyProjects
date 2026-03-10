using AngularApp1.Server.Models;
using AngularApp1.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace AngularApp1.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly DbService _db;
    public StudentsController(DbService db) => _db = db;

    [HttpGet]
    public IActionResult GetAll() => Ok(_db.GetAll());

    [HttpGet("{sno:int}")]
    public IActionResult GetOne(int sno)
    {
        var s = _db.GetBySno(sno);
        return s == null ? NotFound() : Ok(s);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Student s)
    {
        _db.Insert(s);
        return Ok(new { message = "Inserted" });
    }

    [HttpPut("{sno:int}")]
    public IActionResult Update(int sno, [FromBody] Student s)
    {
        if (sno != s.S_no) return BadRequest("URL sno and body S_no must match");
        _db.Update(s);
        return Ok(new { message = "Updated" });
    }

    [HttpDelete("{sno:int}")]
    public IActionResult Delete(int sno)
    {
        _db.Delete(sno);
        return NoContent();
    }
}