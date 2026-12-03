using CSCI_3110_Library_Management_System.Models.DTO;
using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CSCI_3110_Library_Management_System.Controllers.Api;

/// <summary>
/// REST API for loans. Every action requires the Employee role; deleting a
/// loan also requires Admin. Changes need a RequestVerificationToken header.
/// </summary>
[ApiController]
[Route("api/loans")]
[Authorize(Roles = "Employee")]
public class LoansApiController : ControllerBase
{
    private readonly ILoanRepository _loanRepo;

    public LoansApiController(ILoanRepository loanRepo)
    {
        _loanRepo = loanRepo;
    }

    // GET api/loans
    [HttpGet]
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
    [HttpGet("{id:int}")]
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
    [HttpPost]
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
    // Marks the loan returned now. The loan record is kept.
    [HttpPut("{id:int}/return")]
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
    // Admin only. To check a book back in, use PUT api/loans/5/return instead.
    [HttpDelete("{id:int}")]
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

}