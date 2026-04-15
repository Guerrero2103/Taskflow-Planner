using System;
using System.ComponentModel.DataAnnotations;

namespace Taskflow.Models
{
    public class TaskItem : BaseEntity
    {
        [Required(ErrorMessage = "Titel is verplicht.")]
        [StringLength(500)]
        public string Title { get; set; } = null!;
        [StringLength(4000)]
        public string? Description { get; set; }
        public TaskStatus Status { get; set; } = TaskStatus.Todo;
        public DateTime? DueDate { get; set; }

        public int? PriorityId { get; set; }
        public Priority? Priority { get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public int? AssigneeId { get; set; }
        public UserProfile? Assignee { get; set; }
    }
}