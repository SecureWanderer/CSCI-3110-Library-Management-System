using CSCI_3110_Library_Management_System.Models;
using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CSCI_3110_Library_Management_System.Controllers;

/// <summary>
/// Pages for library users: viewing and editing your own account. Employees
/// can also list all users and view any user's account.
/// </summary>
[Authorize]
public class UserController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ILoanRepository _loanRepo;

    /// <summary>
    /// Creates the controller with the services it needs.
    /// </summary>
    /// <param name="userManager">Identity service for finding and updating users.</param>
    /// <param name="loanRepo">Reads and updates loans when a book is returned.</param>
    public UserController(
        UserManager<AppUser> userManager,
        ILoanRepository loanRepo)
    {
        _userManager = userManager;
        _loanRepo = loanRepo;
    }

    /// <summary>
    /// Lists all users for employees.
    /// </summary>
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .Select(u => new UserListItemViewModel
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email ?? String.Empty
            })
        .ToListAsync();

        return View(users);
    }

    /// <summary>
    /// Shows a user's account details and loans. Users can only see their own
    /// account; employees can see anyone's.
    /// </summary>
    /// <param name="id">Id of the user to show; defaults to the signed-in user.</param>
    public async Task<IActionResult> Details(string? id)
    {
        var userId = _userManager.GetUserId(User);
        id ??= userId;
        if (id != userId && !User.IsInRole("Employee"))
        {
            return Forbid();
        }

        var user = await _userManager.Users
            .Include(u => u.Loans)
            .ThenInclude(l => l.Book)
            .FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
        {
            return User.IsInRole("Employee") ? RedirectToAction(nameof(Index)) : RedirectToAction("Index", "Home");
        }
        ViewData["IsOwnAccount"] = user.Id == userId;
        return View(user);
    }

    /// <summary>
    /// Shows the form for the signed-in user to edit their name.
    /// </summary>
    /// <remarks>Users can only edit their own name, so no id is taken.</remarks>
    public async Task<IActionResult> Edit()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        var vm = new EditUserViewModel { FirstName = user.FirstName, LastName = user.LastName };
        return View(vm);
    }

    /// <summary>
    /// Saves the signed-in user's trimmed first and last name, then returns
    /// to their details page.
    /// </summary>
    /// <param name="vm">The submitted first and last name.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditUserViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Index", "Home");
        }

        user.FirstName = vm.FirstName.Trim();
        user.LastName = vm.LastName.Trim();

        await _userManager.UpdateAsync(user);
        return RedirectToAction(nameof(Details));
    }


    /// <summary>
    /// Marks a loan returned, then goes back to the borrower's details page
    /// with a success or error message. Users can only return their own
    /// loans; employees can return anyone's.
    /// </summary>
    /// <param name="id">Id of the loan to return.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReturnBook(int id)
    {
        var loan = await _loanRepo.ReadAsync(id);

        if (loan == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);

        // Users may only return their own books.
        // Employees may return books for any user.
        if (loan.UserId != userId && !User.IsInRole("Employee"))
        {
            return Forbid();
        }

        if (loan.ReturnedAt != null)
        {
            TempData["Error"] = "This book has already been returned.";
            return RedirectToAction(nameof(Details), new { id = loan.UserId });
        }

        loan.ReturnedAt = DateTime.UtcNow;

        await _loanRepo.UpdateAsync(loan.Id, loan);

        TempData["Success"] = "Book successfully returned!";

        return RedirectToAction(nameof(Details), new { id = loan.UserId });
    }

}