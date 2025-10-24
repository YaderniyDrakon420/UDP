using System;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Text;

class UdpFileClient
{
    const int SERVER_PORT = 3000;
    const string SERVER_ADDRESS = "127.0.0.1";

    static void Main()
    {
        UdpClient udpClient = new UdpClient();
        IPEndPoint serverEP = new IPEndPoint(IPAddress.Any, 0);

        Console.WriteLine("Натисніть Enter щоб запросити файл або Q щоб вийти...");
        string input = Console.ReadLine();
        if (input.ToUpper() == "Q") return;

        byte[] request = Encoding.UTF8.GetBytes("REQUEST_FILE");
        udpClient.Send(request, request.Length, SERVER_ADDRESS, SERVER_PORT);

        using (FileStream fs = new FileStream("received_bigfile.txt", FileMode.Create, FileAccess.Write))
        {
            while (true)
            {
                byte[] chunk = udpClient.Receive(ref serverEP);
                string chunkStr = Encoding.UTF8.GetString(chunk);
                if (chunkStr == "FILE_NOT_FOUND")
                {
                    Console.WriteLine("Сервер повідомив: Файл не знайдено!");
                    break;
                }
                if (chunkStr == "END_OF_FILE")
                {
                    Console.WriteLine("Отримання файлу завершено.");
                    break;
                }
                fs.Write(chunk, 0, chunk.Length);
            }
        }

        Console.WriteLine("Файл збережено як received_bigfile.txt");
        Console.WriteLine("Натисніть Enter для виходу...");
        Console.ReadLine();
    }
}
