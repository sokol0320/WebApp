using Microsoft.EntityFrameworkCore;
using WebApp.Entities;

namespace WebApp.Db
{
    public class AgencyDBContext:DbContext
    {
        public AgencyDBContext(DbContextOptions<AgencyDBContext> options)
            :base(options)
        {
        }

        public DbSet<Option> Options { get; set; }
        public DbSet<Navigate> Navigates { get; set; }
        public DbSet<ClientMessage> ClientMessages { get; set; }

    }
}
