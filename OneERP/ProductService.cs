using System.Collections.Generic;

public class ProductService
{
    private readonly List<Product> _products = new List<Product>();
    private int _nextId = 1;

    public void Add(Product product)
    {
        product.Id = _nextId++;
        _products.Add(product);
    }

    public List<Product> GetAll()
    {
        return new List<Product>(_products);
    }

    public void Update(Product product)
    {
        var index = _products.FindIndex(p => p.Id == product.Id);
        if (index >= 0)
        {
            _products[index] = product;
        }
    }

    public void Delete(int id)
    {
        _products.RemoveAll(p => p.Id == id);
    }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}