using System;
using System.Security.Cryptography;

namespace aeskeygen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of Aes
            using (Aes aes = Aes.Create())
            {
                // Set the key size to 256 bits
                aes.KeySize = 256;

                // Generate a random key and IV of the specified size
                aes.GenerateKey();
                aes.GenerateIV();

                // Convert the generated key to a hexadecimal string
                string keyHexString = BitConverter.ToString(aes.Key).Replace("-", "");

                // Convert the generated IV to a hexadecimal string
                string ivHexString = BitConverter.ToString(aes.IV).Replace("-", "");

                // Display the generated key and IV
                Console.WriteLine("Generated Key: " + keyHexString);
                Console.WriteLine("Generated IV: " + ivHexString);
            }
        }
    }
}
