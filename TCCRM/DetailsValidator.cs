using System;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace TCCRM
{
    public static class DetailsValidator
    {
        public static bool IsEmailValid(string email)
        {
            try
            {
                var address = new MailAddress(email);
                return address.Address == email;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool IsPhoneValid(string phone)
        {
            return Regex.IsMatch(phone, @"^\+?\d{10,15}$");
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha256.ComputeHash(inputBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}
