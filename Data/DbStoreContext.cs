using System;
using fkub_website.Models;
using Microsoft.EntityFrameworkCore;

namespace fkub_website.Data;

public class DbStoreContext(DbContextOptions<DbStoreContext> options) : DbContext(options)
{
  public required DbSet<Member> Members { get; set; }
}
