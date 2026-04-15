using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskflow.Data;
using Taskflow.Models;
using Taskflow_Web.Models;

namespace Taskflow_Web.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _db;

        public HomeController(ILogger<HomeController> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public IActionResult Index() => View();

        /// <summary>Ajax: aantal open taken (alleen ingelogd; anders 0).</summary>
        [HttpGet]
        public async Task<IActionResult> OpenTasksCount()
        {
            if (User.Identity?.IsAuthenticated != true)
                return Json(new { count = 0 });

            var count = await _db.Tasks.CountAsync(t =>
                t.Status == Taskflow.Models.TaskStatus.Todo || t.Status == Taskflow.Models.TaskStatus.Doing);
            return Json(new { count });
        }

        /// <summary>Ajax: inhoud voor Bootstrap-modal (tweede Ajax op home).</summary>
        [HttpGet]
        public async Task<IActionResult> ModalHint()
        {
            var open = 0;
            if (User.Identity?.IsAuthenticated == true)
                open = await _db.Tasks.CountAsync(t =>
                    t.Status == Taskflow.Models.TaskStatus.Todo || t.Status == Taskflow.Models.TaskStatus.Doing);
            ViewBag.OpenCount = open;
            return PartialView("_ModalHint");
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
