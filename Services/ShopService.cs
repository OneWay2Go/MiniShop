using MiniShop.Enums;
using MiniShop.Models;

namespace MiniShop.Services;

public class ShopService(string name, int balance)
{
    public List<Product> GlobalProducts = new List<Product>();
    public User ServiceUser = new User(name);
    public Cart CartOfUser = new Cart(new User(name), new List<Product>());
    public int Balance = balance;

    // Buy, Create Order, Add Product to the cart, Remove Product From Cart
    public string Buy(Order order)
    {
        if (order.OrderStatus != OrderStatus.Completed && order.TotalPrice <= Balance)
        {
            order.OrderStatus = OrderStatus.Completed;
            return "success";
        }
        else
        {
            return "already bought or not enough balance";
        }
    }

    public Order? CreateOrder()
    {
        if (CartOfUser.Products.Count > 0)
        {
            var order = new Order(OrderStatus.Pending, CartOfUser, 0);
            for (int i = 0; i < CartOfUser.Products.Count(); i++)
            {
                order.TotalPrice += CartOfUser.Products[i].Price;
            }
            CartOfUser.Products.Clear();
            return order;
        }
        else
        {
            return null;
        }
    }

    public string AddProductToCart(Guid id)
    {
        var product = FindProductById(id);
        if (product != null)
        {
            CartOfUser.AddProduct(product);
            return "success";
        }
        else
        {
            return "no product with provided id";
        }
    }

    public Product? FindProductById(Guid productId)
    {
        for (int i = 0; i < GlobalProducts.Count; i++)
        {
            if (productId == GlobalProducts[i].Id)
            {
                return GlobalProducts[i];
            }
        }
        return null;
    }

    public string RemoveProductFromCart(Guid productId)
    {
        var product = FindProductById(productId);
        if (product != null)
        {
            CartOfUser.Products.RemoveAll(p => p.Id == productId);
            return "success";
        }
        else
        {
            return "Not valid id";
        }
    }

    public void AddProductToTheShop(Product product)
    {
        GlobalProducts.Add(product);
    }
}
