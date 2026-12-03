using CSCI_3110_Library_Management_System.Models.DTO;
using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CSCI_3110_Library_Management_System.Controllers.Api;

/// <summary>
/// REST API for genres. Reads are public; changes require the Employee role
/// and a RequestVerificationToken header.
/// </summary>
[ApiController]
[Route("api/genres")]
public class GenresApiController : ControllerBase
{
    private readonly IGenreRepository _genreRepo;

    public GenresApiController(IGenreRepository genreRepo)
    {
        _genreRepo = genreRepo;
    }

    // GET api/genres
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var genres = await _genreRepo.ReadAllAsync();

        var result = genres.Select(g => new GenreDto
        {
            Id = g.Id,
            Name = g.Name,
            BookCount = g.BookGenres.Count
        });

        return Ok(result);
    }

    // GET api/genres/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var genre = await _genreRepo.ReadAsync(id);
        if (genre == null)
        {
            return NotFound();
        }

        var result = new GenreDto
        {
            Id = genre.Id,
            Name = genre.Name,
            BookCount = genre.BookGenres.Count,
            Books = genre.BookGenres.Select(bg => new GenreBookDto
            {
                BookGenreId = bg.Id,
                BookId = bg.BookId,
                Title = bg.Book!.Title
            }).ToList()
        };

        return Ok(result);
    }

    // POST api/genres
    [HttpPost]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] GenreRequest request)
    {
        var created = await _genreRepo.CreateAsync(new Genre { Name = request.Name});

        var result = new GenreDto
        {
            Id = created.Id,
            Name = created.Name
        };

        return CreatedAtAction(nameof(GetOne), new { id = created.Id }, result);
    }

    // PUT api/genres/5
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, [FromBody] GenreRequest request)
    {
        if (await _genreRepo.UpdateAsync(id, new Genre { Name = request.Name }) == null)
        {
            return NotFound();
        }
        return NoContent();
    }

    // DELETE api/genres/5
    // Removes the genre's book m2m links; the books remain.
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _genreRepo.DeleteAsync(id))
        {
            return NotFound();
        }
        return NoContent();
    }
}