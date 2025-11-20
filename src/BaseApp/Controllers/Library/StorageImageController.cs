using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System;
using System.IO;

namespace mindra.Controllers.Library
{
    public class StorageImageController
    {
        private readonly string _storageDirectory;

        public StorageImageController()
        {
            // Set the storage path to "wwwroot/images" relative to the base directory
            _storageDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

            // Ensure the directory exists
            Directory.CreateDirectory(_storageDirectory);
        }

        /// <summary>
        /// Saves the image bytes to the local storage with a unique filename.
        /// Returns the full path to the saved image.
        /// </summary>
        public string SaveMedia(byte[] fileBytes, string extension)
        {
            // Normalize extension and ensure it starts with a dot
            if (!extension.StartsWith("."))
                extension = "." + extension;

            // Generate a timestamped filename
            var fileName = $"file_{DateTime.Now:yyyyMMdd_HHmmssfff}{extension.ToLower()}";
            var filePath = Path.Combine(_storageDirectory, fileName);

            // Determine save logic based on file type
            switch (extension.ToLower())
            {
                case ".png":
                case ".jpg":
                case ".jpeg":
                case ".gif":
                    // Use ImageSharp to load and save image formats
                    using (var image = Image.Load<Rgba32>(fileBytes))
                    {
                        image.Save(filePath); // auto-detects format from extension
                    }
                    break;

                case ".mp4":
                case ".m4a":
                    // For video/audio, write raw bytes directly
                    File.WriteAllBytes(filePath, fileBytes);
                    break;

                default:
                    throw new NotSupportedException($"Extension '{extension}' is not supported.");
            }

            return Path.Combine("images", fileName).Replace("\\", "/");
        }
    }
}