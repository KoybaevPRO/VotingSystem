using System.ComponentModel.DataAnnotations;

namespace VotingSystem.Models
{
    public class Candidate
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите имя кандидата")]
        [Display(Name = "Полное имя")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Партия / Организация")]
        public string Party { get; set; } = string.Empty;

        [Display(Name = "Биография")]
        public string Biography { get; set; } = string.Empty;

        [Display(Name = "Программа")]
        public string Program { get; set; } = string.Empty;

        [Display(Name = "Район")]
        public string District { get; set; } = string.Empty;

        [Display(Name = "Фото URL")]
        public string? PhotoUrl { get; set; }

        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}
