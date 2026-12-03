using CSCI_3110_Library_Management_System.Models.DTO;
using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CSCI_3110_Library_Management_System.Controllers.Api;

/// <summary>
/// REST API for authors. Reads are public; changes require the Employee role
/// and a RequestVerificationToken header.
/// </summary>
[ApiController]
[Route("api/authors")]
public class AuthorsApiController : ControllerBase
{
    private readonly IAuthorRepository _authorRepo;

    /// <summary>
    /// Creates the controller with the author repository.
    /// </summary>
    /// <param name="authorRepo">Reads and changes authors.</param>
    public AuthorsApiController(IAuthorRepository authorRepo)
    {
        _authorRepo = authorRepo;
    }

    // GET api/authors
    /// <summary>
    /// Returns every author with the number of books they wrote.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var authors = await _authorRepo.ReadAllAsync();

        var result = authors.Select(a => new AuthorDto
        {
            Id = a.Id,
            FirstName = a.FirstName,
            LastName = a.LastName,
            BookCount = a.BookAuthors.Count
        });

        return Ok(result);
    }

    // GET api/authors/5
    /// <summary>
    /// Returns one author and the books they wrote, or 404 if not found.
    /// </summary>
    /// <param name="id">Id of the author.</param>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var author = await _authorRepo.ReadAsync(id);
        if (author == null)
        {
            return NotFound();
        }

        var result = new AuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName,
            BookCount = author.BookAuthors.Count,
            Books = author.BookAuthors.Select(ba => new AuthorBookDto
            {
                BookAuthorId = ba.Id,
                BookId = ba.BookId,
                Title = ba.Book!.Title
            }).ToList()
        };

        return Ok(result);
    }

    // POST api/authors
    /// <summary>
    /// Creates an author. Returns 201 with the new author and its address.
    /// </summary>
    /// <param name="request">The author's first and last name.</param>
    [HttpPost]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] AuthorRequest request)
    {
        var author = new Author
        {
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var created = await _authorRepo.CreateAsync(author);

        var result = new AuthorDto
        {
            Id = created.Id,
            FirstName = created.FirstName,
            LastName = created.LastName
        };

        return CreatedAtAction(nameof(GetOne), new { id = created.Id }, result);
    }

    // PUT api/authors/5
    /// <summary>
    /// Replaces an author's name. Returns 204, or 404 if not found.
    /// </summary>
    /// <param name="id">Id of the author to update.</param>
    /// <param name="request">The new first and last name.</param>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, [FromBody] AuthorRequest request)
    {
        var author = new Author
        {
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        if (await _authorRepo.UpdateAsync(id, author) == null)
        {
            return NotFound();
        }
        return NoContent();
    }

    // DELETE api/authors/5
    /// <summary>
    /// Deletes an author. Returns 204, or 404 if not found. The author's book
    /// links are removed with it (cascade); the books remain.
    /// </summary>
    /// <param name="id">Id of the author to delete.</param>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _authorRepo.DeleteAsync(id))
        {
            return NotFound();
        }
        return NoContent();
    }

}