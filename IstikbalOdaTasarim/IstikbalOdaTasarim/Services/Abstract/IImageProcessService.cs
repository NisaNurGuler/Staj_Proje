namespace IstikbalOdaTasarimAsistani.Services.Abstract
{
    public interface IImageProcessService
    {
        string ExtractDominantColor(string imagePath);
        string DetectRoomContours(string inputFilePath);
        string DetectRoomContoursWithPerspective(string roomPath, string furniturePath, int roomWidth,
            int roomDepth,
            int furnitureWidth,
            int furnitureHeight,
            int furnitureDepth,
            int p1X, int p1Y, int p2X, int p2Y, int p3X, int p3Y, int p4X, int p4Y);

    }
}
