using CSCI_3110_Library_Management_System.Models;
using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CSCI_3110_Library_Management_System.Controllers;

/// <summary>
/// Pages for library users: viewing and editing your own account, and for
/// employees, searching users and clearing overdue loans.
/// </summary>
[Authorize]
public class UserController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ILoanRepository _loanRepo;
    private readonly IUserRepository _userRepo;
    private readonly IConfiguration _config;

    public UserController(UserManager<AppUser> userManager, ILoanRepository loanRepo, IUserRepository userRepo, IConfiguration config)
    {
        _userManager = userManager;
        _loanRepo = loanRepo;
        _userRepo = userRepo;
        _config = config;
    }

    /// <summary>
    /// Lists all users for employees. The view's AJAX search uses the API base
    /// address from the "UserApi:BaseAddress" setting.
    /// </summary>
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Index()
    {
        ViewData["ApiBaseAddress"] = _config["UserApi:BaseAddress"];
        var users = await _userRepo.ReadAllAsync();
        return View(users);
    }

    /// <summary>
    /// AJAX endpoint that returns users matching the search term as JSON
    /// (id, first name, last name, and email only).
    /// </summary>
    /// <param name="searchTerm">Text to match against name or email; blank returns all users.</param>
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Search(string? searchTerm)
    {
        var users = await _userRepo.SearchAsync(searchTerm);
        return Json(users.Select(u => new { u.Id, u.FirstName, u.LastName, u.Email }));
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

        var user = await _userRepo.ReadAsync(id!);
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
    /// Shows the confirmation page for clearing an overdue loan. Shows an
    /// error if the loan is not overdue.
    /// </summary>
    /// <param name="id">Id of the loan to clear.</param>
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> RemoveOverdue(int id)
    {
        var loan = await _loanRepo.ReadAsync(id);
        if (loan == null)
        {
            return RedirectToAction(nameof(Index));

        }
        if (!loan.IsOverdue)
        {
            ModelState.AddModelError(string.Empty, "This loan is not overdue.");
        }
        return View(loan);
    }

    /// <summary>
    /// Clears an overdue loan by marking it returned now, then goes back to the
    /// borrower's details page. The loan record is kept, not deleted.
    /// </summary>
    /// <param name="id">Id of the loan to clear.</param>
    [HttpPost, ActionName("RemoveOverdue")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> RemoveOverdueConfirmed(int id)
    {
        var loan = await _loanRepo.ReadAsync(id);
        if (loan == null)
        {
            return RedirectToAction(nameof(Index));
        }
        if (!loan.IsOverdue)
        {
            ModelState.AddModelError(string.Empty, "This loan is not overdue.");
            return View(loan);
        }

        loan.ReturnedAt = DateTime.UtcNow;
        await _loanRepo.UpdateAsync(loan.Id, loan);
        return RedirectToAction(nameof(Details), new { id = loan.UserId});
    }
}