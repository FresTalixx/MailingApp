using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace MailingApp;

public class HandleHttp
{
    static string ParseImageUrlToFileName(string url)
    {
        var invalidFileNameChars = new List<char>(Path.GetInvalidFileNameChars());
        var uri = new Uri(url);
        var fileName = $"{uri.AbsolutePath}".Replace('/', '_');
        var queryIndex = fileName.IndexOf('?');
        var imagePathName = queryIndex >= 0 ? fileName.Substring(0, queryIndex) : fileName;

        var imagePathParts = imagePathName.Split('_', StringSplitOptions.RemoveEmptyEntries);
        var image = imagePathParts[imagePathParts.Length - 1];

        foreach (var invalidChar in invalidFileNameChars)
        {
            image = image.Replace(invalidChar, '_');
        }
        return $"{image}";
    }
    public static async Task DownloadImagesFromEmailBody(string emailBody, string directoryPath, string uris)
    {
        var returnLinkList = new List<string>();

        HttpClient httpClient = new HttpClient();
        var httpRegex = new Regex(@"https?://[^\s]+", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        var urls = httpRegex.Matches(emailBody);

        await Parallel.ForEachAsync(urls, async (match, cancellationToken) =>
        {
            var imageUrl = match.Value;

            var fileName = ParseImageUrlToFileName(imageUrl);
            var filePath = Path.Combine(directoryPath, fileName);
            if (File.Exists(filePath))
            {
                Console.WriteLine($"File already exists: {filePath}");
            }

            try
            {
                var imageResponse = await httpClient.GetAsync(imageUrl);
                if (imageResponse.IsSuccessStatusCode)
                {
                    var imageBytes = await imageResponse.Content.ReadAsByteArrayAsync();
                    await File.WriteAllBytesAsync(filePath, imageBytes);
                    Console.WriteLine($"Downloaded: {filePath}");
                }
                else
                {
                    Console.WriteLine($"Failed to download {imageUrl}: {imageResponse.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading {imageUrl}: {ex.Message}");
            }
        });
        
    }
        
}
