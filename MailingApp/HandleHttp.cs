namespace MailingApp;

public static class HandleHttp
{
    private static readonly HttpClient httpClient = new();

    public static async Task DownloadFileAsync(string url, string directoryPath)
    {
        try
        {
            Directory.CreateDirectory(directoryPath);

            var fileName = GetFileName(url);
            var filePath = Path.Combine(directoryPath, fileName);

            if (File.Exists(filePath))
            {
                Console.WriteLine($"Already exists: {fileName}");
                return;
            }

            using var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Failed: {url}");
                return;
            }

            var total = response.Content.Headers.ContentLength;

            await using var input = await response.Content.ReadAsStreamAsync();
            await using var output = File.Create(filePath);

            byte[] buffer = new byte[8192];
            long readTotal = 0;
            int read;

            Console.WriteLine($"⬇ Downloading {fileName}");

            while ((read = await input.ReadAsync(buffer)) > 0)
            {
                await output.WriteAsync(buffer.AsMemory(0, read));
                readTotal += read;

                if (total.HasValue)
                {
                    Console.Write($"\r{(double)readTotal / total.Value * 100:0.0}%");
                }
                else
                {
                    Console.Write($"\r{readTotal} bytes");
                }
            }

            Console.WriteLine($"\nSaved: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Download error: {ex.Message}");
        }
    }

    private static string GetFileName(string url)
    {
        try
        {
            var uri = new Uri(url);
            var name = Path.GetFileName(uri.LocalPath);

            if (string.IsNullOrWhiteSpace(name))
                name = Guid.NewGuid() + ".dat";

            foreach (var c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');

            return name;
        }
        catch
        {
            return Guid.NewGuid() + ".dat";
        }
    }
}