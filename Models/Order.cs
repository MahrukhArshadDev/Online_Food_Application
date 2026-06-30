using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // <-- NEED THIS FOR THE [ForeignKey] ATTRIBUTE

namespace Mahrukh_Arshad_IU05_0123_0529.Models;

public class Order
{
    [Key]
    public int OrderID { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public int FoodID { get; set; }

    public int Quantity { get; set; }

    public decimal TotalAmount { get; set; }

    // Add this attribute to explicitly tell EF to use 'FoodID' instead of guessing 'FoodItemFoodID'
    [ForeignKey("FoodID")] 
    public virtual FoodItem? FoodItem { get; set; }
}