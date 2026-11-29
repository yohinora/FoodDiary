namespace FoodDiary.Models;

public class Meal
{
    public int Id { get; set; }
    public string DishName { get; set; } = "";       
    public MealType Type { get; set; }                
    public int WeightGrams { get; set; }             
    public int PlannedCalories { get; set; }         
    public int ActualCalories { get; set; }           
    public DateOnly EatenOn { get; set; }             
    public string? Note { get; set; }                 
}
