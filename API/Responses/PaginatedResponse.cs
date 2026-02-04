namespace Lab01.API.Responses
{
    public class PaginatedResponse<T> : ApiResponse
    {
        public T? Data { get; set; }
        public PaginationMetadata? Pagination { get; set; }
    }
}
