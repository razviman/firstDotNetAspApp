using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace api.Data
{
    public class ApplicationDBContext : IdentityDbContext<AppUser>
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> DbContextOptions) : base(DbContextOptions)
        {
        }

        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            new IdentityRole
            {
                Id = "b74ddd14-6340-4840-95c2-db12554843e5",
                Name = "Admin",
                NormalizedName = "ADMIN"
            };
            new IdentityRole
            {
                Id = "c74ddd14-6340-4840-95c2-db12554843e5",
                Name = "User",
                NormalizedName = "USER"
            };
        }

        public static implicit operator ApplicationBuilder(ApplicationDBContext v)
        {
            throw new NotImplementedException();
        }
    }
}