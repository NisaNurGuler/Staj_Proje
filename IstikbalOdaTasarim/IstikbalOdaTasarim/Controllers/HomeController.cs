using IstikbalOdaTasarimAsistani.Data;
using IstikbalOdaTasarimAsistani.Models;
using IstikbalOdaTasarimAsistani.Models.Entities;
using IstikbalOdaTasarimAsistani.Services.Abstract;
using IstikbalOdaTasarimAsistani.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System.Text.Json;

namespace IstikbalOdaTasarimAsistani.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IImageProcessService _imageProcessService;
        private readonly IFurnitureRecommendationService _furnitureRecommendationService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;
        
        public HomeController(
                IImageProcessService imageProcessService,
                IFurnitureRecommendationService furnitureRecommendationService,
                ApplicationDbContext context, IWebHostEnvironment webHostEnvironment,ILogger<HomeController> logger)
        {

            _webHostEnvironment = webHostEnvironment;
            _imageProcessService = imageProcessService;
            _furnitureRecommendationService = furnitureRecommendationService;
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            _logger.LogInformation("Ana sayfa ziyaret edildi");
            string savedImage = HttpContext.Session.GetString("UserRoomImage");
            if (!string.IsNullOrEmpty(savedImage))
            {
                return Index(null, 0, null, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
            }

            return View(new List<Furniture>());
        }

        [HttpPost]
        public IActionResult Index(IFormFile roomImage, decimal budget, string category, int width, int height, int depth,
                           int p1X, int p1Y, int p2X, int p2Y, int p3X, int p3Y, int p4X, int p4Y)
        {
            List<Furniture> recommendations = new List<Furniture>();

            #region 1. BÜTÇE VE ÖLÇÜLERİ SESSION'A KAYDET / GERİ YÜKLE
            if (budget > 0) HttpContext.Session.SetString("UserBudget", budget.ToString());
            else budget = decimal.TryParse(HttpContext.Session.GetString("UserBudget"), out var b) ? b : 50000;

            if (width > 0) HttpContext.Session.SetString("UserWidth", width.ToString());
            else width = int.TryParse(HttpContext.Session.GetString("UserWidth"), out var w) ? w : 400;

            if (height > 0) HttpContext.Session.SetString("UserHeight", height.ToString());
            else height = int.TryParse(HttpContext.Session.GetString("UserHeight"), out var h) ? h : 500;

            if (depth > 0) HttpContext.Session.SetString("UserDepth", depth.ToString());
            else depth = int.TryParse(HttpContext.Session.GetString("UserDepth"), out var d) ? d : 270;

            if (!string.IsNullOrEmpty(category) && category != "Kategori seçiniz...") HttpContext.Session.SetString("UserCategory", category);
            else category = HttpContext.Session.GetString("UserCategory") ?? "Tümü";

            if (p1X != 0) HttpContext.Session.SetString("p1X", p1X.ToString()); else p1X = int.TryParse(HttpContext.Session.GetString("p1X"), out var px1) ? px1 : 0;
            if (p1Y != 0) HttpContext.Session.SetString("p1Y", p1Y.ToString()); else p1Y = int.TryParse(HttpContext.Session.GetString("p1Y"), out var py1) ? py1 : 0;
            if (p2X != 0) HttpContext.Session.SetString("p2X", p2X.ToString()); else p2X = int.TryParse(HttpContext.Session.GetString("p2X"), out var px2) ? px2 : 0;
            if (p2Y != 0) HttpContext.Session.SetString("p2Y", p2Y.ToString()); else p2Y = int.TryParse(HttpContext.Session.GetString("p2Y"), out var py2) ? py2 : 0;
            if (p3X != 0) HttpContext.Session.SetString("p3X", p3X.ToString()); else p3X = int.TryParse(HttpContext.Session.GetString("p3X"), out var px3) ? px3 : 0;
            if (p3Y != 0) HttpContext.Session.SetString("p3Y", p3Y.ToString()); else p3Y = int.TryParse(HttpContext.Session.GetString("p3Y"), out var py3) ? py3 : 0;
            if (p4X != 0) HttpContext.Session.SetString("p4X", p4X.ToString()); else p4X = int.TryParse(HttpContext.Session.GetString("p4X"), out var px4) ? px4 : 0;
            if (p4Y != 0) HttpContext.Session.SetString("p4Y", p4Y.ToString()); else p4Y = int.TryParse(HttpContext.Session.GetString("p4Y"), out var py4) ? py4 : 0;
            #endregion

            string uniqueFileName = HttpContext.Session.GetString("UserRoomImage");

            if (roomImage != null && roomImage.Length > 0)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                uniqueFileName = Guid.NewGuid().ToString() + "_" + roomImage.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    roomImage.CopyTo(fileStream);
                }

                HttpContext.Session.SetString("UserRoomImage", uniqueFileName);
            }

            if (!string.IsNullOrEmpty(uniqueFileName))
            {
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", uniqueFileName);
                string detectedColor = _imageProcessService.ExtractDominantColor(filePath);

                var allDbFurniture = _context.Furnitures.ToList();
                recommendations = allDbFurniture.Where(f => f.Price <= budget).ToList();

                if (!string.IsNullOrEmpty(category) && category != "Tümü")
                {
                    recommendations = recommendations.Where(f => f.Category == category).ToList();
                }

                ViewBag.RoomImage = "/uploads/" + uniqueFileName;
                ViewBag.DetectedColor = detectedColor;
                ViewBag.Budget = budget;
                ViewBag.SelectedCategory = category;
                ViewBag.Width = width;
                ViewBag.Height = height;
                ViewBag.Depth = depth;

                ViewBag.p1X = p1X; ViewBag.p1Y = p1Y;
                ViewBag.p2X = p2X; ViewBag.p2Y = p2Y;
                ViewBag.p3X = p3X; ViewBag.p3Y = p3Y;
                ViewBag.p4X = p4X; ViewBag.p4Y = p4Y;

                var selectedFurniture = recommendations.FirstOrDefault();
                string openCvImagePath = null;

                if (selectedFurniture != null)
                {
                    string furniturePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        selectedFurniture.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));

                    openCvImagePath = _imageProcessService.DetectRoomContoursWithPerspective(
                        filePath,
                        furniturePath,
                        width,
                        height,
                        (int)selectedFurniture.Width,
                        (int)selectedFurniture.Height,
                        (int)selectedFurniture.Depth,
                        p1X, p1Y, p2X, p2Y, p3X, p3Y, p4X, p4Y);
                }
                ViewBag.OpenCvImage = openCvImagePath + "?v=" + DateTime.Now.Ticks;

                var offer = new Offer
                {
                    RoomImageUrl = "/uploads/" + uniqueFileName,
                    DetectedColorHex = detectedColor,
                    BudgetList = budget,
                    AnalysisDate = DateTime.Now
                };
                _context.Offers.Add(offer);
                _context.SaveChanges();
            }
            else
            {
                recommendations = _context.Furnitures.Where(f => f.Price <= budget).ToList();
            }

            return View(recommendations);
        }

        [HttpPost]
        public IActionResult PlaceFurniture([FromBody] PlaceFurnitureRequest request)
        {
            try
            {
                string roomPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                request.RoomImage.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));

                string furniturePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    request.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
                Furniture furniture = _context.Furnitures.FirstOrDefault(x => x.ImageUrl == request.ImageUrl);

                string result = _imageProcessService.DetectRoomContoursWithPerspective(
                    roomPath,
                    furniturePath,
                    request.RoomWidth,
                    request.RoomDepth,
                    request.FurnitureWidth,
                    request.FurnitureHeight,
                    request.FurnitureDepth,
                    request.p1X,
                    request.p1Y,
                    request.p2X,
                    request.p2Y,
                    request.p3X,
                    request.p3Y,
                    request.p4X,
                    request.p4Y);

                return Json(new
                {
                    success = true,
                    image = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogInformation("Odaya mobilya yerleştirildi. Mobilya ID:{ImageUrl}", request.ImageUrl);
                return Json(new { success = true });
            }
        }

        [HttpPost]
        public IActionResult AddToCart([FromBody] CartRequest request)
        {
            try
            {
                if (request == null || request.FurnitureId <= 0)
                {
                    return Json(new { success = false, message = "Geçersiz ürün ID bilgisi." });
                }

                var furniture = _context.Furnitures.FirstOrDefault(f => f.Id == request.FurnitureId);
                if (furniture == null)
                {
                    return Json(new { success = false, message = "Ürün veritabanında bulunamadı." });
                }

                var cart = HttpContext.Session.GetObjectFromJson<List<FurnitureCartViewModel>>("Cart") ?? new List<FurnitureCartViewModel>();

                var existingItem = cart.Find(x => x.Id == furniture.Id.ToString());
                if (existingItem != null)
                {
                    existingItem.Quantity += 1; 
                }
                else
                {
                    cart.Add(new FurnitureCartViewModel
                    {
                        Id = furniture.Id.ToString(),
                        Name = furniture.Name,
                        Price = furniture.Price,
                        ImageUrl = furniture.ImageUrl,
                        Quantity = 1
                    });
                }

                HttpContext.Session.SetObjectAsJson("Cart", cart);

                int totalQuantity = cart.Sum(x => x.Quantity);

                return Json(new
                {
                    success = true,
                    message = "Ürün başarıyla sepetinize eklendi.",
                    totalItems = totalQuantity,
                    totalCount = totalQuantity,
                    cartCount = totalQuantity,
                    count = totalQuantity
                });

                var userId = User.Identity?.Name ?? HttpContext.Session.Id;
                _logger.LogInformation("Kullanıcı {UserId} sepete {ProductId} ID'li {FurnitureName} mobilyasını seçti.", userId, furniture.Id,furniture.Name);
                return Ok();

                _logger.LogInformation("Sepete ürün eklendi. Mobilya ID: {FurnitureId}", request.FurnitureId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult RemoveFromCart([FromBody] CartRequest request)
        {
            try
            {
                if (request == null || request.FurnitureId <= 0)
                {
                    return Json(new { success = false, message = "Geçersiz istek." });
                }

                var cart = HttpContext.Session.GetObjectFromJson<List<FurnitureCartViewModel>>("Cart") ?? new List<FurnitureCartViewModel>();

                var itemToRemove = cart.Find(x => x.Id == request.FurnitureId.ToString());
                if (itemToRemove != null)
                {
                    cart.Remove(itemToRemove);
                }

                HttpContext.Session.SetObjectAsJson("Cart", cart);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult GetCartItems()
        {
            try
            {
                var cart = HttpContext.Session.GetObjectFromJson<List<FurnitureCartViewModel>>("Cart") ?? new List<FurnitureCartViewModel>();

                var cartItems = cart.Select(item => new {
                    id = item.Id,
                    name = item.Name,
                    price = item.Price,
                    imageUrl = item.ImageUrl,
                    quantity = item.Quantity
                }).ToList();

                decimal total = cart.Sum(item => item.Price * item.Quantity);
                int count = cart.Sum(item => item.Quantity);

                return Json(new { success = true, items = cartItems, total = total, count = count });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class CartRequest
        {
            public int FurnitureId { get; set; }
        }

        [HttpGet]
        public IActionResult GetFilteredFurnitures(string category, int width, int height, int depth, int budget, string roomImage)
        {
            ViewBag.RoomImage = roomImage;
            ViewBag.Budget = budget;
            ViewBag.Width = width;
            ViewBag.Height = height;
            ViewBag.Depth = depth;

            var query = _context.Furnitures.AsQueryable();

            if (!string.IsNullOrEmpty(category) && category != "Tümü")
            {
                query = query.Where(f => f.Category == category);
            }

            if (budget > 0)
            {
                query = query.Where(f => f.Price <= budget);
            }

            var result = query.ToList();
            return Json(result);
        }

        [HttpPost]
        public IActionResult ClearDesign()
        {
            try
            {
                string originalImage = HttpContext.Session.GetString("OriginalRoomImage");

                if (string.IsNullOrEmpty(originalImage))
                {
                    originalImage = "/uploads/default_room.jpg";
                }

                return Json(new { success = true, originalImage = originalImage });

                _logger.LogWarning("Kullanıcı odadaki tüm tasarıyı sıfırladı! ");
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult PlaceFurnitureOnBackground(string roomImageUrl, string furnitureImageUrl, int targetWidth, int yCoordinate)
        {
            try
            {
                if (string.IsNullOrEmpty(roomImageUrl) || string.IsNullOrEmpty(furnitureImageUrl))
                {
                    return Json(new { success = false, message = "Resim yolları eksik." });
                }

                string cleanRoomPath = roomImageUrl.TrimStart('/');
                string cleanFurniturePath = furnitureImageUrl.TrimStart('/');

                string physicalRoomPath = Path.Combine(_webHostEnvironment.WebRootPath, cleanRoomPath);
                string physicalFurniturePath = Path.Combine(_webHostEnvironment.WebRootPath, cleanFurniturePath);

                string fileExtension = Path.GetExtension(physicalRoomPath);
                string newFileName = $"edited_room_{Guid.NewGuid()}{fileExtension}";
                string physicalOutputPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", newFileName);
                string webOutputPath = $"/uploads/{newFileName}";

                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                using (Image arkaplan = Image.Load(physicalRoomPath))
                using (Image mobilya = Image.Load(physicalFurniturePath))
                {
                    double oran = (double)targetWidth / mobilya.Width;
                    int hedonYukseklik = (int)(mobilya.Height * oran);

                    mobilya.Mutate(x => x.Resize(targetWidth, hedonYukseklik, KnownResamplers.Bicubic));

                    int xBaslangic = (arkaplan.Width - mobilya.Width) / 2;
                    int yBaslangic = yCoordinate - mobilya.Height;

                    if (yBaslangic < 0) yBaslangic = 0;
                    if (yBaslangic + mobilya.Height > arkaplan.Height)
                        yBaslangic = arkaplan.Height - mobilya.Height;

                    arkaplan.Mutate(ctx => ctx.DrawImage(mobilya, new Point(xBaslangic, yBaslangic), 1f));

                    arkaplan.Save(physicalOutputPath);
                }

                return Json(new { success = true, newRoomImage = webOutputPath });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Resim işlenirken hata oluştu: " + ex.Message });
            }
        }

        // --- SEPETİM SAYFASI ---
        [HttpGet]
        public IActionResult Cart()
        {
            var cartItems = HttpContext.Session.GetObjectFromJson<List<FurnitureCartViewModel>>("Cart") ?? new List<FurnitureCartViewModel>();

            decimal totalPrice = 0;
            if (cartItems != null)
            {
                foreach (var item in cartItems)
                {
                    totalPrice += item.Price * item.Quantity;
                }
            }
            ViewBag.TotalPrice = totalPrice;
            string savedBudgetStr = HttpContext.Session.GetString("UserBudget");
            decimal userBudget = 50000;
            if(!string.IsNullOrEmpty(savedBudgetStr)&& decimal.TryParse(savedBudgetStr,out decimal savedBudget))
            {
                userBudget = savedBudget;
            }
            ViewBag.UserBudget=userBudget;
            return View(cartItems);
        }

        [HttpPost]
        public IActionResult RemoveFromCartDirect(string id)
        {
            try
            {
                var cartItems = HttpContext.Session.GetObjectFromJson<List<FurnitureCartViewModel>>("Cart") ?? new List<FurnitureCartViewModel>();
                var itemToRemove = cartItems.Find(x => x.Id == id);
                if (itemToRemove != null)
                {
                    cartItems.Remove(itemToRemove);
                }
                HttpContext.Session.SetObjectAsJson("Cart", cartItems);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        public class AddToCartRequest()
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public string ImageUrl { get; set; }
            public string FurnitureId { get; set; } 
        }
        
        public IActionResult Login()
        {
            return View();
        }
        
    }
}