using System.Net;
using System.Net.Mail;

namespace _88243020275_NguyenQuynhThienAn.Extension;

public class EmailServiceNew
{
    /// <summary>Gửi email qua máy chủ SMTP của Google</summary>
    public static async Task<bool> SendMailGoogleSmtp(string _from, string _to, string _subject,
        string _body, string _gmailsend, string _gmailpassword)
    {
        using var client = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            Credentials = new NetworkCredential(_gmailsend, _gmailpassword),
            EnableSsl = true
        };
        return await SendMail(_from, _to, _subject, _body, client);
    }

    /// <summary>Gửi email qua một SmtpClient đã cấu hình</summary>
    public static async Task<bool> SendMail(string _from, string _to, string _subject,
        string _body, SmtpClient client)
    {
        try
        {
            using var message = new MailMessage(_from, _to, _subject, _body)
            {
                BodyEncoding = System.Text.Encoding.UTF8,
                SubjectEncoding = System.Text.Encoding.UTF8,
                IsBodyHtml = true
            };
            message.ReplyToList.Add(new MailAddress(_from));

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            await client.SendMailAsync(message, cts.Token);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Gửi email lỗi: " + ex.Message);
            return false;
        }
    }
}
