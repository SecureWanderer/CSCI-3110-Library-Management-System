

using CSCI_3110_Library_Management_System.Models.DTO;
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Controllers.Api;

/// <summary>
/// Read-only REST API for library users. Every action requires the Employee role.
/// </summary>
[ApiController]
[Route("api/users")]
[Authorize(Roles = "Employee")]
public class UsersApiController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;

    /// <summary>
    /// Creates the controller with the Identity user manager.
    /// </summary>
    /// <param name="userManager">Identity service for reading users.</param>
    public UsersApiController(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    // GET api/users
    // GET api/users?search=ali
    /// <summary>
    /// Returns users sorted by last name, each with their count of open loans.
    /// </summary>
    /// <param name="search">Optional text to match against first name, last
    /// name, or email (ignoring case).</param>
    [HttpGet]
    public async Task<IActionResult> GetAll(string? search)
    {
        var users = _userManager.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            users = users.Where(u => u.FirstName.ToLower().Contains(term)
                || u.LastName.ToLower().Contains(term)
                || u.Email!.ToLower().Contains(term));
        }

        var result = await users
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .Select(u => new UserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email!,
                OpenLoanCount = u.Loans.Count(l => l.ReturnedAt == null)
            })
            .ToListAsync();

        return Ok(result);
    }

    // GET api/users/{id}
    /// <summary>
    /// Returns one user with their full loan history, newest first, or 404 if
    /// not found.
    /// </summary>
    /// <param name="id">Identity id of the user (a string, not a number).</param>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(string id)
    {
        var user = await _userManager.Users
            .Include(u => u.Loans)
            .ThenInclude(l => l.Book)
            .FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
        {
            return NotFound();
        }

        var result = new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email!,
            OpenLoanCount = user.Loans.Count(l => l.ReturnedAt == null),
            Loans = user.Loans
                .OrderByDescending(l => l.CheckedOutAt)
                .Select(l => new LoanDto
                {
                    Id = l.Id,
                    BookId = l.BookId,
                    BookTitle = l.Book!.Title,
                    UserId = l.UserId,
                    UserName = $"{user.FirstName} {user.LastName}",
                    CheckedOutAt = l.CheckedOutAt,
                    DueDate = l.DueDate,
                    ReturnedAt = l.ReturnedAt,
                    IsOverdue = l.IsOverdue
                }).ToList()
        };

        return Ok(result);
    }
}
