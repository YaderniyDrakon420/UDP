using System;
using System.Net;
using System.Net.Sockets;
using System.IO;

class UdpFileServer
{
    const int PORT = 3000;
    const int CHUNK_SIZE = 256;

    static void Main()
    {
        UdpClient udpServer = new UdpClient(PORT);
        Console.WriteLine($"Сервер старт на порту {PORT} ...");

        while (true)
        {
            IPEndPoint clientEP = new IPEndPoint(IPAddress.Any, 0);
            byte[] request = udpServer.Receive(ref clientEP);
            string message = System.Text.Encoding.UTF8.GetString(request);
            Console.WriteLine($"Отримано від клієнта: {message}");

            if (message == "REQUEST_FILE")
            {
                string filePath = "bigfile.txt";
                if (!File.Exists(filePath))
                {
                    byte[] notFound = System.Text.Encoding.UTF8.GetBytes("FILE_NOT_FOUND");
                    udpServer.Send(notFound, notFound.Length, clientEP);
                    continue;
                }

                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    byte[] buffer = new byte[CHUNK_SIZE];
                    int bytesRead;
                    while ((bytesRead = fs.Read(buffer, 0, CHUNK_SIZE)) > 0)
                    {
                        if (bytesRead < CHUNK_SIZE)
                        {
                            byte[] lastChunk = new byte[bytesRead];
                            Array.Copy(buffer, lastChunk, bytesRead);
                            udpServer.Send(lastChunk, lastChunk.Length, clientEP);
                        }
                        else
                        {
                            udpServer.Send(buffer, bytesRead, clientEP);
                        }
                    }
                }

                byte[] endSignal = System.Text.Encoding.UTF8.GetBytes("END_OF_FILE");
                udpServer.Send(endSignal, endSignal.Length, clientEP);
                Console.WriteLine("Файл надіслано клієнту по чанках");
            }
        }
    }
}
