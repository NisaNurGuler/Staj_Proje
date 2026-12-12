using System;
using System.Collections.Generic;
using System.Linq;
using IstikbalOdaTasarimAsistani.Data;
using IstikbalOdaTasarimAsistani.Models.Entities;
using IstikbalOdaTasarimAsistani.Services.Abstract; 

namespace IstikbalOdaTasarimAsistani.Services.Concrete
{
    public class FurnitureRecommendationService : IFurnitureRecommendationService
    {
        private readonly ApplicationDbContext _context;

        public FurnitureRecommendationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Furniture> GetRecommendations(string detectedColorHex, decimal budgetLimit)
        {
            var allFurniture = _context.Furnitures.ToList();

            var budgetFriendly = allFurniture.Where(f => f.Price <= budgetLimit).ToList();

            var recommendedList = budgetFriendly.Where(f => IsColorHarmonious(detectedColorHex, f.ColorHex)).ToList();
            if (!recommendedList.Any())
            {
                return budgetFriendly.Take(5).ToList();
            }

            return recommendedList;
        }
        private bool IsColorHarmonious(string colorHex1, string colorHex2)
        {
            try
            {
                var c1 = System.Drawing.ColorTranslator.FromHtml(colorHex1);
                var c2 = System.Drawing.ColorTranslator.FromHtml(colorHex2);

                int brightness1 = (c1.R * 299 + c1.G * 587 + c1.B * 114) / 1000;
                int brightness2 = (c2.R * 299 + c2.G * 587 + c2.B * 114) / 1000;

                int brightnessDiff = Math.Abs(brightness1 - brightness2);

                return brightnessDiff > 100 || brightnessDiff < 30;
            }
            catch
            {
                return true; 
            }
        }
    }
}
