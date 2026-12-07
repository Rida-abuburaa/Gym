using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModels
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        [Display(Name = "Price (EGP )")]
        public decimal Price { get; set; } = default!;

        [Required(ErrorMessage = "Description is requierd!")]
        public string Description { get; set; } = default!;

        [Range(1, 365)]
        public int DurationDays { get; set; } = default!;

        public bool IsActive { get; set; }
    }
}
