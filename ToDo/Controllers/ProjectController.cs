using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ToDo.Data;
using ToDo.Models;

public class ProjectController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public ProjectController(ApplicationDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    
    public IActionResult Create()
    {
        return View();
    }

    
    [HttpPost]
    public IActionResult Create(Project model)
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (!ModelState.IsValid)
            return View(model);

        model.UserId = userId;

        _context.Projects.Add(model);
        _context.SaveChanges();

        return RedirectToAction("Index", "Tasks", new { projectId = model.ProjectId });
    }

    public IActionResult Index()
    {
        var userId = _userManager.GetUserId(User);

        var projects = _context.Projects
            .Where(p => p.UserId == userId)
            .Include(p => p.Tasks)
            .OrderByDescending(x => x.CreatedAt)
            .ToList();

        return View(projects);
    }

    public IActionResult LastProject()
    {
        var userId = _userManager.GetUserId(User);

        var lastProject = _context.Projects
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.ProjectId)
            .FirstOrDefault();

        if (lastProject == null)
            return RedirectToAction("Create");

        return RedirectToAction("Index", "Tasks", new { projectId = lastProject.ProjectId });
    }
}