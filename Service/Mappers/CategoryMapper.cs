using Lab01.Service.DTOs;
using Repository.Models;

namespace Lab01.Service.Mappers
{
    public static class CategoryMapper
 {
   public static CategoryDto ToDto(Category category)
        {
            return new CategoryDto
   {
   CategoryID = category.CategoryID,
         CategoryName = category.CategoryName,
        CategoryDescription = category.CategoryDescription,
         ParentCategoryID = category.ParentCategoryID,
      ParentCategoryName = category.ParentCategory?.CategoryName,
   isActive = category.isActive
   };
        }

        public static IEnumerable<CategoryDto> ToDto(IEnumerable<Category> categories)
 {
     return categories.Select(ToDto);
        }

        public static Category ToEntity(CreateCategoryDto dto)
        {
     return new Category
        {
      CategoryName = dto.CategoryName,
   CategoryDescription = dto.CategoryDescription,
   ParentCategoryID = dto.ParentCategoryID,
       isActive = dto.isActive
       };
        }

        public static Category ToEntity(UpdateCategoryDto dto)
   {
          return new Category
            {
  CategoryID = dto.CategoryID,
   CategoryName = dto.CategoryName,
 CategoryDescription = dto.CategoryDescription,
ParentCategoryID = dto.ParentCategoryID,
   isActive = dto.isActive
   };
    }

        public static void UpdateEntity(Category entity, UpdateCategoryDto dto)
 {
            entity.CategoryName = dto.CategoryName;
   entity.CategoryDescription = dto.CategoryDescription;
        entity.ParentCategoryID = dto.ParentCategoryID;
    entity.isActive = dto.isActive;
        }
    }
}
