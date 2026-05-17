using System.ComponentModel.DataAnnotations;
using ToDo.Enum;

namespace ToDo.Models
{
    public class TasksItem
    {
        [Key]
        public int TasksId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Status Status { get; set; }
        public DateTime DueDate { get; set; } = DateTime.Now;

        public int ProjectId { get; set; }

        public Project Project { get; set; }

    }
}
