using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CSCI_3110_Library_Management_System.Models;

namespace CSCI_3110_Library_Management_System.Controllers;

public class BookController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Details()
    {
        return View();
    }

    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Add(int id)
    {
        return View();
    }

    public IActionResult Update()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Update(int id)
    {
        return View();
    }

    public IActionResult Status(int id)
    {
        return View();
    }   

    public IActionResult Remove()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Remove(int id)
    {
        return View();
    }

    [HttpPost]
    public IActionResult Overdue()
    {
        return View();
    }

    public IActionResult CheckedOut()
    {
        return View();
    }

}
