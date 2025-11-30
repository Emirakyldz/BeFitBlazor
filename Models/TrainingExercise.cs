using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TrainingExercise
    {
        public int Id { get; set; }

        [Display(Name = "Exercise Type")]
        public int ExerciseTypeId { get; set; }
        public ExerciseType? ExerciseType { get; set; }

        [Display(Name = "Training Session")]
        public int TrainingSessionId { get; set; }
        public TrainingSession? TrainingSession { get; set; }

        [Display(Name = "Load (kg)")]
        public double Load { get; set; }

        [Display(Name = "Sets")]
        public int Sets { get; set; }

        [Display(Name = "Reps")]
        public int Reps { get; set; }
    }
}
