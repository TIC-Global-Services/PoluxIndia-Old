using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Net.Mail;
using System.IO;

/// <summary>
/// Summary description for MailService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
[System.Web.Script.Services.ScriptService]
public class MailService : System.Web.Services.WebService
{

    public MailService()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string SendEnquiry(string FirstName, string Email, string MobileNo, string Message, string Service)
    {
        string status = string.Empty;
        string emailBody = PopulatemailBody(FirstName, Email, MobileNo, Message, Service);
        sendGodaddyMail("design@polux.in", "Polux -  Enquiry", emailBody);
        status = "Success";
        return status;
    }

    private string PopulatemailBody(string name, string Email, string MobileNo, string Message,string Service)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("mailtemplate/Contact-Form.html")))
        {
            body = reader.ReadToEnd();
        }
        body = body.Replace("{FirstName}", name.Trim());
        body = body.Replace("{Email}", Email.Trim());
        body = body.Replace("{MobileNo}", MobileNo.Trim());
        body = body.Replace("{Service}", Service.Trim());
        body = body.Replace("{Message}", Message.Trim());
        return body;
    }

    public static void sendGodaddyMail(string Tomail, string subject, string body)
    {

        //try
        //{
        var SmtpClient = new SmtpClient();
        System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();
        message.From = new MailAddress("inputsfrom@sitequery.info", "Polux -  Enquiry");
        message.Subject = subject;
        message.To.Add(Tomail);
        //message.CC.Add("asmvelan@gmail.com");
        message.Bcc.Add("asmvelan@parampriti.com");
        message.Body = body;
        message.IsBodyHtml = true;
        //SmtpClient.Port = 25; 
        SmtpClient.EnableSsl = false;
        SmtpClient.Send(message);


        //}
        //catch (Exception ex)
        //{

        //}

    }

}
