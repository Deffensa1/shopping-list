using ShoppingApp;

ShoppingList shoppingList = new ShoppingList();

Product p1 = new Product
{
    Name = "Hlyab",
    Price = 2.50m,
    IsBought = true
};

Product p2 = new Product
{
    Name = "Mlyako",
    Price = 3.20m,
    IsBought = false
};

Product p3 = new Product
{
    Name = "Sirene",
    Price = 12.50m,
    IsBought = true
};

shoppingList.Add(p1);
shoppingList.Add(p2);
shoppingList.Add(p3);

Console.WriteLine("Shopping list:");

Console.WriteLine(p1);
Console.WriteLine(p2);
Console.WriteLine(p3);

Console.WriteLine("Total products: " + shoppingList.Count);
