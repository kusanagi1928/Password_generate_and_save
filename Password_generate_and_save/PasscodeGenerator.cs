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

        internal static string GenerateAlphanumericPasscode(int length = 6)
        {
            if (length <= 0) return ""; // エラー回避
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            StringBuilder result = new StringBuilder(length); // パフォーマンス向上のためStringBuilderを使用
            //StringBilderは可変長の文字列を効率的に構築するためのクラスで、文字列の連結が多い場合にパフォーマンスが向上する
            for (int i = 0; i < length; i++)
            {
                int index = RandomNumberGenerator.GetInt32(0, chars.Length);
                result.Append(chars[index]); //StringBuilderのAppendメソッドは、指定された文字をStringBuilderの末尾に追加するためのメソッドで、文字列の連結を効率的に行うことができる
            }
            return result.ToString();
        }

    }
}
