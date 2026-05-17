using Microsoft.AspNetCore.Mvc;
using ToDo.Data;
using ToDo.Models;

namespace ToDo.Controllers
{
    public class CalendarController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CalendarController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public IActionResult Index(int? month)
        {
            int currentMonth = month ?? DateTime.Now.Month;

            ViewBag.Month = currentMonth;

            var tasks = _context.Calendars
                .Where(x => x.DueDate.Month == currentMonth)
                .ToList();

            return View(tasks);
        }

       
        public IActionResult Create(DateTime? date)
        {
            var model = new CalendarTask();

            model.DueDate = date ?? DateTime.Today;

            return View(model);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CalendarTask calendar)
        {
            if (!ModelState.IsValid)
                return View(calendar);

            calendar.DueDate = calendar.DueDate.Date;

            _context.Calendars.Add(calendar);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

       
        public IActionResult Edit(int id)
        {
            var calendar = _context.Calendars.FirstOrDefault(x => x.Id == id);

            if (calendar == null)
                return NotFound();

            return View(calendar);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CalendarTask model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existing = _context.Calendars.FirstOrDefault(x => x.Id == model.Id);

            if (existing == null)
                return NotFound();

            existing.Title = model.Title;
            existing.Description = model.Description;
            existing.DueDate = model.DueDate.Date;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

       
        public IActionResult Details(int id)
        {
            var calendar = _context.Calendars.FirstOrDefault(x => x.Id == id);

            if (calendar == null)
                return NotFound();

            return View(calendar);
        }

       
        public IActionResult Delete(int id)
        {
            var calendar = _context.Calendars.FirstOrDefault(x => x.Id == id);

            if (calendar == null)
                return NotFound();

            _context.Calendars.Remove(calendar);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}