using Lab01.Repository.Implementations;
using Lab01.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab01.Repository
{
    public static class DependencyInjection
    {
       public static IServiceCollection AddRepositoryDI (this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<FUNewsManagementSystemDBContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            //services.AddScoped<typeof(IGenericRepository), typeof(GenericRepository) > ();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ISystemAccountRepository, SystemAccountRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<INewsArticleRepository, NewsArticleRepository>();
            return services;
        }
    }

}
