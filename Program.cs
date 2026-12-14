using MiniShop.Enums;
using MiniShop.Models;
using MiniShop.Services;

// 1. Get the name of the User
// 2. Show the menu of the MiniShop
// 3. Configure it using switch
// 4. and do git init and push the repo to the github

Console.WriteLine("What is your name?");
Console.Write("Enter: ");
string name = Console.ReadLine();
if (!string.IsNullOrEmpty(name))
{
    Console.WriteLine();
}
else
{
    name = "no name";
    Console.WriteLine();
}
var shopService = new ShopService(name, 100);

// Init products
var product = new Product("apple", 5);
shopService.AddProductToTheShop(product);
var product1 = new Product("orange", 10);
shopService.AddProductToTheShop(product1);

// Shop menu
Console.WriteLine("Welcome to the MiniShop");
var needToQuit = false;
while (!needToQuit)
{
    Console.WriteLine("Menu:");
    Console.WriteLine("1. Get products\n2. Add product to the Cart\n3. Buy\n4. Balance\n5. Quit");
    Console.Write("Enter variant: ");
    string variant = Console.ReadLine().Trim();
    switch (variant)
    {
        case "1":
            Console.WriteLine("ID     NAME          PRICE");
            for (int i = 0; i < shopService.GlobalProducts.Count; i++)
            {
                Console.WriteLine(
                    "{0}     {1}          {2}",
                    shopService.GlobalProducts[i].Id,
                    shopService.GlobalProducts[i].Name,
                    shopService.GlobalProducts[i].Price
                );
            }
            break;
        case "2":
            Console.Write("Enter the Id of the product: ");
            var id = Console.ReadLine().Trim();
            if (Guid.TryParse(id, out Guid realId))
            {
                var result = shopService.AddProductToCart(realId);
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("enter valid id");
            }
            break;
        case "3":
            var order = shopService.CreateOrder();
            if (order != null)
            {
                var resultOfPurchase = shopService.Buy(order);
                Console.WriteLine(resultOfPurchase);
            }
            else
            {
                Console.WriteLine("no products to buy");
            }
            break;
        case "4":
            Console.WriteLine("Your balance: {0}", shopService.Balance);
            break;
        case "5":
            needToQuit = true;
            break;
        default:
            Console.WriteLine("enter valid variant");
            break;
    }
}
Console.WriteLine("THANK YOU FOR VISITING THE SHOP!");
