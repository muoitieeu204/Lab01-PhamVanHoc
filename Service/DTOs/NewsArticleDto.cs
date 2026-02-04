using System.ComponentModel.DataAnnotations;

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
        [Required(ErrorMessage = "News title is required")]
        [StringLength(500, ErrorMessage = "News title cannot exceed 500 characters")]
        public string? NewsTitle { get; set; }

        [Required(ErrorMessage = "Headline is required")]
        [StringLength(300, ErrorMessage = "Headline cannot exceed 300 characters")]
        public string? HeadLine { get; set; }

        [Required(ErrorMessage = "News content is required")]
        public string? NewsContent { get; set; }

        [StringLength(200, ErrorMessage = "News source cannot exceed 200 characters")]
        public string? NewsSource { get; set; }

        [Required(ErrorMessage = "Category ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Category ID must be greater than 0")]
        public int CategoryID { get; set; }

        public bool NewsStatus { get; set; }

        [Required(ErrorMessage = "Created By ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Created By ID must be greater than 0")]
        public int CreatedById { get; set; }
    }

    public class UpdateNewsArticleDto
    {
        [Required(ErrorMessage = "News Article ID is required")]
        public int NewsArticleID { get; set; }

        [Required(ErrorMessage = "News title is required")]
        [StringLength(500, ErrorMessage = "News title cannot exceed 500 characters")]
        public string? NewsTitle { get; set; }

        [Required(ErrorMessage = "Headline is required")]
        [StringLength(300, ErrorMessage = "Headline cannot exceed 300 characters")]
        public string? HeadLine { get; set; }

        [Required(ErrorMessage = "News content is required")]
        public string? NewsContent { get; set; }

        [StringLength(200, ErrorMessage = "News source cannot exceed 200 characters")]
        public string? NewsSource { get; set; }

        [Required(ErrorMessage = "Category ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Category ID must be greater than 0")]
        public int CategoryID { get; set; }

        public bool NewsStatus { get; set; }

        [Required(ErrorMessage = "Updated By ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Updated By ID must be greater than 0")]
        public int UpdatedById { get; set; }
    }
}
