//using System.Collections.Generic;
//using System.IO;
//using System.Net;
//using System.Net.Sockets;
//using System.Text;
//namespace ClientSideSock
//{
//    public partial class ClientSide : Form
//    {
//        TcpClient client;
//        NetworkStream stream;

//        //public Dictionary<string, Dictionary<string, int>> dataset = new Dictionary<string, Dictionary<string, int>>();

//        public ClientSide()
//        {
//            InitializeComponent();


//        }




//        private void btn_connect_Click(object sender, EventArgs e)
//        {
//            //string ipAddress = txtIPAddress.Text;
//            //string Port=txtPort.Text;
//            //int port = Convert.ToInt32(Port);

//            //try
//            //{
//            //    client = new TcpClient(ipAddress, port);
//            //    stream = client.GetStream();
//            //    lbl_connection.Text = "Connected to server.";

//            //    // Start a new thread to receive messages
//            //    var receiveThread = new Thread(ReceiveMessages);
//            //    receiveThread.Start();
//            //}
//            //catch (Exception ex)
//            //{
//            //    lbl_connection.Text = $"Error: {ex.Message}";
//            //}
//        }


//    }
//}
using System;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace TcpClientWinForms
{
    public partial class Form1 : Form
    {
        private string _Key = "client";
        private string _IV = "client-server";



        public Form1()
        {
            InitializeComponent();
        }

        //private void btnSend_Click(object sender, EventArgs e)
        //{
        //    var serverAddress = txtServerAddress.Text;
        //    var port = int.Parse(txtPort.Text);
        //    var message = txtMessage.Text;

        //    using (var client = new TcpClient(serverAddress, port))
        //    {
        //        var stream = client.GetStream();

        //        var encryptedmessage = AesEncrypt(message, _Key, _IV);

        //        var data = Encoding.ASCII.GetBytes(encryptedmessage);
        //        stream.Write(data, 0, data.Length);

        //        var buffer = new byte[1024];
        //        var bytesRead = stream.Read(buffer, 0, buffer.Length);
        //        var response = Encoding.ASCII.GetString(buffer, 0, bytesRead);
        //        txtResponse.AppendText(response + Environment.NewLine);
        //    }
        //}

        private void btnSend_Click(object sender, EventArgs e)
        {
            var serverAddress = txtServerAddress.Text;
            var port = int.Parse(txtPort.Text);
            var message = txtMessage.Text;

            using (var client = new TcpClient(serverAddress, port))
            using (var stream = client.GetStream())
            {
                // encrypt message
                string encryptedMessage = AesEncrypt(message, Convert.FromBase64String(_Key), Convert.FromBase64String(_IV));
                byte[] data = Encoding.UTF8.GetBytes(encryptedMessage);
                stream.Write(data, 0, data.Length);

                byte[] buffer = new byte[1024];

                txtResponse.AppendText("----Server Response----\r\n");

                // Receive multiple responses until server closes connection
                int bytesRead;
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string encryptedResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    string decryptedResponse = AesDecrypt(encryptedResponse, Convert.FromBase64String(_Key),
                              Convert.FromBase64String(_IV));

                    txtResponse.AppendText(decryptedResponse + Environment.NewLine);
                }
            }
        }
        public string AesDecrypt(string cipherText, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Padding = PaddingMode.PKCS7;

                using (var decryptor = aes.CreateDecryptor())
                {
                    byte[] bytes = Convert.FromBase64String(cipherText);
                    byte[] decrypted = decryptor.TransformFinalBlock(bytes, 0, bytes.Length);
                    return Encoding.UTF8.GetString(decrypted);
                }
            }
        }
        //public string AesEncrypt(string payload, string KEY, string Iv)
        //{
        //    string strKey = KEY;
        //    string striv = Iv;

        //    var iv = CalculateSHA256Hash(striv).ToLower().Substring(0, 16);
        //    var key = CalculateSHA256Hash(strKey).ToLower().Substring(0, 32);

        //    byte[] ivBytes = Encoding.UTF8.GetBytes(iv);
        //    byte[] keyBytes = Encoding.UTF8.GetBytes(key);

        //    byte[] encryptedBytes;

        //    using (Aes aes = Aes.Create())
        //    {
        //        aes.Mode = CipherMode.CBC;
        //        aes.Key = keyBytes;
        //        aes.IV = ivBytes;
        //        aes.Padding = PaddingMode.PKCS7;

        //        ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        //        using (MemoryStream memoryStream = new MemoryStream())
        //        {
        //            using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
        //            {
        //                using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
        //                {
        //                    streamWriter.Write(payload);
        //                }
        //                encryptedBytes = memoryStream.ToArray();
        //            }
        //        }
        //    }
        //    return Convert.ToBase64String(encryptedBytes);
        //}
        public string AesEncrypt(string plainText, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Padding = PaddingMode.PKCS7;

                using (var encryptor = aes.CreateEncryptor())
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(plainText);
                    byte[] encrypted = encryptor.TransformFinalBlock(bytes, 0, bytes.Length);
                    return Convert.ToBase64String(encrypted);
                }
            }
        }

        static string CalculateSHA256Hash(string input) 
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                    return BitConverter.ToString(hashBytes).Replace("-", String.Empty);
                }
            }


        
    }
}
