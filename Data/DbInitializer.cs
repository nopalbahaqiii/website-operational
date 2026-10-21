using System;
using Microsoft.EntityFrameworkCore;

namespace fkub_website.Data;

public class DbInitializer
{
  public static async Task InitDb(WebApplication app)
  {
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider.GetRequiredService<DbStoreContext>();

    await SeedData(context);
  }

  private static async Task SeedData(DbStoreContext context)
  {
    context.Database.Migrate();

    if (context.Members.Any()) return;


  }
}
