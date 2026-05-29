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
        /*　今まで使っていた数字，文字，記号別の関数たち．　エラーなどで動かなくなったけど，間に合わせでも良いから動かせるようにしたい！！！　というときはこの下のコメントアウトを外してね．*/
        /*internal static string GenerateNumericPasscode(int length = 6)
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
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789"; //わかりやすさのために，ガチャプールを設定．メモリが大量に使えるからこそできる横暴

            StringBuilder result = new StringBuilder(length); // パフォーマンス向上のためStringBuilderを使用
            //StringBilderは可変長の文字列を効率的に構築するためのクラスで、文字列の連結が多い場合にパフォーマンスが向上する
            for (int i = 0; i < length; i++)
            {
                int index = RandomNumberGenerator.GetInt32(0, chars.Length);
                result.Append(chars[index]); //StringBuilderのAppendメソッドは、指定された文字をStringBuilderの末尾に追加するためのメソッドで、文字列の連結を効率的に行うことができる
            }
            return result.ToString();
        }

        internal static string GeneratePasscodeWithSynbols(
            int length = 8, 
            string customSynbols = "!@#$%^&*-_+-=?"
        )
        {
            if (length <= 0) return ""; // エラー回避
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            string allChars = chars + customSynbols;　//customSynbolsを繋いで一行のプールに
            StringBuilder result = new StringBuilder(length);
            for (int i = 0; i < length; i++)
            {
                int index = RandomNumberGenerator.GetInt32(0, allChars.Length);
                result.Append(allChars[index]);
            }
            return result.ToString();
        }*/

        internal static string GenerateCustomPasscode(
            int length = 8,
            bool includeNumbers = true,
            bool includeLower = true,
            bool includeUpper = true,
            bool includeSymbols = true,
            string customSymbols = "!@#$%^&*-_+-=?"
        )
        {
            if (length <= 0) return ""; // エラー回避
            var chars = new StringBuilder();
            if (includeNumbers) chars.Append("0123456789");
            if (includeLower) chars.Append("abcdefghijklmnopqrstuvwxyz");
            if (includeUpper) chars.Append("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
            if (includeSymbols) chars.Append(customSymbols);
            if (chars.Length == 0) chars.Append("0123456789"); // どの文字も選択されていない場合のエラー回避
            StringBuilder result = new StringBuilder(length);
            for (int i = 0; i < length; i++)
            {
                int index = RandomNumberGenerator.GetInt32(0, chars.Length);
                result.Append(chars[index]);
            }
            return result.ToString();
        }
    }
}
