using Microsoft.EntityFrameworkCore;
using mindra.Models;

namespace mindra.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() { } // 👈 Parameterless constructor

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
    public DbSet<UserPermission> UserPermissions { get; set; }
    public DbSet<PersonalAccessToken> PersonalAccessTokens { get; set; }
    public DbSet<UserPicture> UserPictures { get; set; }
    public DbSet<GoogleAuth> GoogleAuths { get; set; }
    public DbSet<ResetPassword> ResetPasswords { get; set; }
protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

         public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}