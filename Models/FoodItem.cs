using System.ComponentModel.DataAnnotations; // <-- NEED THIS FOR THE [Key] ATTRIBUTE

namespace Mahrukh_Arshad_IU05_0123_0529.Models;

public class FoodItem
{
    [Key] // <-- Add this line
    public int FoodID { get; set; }
    public string FoodName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
}