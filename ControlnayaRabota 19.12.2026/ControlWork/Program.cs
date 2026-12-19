using System;
using System.Threading.Tasks;

namespace ControlWork;

class Program
{
    static async Task Main(string[] args)
    {
        string mode = args.Length > 0 ? args[0].ToLower() : "server";

        if (mode == "server")
            await Server.RunAsync();
        else if (mode == "client")
            await Client.RunAsync();
        else if (mode == "upload")
            await HttpUploadServer.RunAsync(8080);
        else
            Console.WriteLine("Запуск: ControlWork.exe server | client | upload");
    }
}