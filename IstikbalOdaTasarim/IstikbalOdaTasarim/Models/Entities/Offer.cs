using System.ComponentModel.DataAnnotations;

namespace IstikbalOdaTasarimAsistani.Models.Entities
{
    public class Offer
    {
        [Key] 
        public int Id { get; set; }
        [Required] 
        public string RoomImageUrl { get; set; } = string.Empty;
        public string DetectedColorHex { get; set; } = string.Empty;
        public decimal BudgetList { get; set; }
        public DateTime AnalysisDate { get; set; }= DateTime.Now;

    }
}
