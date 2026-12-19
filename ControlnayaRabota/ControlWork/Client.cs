using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace ControlWork;

internal static class Client
{
    public static async Task RunAsync()
    {
        using TcpClient client = new TcpClient();
        await client.ConnectAsync(IPAddress.Loopback, Config.Port);
        Console.WriteLine("Подключился к серверу, принимаю файл...");
        NetworkStream stream = client.GetStream();
        
        byte[] header = new byte[8];
        await NetworkUtils.ReadExactAsync(stream, header);
        long size = BitConverter.ToInt64(header);
        Console.WriteLine($"Сервер сообщает размер: {size} байт");
        
        byte[] buffer = new byte[Config.ChunkSize];
        using FileStream fs = new FileStream(Config.OutPath, FileMode.Create, FileAccess.Write);
        long received = 0;
        int read;
        while (received < size &&
               (read = await stream.ReadAsync(buffer.AsMemory(0, Config.ChunkSize))) > 0)
        {
            await fs.WriteAsync(buffer.AsMemory(0, read));
            received += read;
            Console.WriteLine($"получено {received} / {size}");
        }

        Console.WriteLine($"Файл записан в {Config.OutPath}, байт: {received}");
        stream.Close();
        client.Close();
    }
}