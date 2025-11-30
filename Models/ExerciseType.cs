using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Display(Name = "Exercise Name")]
        [Required]
        public string? Name { get; set; }
    }
}
