using Microsoft.AspNetCore.Mvc;
using WebApp.Entities;

namespace WebApp.ViewComponents
{
    public class NavigationMenuViewComponent : ViewComponent
    {
        private List<Navigate> _navigateThree;

        public NavigationMenuViewComponent()
        {
            _navigateThree = new List<Navigate>();
            _navigateThree.Add(new Navigate() { Id = 1, Title = "Главная", Href = "/", Order = 1, ParentID = null });

            Navigate about = new Navigate() { Id = 2, Title = "О Нас", Href = "/about/index", Order = 2, ParentID = null };
            Navigate contactus = new Navigate() { Id = 3, Title = "Связаться с нами", Href = "/about/contactus", ParentID = 2, Order = 1 };
            about.Childs.Add(contactus);
            Navigate cervices = new Navigate() { Id = 4, Title = "Услуги", Href = "/about/services", ParentID = 2, Order = 2 };
            about.Childs.Add(cervices);
            _navigateThree.Add(about);
        }

        public IViewComponentResult Invoke()
        {
            return View("NavigationMenu", _navigateThree);
        }
    }
}
