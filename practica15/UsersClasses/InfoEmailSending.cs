using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica15.UsersClasses
{
    internal class InfoEmailSending
    {
        public InfoEmailSending(
            string smtpClientAdress,
            StringPair emailAddressFrom,
            string emailPassword,
            StringPair emailAdressTo,
            string subject,
            string body)
        {
            SmtpClientAdress = string.IsNullOrWhiteSpace(smtpClientAdress)
                ? throw new Exception("Нельзя вставлять пробелы или пустое значение!")
                : smtpClientAdress;

            EmailAddressFrom = emailAddressFrom ?? throw new ArgumentNullException(nameof(emailAddressFrom));

            EmailPassword = string.IsNullOrWhiteSpace(emailPassword)
                ? throw new Exception("Нельзя вставлять пробелы или пустое значение!")
                : emailPassword;

            EmailAdressTo = emailAdressTo ?? throw new ArgumentNullException(nameof(emailAdressTo));

            Subject = subject ?? throw new ArgumentNullException(nameof(subject));

            Body = body ?? throw new ArgumentNullException(nameof(body));
        }

        public string SmtpClientAdress { get; set; }

        public StringPair EmailAddressFrom { get; set; }

        public string EmailPassword { get; set; }

        public StringPair EmailAdressTo { get; set; }

        public string Subject { get; set; }

        public string Body { get; set; }
    }
    public class StringPair
    {
        public StringPair(string emailAdress, string name)
        {
            EmailAdress = String.IsNullOrEmpty(emailAdress) ?
                throw new Exception("Нельзя вставлять пробелы или пустое значение!") :
                emailAdress;

            Name = String.IsNullOrWhiteSpace(name) ?
                throw new Exception("Нельзя вставлять пробелы или пустое значение!") :
                name;
        }
        public string EmailAdress { get; set; }
        public string Name { get; set; }
    }
}   
