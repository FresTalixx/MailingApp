using MailKit;
using MailKit.Net.Imap;
using System.Net;
using System.Net.Mail;

namespace MailingApp;

public class HandleMailOperations
{
    public static void Send(string email, SmtpClient smtpClient)
    {
        Console.WriteLine("To:");
        var to = Console.ReadLine();

        Console.WriteLine("Subject:");
        var subject = Console.ReadLine();

        Console.WriteLine("Message:");
        var body = Console.ReadLine();

        var msg = new MailMessage(email, to!, subject, body);

        smtpClient.Send(msg);

        Console.WriteLine("Sent.");
    }

    public static void Receive(
        ImapClient client,
        string server,
        string email,
        string password)
    {
        if (!client.IsConnected)
        {
            client.Connect(server, 143, false);
            client.Authenticate(email, password);
        }

        var inbox = client.Inbox;
        inbox.Open(FolderAccess.ReadOnly);

        for (int i = 0; i < inbox.Count; i++)
        {
            var msg = inbox.GetMessage(i);

            Console.WriteLine($"\n[{i + 1}] {msg.Subject}");
        }
    }
}