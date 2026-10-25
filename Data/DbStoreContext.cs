using System;
using fkub_website.Models;
using Microsoft.EntityFrameworkCore;

namespace fkub_website.Data;

public class DbStoreContext(DbContextOptions<DbStoreContext> options) : DbContext(options)
{
  public required DbSet<Member> Members { get; set; }
  public required DbSet<Artikels> Artikels { get; set; }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Member>().HasData(
      new Member
      {
        Id = 1,
        FirstName = "Naufal",
        LastName = "Baihaqi",
        Email = "nopal@gmail.com",
        HireDate = new DateTime(2025, 1, 1),
        Salary = 5000000,
        Departement = "Staff",
        Status = 0
      }
    );
  }
}
