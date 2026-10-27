using System;
using fkub_website.Models;
using fkub_website.Models.Enum;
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

    modelBuilder.Entity<Artikels>().HasData(
      new Artikels
      {
        Id = 1,
        Title = "Dialog Lintas Agama Jakarta Barat",
        Slug = "dialog-lintas-agama-jakarta-barat",
        Isi_article = "FKUB Jakarta Barat menggelar dialog lintas agama yang dihadiri tokoh dari enam agama untuk membahas kerukunan di tingkat kelurahan.",
        Category = (Category)0,
        Date = new DateTime(2025, 1, 10),
        PictureUrl = "-",
        Description = "Dialog tokoh lintas agama tingkat kelurahan.",
        MemberId = 1,
      },
      new Artikels
      {
        Id = 2,
        Title = "Bakti Sosial Bersama Umat Lintas Agama",
        Slug = "bakti-sosial-bersama-umat-lintas-agama",
        Isi_article = "Ratusan relawan dari berbagai rumah ibadah membagikan paket sembako kepada warga yang membutuhkan di wilayah Jakarta Barat.",
        Category = (Category)0,
        Date = new DateTime(2025, 2, 14),
        PictureUrl = "-",
        Description = "Pembagian sembako oleh relawan lintas agama.",
        MemberId = 1,
      },
      new Artikels
      {
        Id = 3,
        Title = "Rapat Koordinasi FKUB DKI Jakarta",
        Slug = "rapat-koordinasi-fkub-dki-jakarta",
        Isi_article = "Rapat koordinasi tahunan membahas program kerja, evaluasi kegiatan, dan penguatan peran FKUB dalam menjaga kerukunan di ibu kota.",
        Category = (Category)0,
        Date = new DateTime(2025, 3, 5),
        PictureUrl = "-",
        Description = "Rapat tahunan program kerja dan evaluasi.",
        MemberId = 1,
        IsEdited = true
      },
      new Artikels
      {
        Id = 4,
        Title = "Peringatan Hari Toleransi Internasional",
        Slug = "peringatan-hari-toleransi-internasional",
        Isi_article = "Peringatan Hari Toleransi diisi dengan doa bersama, pentas seni budaya, dan penandatanganan komitmen menjaga kerukunan antarumat beragama.",
        Category = (Category)0,
        Date = new DateTime(2025, 4, 20),
        PictureUrl = "-",
        Description = "Doa bersama dan pentas budaya lintas agama.",
        MemberId = 1,
      },
      new Artikels
      {
        Id = 5,
        Title = "Pelatihan Moderasi Beragama untuk Pemuda",
        Slug = "pelatihan-moderasi-beragama-untuk-pemuda",
        Isi_article = "Pelatihan selama dua hari ini membekali pemuda dengan pemahaman moderasi beragama, komunikasi lintas iman, dan cara menangkal hoaks bernuansa SARA.",
        Category = (Category)0,
        Date = new DateTime(2025, 5, 18),
        PictureUrl = "-",
        Description = "Pelatihan moderasi beragama bagi pemuda.",
        MemberId = 1,
      }
    );
  }
}
