using KeelteKoolV2.Core.Domain;
using KeelteKoolV2.Core.DTO;
using KeelteKoolV2.Core.ServiceInterface;
using KeelteKoolV2.Data;
using KeelteKoolV2.Models.Api;
using Microsoft.AspNetCore.Mvc;

namespace KeelteKoolV2.Controllers.Api;

// õpilaste API, kasutab samu teenuseid mis tavaline StudentsController
[ApiController]
[Route("api/students")]
public class StudentsApiController : ControllerBase
{
    private readonly KeelteKoolV2Context _context;
    private readonly IStudentServices _studentServices;

    public StudentsApiController(KeelteKoolV2Context context, IStudentServices studentServices)
    {
        _context = context;
        _studentServices = studentServices;
    }

    // GET api/students - kõik õpilased
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<StudentResponse>> GetAll()
    {
        var students = _context.Students
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToList();

        return Ok(students.Select(ToResponse).ToList());
    }

    // GET api/students/{id} - üks õpilane
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentResponse>> GetById(Guid id)
    {
        var student = await _studentServices.DetailAsync(id);

        if (student == null)
        {
            return NotFound(new { message = "Õpilast ei leitud" });
        }

        return Ok(ToResponse(student));
    }

    // POST api/students - uue õpilase lisamine
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StudentResponse>> Create(StudentRequest request)
    {
        var dto = new StudentDTO
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Grades = request.Grades ?? []
        };

        var student = await _studentServices.Create(dto);

        return CreatedAtAction(nameof(GetById), new { id = student.Id }, ToResponse(student));
    }

    // PUT api/students/{id} - õpilase andmete muutmine
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentResponse>> Update(Guid id, StudentRequest request)
    {
        var dto = new StudentDTO
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Grades = request.Grades ?? []
        };

        var student = await _studentServices.UpdateAsync(id, dto);

        if (student == null)
        {
            return NotFound(new { message = "Õpilast ei leitud" });
        }

        return Ok(ToResponse(student));
    }

    // DELETE api/students/{id} - õpilase kustutamine
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var student = await _studentServices.DeleteAsync(id);

        if (student == null)
        {
            return NotFound(new { message = "Õpilast ei leitud" });
        }

        return NoContent();
    }

    private static StudentResponse ToResponse(Student student)
    {
        return new StudentResponse
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            Grades = student.Grades ?? [],
            CreatedAt = student.CreatedAt,
            ModifiedAt = student.ModifiedAt
        };
    }
}
