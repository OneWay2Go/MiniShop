namespace MiniShop.Models;

public class Product(string name, int price)
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = name;
    public int Price { get; set; } = price;

    // if updateName is empty or updatePrice is less that or equal to 0 than they are not gonna be udpated
    public void UpdateProduct(string updateName = "", int updatePrice = 0)
    {
        if (!string.IsNullOrEmpty(updateName))
        {
            Name = updateName;
        }
        else
        {
            Console.WriteLine("Provide valid name please!");
        }

        if (updatePrice != 0 && updatePrice > 0)
        {
            Price = updatePrice;
        }
        else
        {
            Console.WriteLine("Provide valid price please!");
        }
    }
}
