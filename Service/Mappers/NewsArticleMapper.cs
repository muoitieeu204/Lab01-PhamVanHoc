using Lab01.Service.DTOs;
using Repository.Models;

namespace Lab01.Service.Mappers
{
    public static class NewsArticleMapper
    {
   public static NewsArticleDto ToDto(NewsArticle newsArticle)
      {
  return new NewsArticleDto
            {
    NewsArticleID = newsArticle.NewsArticleID,
     NewsTitle = newsArticle.NewsTitle,
       HeadLine = newsArticle.HeadLine,
       CreatedDate = newsArticle.CreatedDate,
 NewsContent = newsArticle.NewsContent,
NewsSource = newsArticle.NewsSource,
 CategoryID = newsArticle.CategoryID,
         CategoryName = newsArticle.Category?.CategoryName,
NewsStatus = newsArticle.NewsStatus,
          CreatedById = newsArticle.CreatedById,
      CreatedByName = newsArticle.CreatedBy?.AccountName,
UpdatedById = newsArticle.UpdatedById,
                UpdatedByName = newsArticle.UpdatedBy?.AccountName,
     ModifiedDate = newsArticle.ModifiedDate
      };
        }

        public static IEnumerable<NewsArticleDto> ToDto(IEnumerable<NewsArticle> newsArticles)
        {
     return newsArticles.Select(ToDto);
   }

      public static NewsArticle ToEntity(CreateNewsArticleDto dto)
        {
  return new NewsArticle
   {
   NewsTitle = dto.NewsTitle,
            HeadLine = dto.HeadLine,
         NewsContent = dto.NewsContent,
           NewsSource = dto.NewsSource,
        CategoryID = dto.CategoryID,
      NewsStatus = dto.NewsStatus,
           CreatedById = dto.CreatedById,
      CreatedDate = DateTime.Now,
        UpdatedById = dto.CreatedById,
ModifiedDate = DateTime.Now
            };
        }

        public static NewsArticle ToEntity(UpdateNewsArticleDto dto)
   {
       return new NewsArticle
            {
   NewsArticleID = dto.NewsArticleID,
         NewsTitle = dto.NewsTitle,
     HeadLine = dto.HeadLine,
        NewsContent = dto.NewsContent,
       NewsSource = dto.NewsSource,
   CategoryID = dto.CategoryID,
      NewsStatus = dto.NewsStatus,
                UpdatedById = dto.UpdatedById,
            ModifiedDate = DateTime.Now
            };
        }

        public static void UpdateEntity(NewsArticle entity, UpdateNewsArticleDto dto)
  {
 entity.NewsTitle = dto.NewsTitle;
        entity.HeadLine = dto.HeadLine;
            entity.NewsContent = dto.NewsContent;
  entity.NewsSource = dto.NewsSource;
 entity.CategoryID = dto.CategoryID;
 entity.NewsStatus = dto.NewsStatus;
            entity.UpdatedById = dto.UpdatedById;
 entity.ModifiedDate = DateTime.Now;
  }
    }
}
