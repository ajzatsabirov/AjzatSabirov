using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace ControlWork;

internal static class Server
{
    public static async Task RunAsync()
    {
        var listener = new TcpListener(IPAddress.Loopback, Config.Port);
        listener.Start();
        if (!File.Exists(Config.FilePath))
        {
            Console.WriteLine($"Файл {Config.FilePath} не найден, создаю тестовый 3 ГБ...");
            using (var createFs = new FileStream(Config.FilePath, FileMode.Create, FileAccess.Write))
            {
                createFs.SetLength(3L * 1024 * 1024 * 1024);
            }
            Console.WriteLine("Тестовый файл создан.");
        }
        Console.WriteLine($"Сервер слушает порт {Config.Port}, жду подключения клиента...");

        using TcpClient client = listener.AcceptTcpClient();
        Console.WriteLine("Клиент подключился, начинаю отправку.");
        NetworkStream stream = client.GetStream();

        long size = new FileInfo(Config.FilePath).Length;
        
        byte[] header = BitConverter.GetBytes(size);
        await stream.WriteAsync(header);
        
        byte[] buffer = new byte[Config.ChunkSize];
        using FileStream fs = new FileStream(
            Config.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        int read;
        int chunkIndex = 0;
        while ((read = await fs.ReadAsync(buffer.AsMemory(0, Config.ChunkSize))) > 0)
        {
            await stream.WriteAsync(buffer.AsMemory(0, read));
            chunkIndex++;
            Console.WriteLine($"отправлен чанк {chunkIndex}: {read} байт");
        }

        Console.WriteLine($"Готово. Чанков: {chunkIndex}, байт: {size}");
        stream.Close();
        client.Close();
        listener.Stop();
    }
}