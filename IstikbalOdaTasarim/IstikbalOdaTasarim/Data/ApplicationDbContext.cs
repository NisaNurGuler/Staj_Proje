using IstikbalOdaTasarimAsistani.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Audit.EntityFramework;

namespace IstikbalOdaTasarimAsistani.Data
{
    public class ApplicationDbContext : AuditDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        
        public DbSet<Furniture> Furnitures { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            /* 101=> Köşe Koltuk Takımı
             * 202=> TV Ünitesi
             * 303=> Orta Sehpa
             * 404=> Kitaplık
             * 505=> Koltuk Takımı
             */
            
            modelBuilder.Entity<Furniture>().HasData(
                new Furniture { Id = 1101, Name = "Legato Köşe Koltuk Takımı", Category = "Köşe Koltuk Takımı", Price = 54000, ColorHex = "#D2B48C", Width = 320, Height = 85, Depth = 200, ImageUrl = "/mobilyalar/kosekoltuktakimi/legato__kosekoltuktakimi_.png" },
                new Furniture { Id = 1202, Name = "Lavita TV Ünitesi", Category = "TV Ünitesi", Price = 12750, ColorHex = "#3E2723", Width = 210, Height = 50, Depth = 45, ImageUrl = "/mobilyalar/tvunitesi/lavita__tvunitesi_.png" },
                new Furniture { Id = 1303, Name = "Borneo Bohem Orta Sehpa", Category = "Orta Sehpa", Price = 10250, ColorHex = "#F5F5DC", Width = 110, Height = 42, Depth = 70, ImageUrl = "/mobilyalar/ortasehpa/borneo_bohem_ortasehpa_.png" },
                new Furniture { Id = 1505, Name = "Tetra Koltuk Takımı ", Category = "Koltuk Takımı", Price = 76500, ColorHex = "#454546", Width = 310, Height = 82, Depth = 200, ImageUrl = "/mobilyalar/koltuktakimi/tetra_koltuktakimi_.png" },
                new Furniture { Id = 2303, Name = "Briella Orta Sehpa", Category = "Orta Sehpa", Price = 13000, ColorHex = "#F5F5DC", Width = 110, Height = 42, Depth = 70, ImageUrl = "/mobilyalar/ortasehpa/briella_ortasehpa_.png" },
                new Furniture { Id = 1404, Name = "Daisy Kitaplık", Category = "Kitaplık", Price = 7500, ColorHex = "#D4B996", Width = 50, Height = 163, Depth = 50, ImageUrl = "/mobilyalar/kitaplik/Daisy_Kitaplik_.png" },
                new Furniture { Id = 2404, Name = "Lena Kitaplık", Category = "Kitaplık", Price = 12000, ColorHex = "#8F9499", Width = 93, Height = 163, Depth = 46, ImageUrl = "/mobilyalar/kitaplik/lena_kitaplik_.png" },
                new Furniture { Id = 3404, Name = "Molly Kitaplık", Category = "Kitaplık", Price = 18500, ColorHex = "#C2A683", Width = 85, Height = 172, Depth = 46, ImageUrl = "/mobilyalar/kitaplik/molly_kitaplik_.png" },
                new Furniture { Id = 4404, Name = "Vega Kitaplık", Category = "Kitaplık", Price = 12300, ColorHex = "#3E4246", Width = 97, Height = 167, Depth = 45, ImageUrl = "/mobilyalar/kitaplik/vega_kitaplik_.png" },
                new Furniture { Id = 2101, Name = "Legato Uzanmalı Köşe Koltuk Takımı", Category = "Köşe Koltuk Takımı", Price = 37000, ColorHex = "#6B8294", Width = 257, Height = 83, Depth = 152, ImageUrl = "/mobilyalar/kosekoltuktakimi/legato_uzanmali_kosekoltuktakimi_.png" },
                new Furniture { Id = 3101, Name = "Mitra Köşe Koltuk Takımı", Category = "Köşe Koltuk Takımı", Price = 61000, ColorHex = "#E7DFD3", Width = 290, Height = 76, Depth = 157, ImageUrl = "/mobilyalar/kosekoltuktakimi/mitra_kosekoltuktakimi_.png" },
                new Furniture { Id = 4101, Name = "Elizya S Köşe Koltuk Takımı", Category = "Köşe Koltuk Takımı", Price =46000, ColorHex = "#2E4057", Width = 250, Height = 81, Depth = 130, ImageUrl = "/mobilyalar/kosekoltuktakimi/elizyas_kosekoltuktakimi_.png" },
                new Furniture { Id = 2202, Name = "Lena TV Ünitesi", Category = "TV Ünitesi", Price = 12000, ColorHex = "#F4F3EF", Width = 180, Height = 66, Depth = 47, ImageUrl = "/mobilyalar/tvunitesi/lena_tvunitesi_.png" },
                new Furniture { Id = 3202, Name = "Shine TV Ünitesi", Category = "TV Ünitesi", Price = 21000, ColorHex = "#E3DDD3", Width = 202, Height = 64, Depth = 45, ImageUrl = "/mobilyalar/tvunitesi/shine_tvunitesi_.png" },
                new Furniture { Id = 4202, Name = "Vista TV Ünitesi", Category = "TV Ünitesi", Price = 11500, ColorHex = "#7D5C43", Width = 140, Height = 67, Depth = 46, ImageUrl = "/mobilyalar/tvunitesi/vista_tvunitesi_.png" },
                new Furniture { Id = 3303, Name = "Talia Orta Sehpa", Category = "Orta Sehpa", Price = 8900, ColorHex = "#5C4033", Width = 92, Height = 45, Depth = 92, ImageUrl = "/mobilyalar/ortasehpa/talia_ortasehpa_.png" },
                new Furniture { Id = 4303, Name = "Vista Orta Sehpa", Category = "Orta Sehpa", Price = 4600, ColorHex = "#4A3B32", Width = 85, Height = 85, Depth = 41, ImageUrl = "/mobilyalar/ortasehpa/vista_ortasehpa_.png" }

            );
        }
    }
}
