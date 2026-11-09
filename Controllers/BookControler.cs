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

    [Post]
    public IActionResult Add()
    {
        return View()
    }

    public IActionResult Update()
    {
        return View();
    }

    [Post]
    public IActionResult Update()
    {
        return View()
    }

    public IActionResult Status()
    {
        return View();
    }

    [Post]
    public IActionResult Status()
    {
        return View()
    }    

    public IActionResult Remove()
    {
        return View();
    }

    [Post]
    public IActionResult Remove()
    {
        return View()
    }

    [Post]
    public IActionResult Overdue()
    {
        return View()
    }

}
