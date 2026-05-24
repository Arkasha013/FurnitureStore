using FurnitureStore.Web.Models;

namespace FurnitureStore.Web.Data;

public static class DbInitializer
{
    public static void Initialize(ApplicationContext context)
    {
        context.Database.EnsureCreated();

        if (context.FurnitureItems.Any())
            return;

        var items = new FurnitureItem[]
        {
            new FurnitureItem { Name = "Диван Комфорт", Description = "Угловой диван с механизмом трансформации", Price = 45990m, Category = "Диваны", ImageUrl = "/images/divan_komfort.jpg" },
            new FurnitureItem { Name = "Диван Люкс", Description = "Прямой диван с велюровой обивкой", Price = 68990m, Category = "Диваны", ImageUrl = "/images/divan_lyuks.jpg" },
            new FurnitureItem { Name = "Стол обеденный Дуб", Description = "Раздвижной стол из массива дуба", Price = 18990m, Category = "Столы", ImageUrl = "/images/stol_dub.jpg" },
            new FurnitureItem { Name = "Стул офисный", Description = "Эргономичный стул с регулировкой", Price = 5990m, Category = "Стулья", ImageUrl = "/images/stul_ofisny.jpg" },
            new FurnitureItem { Name = "Кровать двуспальная", Description = "С ортопедическим основанием", Price = 32990m, Category = "Кровати", ImageUrl = "/images/krovat.jpg" },
            new FurnitureItem { Name = "Шкаф-купе", Description = "Вместительный шкаф с зеркалами", Price = 49990m, Category = "Шкафы", ImageUrl = "/images/shkaf_kupe.jpg" },
        };

        context.FurnitureItems.AddRange(items);
        context.SaveChanges();
    }
}