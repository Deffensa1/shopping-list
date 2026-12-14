namespace ShoppingApp;

public class Product
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public bool IsBought { get; set; }
}

public class Product
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public bool IsBought { get; set; }

    public override string ToString()
    {
        string mark = IsBought ? "X" : " ";

        return $"[{mark}] {Name} ({Price:F2} лв.)";
    }
}