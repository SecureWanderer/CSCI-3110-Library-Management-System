using CSCI_3110_Library_Management_System.Models.DTO;
using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CSCI_3110_Library_Management_System.Controllers.Api;

/// <summary>
/// REST API for loans. Most actions require the Employee role; deleting a loan
/// also requires Admin. Checkout is open to any signed-in user. Changes need a
/// RequestVerificationToken header.
/// </summary>
[ApiController]
[Route("api/loans")]
[Authorize]
public class LoansApiController : ControllerBase
{
    private readonly ILoanRepository _loanRepo;
    private readonly UserManager<AppUser> _userManager;

    /// <summary>
    /// Creates the controller with the services it needs.
    /// </summary>
    /// <param name="loanRepo">Reads and changes loans.</param>
    /// <param name="userManager">Identity service for finding the signed-in user at checkout.</param>
    public LoansApiController(ILoanRepository loanRepo, UserManager<AppUser> userManager)
    {
        _loanRepo = loanRepo;
        _userManager = userManager;
    }

    // GET api/loans
    /// <summary>
    /// Returns every loan, past and current, with book and borrower names.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> GetAll()
    {
        var loans = await _loanRepo.ReadAllAsync();

        var result = loans.Select(l => new LoanDto
        {
            Id = l.Id,
            BookId = l.BookId,
            BookTitle = l.Book!.Title,
            UserId = l.UserId,
            UserName = $"{l.User!.FirstName} {l.User!.LastName}",
            CheckedOutAt = l.CheckedOutAt,
            DueDate = l.DueDate,
            ReturnedAt = l.ReturnedAt,
            IsOverdue = l.IsOverdue
        });

        return Ok(result);
    }

    // GET api/loans/5
    /// <summary>
    /// Returns one loan, or 404 if not found.
    /// </summary>
    /// <param name="id">Id of the loan.</param>
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> GetOne(int id)
    {
        var loan = await _loanRepo.ReadAsync(id);
        if (loan == null)
        {
            return NotFound();
        }

        var result = new LoanDto
        {
            Id = loan.Id,
            BookId = loan.BookId,
            BookTitle = loan.Book!.Title,
            UserId = loan.UserId,
            UserName = $"{loan.User!.FirstName} {loan.User!.LastName}",
            CheckedOutAt = loan.CheckedOutAt,
            DueDate = loan.DueDate,
            ReturnedAt = loan.ReturnedAt,
            IsOverdue = loan.IsOverdue
        };

        return Ok(result);
    }

    // POST api/loans
    /// <summary>
    /// Checks out a book to any user, for employees at the desk. Returns 201
    /// with the new loan, 409 if the book is already checked out, or 400 if
    /// the book or user does not exist.
    /// </summary>
    /// <param name="request">The book, the borrower, and the due date.</param>
    [HttpPost]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] LoanRequest request)
    {
        if (await _loanRepo.IsCheckedOutAsync(request.BookId))
        {
            return Conflict("This book is already checked out.");
        }

        var loan = new Loan
        {
            CheckedOutAt = DateTime.UtcNow,
            DueDate = request.DueDate
        };

        var created = await _loanRepo.CreateAsync(loan, request.BookId, request.UserId);
        if (created == null)
        {
            return BadRequest("The book or user does not exist.");
        }

        var result = new LoanDto
        {
            Id = created.Id,
            BookId = created.BookId,
            BookTitle = created.Book!.Title,
            UserId = created.UserId,
            UserName = $"{created.User!.FirstName} {created.User!.LastName}",
            CheckedOutAt = created.CheckedOutAt,
            DueDate = created.DueDate,
            ReturnedAt = created.ReturnedAt,
            IsOverdue = created.IsOverdue
        };

        return CreatedAtAction(nameof(GetOne), new { id = created.Id }, result);
    }

    // PUT api/loans/5/return
    /// <summary>
    /// Marks the loan returned now. The loan record is kept as history.
    /// Returns 204, 404 if not found, or 409 if it was already returned.
    /// </summary>
    /// <param name="id">Id of the loan to return.</param>
    [HttpPut("{id:int}/return")]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id)
    {
        var loan = await _loanRepo.ReadAsync(id);
        if (loan == null)
        {
            return NotFound();
        }
        if (loan.ReturnedAt != null)
        {
            return Conflict("This loan has already been returned.");
        }

        loan.ReturnedAt = DateTime.UtcNow;
        await _loanRepo.UpdateAsync(id, loan);
        return NoContent();
    }

    // DELETE api/loans/5
    /// <summary>
    /// Permanently deletes a loan record. Admin only. Returns 204, or 404 if
    /// not found. To check a book back in, use PUT api/loans/5/return instead.
    /// </summary>
    /// <param name="id">Id of the loan to delete.</param>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Employee")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _loanRepo.DeleteAsync(id))
        {
            return NotFound();
        }
        return NoContent();
    }

    // POST api/loans/checkout/5
    /// <summary>
    /// Checks out a book to the signed-in user for 14 days. Used by the
    /// catalog's Check Out button. Returns 201 with the new loan, 409 if the
    /// book is already checked out, or 404 if the book does not exist.
    /// </summary>
    /// <param name="bookId">Id of the book to check out.</param>
    [HttpPost("checkout/{bookId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(int bookId)
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        if (await _loanRepo.IsCheckedOutAsync(bookId))
        {
            return Conflict("This book is no longer available");
        }

        var loan = new Loan
        {
            CheckedOutAt = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(14)
        };

        var created = await _loanRepo.CreateAsync(loan, bookId, userId);
        if (created == null)
        {
            return NotFound("The selected book could not be found.");
        }

        var result = new LoanDto
        {
            Id = created.Id,
            BookId = created.BookId,
            BookTitle = created.Book!.Title,
            UserId = created.UserId,
            UserName = $"{created.User!.FirstName} {created.User!.LastName}",
            CheckedOutAt = created.CheckedOutAt,
            DueDate = created.DueDate,
            ReturnedAt = created.ReturnedAt,
            IsOverdue = created.IsOverdue
        };

        return CreatedAtAction(nameof(GetOne), new { id = created.Id }, result);
    }

}