using System.ComponentModel.DataAnnotations;

namespace ApnaTiffinService.Model
{
    public class TiffinPlan
    {
        [Key]
        public int TiffinPlanId { get; set; }
        public string? PlanName { get; set; }
        public decimal Price { get; set; }
        public string? MealType { get; set; }
        public string? Description { get; set; }
    }
}
