namespace MiniShop.Models;

public class Cart(User cartOwner, List<Product> products)
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public User CartOwner { get; set; } = cartOwner;
    public List<Product> Products { get; set; } = products;

    public void AddProduct(Product product)
    {
        Products.Add(product);
    }

    public void RemoveAllProducts()
    {
        Products.Clear();
    }
}
