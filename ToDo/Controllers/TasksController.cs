using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Plugins;
using ToDo.Models;
using ToDo.Data;
using ToDo.Enum;
using Microsoft.Build.Utilities;
using System.Threading.Tasks;
using System.Globalization;
namespace ToDo.Controllers
{

    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index(int projectId)
        {
            var tasks = _context.Tasks
                .Where(x => x.ProjectId == projectId)
                .ToList();

            ViewBag.ProjectId = projectId;

            return View(tasks);
        }
        public IActionResult Create(int projectId)
        {
            return View(new TasksItem
            {
                ProjectId = projectId,
                Status = Status.ToDo
            });
        }

        [HttpPost]
        public IActionResult Create(TasksItem task, int projectId)
        {
            task.ProjectId = projectId;
            task.DueDate = task.DueDate.Date;

            _context.Tasks.Add(task);
            _context.SaveChanges();

            return RedirectToAction("Index", new { projectId });
        }

        [HttpPost]
        public IActionResult UpdateStatus([FromBody] UpdateTasksStatus model)
        {
            var task = _context.Tasks.Find(model.Id);

            if (task == null)
            {
                return NotFound();
            }

            task.Status = System.Enum.Parse<Status>(model.Status);

            _context.SaveChanges();

            return Ok();
        }

        public IActionResult Edit(int id ,int projectId)
        {
            var tasks = _context.Tasks.FirstOrDefault(x => x.TasksId == id);
            if (tasks == null)
            {
                return NotFound();
            }

            return View(tasks);
        }
        [HttpPost]
        public IActionResult Edit(TasksItem model)
        {
            
            var task = _context.Tasks.FirstOrDefault(x => x.TasksId == model.TasksId);

            if (task == null)
                return NotFound();

            task.Title = model.Title;
            task.Description = model.Description;
            task.Status = task.Status;

            _context.SaveChanges();

            return RedirectToAction("Index", new { projectId = model.ProjectId });
        }

        public IActionResult Delete(int id)
        {
            var tasks = _context.Tasks.Find(id);
            if(tasks == null)
            {
                return NotFound();
            }
            _context.Tasks.Remove(tasks);
            _context.SaveChanges();
            return RedirectToAction("Index", new { projectId = tasks.ProjectId });
        }

        public IActionResult Details(int id)
        {
            var task = _context.Tasks.Find(id);
            if (task == null) return NotFound();

            ViewBag.ProjectId = task.ProjectId;

            return View(task);
        }

    }
}