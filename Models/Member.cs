using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using fkub_website.Models.Enum;
using Microsoft.EntityFrameworkCore;

namespace fkub_website.Models;

public class Member
{
  public int Id { get; set; }

  [Required]
  public required string FirstName { get; set; }

  [Required]
  public required string LastName { get; set; }
  public string Email { get; set; } = string.Empty;
  public DateTime HireDate { get; set; }

  [Required]
  [Precision(18, 2)]
  public decimal Salary { get; set; }

  [Required]
  public required string Departement { get; set; }

  [JsonConverter(typeof(JsonStringEnumConverter))]
  public Status Status { get; set; }
}
