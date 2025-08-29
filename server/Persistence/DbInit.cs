using Domain.Entity;

namespace Persistence
{
    public class DbInit
    {
        public static async Task SeedData(AppDbContext context)
        {
            List<string> categories = new List<string>() { "Học tập", "Thể thao", "Giải trí", "Việc nhà", "Khác" };
            if (!context.Categories.Any())
            {
                foreach (var category in categories)
                {
                    var cat = new Category
                    {
                        Name = category,
                        Description = $"Danh mục {category}"
                    };
                    await context.Categories.AddAsync(cat);
                }
                context.SaveChanges();
            }
            
        }
    }
}