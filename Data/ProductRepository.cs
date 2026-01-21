using System.Net.NetworkInformation;
using M02.Models;

namespace M02.Data ;

public class ProductRepository
{
    

    private List<Product> _products =
    [
       new Product { Id = Guid.Parse("2779ee47-10b0-4bd7-8342-404006aa1392"), Name = "Soda", Price = 1.99m },
       new Product { Id = Guid.Parse("27a65726-a07f-484c-9b0c-334611ec1c18"), Name = "Milk", Price = 3.49m },
       new Product { Id = Guid.Parse("69a0b1fe-3c20-4a4a-bc57-13a8078d8e00"), Name = "Juice", Price = 4.75m }
       
    ];

    private List<ProductReviews> _reviews =
    [
        new ProductReviews { Id = Guid.Parse("ddd4e07a-4772-47f7-9cba-6bfc07c26bfe"), ProductId = Guid.Parse("2779ee47-10b0-4bd7-8342-404006aa1392"), ReviewerName = "John Doe", Stars = 4 },
        new ProductReviews { Id = Guid.Parse("c30d9647-1603-4948-8266-88a850547be0"), ProductId = Guid.Parse("2779ee47-10b0-4bd7-8342-404006aa1392"), ReviewerName = "Sarah Peter", Stars = 3 },
    ];

    public int GetProductsCount() => _products.Count() ;

    public Product? GetProductByID (Guid productid)
    {
        var product = _products.FirstOrDefault(p => p.Id == productid) ;
        if(product is null)
         return null ;

        return product ;
    }

    public List<ProductReviews> GetProductRevi(Guid productid)
    {
        return _reviews.Where(r => r.ProductId == productid).ToList() ;
    }

    public ProductReviews? GetReview(Guid productid, Guid reviewid)
    {
        return _reviews.FirstOrDefault(r => r.ProductId == productid && r.Id == reviewid) ;
    }
    public bool AddProduct(Product p)
    {
        _products.Add(p);
        return true ;
    }

     public bool AddProductReview(ProductReviews pr)
    {
        if(!_products.Any(p => p.Id == pr.ProductId))
            return false ;

        _reviews.Add(pr);
        return true ;
    }
    public bool UpdateProduct(Product updateProduct)
    {
        var exisiting = _products.FirstOrDefault(p => p.Id == updateProduct.Id);
        if(exisiting is null) 
                return false    ;

         exisiting.Name = updateProduct.Name;
        exisiting.Price = updateProduct.Price;

        return true;

    }
    public bool DeleteProduct(Guid id)
    {
         var product = _products.FirstOrDefault(p => p.Id == id);

        if (product == null)
            return false;

        _products.Remove(product);

        _reviews.RemoveAll(r => r.ProductId == id);

        return true;
    }

    public bool ExistsByID (Guid productid) => _products.Any(p => p.Id == productid) ;
    public bool ExistsByName (string? Name) => _products.Any(p => string.Equals(p.Name,Name,StringComparison.OrdinalIgnoreCase)) ;
}