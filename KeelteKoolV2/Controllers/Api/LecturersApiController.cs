using KeelteKoolV2.Core.Domain;
using KeelteKoolV2.Core.DTO;
using KeelteKoolV2.Core.ServiceInterface;
using KeelteKoolV2.Data;
using KeelteKoolV2.Models.Api;
using Microsoft.AspNetCore.Mvc;

namespace KeelteKoolV2.Controllers.Api;

// õpetajate API, kasutab samu teenuseid mis tavaline LecturersController
[ApiController]
[Route("api/lecturers")]
public class LecturersApiController : ControllerBase
{
    private readonly KeelteKoolV2Context _context;
    private readonly ILecturerServices _lecturerServices;

    public LecturersApiController(KeelteKoolV2Context context, ILecturerServices lecturerServices)
    {
        _context = context;
        _lecturerServices = lecturerServices;
    }

    // GET api/lecturers - kõik õpetajad
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<LecturerResponse>> GetAll()
    {
        var lecturers = _context.Lecturers
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToList();

        return Ok(lecturers.Select(ToResponse).ToList());
    }

    // GET api/lecturers/{id} - üks õpetaja
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LecturerResponse>> GetById(Guid id)
    {
        var lecturer = await _lecturerServices.DetailAsync(id);

        if (lecturer == null)
        {
            return NotFound(new { message = "Õpetajat ei leitud" });
        }

        return Ok(ToResponse(lecturer));
    }

    // POST api/lecturers - uue õpetaja lisamine
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LecturerResponse>> Create(LecturerRequest request)
    {
        var dto = new LecturerDTO
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Qualifications = request.Qualifications.Trim()
        };

        var lecturer = await _lecturerServices.Create(dto);

        return CreatedAtAction(nameof(GetById), new { id = lecturer.Id }, ToResponse(lecturer));
    }

    // PUT api/lecturers/{id} - õpetaja andmete muutmine
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LecturerResponse>> Update(Guid id, LecturerRequest request)
    {
        var existing = await _lecturerServices.DetailAsync(id);

        if (existing == null)
        {
            return NotFound(new { message = "Õpetajat ei leitud" });
        }

        // UserID jääb samaks, muidu teenus kirjutaks selle tühjaks
        var dto = new LecturerDTO
        {
            Id = id,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Qualifications = request.Qualifications.Trim(),
            UserID = existing.UserID
        };

        var lecturer = await _lecturerServices.Update(dto);

        return Ok(ToResponse(lecturer));
    }

    // DELETE api/lecturers/{id} - õpetaja kustutamine
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var lecturer = await _lecturerServices.Delete(id);

        if (lecturer == null)
        {
            return NotFound(new { message = "Õpetajat ei leitud" });
        }

        return NoContent();
    }

    private static LecturerResponse ToResponse(Lecturer lecturer)
    {
        return new LecturerResponse
        {
            Id = lecturer.Id,
            FirstName = lecturer.FirstName,
            LastName = lecturer.LastName,
            Qualifications = lecturer.Qualifications,
            CreatedAt = lecturer.CreatedAt,
            ModifiedAt = lecturer.ModifiedAt
        };
    }
}
