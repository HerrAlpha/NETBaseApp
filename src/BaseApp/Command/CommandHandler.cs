using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace mindra.Command
{
    public static class CommandHandler
    {
        public static void HandleCommand(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("No command provided. Use `dotnet run -- help` for available commands.");
                return;
            }

            string command = args[0].ToLower();

            switch (command)
            {
                case "create:model":
                    if (args.Length < 2)
                    {
                        Console.WriteLine("Usage: dotnet run -- create:model ModelName");
                        return;
                    }
                    CreateModel(args[1]);
                    break;

                case "create:controller":
                    if (args.Length < 2)
                    {
                        Console.WriteLine("Usage: dotnet run -- create:controller ControllerName");
                        return;
                    }
                    CreateController(args[1]);
                    break;

                case "create:view":
                    if (args.Length < 2)
                    {
                        Console.WriteLine("Usage: dotnet run -- create:view ViewName");
                        return;
                    }
                    CreateView(args[1]);
                    break;

                case "create:appkey":
                    CreateAppKey();
                    break;

                case "help":
                    Console.WriteLine("Available commands:");
                    Console.WriteLine("  dotnet run -- create:model ModelName");
                    Console.WriteLine("  dotnet run -- create:controller ControllerName");
                    Console.WriteLine("  dotnet run -- create:view ViewName");
                    Console.WriteLine("  dotnet run -- create:appkey");
                    break;

                default:
                    Console.WriteLine($"Unknown command: {command}");
                    break;
            }
        }

        public static void CreateModel(string modelName)
        {
            string modelsPath = Path.Combine("Models");
            string modelFilePath = Path.Combine(modelsPath, $"{modelName}.cs");
            string dbContextPath = Path.Combine("Data", "ApplicationDbContext.cs");

            // Pastikan folder Models ada
            if (!Directory.Exists(modelsPath))
                Directory.CreateDirectory(modelsPath);

            // Jika model sudah ada, hentikan eksekusi
            if (File.Exists(modelFilePath))
            {
                Console.WriteLine($"Model {modelName} sudah ada.");
                return;
            }

            // Buat file model baru
            string modelContent = $@"using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mindra.Models
{{
    public class {modelName}
    {{
        [Key]
        public Guid Id{modelName} {{ get; set; }} = Guid.NewGuid();

        // Tambahkan properti lain sesuai kebutuhan

        public DateTime CreatedAt {{ get; set; }} = DateTime.UtcNow;
        public DateTime UpdatedAt {{ get; set; }} = DateTime.UtcNow;
    }}
}}";

            File.WriteAllText(modelFilePath, modelContent);
            Console.WriteLine($"Model created: {modelFilePath}");

            // Tambahkan model ke ApplicationDbContext.cs
            UpdateApplicationDbContext(modelName, dbContextPath);
        }

        private static void UpdateApplicationDbContext(string modelName, string dbContextPath)
        {
            if (!File.Exists(dbContextPath))
            {
                Console.WriteLine("ApplicationDbContext.cs tidak ditemukan!");
                return;
            }

            string dbContextContent = File.ReadAllText(dbContextPath);

            // Cek apakah model sudah ada di DbContext
            if (dbContextContent.Contains($"DbSet<{modelName}>"))
            {
                Console.WriteLine($"DbSet<{modelName}> sudah ada di ApplicationDbContext.");
                return;
            }

            // Tambahkan DbSet ke dalam DbContext
            string newDbSet = $"    public DbSet<{modelName}> {modelName}s {{ get; set; }}\n";

            // Sisipkan sebelum `OnModelCreating`
            int index = dbContextContent.IndexOf("protected override void OnModelCreating");
            if (index != -1)
            {
                dbContextContent = dbContextContent.Insert(index, newDbSet);
                File.WriteAllText(dbContextPath, dbContextContent);
                Console.WriteLine($"DbSet<{modelName}> berhasil ditambahkan ke ApplicationDbContext.");
            }
            else
            {
                Console.WriteLine("OnModelCreating tidak ditemukan di ApplicationDbContext.");
            }
        }

        private static void CreateController(string controllerPath)
        {
            string directory = Path.GetDirectoryName(controllerPath) ?? "";
            string className = Path.GetFileName(controllerPath);

            if (string.IsNullOrEmpty(className))
            {
                Console.WriteLine("Invalid controller name.");
                return;
            }

            string namespaceName = directory.Replace("\\", ".");
            string filePath = Path.Combine("Controllers", controllerPath + "Controller.cs");

            if (!Directory.Exists(Path.Combine("Controllers", directory)))
                Directory.CreateDirectory(Path.Combine("Controllers", directory));

            string content = $@"using Microsoft.AspNetCore.Mvc;

namespace mindra.Controllers{(string.IsNullOrEmpty(namespaceName) ? "" : "." + namespaceName)}
{{
    public class {className}Controller : Controller
    {{
        public IActionResult Index()
        {{
            return View();
        }}
    }}
}}";

            File.WriteAllText(filePath, content);
            Console.WriteLine($"Controller created: {filePath}");
        }



        private static void CreateView(string viewName)
        {
            string path = Path.Combine("Views", viewName + ".cshtml");
            if (!Directory.Exists("Views"))
                Directory.CreateDirectory("Views");

            string content = "<h1>" + viewName + " View</h1>";
            File.WriteAllText(path, content);
            Console.WriteLine($"View created: {path}");
        }

        private static void CreateAppKey()
        {
            string envPath = ".env";
            string appKey = GenerateAppKey();

            if (!File.Exists(envPath))
            {
                File.WriteAllText(envPath, $"APP_KEY={appKey}\n");
                Console.WriteLine($"✅ APP_KEY generated and saved in {envPath}");
                return;
            }

            // Read existing file content
            string envContent = File.ReadAllText(envPath);
            if (Regex.IsMatch(envContent, @"^APP_KEY=.*$", RegexOptions.Multiline))
            {
                envContent = Regex.Replace(envContent, @"^APP_KEY=.*$", $"APP_KEY={appKey}", RegexOptions.Multiline);
                File.WriteAllText(envPath, envContent);
                Console.WriteLine($"✅ APP_KEY updated in {envPath}");
            }
            else
            {
                File.AppendAllText(envPath, $"\nAPP_KEY={appKey}\n");
                Console.WriteLine($"✅ APP_KEY added to {envPath}");
            }
        }

        private static string GenerateAppKey()
        {
            using var rng = RandomNumberGenerator.Create();
            byte[] keyBytes = new byte[32];
            rng.GetBytes(keyBytes);
            return Convert.ToBase64String(keyBytes);
        }
    }
}
