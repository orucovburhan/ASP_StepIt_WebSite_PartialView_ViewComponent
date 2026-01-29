using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.ViewComponents;

public class EducationForAdultsViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var categories = new List<CategoryItem>
        {
            new ("Dizayn", "5 kursların", "https://fsx3.itstep.org/api/v1/files/dxroz0QV1nGijRi3LtIew_H4x4vd80En?inline=true&f=webp&h=515"),
            new ("Proqramlaşdırma", "1 kurs", "https://fsx3.itstep.org/api/v1/files/OXbyEb86yOm_7xv-4Z4_3XEAVQspxXVz?inline=true&f=webp&h=515"),
            new ("Şəbəkə texnologiyaları və kibertəhlükəsizlik", "1 kurs", "https://fsx3.itstep.org/api/v1/files/bJ5N4D676_yqrft9QSKGPVdqgHreRmla?inline=true&f=webp&h=515"),
            new ("Biznes", "1 kurs", "https://fsx3.itstep.org/api/v1/files/8rG0E8CdXtwMVffmsrKupM9nytxJL-wu?inline=true&f=webp&h=515")
        };

        return View(categories);
    }
}

public record CategoryItem(string Title, string Count, string ImagePath);