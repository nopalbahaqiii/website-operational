using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using fkub_website.Models.Enum;

namespace fkub_website.Models;

[Table("Artikel")]
public class Artikels
{
  public int Id { get; set; }

  [Required]
  [Column("title")]
  public required string Title { get; set; }


  [Required]
  [Column("slug")]
  public required string Slug { get; set; }

  [Required]
  [Column("isi_article")]
  public required string Isi_article { get; set; }

  [Required]
  [Column("category")]
  [JsonConverter(typeof(JsonStringEnumConverter))]
  public Category Category { get; set; }

  [Required]
  [Column("date")]
  public DateTime Date { get; set; }

  [Required]
  [Column("picture_url")]
  public required string PictureUrl { get; set; }

  [Required]
  [Column("description")]
  public required string Description { get; set; }


  [Column("published_by")]
  public int? MemberId { get; set; }

  public Member? Member { get; set; }

  [Required]
  [Column("users_id")]  // atau nama lain yang kamu pilih
  public required string UsersId { get; set; }

  public Users? User { get; set; }

  [Column("public_id")]
  public string? PublicId { get; set; }

  [Column("edited")]
  public bool IsEdited { get; set; } = false;

}
