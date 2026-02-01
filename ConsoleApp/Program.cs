using System.Text.RegularExpressions;
using WebPFileConverter;

namespace ConsoleApp
{
    internal class Program
    {
        static List<string> StartArgs;
        static string LaunchDirectory = Environment.CurrentDirectory;

        static List<string> GetDirImages(string launchDirectory)
        {
            return Directory.EnumerateFiles(launchDirectory)
                            .Where(file => WebPConverter.AllowedFormats.Contains(Path.GetExtension(file).ToLower()))
                            .ToList();
        }
        static List<string> GetFilesToConvert(List<string> images)
        {
            if (StartArgs.Contains("a")) {
                Console.WriteLine("Start agument : Converting all iamges");
                return images;
            }

            List<string> imageNames = images.Select(iamge => Path.GetFileName(iamge)).ToList();
            Console.WriteLine("Select images to convert");
            Dictionary<string, bool>? selectedFiles = CheckboxSelect.Select(imageNames);

            if (selectedFiles == null)
                return new List<string>();

            return selectedFiles.Where(kvp => kvp.Value)
                                .Select(kvp => $"{LaunchDirectory}\\{kvp.Key}")
                                .ToList();            
        }

        static int GetQuality()
        {
            int? number = StartArgs.Select(s => Regex.Match(s, @"^q:(\d+)$"))
                                   .Where(m => m.Success)
                                   .Select(m => int.Parse(m.Groups[1].Value))
                                   .FirstOrDefault();

            if (number != null && (number >= 1 && number <= 100))
            {
                Console.WriteLine($"Start agument : Quality {number}");
                return (int)number;
            }


            int quality = 85;
            Console.WriteLine($"Enter quality 1-100 (default: {quality}): ");
            while(true)
            {
                string input = Console.ReadLine();
                if (input == "")
                {
                    Console.SetCursorPosition(0, Console.CursorTop - 1);
                    Console.WriteLine(quality);
                    return quality;
                }
                else
                {
                    bool isValid = false;
                    bool isNumber = int.TryParse(input, out quality);
                    if (isNumber)
                    {
                        isValid = (quality >= 1 && quality <= 100);
                    }

                    if(isValid) 
                        return quality;

                    Console.SetCursorPosition(0, Console.CursorTop - 1);
                    Console.WriteLine($"{input} -  Not a valid value");
                }
            }
        }

        static bool? GetDeleteAfter()
        {
            if (StartArgs.Contains("d:y") || StartArgs.Contains("d:n"))
            {
                bool deleteAfter = StartArgs.Contains("d:y");
                Console.WriteLine($"Start agument : Leave soruce images after convert");
                return deleteAfter;
            }

            Console.Write($"Delete soruce images after convert ? (y/n): ");
            ConsoleKey? KeyPress;
            while (true)
            {
                KeyPress = Console.KeyAvailable ? Console.ReadKey(true).Key : null;
                if (KeyPress == null) continue;
                else if(KeyPress == ConsoleKey.Escape) return null;
                else if(KeyPress == ConsoleKey.Y || KeyPress == ConsoleKey.N)
                {
                    bool y = KeyPress == ConsoleKey.Y;
                    Console.Write(y ? "y" : "n");
                    return y;
                }
            }
        }

        static void Main(string[] args)
        {
            StartArgs = args.Select(arg => arg.Replace("-", "").ToLower()).ToList();

            //StartArgs.AddRange("a", "q:2");

            List<string> images = GetDirImages(LaunchDirectory);
            Console.WriteLine($"WebPConverter - Running in {LaunchDirectory}");
            Console.WriteLine($"Directory contians {images.Count} image{(images.Count == 1 ? "" : "s")}");

            if(images.Count == 0){
                Console.WriteLine("No images in folder");
                return;
            }

            List<string> filesToConvert = GetFilesToConvert(images);
            if(filesToConvert.Count == 0){
                Console.WriteLine("No files Selected");
                return;
            }

            int quality = GetQuality();

            bool? deleteAfter = GetDeleteAfter();
            if (deleteAfter == null)
            {
                Console.WriteLine("Aborted");
                return;
            }

            Console.WriteLine("\n\nConverting files");
            WebPConverter.ConverterFiles(filesToConvert, quality, (bool)deleteAfter, Console.WriteLine);                
        }
    }
}