using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SchoolPortal.Api.Models;
using SchoolPortal.Api.Services;

namespace SchoolPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarksController : ControllerBase
{
    private readonly IMarkService _svc;

    public MarksController(IMarkService svc) => _svc = svc;

    [HttpGet]
    public IActionResult GetAll() => Ok(_svc.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var m = _svc.GetById(id);
        return m == null ? NotFound() : Ok(m);
    }

    [HttpPost]
    public IActionResult Add(MarkRequest req) => Run(() =>
    {
        var id = _svc.Add(req);
        return CreatedAtAction(nameof(GetById), new { id }, _svc.GetById(id));
    });

    [HttpPut("{id}")]
    public IActionResult Update(int id, MarkRequest req) => Run(() =>
        _svc.Update(id, req) ? Ok(_svc.GetById(id)) : NotFound());

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) => _svc.Delete(id) ? NoContent() : NotFound();

    private IActionResult Run(Func<IActionResult> f)
    {
        try { return f(); }
        catch (ArgumentException e) { return BadRequest(e.Message); }
        catch (SqlException e) when (e.Number is 2627 or 2601) { return Conflict("This student already has a mark for this subject"); }
        catch (SqlException e) when (e.Number == 547) { return BadRequest("Student, subject or teacher does not exist"); }
    }
}