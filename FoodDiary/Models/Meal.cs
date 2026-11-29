using System.ComponentModel.DataAnnotations;

namespace FoodDiary.Models;

public class Meal
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву страви або продукту")]
    [StringLength(150, ErrorMessage = "Назва страви не повинна перевищувати 150 символів")]
    public string DishName { get; set; } = "";

    public MealType Type { get; set; }

    [Range(1, 3000, ErrorMessage = "Вага порції має бути від 1 до 3000 г")]
    public int WeightGrams { get; set; }

    [Range(0, 5000, ErrorMessage = "Планова калорійність має бути від 0 до 5000 ккал")]
    public int PlannedCalories { get; set; }

    [Range(0, 5000, ErrorMessage = "Фактична калорійність має бути від 0 до 5000 ккал")]
    public int ActualCalories { get; set; }

    public DateOnly EatenOn { get; set; }

    [StringLength(500, ErrorMessage = "Примітка не повинна перевищувати 500 символів")]
    public string? Note { get; set; }
}
