using MailingApp;
using MailKit.Net.Imap;
using System.Net;
using System.Net.Mail;

Console.WriteLine("Login");

Console.Write("Email: ");
var email = Console.ReadLine();

Console.Write("Password: ");
var password = Console.ReadLine();

var mailServer = "localhost";

// SMTP (hMailServer)
var smtpClient = new SmtpClient("localhost", 25)
{
    Credentials = new NetworkCredential(email, password),
    EnableSsl = false
};

var downloadDir = "downloads";
Directory.CreateDirectory(downloadDir);

// Background monitor
Task.Run(async () =>
    await MailMonitor.StartMonitoring(
        mailServer,
        email!,
        password!,
        downloadDir
    )
);

var imapClient = new ImapClient();

while (true)
{
    Console.WriteLine("\n1. Send email");
    Console.WriteLine("2. Check inbox");
    Console.WriteLine("3. Exit");

    if (!int.TryParse(Console.ReadLine(), out int choice))
        continue;

    switch (choice)
    {
        case 1:
            HandleMailOperations.Send(email!, smtpClient);
            break;

        case 2:
            HandleMailOperations.Receive(imapClient, mailServer, email!, password!);
            break;

        case 3:
            imapClient.Dispose();
            smtpClient.Dispose();
            return;
    }
}