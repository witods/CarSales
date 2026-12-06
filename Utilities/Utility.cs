using Microsoft.EntityFrameworkCore;

namespace CarSales.Utilities
{
    public class Utility
    {
        public static int pageSize = 10;
        public static string AdminRoleName = "Admin";
        private const long MaxImageBytes = 2 * 1024 * 1024;
        private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        public static async Task<bool> IsValidPngAsync(IFormFile image)
        {
            if (image.Length == 0 || image.Length > MaxImageBytes)
            {
                return false;
            }

            byte[] header = new byte[PngSignature.Length];
            using Stream stream = image.OpenReadStream();
            int read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);

            return read == header.Length && header.AsSpan().SequenceEqual(PngSignature);
        }
        public static async Task<string?> UploadCarImage(IFormFile Image)
        {
           if (Image == null || !await IsValidPngAsync(Image))
            {
                return null;
            }

            string uploadsFolder = Path.Combine("wwwroot", "images", "cars");
            string uniqueFileName = $"{Guid.NewGuid()}.png";

            try
            {
                Directory.CreateDirectory(uploadsFolder);
                using FileStream stream = new FileStream(
                    Path.Combine(uploadsFolder, uniqueFileName), FileMode.Create);

                await Image.CopyToAsync(stream);

                return $"/images/cars/{uniqueFileName}";
            }
            catch (Exception)
            {
                return null;
            }
        }


        public static bool DeleteImage(string imagePath)
        {
            string fullPath = Path.Combine("wwwroot", imagePath.TrimStart('/'));
            try
            {
                if (Path.Exists(fullPath))
                {
                    // Delete the image file
                    File.Delete(fullPath);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static async Task<List<T>> GetPageAsync<T>(IQueryable<T> query, int pageNumber)
        {
            int page = Math.Clamp(pageNumber, 1, 100000);
            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
