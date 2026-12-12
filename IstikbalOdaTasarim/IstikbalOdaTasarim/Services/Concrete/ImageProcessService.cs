using System;
using System.IO;
using OpenCvSharp;
using System.Collections.Generic;
using System.Linq;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using IstikbalOdaTasarimAsistani.Services.Abstract;

using Point = OpenCvSharp.Point;
using Point2f = OpenCvSharp.Point;
using Size = OpenCvSharp.Point;

namespace IstikbalOdaTasarimAsistani.Services.Concrete
{
    public class ImageProcessService : IImageProcessService
    {
        public string ExtractDominantColor(string imagePath)
        {
            try
            {
                using (Image<Rgba32> image = Image.Load<Rgba32>(imagePath))
                {
                    var colorCounts = new Dictionary<string, int>();

                    for (int y = 0; y < image.Height; y += 10)
                    {
                        for (int x = 0; x < image.Width; x += 10)
                        {
                            Rgba32 pixel = image[x, y];

                            if ((pixel.R < 30 && pixel.G < 30 && pixel.B < 30) || (pixel.R > 230 && pixel.G > 230 && pixel.B > 230))
                                continue;

                            string hex = $"#{pixel.R:X2}{pixel.G:X2}{pixel.B:X2}";

                            if (colorCounts.ContainsKey(hex))
                                colorCounts[hex]++;
                            else
                                colorCounts[hex] = 1;
                        }
                    }

                    var dominantColor = colorCounts.OrderByDescending(x => x.Value).FirstOrDefault();
                    return dominantColor.Key ?? "#E5E5E5";
                }
            }
            catch (Exception)
            {
                return "#D3D3D3";
            }
        }

        public string DetectRoomContours(string inputFilePath)
        {
            try
            {
                using (Mat src = Cv2.ImRead(inputFilePath, ImreadModes.Color))
                using (Mat gray = new Mat())
                using (Mat edges = new Mat())
                {
                    if (src.Empty()) { return null; }

                    Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
                    Cv2.GaussianBlur(gray, gray, new OpenCvSharp.Size(5, 5), 0);
                    Cv2.Canny(gray, edges, 50, 150);

                    string fileName = "opencv_" + Path.GetFileName(inputFilePath);
                    string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);

                    Cv2.ImWrite(outputPath, edges);
                    return "/uploads/" + fileName;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        public string DetectRoomContoursWithPerspective(
            string roomImagePath,
            string furnitureImagePath,
            int roomWidth,
            int roomDepth,
            int furnitureWidth,
            int furnitureHeight,
            int furnitureDepth,
            int p1X, int p1Y,
            int p2X, int p2Y,
            int p3X, int p3Y,
            int p4X, int p4Y)
        {
            using (OpenCvSharp.Mat roomMat = OpenCvSharp.Cv2.ImRead(roomImagePath))
            using (OpenCvSharp.Mat furnitureMat = OpenCvSharp.Cv2.ImRead(furnitureImagePath, OpenCvSharp.ImreadModes.Unchanged))
            {
                if (roomMat.Empty() || furnitureMat.Empty()) return roomImagePath;

                OpenCvSharp.Point2f[] srcPoints = new OpenCvSharp.Point2f[]
                {
                    new OpenCvSharp.Point2f(0, 0),
                    new OpenCvSharp.Point2f(furnitureMat.Width, 0),
                    new OpenCvSharp.Point2f(furnitureMat.Width, furnitureMat.Height),
                    new OpenCvSharp.Point2f(0, furnitureMat.Height)
                };

                OpenCvSharp.Point2f[] dstPoints = new OpenCvSharp.Point2f[]
                {
                    new OpenCvSharp.Point2f(p1X, p1Y),
                    new OpenCvSharp.Point2f(p2X, p2Y),
                    new OpenCvSharp.Point2f(p3X, p3Y),
                    new OpenCvSharp.Point2f(p4X, p4Y)
                };

                using (OpenCvSharp.Mat matrix = OpenCvSharp.Cv2.GetPerspectiveTransform(srcPoints, dstPoints))
                using (OpenCvSharp.Mat warpedFurniture = new OpenCvSharp.Mat(roomMat.Size(), furnitureMat.Type(), new OpenCvSharp.Scalar(0, 0, 0, 0)))
                {
                    OpenCvSharp.Cv2.WarpPerspective(furnitureMat, warpedFurniture, matrix, roomMat.Size());

                    if (warpedFurniture.Channels() == 4)
                    {
                        OpenCvSharp.Mat[] channels = OpenCvSharp.Cv2.Split(warpedFurniture);
                        OpenCvSharp.Mat alpha = channels[3]; 

                        OpenCvSharp.Cv2.GaussianBlur(alpha, alpha, new OpenCvSharp.Size(3, 3), 0);

                        for (int y = 0; y < roomMat.Rows; y++)
                        {
                            for (int x = 0; x < roomMat.Cols; x++)
                            {
                                byte alphaVal = alpha.At<byte>(y, x);
                                if (alphaVal > 0)
                                {
                                    float factor = alphaVal / 255.0f;

                                    OpenCvSharp.Vec3b roomPixel = roomMat.At<OpenCvSharp.Vec3b>(y, x);
                                    OpenCvSharp.Vec3b furnPixel = new OpenCvSharp.Vec3b(
                                        channels[0].At<byte>(y, x),
                                        channels[1].At<byte>(y, x),
                                        channels[2].At<byte>(y, x)
                                    );

                                    OpenCvSharp.Vec3b blendedPixel = new OpenCvSharp.Vec3b(
                                        (byte)(furnPixel.Item0 * factor + roomPixel.Item0 * (1 - factor)),
                                        (byte)(furnPixel.Item1 * factor + roomPixel.Item1 * (1 - factor)),
                                        (byte)(furnPixel.Item2 * factor + roomPixel.Item2 * (1 - factor))
                                    );

                                    roomMat.Set(y, x, blendedPixel);
                                }
                            }
                        }

                        foreach (var c in channels) c.Dispose();
                    }
                    else
                    {
                        using (OpenCvSharp.Mat grayWarped = new OpenCvSharp.Mat())
                        using (OpenCvSharp.Mat mask = new OpenCvSharp.Mat())
                        {
                            OpenCvSharp.Cv2.CvtColor(warpedFurniture, grayWarped, OpenCvSharp.ColorConversionCodes.BGR2GRAY);
                            OpenCvSharp.Cv2.Threshold(grayWarped, mask, 1, 255, OpenCvSharp.ThresholdTypes.Binary);
                            warpedFurniture.CopyTo(roomMat, mask);
                        }
                    }
                }

                string fileName = "edited_room_" + Guid.NewGuid() + ".jpg";
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", fileName);
                OpenCvSharp.Cv2.ImWrite(outputPath, roomMat);

                return "/uploads/" + fileName;
            }
        }
    }
}