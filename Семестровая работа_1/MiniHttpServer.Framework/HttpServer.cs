using System.Net;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer.Framework;

public class HttpServer
{
    private HttpListener _listener;
    private bool _isRunning;

    public HttpServer()
    {
        _listener = new HttpListener();
    }

    public async Task StartAsync()
    {
        try
        {
            if (!File.Exists("settings.json"))
            {
                Console.WriteLine("Ошибка: файл settings.json не найден!");
                return;
            }

            var settings = ConfigurationManager.Instance.Settings;

            string path = settings.Path.Trim('/');
            string host = settings.Host == "0.0.0.0" ? "+" : settings.Host;
            string displayHost = settings.Host == "0.0.0.0" ? "127.0.0.1" : settings.Host;
            string prefix = $"http://{host}:{settings.Port}/{path}/";

            _listener.Prefixes.Add(prefix);
            _listener.Start();
            _isRunning = true;

            Console.WriteLine("Сервер запущен и слушает запросы...");
            string url = $"http://{displayHost}:{settings.Port}/{path}/cards/index";
            Console.WriteLine($"\x1b]8;;{url}\x1b\\Откройте в браузере: {url}\x1b]8;;\x1b\\");
            Console.WriteLine("Введите 'stop' для остановки сервера...");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при запуске сервера: {ex.Message}");
            return;
        }
        
        var staticFilesHandler = new StaticFilesHandler();
        var controllersHandler = new ControllersHandler();
        var notFoundHandler = new NotFoundHandler();

        staticFilesHandler.SetNext(controllersHandler);
        controllersHandler.SetNext(notFoundHandler);
        
        while (_isRunning)
        {
            try
            {
                var context = await _listener.GetContextAsync();
                await staticFilesHandler.HandleAsync(context);
            }
            catch (HttpListenerException)
            {
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обработке запроса: {ex.Message}");
            }
        }
    }

    public void Stop()
    {
        if (!_isRunning) return;

        _isRunning = false;
        _listener.Stop();
        _listener.Close();
        Console.WriteLine("Сервер остановлен.");
    }
}