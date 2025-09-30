using System.Drawing;
using Tesseract;

namespace PyxisNice.Utils
{
    public static class ImageCapture
    {
        public static string CapturarTelaEExtrairNumero(Rectangle bounds, string tessdataPath, string language = "eng")
        {
            string screenshotPath = "screenshot.png";

            try
            {
                using (Bitmap screenshot = new Bitmap(bounds.Width, bounds.Height))
                {
                    using (Graphics graphics = Graphics.FromImage(screenshot))
                    {
                        graphics.CopyFromScreen(new Point(bounds.X, bounds.Y), Point.Empty, bounds.Size);
                    }
                    screenshot.Save(screenshotPath, System.Drawing.Imaging.ImageFormat.Png);
                }

                // Usa o Tesseract para extrair o número de 6 dígitos
                string numeroExtraido = string.Empty;
                using (var engine = new TesseractEngine(tessdataPath, language, EngineMode.Default))
                {
                    using (var img = Pix.LoadFromFile(screenshotPath))
                    {
                        using (var page = engine.Process(img))
                        {
                            numeroExtraido = page.GetText().Trim();
                        }
                    }
                }

                // Filtra apenas o número de 6 dígitos
                numeroExtraido = new string(numeroExtraido.Where(char.IsDigit).ToArray());
                if (numeroExtraido.Length > 6)
                {
                    numeroExtraido = numeroExtraido.Substring(0, 6);
                }

                Console.WriteLine($"###### Numero Extraido: {numeroExtraido}");
                return numeroExtraido;
            }
            finally
            {
                // Exclui a imagem capturada
                if (File.Exists(screenshotPath))
                {
                    File.Delete(screenshotPath);
                }
            }
        }
    }
}
