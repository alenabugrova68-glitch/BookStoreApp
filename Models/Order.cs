using System;

namespace BookStoreApp.Models;

public class Order
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int BookId { get; set; }
    public int Quantity { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalSum { get; set; }
    public string ClientName { get; set; } = "";
    public string BookTitle { get; set; } = "";
}