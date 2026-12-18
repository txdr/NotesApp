using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CapNotesApp.Models;

namespace CapNotesApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity!.IsAuthenticated)
        {
            return RedirectToAction("Index", "Notes");
        }
        return RedirectToAction("Register", "Account");
    }

}
