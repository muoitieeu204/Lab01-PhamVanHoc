using System.ComponentModel.DataAnnotations;

namespace Lab01.Service.DTOs
{
    public class CategoryDto
    {
        public int CategoryID { get; set; }
        public string? CategoryName { get; set; }
        public string? CategoryDescription { get; set; }
        public int ParentCategoryID { get; set; }
        public string? ParentCategoryName { get; set; }
        public bool isActive { get; set; }
    }

    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Category name is required")]
        [StringLength(200, ErrorMessage = "Category name cannot exceed 200 characters")]
        public string? CategoryName { get; set; }

        [StringLength(500, ErrorMessage = "Category description cannot exceed 500 characters")]
        public string? CategoryDescription { get; set; }

        public int ParentCategoryID { get; set; }

        public bool isActive { get; set; } = true;
    }

    public class UpdateCategoryDto
    {
        [Required(ErrorMessage = "Category ID is required")]
        public int CategoryID { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        [StringLength(200, ErrorMessage = "Category name cannot exceed 200 characters")]
        public string? CategoryName { get; set; }

        [StringLength(500, ErrorMessage = "Category description cannot exceed 500 characters")]
        public string? CategoryDescription { get; set; }

        public int ParentCategoryID { get; set; }

        public bool isActive { get; set; }
    }
}
