using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> Lines => Set<OrderLine>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Product>().HasOne(p => p.Section).WithOne(s => s.Product)
            .HasForeignKey<ProductCategory>(s => s.ProductId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<Member>().HasIndex(m => m.Email).IsUnique();
        model.Entity<Order>().HasOne(o => o.Member).WithMany().OnDelete(DeleteBehavior.Restrict);
        model.Entity<OrderLine>().HasOne(l => l.Product).WithMany().OnDelete(DeleteBehavior.Restrict);
        model.Entity<Order>().HasMany(o => o.Lines).WithOne().HasForeignKey(l => l.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Initialize()
    {
        bool created = Database.EnsureCreated();
        // Частичный уникальный индекс ограничивает число администраторов даже в старой базе.
        Database.ExecuteSqlRaw("CREATE UNIQUE INDEX IF NOT EXISTS IX_SingleOwner ON Members(IsAdmin) WHERE IsAdmin = 1");
        if (!created)
        {
            // До появления страницы оформления в заказах не было пункта выдачи.
            using var upgrade = Database.BeginTransaction();
            var columns = Database.SqlQueryRaw<string>("SELECT name AS Value FROM pragma_table_info('Orders')").ToList();
            if (!columns.Contains("Pickup"))
                Database.ExecuteSqlRaw("ALTER TABLE Orders ADD COLUMN Pickup TEXT NOT NULL DEFAULT 'Вайс-Сити'");
            // Переход с предыдущей версии: переносим категории без смены ID товаров.
            var productColumns = Database.SqlQueryRaw<string>("SELECT name AS Value FROM pragma_table_info('Products')").ToList();
            if (productColumns.Contains("Category"))
            {
                Database.ExecuteSqlRaw("""
                    CREATE TABLE "ProductCategories" (
                        "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                        "ProductId" INTEGER NOT NULL REFERENCES "Products"("Id") ON DELETE CASCADE,
                        "Category" TEXT NOT NULL
                    );
                    CREATE UNIQUE INDEX "IX_ProductCategories_ProductId" ON "ProductCategories" ("ProductId");
                    INSERT INTO "ProductCategories" ("ProductId", "Category")
                        SELECT "Id", "Category" FROM "Products" WHERE "Category" <> '';
                    ALTER TABLE "Products" DROP COLUMN "Category";
                    """);
            }
            upgrade.Commit();
            return;
        }
        Articles.AddRange(Guide.Articles());
        Products.AddRange(
            new Product { Name = "Футболка Vice City", Category = "Одежда", Price = 1890, Image = "shirt", Description = "Чёрная футболка с градиентной надписью Vice City в розовых и синих тонах." },
            new Product { Name = "Кепка GTA VI", Category = "Аксессуары", Price = 1290, Image = "cap", Description = "Розовая бейсболка с изогнутым козырьком и синим логотипом Grand Theft Auto VI." },
            new Product { Name = "Шопер GTA VI", Category = "Аксессуары", Price = 890, Image = "tote", Description = "Розовая сумка из плотной ткани с длинными ручками и крупным синим логотипом VI." },
            new Product { Name = "Постер «Карта Леониды»", Category = "Для дома", Price = 1190, Image = "poster", Description = "Двусторонний постер. На одной стороне — карта штата Леонида, на другой — обложка GTA VI." },
            new Product { Name = "Кружка Macca & Friends", Category = "Для дома", Price = 650, Image = "mug", Description = "Чёрная кружка с яркими персонажами и надписью Vice City в центре рисунка." },
            new Product { Name = "Значки Local Legends", Category = "Аксессуары", Price = 390, Image = "pins", Description = "Набор эмалированных значков с логотипами местных брендов и заведений Леониды." });
        SaveChanges();
    }
}
