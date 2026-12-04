using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer1
{
    public class clsEncryptionDecryption
    {
        public string EncryptText(string text, short encryptionKey = -16)
        {
            char[] encrypted = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                encrypted[i] = (char)(text[i] + encryptionKey);
            }

            return new string(encrypted);
        }

        public string DecryptText(string text, short encryptionKey = -16)
        {
            char[] decrypted = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                decrypted[i] = (char)(text[i] - encryptionKey);
            }

            return new string(decrypted);
        }
    }
}
