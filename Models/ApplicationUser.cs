using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace VotingSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Display(Name = "Полное имя")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Дата рождения")]
        public DateTime DateOfBirth { get; set; }

        [Display(Name = "Район проживания")]
        public string District { get; set; } = string.Empty;

        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}
