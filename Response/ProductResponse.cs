
using System.Collections.Specialized;
using M02.Models;

namespace M02.Response ;

public class ProductResponse
{   
    public Guid Id {get;set;}
    public string? Name{get;set;}
    public decimal Price{get;set;}
    public IEnumerable<ProductReviewResponse>? productReviews {get;set;}
    ProductResponse(){}
    
    public static ProductResponse ProductModel(Product product, IEnumerable<ProductReviews>? reviews = null)
    {
        if (product is null)
        {
            throw new ArgumentNullException(nameof(product),"Cannot create empty product");
        }
        var response = new ProductResponse
        {
            Id = product.Id ,
            Name= product.Name ,
            Price = product.Price
        };
        if (reviews != null)
        {
            response.productReviews = ProductReviewResponse.FromModels(reviews).ToList();
        };
        return response ;
    }

    public static IEnumerable<ProductResponse> ProductModels(IEnumerable<Product> products)
    {
        if (products is null)
        {
            throw new ArgumentNullException(nameof(products),"Cannot create empty product");
        }

        return products.Select(p => ProductModel(p));

    }
}