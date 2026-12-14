using MiniShop.Enums;

namespace MiniShop.Models;

public class Order(OrderStatus orderStatus, Cart cart, int totalPrice)
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public OrderStatus OrderStatus { get; set; } = orderStatus;
    public Cart Cart { get; set; } = cart;
    public int TotalPrice { get; set; } = totalPrice;
}
