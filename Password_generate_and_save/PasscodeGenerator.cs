using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Password_generate_and_save
{
    internal static class PasscodeGenerator
    {
        internal static string GenerateNumericPasscode(int length = 6)
        {
            if (length <= 0) return ""; // エラー回避

            string result = "";

            for (int i = 0; i < length; i++)
            {
                int num = RandomNumberGenerator.GetInt32(0, 9);
                result += num.ToString();
            }
            return result;
        }

        
        }
}
