using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PC_Service.Data.Entities;
using System.Reflection.Emit;

namespace PC_Service.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<AppUser> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = "1",
                Name = PC_Service.Data.Constants.UserRoles.Admin,
                NormalizedName = PC_Service.Data.Constants.UserRoles.Admin.ToUpper()
            },
            new IdentityRole
            {
                Id = "2",
                Name = PC_Service.Data.Constants.UserRoles.Technician,
                NormalizedName = PC_Service.Data.Constants.UserRoles.Technician.ToUpper()
            },
            new IdentityRole
            {
                Id = "3",
                Name = PC_Service.Data.Constants.UserRoles.User,
                NormalizedName = PC_Service.Data.Constants.UserRoles.User.ToUpper()
            });
        }
    }
}
