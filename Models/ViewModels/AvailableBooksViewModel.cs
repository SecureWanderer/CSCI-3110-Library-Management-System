
using CSCI_3110_Library_Management_System.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace CSCI_3110_Library_Management_System.Models.ViewModels;

public class AvailableBooksViewModel
{
    public List<Book> AvailableBooks { get; set; } = new();
}
