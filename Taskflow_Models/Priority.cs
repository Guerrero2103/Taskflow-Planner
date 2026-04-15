using System.ComponentModel.DataAnnotations;

namespace Taskflow.Models
{
    public class Priority : BaseEntity
    {
        [Required(ErrorMessage = "Naam is verplicht.")]
        [StringLength(80)]
        public string Name { get; set; } = null!;

        public int Level { get; set; }
    }
}