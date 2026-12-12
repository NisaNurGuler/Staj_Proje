namespace IstikbalOdaTasarimAsistani.Models
{
    public class PlaceFurnitureRequest
    {
        public string RoomImage { get; set; }
        public string ImageUrl { get; set; }
        public int RoomWidth {  get; set; }
        public int RoomHeight { get; set; }
        public int RoomDepth { get; set; }
        public int FurnitureWidth { get; set; }
        public int FurnitureDepth { get; set; }
        public int FurnitureHeight { get; set; }



        public int p1X { get; set; }
        public int p1Y { get; set; }
        public int p2X { get; set; }
        public int p2Y { get; set; }
        public int p3X { get; set; }
        public int p3Y { get; set; }
        public int p4X { get; set; }
        public int p4Y { get; set; }
    }
}