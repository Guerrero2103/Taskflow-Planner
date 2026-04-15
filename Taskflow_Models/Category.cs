using System.ComponentModel.DataAnnotations;

namespace Taskflow.Models
{
    public class Category : BaseEntity
    {
        [Required(ErrorMessage = "Naam is verplicht.")]
        [StringLength(120, MinimumLength = 2)]
        public string Name { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}