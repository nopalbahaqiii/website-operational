using System;
using System.Text.Json;
using fkub_website.Helper;

namespace fkub_website.Extensions;

public static class HttpExtensions
{
  public static void AddPaginationHeader(this HttpResponse response, PaginationMetaData metaData)
  {
    var option = new JsonSerializerOptions
    {
      PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    response.Headers.Append("Pagination", JsonSerializer.Serialize(metaData, option));
  }
}
