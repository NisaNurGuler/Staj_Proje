using System.Collections.Generic;
using IstikbalOdaTasarimAsistani;
using IstikbalOdaTasarimAsistani.Models.Entities;
namespace IstikbalOdaTasarimAsistani.Services.Abstract
{
    public interface IFurnitureRecommendationService
    {
        List<Furniture> GetRecommendations(string detectedColorHex, decimal BudgetLimits);
    }
}
