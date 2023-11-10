using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.Shared.Utilities
{
    public static class PasswordGenerator
    {
        private static readonly Random random = new Random();
        private const string characters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        public static string GenerateRandomPassword(int length)
        {
            StringBuilder password = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                int index = random.Next(characters.Length);
                password.Append(characters[index]);
            }
            return password.ToString();
        }
    }
}
