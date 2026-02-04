namespace Lab01.API.Responses
{
    public class PagedResponse<T> : ApiResponse
    {
        public T? Data { get; set; }
        public PaginationMetadata? Pagination { get; set; }
    }

    public class PaginationMetadata
    {
        public int Page { get; set; }
     public int PageSize { get; set; }
      public int TotalItems { get; set; }
        public int TotalPages { get; set; }
      public bool HasPrevious => Page > 1;
        public bool HasNext => Page < TotalPages;
    }
}
