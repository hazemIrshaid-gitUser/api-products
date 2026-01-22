
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace M02.Response ;

public class PagedResults<T>
{
    public IEnumerable<T> Values{get;set;} = Enumerable.Empty<T>() ;
    public int ValuesCount{get;set;}
    public int Page {get;set;}
    public int PageSize {get;set;}

    public int TotalPages => (int)Math.Ceiling(ValuesCount/(double)PageSize);

    public bool HasPervious => Page > 1 ;
    public bool HasNext => Page < TotalPages ;

    private PagedResults(){}

    public static PagedResults<T> Create(IEnumerable<T> items , int Count, int PageNumer
    ,int pagesize)
    {
        return new PagedResults<T>
        {
            Values = items ,
            ValuesCount = Count,
            Page = PageNumer ,
            PageSize = pagesize
        };
    }

}