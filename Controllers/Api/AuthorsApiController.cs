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

    public AuthorsApiController(IAuthorRepository authorRepo)
    {
        _authorRepo = authorRepo;
    }

    // GET api/authors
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
    // The author's book links are removed with it (cascade); the books remain.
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