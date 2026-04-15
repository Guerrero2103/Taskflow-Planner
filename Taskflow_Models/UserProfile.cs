using System.ComponentModel.DataAnnotations;

namespace Taskflow.Models
{
    /// <summary>Koppelbare profielen voor taak-toewijzing, optioneel gekoppeld aan een Identity-gebruiker.</summary>
    public class UserProfile : BaseEntity
    {
        [Required]
        [StringLength(200)]
        public string DisplayName { get; set; } = null!;

        [EmailAddress]
        [StringLength(256)]
        public string? Email { get; set; }

        [StringLength(450)]
        public string? IdentityUserId { get; set; }
    }
}