using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Web.Controllers;

public class ErrorController : Controller
{
    [Route("Error/{statusCode}")]
    public IActionResult HttpStatusCodeHandler(int statusCode)
    {
        switch (statusCode)
        {
            case 404:
                ViewBag.ErrorMessage = "The page you requested could not be found.";
                ViewBag.ErrorTitle = "404 - Page Not Found";
                break;
            default:
                ViewBag.ErrorMessage = "Something went wrong. Please try again.";
                ViewBag.ErrorTitle = $"Error {statusCode}";
                break;
        }
        return View("Error");
    }

    [Route("Error")]
    public IActionResult Error()
    {
        ViewBag.ErrorTitle = "500 - Internal Server Error";
        ViewBag.ErrorMessage = "An unexpected error occurred.";
        return View();
    }
}
