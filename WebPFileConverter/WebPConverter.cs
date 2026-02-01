using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;

namespace WebPFileConverter
{
    public static class WebPConverter
    {
        public static readonly string[] AllowedFormats = { ".jpg", ".jpeg", ".png" };

        public static void ConverterFiles(List<string> files, int quality , bool deleteAfter , Action<string> logMethod)
        {
            foreach (string file in files)
            {
                string ext = Path.GetExtension(file);
                if (AllowedFormats.Contains(ext))
                {
                    string fileName = Path.GetFileNameWithoutExtension(file);
                    string path = Path.GetDirectoryName(file);
                    string savePath = path + "\\" + fileName + ".webp"; 
                    
                    try
                    {
                        Image image = Image.Load(file);
                        image.SaveAsWebp(savePath, new WebpEncoder(){
                            Quality = quality
                        });
                        logMethod($"Saving {savePath}");

                        if (deleteAfter)
                        {
                            File.Delete(file);
                            logMethod($"Deleting {file}");
                        }
                    }
                    catch(Exception ex) {
                        logMethod($"! {ex.Message}");
                    }

                }
            }
        }
    }
}
