using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Exercise
    {
        public int Id { get; set; }
        [Display(Name = "Waga")]
        [Range(1, 500, ErrorMessage = "Waga musi być z przedziału 1-500")]
        public int Weight { get; set; }
        [Display(Name = "Liczba serii")]
        [Range(1, 500, ErrorMessage = "Ilość serii musi być z przedziału 1-500")]
        public int NumOfSeries { get; set; }
        [Display(Name = "Liczba powtórzeń")]
        [Range(1, 1000, ErrorMessage = "Waga musi być z przedziału 1-1000")]
        public int NumOfReps { get; set; }
        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }
        [Display(Name = "Typ ćwiczenia")]
        public virtual ExercisType? ExerciseType { get; set; }
        [Display(Name = "Start sesji")]
        public int SessionId {  get; set; }
        [Display(Name = "Start sesji")]
        public virtual Session? Session { get; set; }
    }
}
