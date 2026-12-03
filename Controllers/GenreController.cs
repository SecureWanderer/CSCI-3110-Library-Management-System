using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace CSCI_3110_Library_Management_System.Controllers;

/// <summary>
/// Employee-only page for managing genres.
/// </summary>
[Authorize(Roles = "Employee")]
public class GenreController : Controller
{
    /// <summary>
    /// Shows the genre list. Adding and deleting genres runs in genres.js
    /// through the genres API, whose address is passed to the view here.
    /// </summary>
    public IActionResult Index()
    {
        ViewData["GenreApiBaseAddress"] = Url.Content("~/api/genres");
        return View();
    }

}