using System.Net;

namespace Infrastructure.Response;

public class PaginationResponse<T> : Response<T>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }

    public PaginationResponse(T data, int pageNumber, int pageSize, int totalRecords) : base(data)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalRecords = totalRecords;
        TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
    }
    
    public PaginationResponse(T data) : base(data)
    {
    }

    public PaginationResponse(HttpStatusCode statusCode, string message) : base(statusCode, message)
    {
    }
    
}