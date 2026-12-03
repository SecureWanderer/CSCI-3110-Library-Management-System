
using CSCI_3110_Library_Management_System.Models.Entities;
using CSCI_3110_Library_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace CSCI_3110_Library_Management_System.Controllers;

/// <summary>
/// The public book catalog page. Open to everyone.
/// </summary>
public class BrowseController : Controller
{
    /// <summary>
    /// Shows the catalog. Search, filtering, and checkout run in browse.js
    /// through the books and loans APIs, whose addresses are passed to the
    /// view here.
    /// </summary>
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["BookApiBaseAddress"] = Url.Content("~/api/books");
        ViewData["LoanApiBaseAddress"] = Url.Content("~/api/loans");
        return View();
    }
}
