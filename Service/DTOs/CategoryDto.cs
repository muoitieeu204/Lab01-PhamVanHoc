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
        public string? CategoryName { get; set; }
        public string? CategoryDescription { get; set; }
        public int ParentCategoryID { get; set; }
   public bool isActive { get; set; }
    }

    public class UpdateCategoryDto
    {
        public int CategoryID { get; set; }
        public string? CategoryName { get; set; }
        public string? CategoryDescription { get; set; }
        public int ParentCategoryID { get; set; }
   public bool isActive { get; set; }
 }
}
