using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using System.Text.RegularExpressions;

namespace MailingApp;

public static class MailMonitor
{
    private static readonly Regex UrlRegex =
        new(@"https?://[^\s]+", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly HashSet<string> processed = new();

    public static async Task StartMonitoring(
        string mailServer,
        string email,
        string password,
        string downloadDir)
    {
        while (true)
        {
            try
            {
                using var client = new ImapClient();

                await client.ConnectAsync(mailServer, 143, false);
                await client.AuthenticateAsync(email, password);

                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadOnly);

                var uids = await inbox.SearchAsync(SearchQuery.All);

                foreach (var uid in uids)
                {
                    var message = await inbox.GetMessageAsync(uid);

                    var messageId = message.MessageId ?? uid.ToString();

                    if (processed.Contains(messageId))
                        continue;

                    processed.Add(messageId);

                    Console.WriteLine("\nNew email:");
                    Console.WriteLine($"From: {message.From}");
                    Console.WriteLine($"Subject: {message.Subject}");
                    Console.WriteLine($"Date: {message.Date}");

                    var body = message.TextBody ?? message.HtmlBody ?? "";

                    var matches = UrlRegex.Matches(body);

                    foreach (Match match in matches)
                    {
                        Console.WriteLine($"🔗 Found: {match.Value}");

                        await HandleHttp.DownloadFileAsync(
                            match.Value,
                            downloadDir
                        );
                    }
                }

                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Monitor error: {ex.Message}");
            }

            await Task.Delay(30000);
        }
    }
}