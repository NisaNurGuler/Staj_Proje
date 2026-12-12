using IstikbalOdaTasarimAsistani.Data;
using IstikbalOdaTasarimAsistani.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using IstikbalOdaTasarimAsistani.Helpers;
using Microsoft.Extensions.Caching.Memory;
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using IstikbalOdaTasarimAsistani.Hubs;

namespace IstikbalOdaTasarimAsistani.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class TasarimApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IHubContext<NotificationHub> _hubContext;
        public TasarimApiController(ApplicationDbContext context, IMemoryCache cache,IMapper mapper,IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _cache = cache;
            _mapper = mapper;
            _hubContext = hubContext;
        }

        // --- KULLANICI KAYIT (REGISTER - MYSQL) ---
        [Authorize(Roles = "Admin")]
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { message = "Geçersiz istek verisi." });
            }

            var existingUser = _context.Users.FirstOrDefault(u => u.KullaniciAdi.ToLower() == request.KullaniciAdi.ToLower());
            if (existingUser != null)
            {
                return BadRequest(new { message = "Bu kullanıcı adı zaten alınmış." });
            }

            var newUser=_mapper.Map<User>(request);

            newUser.SifreHash = PasswordHasher.HashPassword(request.Sifre);
            newUser.Role = "User";

            _context.Users.Add(newUser);
            _context.SaveChanges();

            return Ok(new { message = $"'{request.KullaniciAdi}' kullanıcısı veritabanına başarıyla kaydedildi." });

        }

        // GİRİŞ VE TOKEN ÜRETME 
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.KullaniciAdi) || string.IsNullOrEmpty(model.Sifre))
            {
                return BadRequest(new { message = "Kullanıcı adı veya şifre boş olamaz." });
            }

            string userRole = "User";
            bool isValidUser = false;

            // Sabit Admin Kontrolü
            if (model.KullaniciAdi == "admin" && model.Sifre == "admin132")
            {
                isValidUser = true;
                userRole = "Admin";
            }
            else
            {
                if(_context != null)
                {
                    var dbUser = _context.Users.FirstOrDefault(u => u.KullaniciAdi.ToLower() == model.KullaniciAdi.ToLower());
                    if (dbUser != null)
                    {
                        isValidUser = PasswordHasher.VerifyPassword(model.Sifre, dbUser.SifreHash);
                        userRole = dbUser.Role;
                    }
                }
            }

            if (!isValidUser)
            {
                return Unauthorized(new { message = "Kullanıcı adı veya şifre hatalı." });
            }

            // JWT Token Üretme 
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes("JwtAnahtarimiz12345!JwtAnahtarimiz12345!JwtAnahtarimiz12345!JwtAnahtarimiz12345!");
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, model.KullaniciAdi),
                    new Claim(ClaimTypes.Role, userRole)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return Ok(new
            {
                Token = tokenString,
                Kullanici = model.KullaniciAdi,
                Rol = userRole
            });
        }

        /// <summary>
        /// API servisinin aktif olup olmadığını kontrol eder.
        /// </summary>
        [HttpGet("durum")]
        public async Task<IActionResult> GetStatus()
        {
            string cacheKey = "api_durum_bilgisi";

            if (!_cache.TryGetValue(cacheKey, out string cacheTarih))
            {
                cacheTarih = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

                _cache.Set(cacheKey, cacheTarih, cacheOptions);
            }
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", "Test bildirimi gönderildi");

            return Ok(new
            {
                Mesaj = "İstikbal API Başarıyla Çalışıyor",
                Tarih = cacheTarih
            });

        }

        /// <summary>
        /// Veri tabanındaki tüm mobilyaları listeler.
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet("mobilyalar")]
        public IActionResult GetFurnitures()
        {
            var mobilyalar = _context.Furnitures.ToList();
            if (!mobilyalar.Any())
            {
                return Ok(new { Mesaj = "Veritabanına bağlandı ama Furnitures Tablosu şu an boş!" });
            }
            return Ok(mobilyalar);
        }

        /// <summary>
        /// Belirtilen ID'ye sahip tek bir mobilyanın detaylarını getirir.
        /// </summary>
        [HttpGet("mobilya/{id}")]
        public IActionResult GetById(int id)
        {
            var mobilya = _context.Furnitures.FirstOrDefault(x => x.Id == id);
            if (mobilya == null)
                return NotFound(new { Mesaj = "Aradığınız ID'ye ait mobilya bulunamadı!" });

            return Ok(mobilya);
        }

        /// <summary>
        /// Kategori adına göre mobilyaları filtreler.
        /// </summary>
        [HttpGet("kategori/{category}")]
        public IActionResult GetByCategory(string category)
        {
            var urunler = _context.Furnitures.Where(x => x.Category.ToLower().Contains(category.ToLower())).ToList();
            if (!urunler.Any())
            {
                return NotFound(new { Mesaj = $"{category} kategorisinde ürün bulunamadı." });
            }
            return Ok(urunler);
        }

        /// <summary>
        /// Belirtilen minimum ve maksimum fiyat aralığına göre ürünleri filtreler.
        /// </summary>
        [HttpGet("fiyat-filtre")]
        public IActionResult GetByPriceRange(decimal min, decimal max)
        {
            var urunler = _context.Furnitures.Where(x => x.Price >= min && x.Price <= max).ToList();
            return Ok(urunler);
        }

        /// <summary>
        /// Veri tabanına yeni bir mobilya kaydı ekler.
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPost("ekle")]
        public IActionResult AddFurniture([FromBody] Furniture yeniMobilya)
        {
            if (yeniMobilya == null)
                return BadRequest(new { Mesaj = "Gönderilen veri boş olamaz!" });

            _context.Furnitures.Add(yeniMobilya);
            _context.SaveChanges();

            return Ok(new { Mesaj = "Yeni ürün başarıyla eklendi", Urun = yeniMobilya });
        }

        /// <summary>
        /// Belirtilen ID'ye sahip mobilyayı siler.
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpDelete("sil/{id}")]
        public IActionResult DeleteFurniture(int id)
        {
            var mobilya = _context.Furnitures.FirstOrDefault(x => x.Id == id);
            if (mobilya == null)
                return NotFound(new { Mesaj = $"{id} ID'li silinecek mobilya bulunamadı!" });

            _context.Furnitures.Remove(mobilya);
            _context.SaveChanges();

            return Ok(new { Mesaj = $"{id} ID'li ürün başarıyla silindi", SilinenUrun = mobilya });
        }

        /// <summary>
        /// Var olan bir mobilyanın bilgilerini günceller.
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPut("guncelle/{id}")]
        public IActionResult UpdateFurniture(int id, [FromBody] Furniture guncelMobilya)
        {
            var mevcutMobilya = _context.Furnitures.FirstOrDefault(x => x.Id == id);
            if (mevcutMobilya == null)
                return NotFound(new { Mesaj = $"{id} ID'li güncellenecek mobilya bulunamadı!" });

            mevcutMobilya.Name = guncelMobilya.Name;
            mevcutMobilya.Category = guncelMobilya.Category;
            mevcutMobilya.Price = guncelMobilya.Price;
            mevcutMobilya.Width = guncelMobilya.Width;
            mevcutMobilya.Height = guncelMobilya.Height;
            mevcutMobilya.Depth = guncelMobilya.Depth;
            mevcutMobilya.ColorHex = guncelMobilya.ColorHex;
            mevcutMobilya.ImageUrl = guncelMobilya.ImageUrl;

            _context.SaveChanges();

            return Ok(new { Mesaj = $"{id} ID'li mobilya başarıyla güncellendi!", Urun = mevcutMobilya });
        }

        [HttpGet("ara/{kelime}")]
        public IActionResult Search(string kelime)
        {
            var sonuclar = _context.Furnitures.Where(x => x.Name.ToLower().Contains(kelime.ToLower())).ToList();
            if (!sonuclar.Any())
                return NotFound(new { Mesaj = $"'{kelime}' ile eşleşen mobilya bulunamadı." });

            return Ok(sonuclar);
        }

        [HttpGet("istatistikler")]
        public IActionResult GetStats()
        {
            if (!_context.Furnitures.Any())
            {
                return Ok(new { Mesaj = "Veritabanında ürün olmadığı için istatistik hesaplanamadı." });
            }

            var toplamUrun = _context.Furnitures.Count();
            var enPahaliUrun = _context.Furnitures.OrderByDescending(x => x.Price).FirstOrDefault();
            var ortalamaFiyat = _context.Furnitures.Average(x => x.Price);

            return Ok(new
            {
                ToplamMobilyaSayisi = toplamUrun,
                EnPahaliMobilya = enPahaliUrun?.Name,
                EnPahaliFiyat = enPahaliUrun?.Price,
                OrtalamaFiyat = Math.Round(ortalamaFiyat, 2)
            });
        }

        [HttpGet("siralama")]
        public IActionResult GetSorted(string tip = "artan")
        {
            var query = _context.Furnitures.AsQueryable();
            if (tip.ToLower() == "azalan")
                query = query.OrderByDescending(x => x.Price);
            else
                query = query.OrderBy(x => x.Price);

            return Ok(query.ToList());
        }
    }

    // --- MODEL SINIFLARI ---
    public class LoginModel
    {
        public string KullaniciAdi { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        public string KullaniciAdi { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
    }
}