namespace ShoppingApp;

public class ShoppingList
{
    private List<Product> products = new List<Product>();

    public int Count
    {
        get { return products.Count; }
    }

    public void Add(Product product)
    {
        products.Add(product);
    }
}