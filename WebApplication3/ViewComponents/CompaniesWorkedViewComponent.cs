using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.ViewComponents;

public class CompaniesWorkedViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var companies = new List<string>();

        for (int i = 1; i <= 66; i++)
        {
            companies.Add($"https://itstep.az/dist/images/home/redesign/companies/icon{i}.png");
        }

        return View(companies);
    }
}