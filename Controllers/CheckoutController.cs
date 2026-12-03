
using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Models.ViewModels;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CSCI_3110_Library_Management_System.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly IBookRepository _bookRepo;
    private readonly ILoanRepository _loanRepo;
    private readonly UserManager<AppUser> _userManager;

    public CheckoutController(
        IBookRepository bookRepo,
        ILoanRepository loanRepo,
        UserManager<AppUser> userManager)
    {
        _bookRepo = bookRepo;
        _loanRepo = loanRepo;
        _userManager = userManager;
    }

    // Displays all books that are currently available.
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var books = await _bookRepo.ReadAllAsync();

        var model = new AvailableBooksViewModel
        {
            AvailableBooks = books
                .Where(b => !b.Loans.Any(l => l.ReturnedAt == null))
                .ToList()
        };

        return View(model);
    }

    // Checks out a selected book for the logged-in user.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(int bookId)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var book = await _bookRepo.ReadAsync(bookId);

        if (book == null)
        {
            TempData["ErrorMessage"] =
                "The selected book could not be found.";

            return RedirectToAction(nameof(Index));
        }

        // Make sure the book has not already been checked out.
        if (await _loanRepo.IsCheckedOutAsync(bookId))
        {
            TempData["ErrorMessage"] =
                "This book is no longer available.";

            return RedirectToAction(nameof(Index));
        }

        // Create the loan.
        var loan = new Loan
        {
            CheckedOutAt = DateTime.UtcNow,

            // Assumes a 14-day borrowing period.
            DueDate = DateTime.UtcNow.AddDays(14)
        };

        var createdLoan = await _loanRepo.CreateAsync(
            loan,
            bookId,
            userId);

        if (createdLoan == null)
        {
            TempData["ErrorMessage"] =
                "Unable to check out this book.";

            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] =
            $"You successfully checked out '{book.Title}'!";

        return RedirectToAction(nameof(Index));
    }
}
