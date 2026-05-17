using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ToDo.Models;

namespace ToDo.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options)
            : base(options) {
        }

       public DbSet<TasksItem> Tasks { get; set; }
        public DbSet<CalendarTask> Calendars { get; set; }
        public DbSet<Project> Projects { get; set; }
    }
}
