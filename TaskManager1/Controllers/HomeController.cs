using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework;
using System.Diagnostics;
using TaskManager1.Models;

namespace TaskManager1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [AllowAnonymous]
        [Route("Home/StatusCode")]
        public IActionResult StatusCodePage(int code)
        {
            ViewData["Code"] = code;
            ViewData["Title"] = code == 404 ? "Page not found" : "Something went wrong";

            var original = HttpContext.Features.Get<Microsoft.AspNetCore.Diagnostics.IStatusCodeReExecuteFeature>();
            if (original != null)
            {
                _logger.LogWarning("Status {Code} for path {Path}", code, original.OriginalPath);
            }

            Response.StatusCode = code;
            return View("StatusCodePage");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            Response.StatusCode = 403;
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }
        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }
  
    }
}
