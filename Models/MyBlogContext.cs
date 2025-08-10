using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.General;
using razorweb.models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace razorweb.models
{
    public class MyBlogContext : IdentityDbContext<AppUser>
    {
        public MyBlogContext(DbContextOptions<MyBlogContext> options) : base(options)
        {
            //.....
        }
        //Lop co so 
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //
            foreach (var entitiType in modelBuilder.Model.GetEntityTypes())
            {
                var tableName = entitiType.GetTableName();
                if (tableName.StartsWith("AspNet"))
                {
                    entitiType.SetTableName(tableName.Substring(6));
                }
            }
        }
        //Khai bao bang
        public DbSet<Article> articles { get; set; }
        
    }
}