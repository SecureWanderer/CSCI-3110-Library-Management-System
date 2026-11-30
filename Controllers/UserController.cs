using CSCI_3110_Library_Management_System.Models;
using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CSCI_3110_Library_Management_System.Controllers;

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

    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Index()
    {
        ViewData["ApiBaseAddress"] = _config["UserApi:BaseAddress"];
        var users = await _userRepo.ReadAllAsync();
        return View(users);
    }

    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> Search(string? searchTerm)
    {
        var users = await _userRepo.SearchAsync(searchTerm);
        return Json(users.Select(u => new { u.Id, u.FirstName, u.LastName, u.Email }));
    }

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