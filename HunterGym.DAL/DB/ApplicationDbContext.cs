using HunterGym.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HunterGym.DAL.DB
{
    public class ApplicationDBcontext : IdentityDbContext<ApplicationUser>
    {

        public ApplicationDBcontext(DbContextOptions<ApplicationDBcontext> options) : base(options)
        {

        }
        public DbSet<Member> members { get; set; }
        public DbSet<Owner> owners { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<IdentityRole>().HasData(
         new IdentityRole
         {
             Id = "1",  
             Name = "Owner",
             NormalizedName = "OWNER",
             ConcurrencyStamp = "a1b2c3d4-e5f6-7890-1234-56789abcdef0" // also fix this
         },
         new IdentityRole
         {
             Id = "2",  
             Name = "Worker",
             NormalizedName = "WORKER",
             ConcurrencyStamp = "f1c5d7d4-5d2e-42d6-a93f-1c5d6d7e8f91" // also fix this
         }
            );

            
        }
    }
}

