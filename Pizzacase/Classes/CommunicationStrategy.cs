using Pizzacase.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;


namespace Pizzacase.Classes
{
    public class TCPCommunicationStrategy : ICommunicationStrategy
    {
        private readonly TcpClient client;
        private readonly NetworkStream stream;
        private readonly Aes aes;

        public TCPCommunicationStrategy()
        {
            client = new TcpClient("localhost", 80); 
            stream = client.GetStream();

            // Initialize AES encryption
            aes = Aes.Create();
            aes.Key = HexStringToByteArray("FD44654F2084100701853083B8187F067B13D47DAE7AE319FD37C79C5E842AD4"); 
            aes.IV = HexStringToByteArray("1D80D07BC61FF7B2A537B6951E66E4E5"); 
        }

        private byte[] HexStringToByteArray(string hex)
        {
            int numberChars = hex.Length / 2;
            byte[] bytes = new byte[numberChars];
            using (var sr = new StringReader(hex))
            {
                for (int i = 0; i < numberChars; i++)
                    bytes[i] = Convert.ToByte(new string(new char[2] { (char)sr.Read(), (char)sr.Read() }), 16);
            }
            return bytes;
        }

        public void SendData(string data)
        {
            // Encrypt the data
            byte[] encryptedData;
            using (ICryptoTransform encryptor = aes.CreateEncryptor())
            {
                byte[] rawData = Encoding.UTF8.GetBytes(data);
                encryptedData = encryptor.TransformFinalBlock(rawData, 0, rawData.Length);
            }

            // Send the encrypted data
            stream.Write(encryptedData, 0, encryptedData.Length);
        }
        public string ReceiveData()
        {
            byte[] buffer = new byte[1024]; // Adjust buffer size as needed
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            return Encoding.UTF8.GetString(buffer, 0, bytesRead);
        }
        public void Dispose()
        {
            stream.Close();
            client.Close();
        }
    }
    public class UDPCommunicationStrategy : ICommunicationStrategy
    {
        private const int port = 11000;
        private readonly Aes aes;

        public UDPCommunicationStrategy()
        {
            // Initialize AES encryption
            aes = Aes.Create();
            aes.Key = HexStringToByteArray("5D8C522C5B08794CEDD0AB5D8C2F0B1F62EEA51AFF765251203179D2C5703600");
            aes.IV = HexStringToByteArray("082FDA7BF8D164356D746172F65F4FF1"); 
        }

        private byte[] HexStringToByteArray(string hex)
        {
            int numberChars = hex.Length / 2;
            byte[] bytes = new byte[numberChars];
            using (var sr = new StringReader(hex))
            {
                for (int i = 0; i < numberChars; i++)
                    bytes[i] = Convert.ToByte(new string(new char[2] { (char)sr.Read(), (char)sr.Read() }), 16);
            }
            return bytes;
        }

        public void SendData(string data)
        {
            try
            {
                UdpClient udpClient = new UdpClient();
                udpClient.Connect("localhost", port);

                // Encrypt the data
                byte[] encryptedData;
                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                {
                    byte[] rawData = Encoding.UTF8.GetBytes(data);
                    encryptedData = encryptor.TransformFinalBlock(rawData, 0, rawData.Length);
                }

                // Send the encrypted data
                udpClient.Send(encryptedData, encryptedData.Length);

                udpClient.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error sending data: {0}", e);
            }
        }
        public string ReceiveData()
        {
            try
            {
                UdpClient udpClient = new UdpClient(port);
                IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, port);

                // Receive the data
                byte[] bytes = udpClient.Receive(ref endPoint);

                udpClient.Close();

                // Decrypt the data
                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    byte[] decryptedData = decryptor.TransformFinalBlock(bytes, 0, bytes.Length);
                    return Encoding.UTF8.GetString(decryptedData);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error receiving data: {0}", e);
                return null;
            }
        }
    }
}