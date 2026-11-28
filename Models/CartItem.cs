namespace LXR_The_Tavern_Order_Management_System.Models;

public class CartItem
{
    public int ID { get; set; }

public string SessionId { get; set; } = string.Empty;

    public int MenuItemID { get; set; }

    public string MenuItemName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Quantity { get; set; }
}