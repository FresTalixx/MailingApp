using MailKit;
using MailKit.Net.Imap;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace MailingApp;

public class HandleMailOperations
{
    public static void Send(string email, SmtpClient smtpClient)
    {
        Console.WriteLine("Enter recipient email:");
        var recipient = Console.ReadLine();
        Console.WriteLine("Enter subject:");
        var subject = Console.ReadLine();
        Console.WriteLine("Enter message:");
        var message = Console.ReadLine();

        var mailMessage = new MailMessage(email, recipient, subject, message);

        Console.WriteLine("Do you want to add some attachments? (yes/no)");
        var addAttachments = Console.ReadLine();

        if (addAttachments != null && addAttachments.ToLower() == "yes")
        {
            Console.WriteLine("write exit to stop adding attachments");
            while (true)
            {
                Console.WriteLine("Enter the file path of the attachment:");
                var attachmentPath = Console.ReadLine();
                if (attachmentPath != null && attachmentPath.ToLower() == "exit")
                {
                    break;
                }
                mailMessage.Attachments.Add(new Attachment(attachmentPath));
            }
        }
        smtpClient.Send(mailMessage);
        Console.WriteLine("Email sent successfully.");

    }

    public static void Receive(ImapClient imapClient, string mailServer, string email, string password)
    {
        try
        {
            imapClient.Connect(mailServer, 143, false);
            imapClient.Authenticate(email, password);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error connecting to IMAP server: {ex.Message}");
        }

        imapClient.Inbox.Open(FolderAccess.ReadWrite);
        int messageCount = imapClient.Inbox.Count;
        Console.WriteLine($"Number of messages in inbox: {messageCount}");
        for (int i = 0; i < messageCount; i++)
        {
            var message = imapClient.Inbox.GetMessage(i);
            Console.WriteLine($"Message {i + 1}: {message.Subject} From: {message.From}");
        }

        Console.WriteLine("Choose a message to view or to delete:");
        var choiceMessage = int.Parse(Console.ReadLine() ?? "0");

        if (choiceMessage > 0 && choiceMessage <= messageCount)
        {
            var selectedMessage = imapClient.Inbox.GetMessage(choiceMessage - 1);
            Console.WriteLine($"Subject: {selectedMessage.Subject}");
            Console.WriteLine($"From: {selectedMessage.From}");
            Console.WriteLine($"Body: {selectedMessage.TextBody}");
            Console.WriteLine("Do you want to delete this message? (yes/no)");
            var deleteChoice = Console.ReadLine();
            if (deleteChoice != null && deleteChoice.ToLower() == "yes")
            {
                imapClient.Inbox.AddFlags(choiceMessage - 1, MessageFlags.Deleted, true);
                imapClient.Inbox.Expunge();
                Console.WriteLine("Message deleted.");
            }
        }
    }
}
