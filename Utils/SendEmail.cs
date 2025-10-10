using System.Net;
using System.Net.Mail;

namespace PyxisNice.Utils
{
    class SendEmail
    {
        public static void Executar(string[] args)
        {

            string assunto      = args[0];
            string corpo        = args[1];

            string logFileName  = $"{DateTime.Now:yyyy-MM-dd}-error.log";
            string logFolder    = "Logs";
            string logPath      = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, logFolder, logFileName);

            MailAddress from    = new MailAddress("cco@almavivaexperience.com.br");
            MailAddress to      = new MailAddress("uoliveira@almavivaexperience.com.br");
            MailAddress copy    = new MailAddress("cesantos@almavivaexperience.com.br");

            MailMessage email   = new MailMessage(from, to);
            email.Subject       = assunto;
            email.Body          = corpo;
            email.Priority      = MailPriority.High;
            email.CC.Add(copy);
            email.IsBodyHtml    = true;

            if(!string.IsNullOrEmpty(logPath) && File.Exists(logPath))
            {
                Attachment logAnexo = new Attachment(logPath);
                email.Attachments.Add(logAnexo);
            }

            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.office365.com";
            smtp.Port = 587;
            smtp.Credentials = new NetworkCredential("cesantos@almavivadobrasil.com.br", "wdjfhttkgtskkcqf");
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtp.EnableSsl = true;

            try
            {
                smtp.Send(email);
                Console.WriteLine("Enviado com sucesso!");
            }
            catch(SmtpException ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
