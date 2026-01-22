
using M02.Data;
using M02.Models;
using M02.Request;
using M02.Response;
using Microsoft.AspNetCore.Mvc;

namespace M02.Controller ;

[ApiController]
[Route("products")]
public class ProductController(ProductRepository repository) : ControllerBase
{
    [HttpOptions]
    public IActionResult OptionsProducts()
    {
        Response.Headers.Append("Allow","Get,PUT,POST,HEAD,OPTIONS,PTCH");
        return NoContent(); 
    }

    [HttpHead("{productId:guid}")]
    public IActionResult HeadPRoduct(Guid productId)
    {
        return repository.ExistsByID(productId) ? Ok() : NotFound();
    }

    [HttpGet("{productId:guid}", Name = "GetProductById")]
    public ActionResult<ProductResponse> GetProductById(Guid productId, bool review = false)
    {
        var product = repository.GetProductByID(productId);

        if ( product is null )
            return NotFound($"Product with Id '{productId}' not found");

        List<ProductReviews>? reviews = null;

        if (review == true)
        {
            reviews = repository.GetProductRevi(productId);
        }

        return ProductResponse.ProductModel(product, reviews);
    }

    [HttpGet]
    public IActionResult GetPaged(int page = 1 , int pagesize = 10)
    {
        page = Math.Max(1,page);
        pagesize = Math.Clamp(pagesize,1,100);

        int totalcount = repository.GetProductsCount();
        var produspaged =repository.GetPagedProducts(page, pagesize);
        var pagedproducs = PagedResults<ProductResponse>.Create(
            ProductResponse.ProductModels(produspaged),totalcount,page,pagesize
        );

        return Ok(pagedproducs) ;
    }

    [HttpPost]
    public IActionResult AddNewProduct(CreateProductReqeust request)
    {
       
        if ( repository.ExistsByName(request.Name))
        {
            return  Conflict("there is a product with the same name already exisit") ;
        }
        var product = new Product
        {
            Id = Guid.NewGuid() ,
            Name = request.Name ,
            Price = request.Price
        };
        repository.AddProduct(product) ;
        return CreatedAtRoute(routeName: nameof(GetProductById),
                              routeValues: new { productId = product.Id },
                              value: ProductResponse.ProductModel(product));
    }
   
    
}