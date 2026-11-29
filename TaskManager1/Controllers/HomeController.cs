using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework;
using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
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
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

            var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            if (feature?.Error != null)
            {
                _logger.LogError(feature.Error,
                    "Unhandled exception on {Path}. RequestId: {RequestId}, User: {User}",
                    feature.Path, requestId, User.Identity?.Name ?? "anonymous");
            }
            else
            {
                _logger.LogError("Error page reached without exception details. RequestId: {RequestId}", requestId);
            }

            return View(new ErrorViewModel { RequestId = requestId });
        }
        [AllowAnonymous]
        public IActionResult Crash()
        {
            throw new Exception("Test exception for error page");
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
