namespace Domain.Filters;

public class BaseFilter
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }

    public BaseFilter()
    {
        PageNumber = 1;
        PageSize = 10;
    }

    public BaseFilter(int pageNumber, int pageSize)
    {
        PageNumber = pageNumber > 0 ?  pageNumber : 1;
        PageSize = pageSize > 0 ?  pageNumber : 10;
    }
}