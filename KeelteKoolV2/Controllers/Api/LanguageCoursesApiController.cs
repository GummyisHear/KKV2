using KeelteKoolV2.Core.Domain;
using KeelteKoolV2.Core.DTO;
using KeelteKoolV2.Core.ServiceInterface;
using KeelteKoolV2.Data;
using KeelteKoolV2.Models.Api;
using Microsoft.AspNetCore.Mvc;

namespace KeelteKoolV2.Controllers.Api;

// keelekursuste API, kasutab samu teenuseid mis tavaline LanguageCoursesController
[ApiController]
[Route("api/languagecourses")]
public class LanguageCoursesApiController : ControllerBase
{
    private readonly KeelteKoolV2Context _context;
    private readonly ILanguageCoursesServices _languageCoursesServices;

    public LanguageCoursesApiController(KeelteKoolV2Context context, ILanguageCoursesServices languageCoursesServices)
    {
        _context = context;
        _languageCoursesServices = languageCoursesServices;
    }

    // GET api/languagecourses - kõik kursused
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<LanguageCourseResponse>> GetAll()
    {
        var courses = _context.LanguageCourses
            .OrderBy(x => x.Keel)
            .ThenBy(x => x.Nimetus)
            .ToList();

        return Ok(courses.Select(ToResponse).ToList());
    }

    // GET api/languagecourses/{id} - üks kursus
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LanguageCourseResponse>> GetById(Guid id)
    {
        var course = await _languageCoursesServices.DetailsAsync(id);

        if (course == null)
        {
            return NotFound(new { message = "Kursust ei leitud" });
        }

        return Ok(ToResponse(course));
    }

    // POST api/languagecourses - uue kursuse lisamine
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LanguageCourseResponse>> Create(LanguageCourseRequest request)
    {
        var course = await _languageCoursesServices.Create(ToDto(request));

        if (course == null)
        {
            return BadRequest(new { message = "Kursust ei õnnestunud lisada" });
        }

        return CreatedAtAction(nameof(GetById), new { id = course.Id }, ToResponse(course));
    }

    // PUT api/languagecourses/{id} - kursuse andmete muutmine
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LanguageCourseResponse>> Update(Guid id, LanguageCourseRequest request)
    {
        var dto = ToDto(request);
        dto.Id = id;

        var course = await _languageCoursesServices.Update(dto);

        if (course == null)
        {
            return NotFound(new { message = "Kursust ei leitud" });
        }

        return Ok(ToResponse(course));
    }

    // DELETE api/languagecourses/{id} - kursuse kustutamine
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var course = await _languageCoursesServices.Delete(id);

        if (course == null)
        {
            return NotFound(new { message = "Kursust ei leitud" });
        }

        return NoContent();
    }

    // Tase ja Kirjeldus on andmebaasis kohustuslikud, seega tühja väärtuse asemel pannakse ""
    private static LanguageCourseDTO ToDto(LanguageCourseRequest request)
    {
        return new LanguageCourseDTO
        {
            Nimetus = request.Nimetus.Trim(),
            Keel = request.Keel.Trim(),
            Tase = request.Tase?.Trim() ?? string.Empty,
            Kirjeldus = request.Kirjeldus?.Trim() ?? string.Empty
        };
    }

    private static LanguageCourseResponse ToResponse(LanguageCourse course)
    {
        return new LanguageCourseResponse
        {
            Id = course.Id,
            Nimetus = course.Nimetus,
            Keel = course.Keel,
            Tase = course.Tase,
            Kirjeldus = course.Kirjeldus,
            CreatedAt = course.CreatedAt,
            ModifiedAt = course.ModifiedAt
        };
    }
}
