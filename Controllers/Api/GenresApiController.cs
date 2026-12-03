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

    /// <summary>
    /// Creates the controller with the genre repository.
    /// </summary>
    /// <param name="genreRepo">Reads and changes genres.</param>
    public GenresApiController(IGenreRepository genreRepo)
    {
        _genreRepo = genreRepo;
    }

    // GET api/genres
    /// <summary>
    /// Returns every genre with the number of books in it.
    /// </summary>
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
    /// <summary>
    /// Returns one genre and its books, or 404 if not found.
    /// </summary>
    /// <param name="id">Id of the genre.</param>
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
    /// <summary>
    /// Creates a genre. Returns 201 with the new genre, or 409 if a genre with
    /// the same name (ignoring case) already exists.
    /// </summary>
    /// <param name="request">The genre's name.</param>
    [HttpPost]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] GenreRequest request)
    {
        // Compare trimmed, case-insensitive names so "Horror" and " horror" match.
        var name = request.Name.Trim();
        var genres = await _genreRepo.ReadAllAsync();
        if (genres.Any(g => string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict($"The genre '{name}' already exists.");
        }
        
        var created = await _genreRepo.CreateAsync(new Genre { Name = request.Name });

        var result = new GenreDto
        {
            Id = created.Id,
            Name = created.Name
        };

        return CreatedAtAction(nameof(GetOne), new { id = created.Id }, result);
    }

    // PUT api/genres/5
    /// <summary>
    /// Renames a genre. Returns 204, or 404 if not found.
    /// </summary>
    /// <param name="id">Id of the genre to rename.</param>
    /// <param name="request">The new name.</param>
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
    /// <summary>
    /// Deletes a genre. Returns 204, or 404 if not found. The genre's book
    /// links are removed with it (cascade); the books remain.
    /// </summary>
    /// <param name="id">Id of the genre to delete.</param>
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