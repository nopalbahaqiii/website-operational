using System;
using fkub_website.Models;
using Microsoft.EntityFrameworkCore;

namespace fkub_website.Data;

public class DbStoreContext(DbContextOptions<DbStoreContext> options) : DbContext(options)
{
  public required DbSet<Member> Members { get; set; }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Member>().HasData(
      new Member
      {
        Id = 1,
        FirstName = "Naufal",
        LastName = "Baihaqi",
        Email = "nopal@gmail.com",
        HireDate = DateTime.UtcNow,
        Salary = 5000000,
        Departement = "Staff",
        Status = 0
      }
    );
  }
}
