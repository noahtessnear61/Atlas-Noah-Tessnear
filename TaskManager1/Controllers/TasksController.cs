using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis;
using TaskManager1.Data;
using TaskManager1.Models;


namespace TaskManager1.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {

        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet("Home/AccessDenied")]
        public IActionResult DenyAccess()
        {
            ViewData["ErrorMessage"] = "You do not have the required administrative role to access this function.";
            return View();
        }




        public IActionResult Index()
        {

          
            var tasks = _context.Tasks.ToList();


            return View(tasks);
        }





        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TaskModel task)
        {
            if (task != null && ModelState.IsValid)
            {

                _context.Tasks.Add(task);
                _context.SaveChanges();


                TempData["SuccessMessage"] = "Your task was saved!";


                return RedirectToAction("Index");
            }

            var duplicate = _context.Tasks.Any(t =>
            t.SKUs == task.SKUs &&
            t.EmployeeAssigned == task.EmployeeAssigned &&
            t.Bin == task.Bin &&
            t.Status == task.Status);

            if (duplicate)
            {
                TempData["ErrorMessage"] = $"Duplicate task submission blocked for {User}, SKU {task.SKUs}.";
                
                return View(task);
            }

            return View(task);
        }



        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!User.IsInRole("Manager") && !User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "You do not have permission to edit tasks.";
                return RedirectToAction(nameof(Index));
            }
            var task = _context.Tasks.Find(id);
            if (task == null)
            {
                return NotFound();
            }

            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TaskModel task)
        {
            if (!User.IsInRole("Manager") && !User.IsInRole("Admin"))   
            {
                TempData["ErrorMessage"] = "You do not have permission to edit tasks.";
                return RedirectToAction(nameof(Index));
            }
            if (!ModelState.IsValid) return View(task);

            _context.Tasks.Update(task);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Your task was updated!";
            return RedirectToAction(nameof(Index));
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
           
            if (!User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "You do not have permission to delete tasks.";
                return RedirectToAction(nameof(Index));
            }

            var task = _context.Tasks.Find(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Task deleted!";
            }

            return RedirectToAction(nameof(Index));
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CompleteTask(int id)
        {
            var task = _context.Tasks.Find(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);

     

                _context.SaveChanges();
                TempData["SuccessMessage"] = $"Task {id} was marked as complete and removed!";
            }
            return RedirectToAction("Index");
        }

    }
}
