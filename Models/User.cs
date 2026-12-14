namespace MiniShop.Models;

public class User(string name)
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = name;
    public int Money = 100;

    public void GetMoreMoney()
    {
        Money = 100;
    }

    public void ChangeName(string name)
    {
        if (!string.IsNullOrEmpty(name))
        {
            Name = name;
        }
        else
        {
            Console.WriteLine("Provide valid name please!");
        }
    }
}
