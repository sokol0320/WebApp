using Microsoft.AspNetCore.Mvc;
using WebApp.Db;
using WebApp.Entities;
using WebApp.Models;

namespace WebApp.ViewComponents
{
    public class LogoViewComponent:ViewComponent
    {
        private readonly AgencyDBContext _context;
        private OptionModels _OptionModel;

        public LogoViewComponent(AgencyDBContext context)
        {
            _context = context;
            _OptionModel = new OptionModels(context);
        }
        public IViewComponentResult Invoke()
        {
            
            return View("Logo", _OptionModel.GetSiteLogo());
        }
    }
}
