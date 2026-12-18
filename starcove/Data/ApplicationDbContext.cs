using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using starcove.Models;

namespace starcove.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Relation> Relations => Set<Relation>();
        public DbSet<SocialApp> SocialApps => Set<SocialApp>();
        public DbSet<Contact> Contacts => Set<Contact>();
        public DbSet<Backend> Backend => Set<Backend>();
        public DbSet<Memory> Memories => Set<Memory>();
        public DbSet<Fact> Facts => Set<Fact>();
    }
}
