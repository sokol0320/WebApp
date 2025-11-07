using WebApp.Db;
using WebApp.Entities;

namespace WebApp.Models
{
    public class OptionModels
    {
        private AgencyDBContext _agencyDBContext;
        public OptionModels(AgencyDBContext agencyDBContext)
        {
            _agencyDBContext = agencyDBContext;
        }

        public IEnumerable<Option> GetSocialLinks()
        {
            return _agencyDBContext.Options.Where(o => o.Relation == "social-link").OrderBy(o => o.Order).ToList();
        }

        internal IEnumerable<Option> GetContactInformation()
        {
            return _agencyDBContext.Options.Where(o => o.Relation == "contact-info").OrderBy(o => o.Order).ToList();
        }

        public Option? GetSiteLogo()
        {
            return _agencyDBContext.Options.FirstOrDefault(o => o.Name == "site-logo");
        }
    }
}
