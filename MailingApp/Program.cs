using MailingApp;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Pop3;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;

/*
 * Створити консольний поштовий клієнт на C# 
 *  Функціонал:
 *  - надсилання електронної пошти через SMTP
 *  - отримання електронної пошти через POP3 або IMAP
 *  
 *  Запитуємо у клієнта пошту та пароль для підключення до поштового сервера
 *  Текст повідомлення та кому надсиласт також ззапитуємо у користувача
 *  
 *  Отримання повідомлень з поштового сервера через POP3 або IMAP
 *  Показуємо заголовки повідомлень 
 *  Користувач може обрати повідомлення для перегляду та видалення
 * 
 * 
 */

//Завдання 2. 
//Автоматичний моніторинг пошти + завантаження файлів

//Створіть застосунок на C#, який кожні 30 секунд перевіряє поштову скриньку через IMAP.

//📌 Вимоги
//1. Моніторинг пошти
//підключення до IMAP-сервера;
//перевірка нових листів;
//обробка тільки нових повідомлень (без дублювання);

//Для кожного нового листа виводити:

//відправника;
//тему;
//дату отримання.
//2.Пошук файлів у листі

//Програма повинна:

//знаходити посилання на файли в тексті листа;
//підтримувати:
//http://...
//https://...
//3.Завантаження файлів

//Якщо в листі є посилання:

//файл автоматично завантажується;
//зберігається в окрему папку, наприклад:
// downloads
//ім’я файлу береться з URL (або генерується, якщо його немає);
//📌 Додаткові вимоги
//не завантажувати один і той самий файл двічі;
//створювати папку downloads, якщо її немає;
//показувати прогрес завантаження (хоча б у відсотках або байтах);
//📌 Приклад логіки
//Нове повідомлення:
//Від: user @gmail.com
//Тема: Файл для тебе

//Знайдено посилання:
//https://example.com/file.zip

//Завантаження...
//[██████░░░░] 60 %

//Файл збережено: downloads / file.zip


Console.WriteLine("Log in into your accaunt");
Console.WriteLine("Enter your email:");
var email = Console.ReadLine();
Console.WriteLine("Enter your password:");
var password = Console.ReadLine();

var mailServer = "localhost";
var directoryPath = "downloads";
var smtpClient = new SmtpClient(mailServer, 25);

var imapClient = new ImapClient();

smtpClient.Credentials = new NetworkCredential(email, password);
smtpClient.EnableSsl = false; // Set to true if using SSL/TLS





var monitorTask = Task.Run(async () =>
{

    if (!Directory.Exists(directoryPath))
    {
        Directory.CreateDirectory(directoryPath);
    }

    while (true)
    {
        try
        {
            using var imapClient = new ImapClient();
            imapClient.Connect("localhost", 143, false);
            imapClient.Authenticate(email, password);
            var inbox = imapClient.Inbox;
            inbox.Open(FolderAccess.ReadOnly);
            for (int i = 0; i < inbox.Count; i++)
            {
                var message = inbox.GetMessage(i);
                Console.WriteLine($"New message from: {message.From}, Subject: {message.Subject}, Date: {message.Date}");

                foreach (Match url in urls)
                {
                    Console.WriteLine($"Found file link: {url.Value}");
                    var fileName = ParseImageUrlToFileName(url.Value);
                    var filePath = Path.Combine(directoryPath, fileName);
                }
            }
            imapClient.Disconnect(true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error checking mail: {ex.Message}");
        }
        await Task.Delay(TimeSpan.FromSeconds(30));
    }
});


Console.WriteLine("Connected to the mail server.");
while (true)
{
    Console.WriteLine("Choose an option:");
    Console.WriteLine("1. Send an email");
    Console.WriteLine("2. Check inbox");
    Console.WriteLine("3. Exit");

    int choice = int.Parse(Console.ReadLine() ?? "0");

    switch (choice)
    {
        case 1:

            HandleMailOperations.Send(email, smtpClient);
            break;
           
        case 2:
            HandleMailOperations.Receive(imapClient, mailServer, email, password);
            break;
        case 3:
            {
                imapClient.Dispose();
                smtpClient.Dispose();
                Console.WriteLine("Exiting...");
                return;
            }
        default:
            {
                Console.WriteLine("Invalid choice. Please try again.");
                break;
            }
    }
    
}


