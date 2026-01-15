namespace Lab01.Service.DTOs
{
    public class NewsArticleDto
    {
        public int NewsArticleID { get; set; }
        public string? NewsTitle { get; set; }
        public string? HeadLine { get; set; }
 public DateTime CreatedDate { get; set; }
   public string? NewsContent { get; set; }
        public string? NewsSource { get; set; }
        public int CategoryID { get; set; }
        public string? CategoryName { get; set; }
        public bool NewsStatus { get; set; }
        public int CreatedById { get; set; }
        public string? CreatedByName { get; set; }
   public int UpdatedById { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime ModifiedDate { get; set; }
    }

    public class CreateNewsArticleDto
    {
        public string? NewsTitle { get; set; }
        public string? HeadLine { get; set; }
    public string? NewsContent { get; set; }
        public string? NewsSource { get; set; }
        public int CategoryID { get; set; }
        public bool NewsStatus { get; set; }
        public int CreatedById { get; set; }
    }

    public class UpdateNewsArticleDto
    {
        public int NewsArticleID { get; set; }
      public string? NewsTitle { get; set; }
        public string? HeadLine { get; set; }
        public string? NewsContent { get; set; }
        public string? NewsSource { get; set; }
        public int CategoryID { get; set; }
  public bool NewsStatus { get; set; }
        public int UpdatedById { get; set; }
    }
}
