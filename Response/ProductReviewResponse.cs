
using M02.Models;

namespace M02.Response ;

public class ProductReviewResponse
{
    public Guid ReviewId {get;set;}
    public Guid ProductId{get;set;}
    public string ReviewerName {get;set;} = string.Empty ;
    public int Stars{get;set;}

    ProductReviewResponse(){}

    public static ProductReviewResponse FromModel(ProductReviews review)
    {
        if(review == null)
         throw new ArgumentNullException(nameof(review),"Cannot Create a review from empty response") ;

        return new ProductReviewResponse
        {
          ReviewId = review.Id,  
          ProductId = review.ProductId,  
          ReviewerName = review.ReviewerName,  
          Stars = review.Stars,  
        };
    }

    public static IEnumerable<ProductReviewResponse> FromModels(IEnumerable<ProductReviews> reviews)
    {
        if(reviews == null)
         throw new ArgumentNullException(nameof(reviews),"Cannot Create a review from empty response") ;

        return reviews.Select(FromModel) ;
    }
}