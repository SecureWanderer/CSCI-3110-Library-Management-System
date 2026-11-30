using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Models;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CSCI_3110_Library_Management_System.Controllers;

/// <summary>
/// Employee-only area: the staff dashboard, plus admin-only pages for
/// listing, promoting, and demoting employees.
/// </summary>
[Authorize(Roles = "Employee")]
public class EmployeeController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ILoanRepository _loanRepo;
    private readonly IUserRepository _userRepo;

    public EmployeeController(UserManager<AppUser> userManager, ILoanRepository loanRepo, IUserRepository userRepo)
    {
        _userManager = userManager;
        _loanRepo = loanRepo;
        _userRepo = userRepo;
    }

    /// <summary>
    /// Lists all employees by last name. Admin ids are passed to the view so
    /// admins can be shown without a remove option.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var employees = await _userManager.GetUsersInRoleAsync("Employee");
        ViewData["AdminIds"] = (await _userManager.GetUsersInRoleAsync("Admin"))
            .Select(a => a.Id)
            .ToList();
        return View(employees.OrderBy(e => e.LastName));
    }

    /// <summary>
    /// Shows the employee dashboard with counts of users, employees,
    /// checked-out books, and overdue loans.
    /// </summary>
    public async Task<IActionResult> Dashboard()
    {
        var loans = await _loanRepo.ReadAllAsync();
        var vm = new DashboardViewModel
        {
            UserCount = (await _userRepo.ReadAllAsync()).Count(),
            EmployeeCount = (await _userManager.GetUsersInRoleAsync("Employee")).Count,
            CheckedOutCount = loans.Count(l => l.ReturnedAt == null),
            OverdueCount = loans.Count(l => l.IsOverdue)
        };
        return View(vm);
    }

    /// <summary>
    /// Lists users who are not yet employees so an admin can pick one to promote.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Add()
    {
        var users = await _userRepo.ReadAllAsync();
        var employeeIds = (await _userManager.GetUsersInRoleAsync("Employee"))
            .Select(e => e.Id)
            .ToList();
        return View(users.Where(u => !employeeIds.Contains(u.Id)));
    }

    /// <summary>
    /// Adds the user to the Employee role. The security stamp is refreshed so
    /// the user's sign-in picks up the new role.
    /// </summary>
    /// <param name="id">Id of the user to promote.</param>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Add(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return RedirectToAction(nameof(Add));
        }
        if (!await _userManager.IsInRoleAsync(user, "Employee"))
        {
            await _userManager.AddToRoleAsync(user, "Employee");
            await _userManager.UpdateSecurityStampAsync(user);
        }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Shows the confirmation page for removing a user from the Employee role.
    /// Shows an error if the user is an admin, since admins cannot be removed.
    /// </summary>
    /// <param name="id">Id of the employee to remove.</param>
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Remove(string? id)
    {
        if (id == null)
        {
            return RedirectToAction(nameof(Index));
        }
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            ModelState.AddModelError(string.Empty, "Administrators cannot be removed from the Employee role.");

        }
        return View(user);
    }

    /// <summary>
    /// Removes the user from the Employee role, unless they are an admin.
    /// The security stamp is refreshed so the user's sign-in drops the role.
    /// </summary>
    /// <param name="id">Id of the employee to remove.</param>
    [HttpPost, ActionName("Remove")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveConfirmed(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return RedirectToAction(nameof(Index));
        }
        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            ModelState.AddModelError(string.Empty, "Administrators cannot be removed from the Employee role.");
            return View(user);
        }

        await _userManager.RemoveFromRoleAsync(user, "Employee");
        await _userManager.UpdateSecurityStampAsync(user);
        return RedirectToAction(nameof(Index));
    }
}