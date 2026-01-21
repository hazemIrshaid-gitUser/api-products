
namespace M02.Models;

public class ProductReviews
{
    public Guid Id {get;set;}
    public Guid ProductId{get;set;}
    public string ReviewerName {get;set;} = string.Empty ;
    public int Stars{get;set;}
    
}