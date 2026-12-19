using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ControlWork;

internal static class HttpUploadServer
{
    public static async Task RunAsync(int port = 8080)
    {
        var listener = new HttpListener();
        listener.Prefixes.Add($"http://localhost:{port}/");
        listener.Start();
        string url = $"http://localhost:{port}/";
        Console.Write("Сервер запущен. Открой в браузере: ");
        Console.Write($"\x1b]8;;{url}\x1b\\{url}\x1b]8;;\x1b\\");
        Console.WriteLine();

        while (true)
        {
            HttpListenerContext context = await listener.GetContextAsync();
            _ = HandleRequestAsync(context);
        }
    }

    private static async Task HandleRequestAsync(HttpListenerContext context)
    {
        string path = context.Request.Url?.AbsolutePath ?? "/";

        if (path == "/" || path == "/index.html")
        {
            await ServeHtml(context);
        }
        else if (path == "/upload" && context.Request.HttpMethod == "POST")
        {
            await HandleUpload(context);
        }
        else
        {
            context.Response.StatusCode = 404;
            byte[] msg = Encoding.UTF8.GetBytes("404 Not Found");
            await context.Response.OutputStream.WriteAsync(msg);
            context.Response.Close();
        }
    }

    private static async Task ServeHtml(HttpListenerContext context)
    {
        string htmlPath = Path.Combine(AppContext.BaseDirectory, "index.html");
        if (!File.Exists(htmlPath))
        {
            context.Response.StatusCode = 500;
            byte[] msg = Encoding.UTF8.GetBytes("index.html не найден");
            await context.Response.OutputStream.WriteAsync(msg);
            context.Response.Close();
            return;
        }

        byte[] html = await File.ReadAllBytesAsync(htmlPath);
        context.Response.ContentType = "text/html; charset=utf-8";
        context.Response.ContentLength64 = html.Length;
        await context.Response.OutputStream.WriteAsync(html);
        context.Response.Close();
    }

    private static async Task HandleUpload(HttpListenerContext context)
    {
        string contentType = context.Request.ContentType ?? "";
        string boundary = ExtractBoundary(contentType);
        if (boundary == null)
        {
            context.Response.StatusCode = 400;
            context.Response.Close();
            return;
        }
        
        string savePath = Path.Combine(AppContext.BaseDirectory, "uploaded_file.bin");
        using var fs = new FileStream(savePath, FileMode.Create, FileAccess.Write);
    
        byte[] buffer = new byte[Config.ChunkSize]; // 20 МБ
        int read;
        long totalRead = 0;
    
        while ((read = await context.Request.InputStream.ReadAsync(buffer)) > 0)
        {
            await fs.WriteAsync(buffer.AsMemory(0, read));
            totalRead += read;
            Console.WriteLine($"прочитано {totalRead} байт из тела запроса");
        }
    
        Console.WriteLine($"Файл сохранён: {savePath}, размер: {totalRead} байт");
    
        byte[] response = Encoding.UTF8.GetBytes($"Файл загружен, размер: {totalRead} байт");
        context.Response.ContentType = "text/plain; charset=utf-8";
        context.Response.ContentLength64 = response.Length;
        await context.Response.OutputStream.WriteAsync(response);
        context.Response.Close();
    }

    private static string ExtractBoundary(string contentType)
    {
        const string marker = "boundary=";
        int idx = contentType.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (idx < 0) return null;
        string b = contentType.Substring(idx + marker.Length).Trim();
        if (b.StartsWith("\"") && b.EndsWith("\""))
            b = b.Substring(1, b.Length - 2);
        return b;
    }

    private static byte[] ExtractFilePart(byte[] data, string boundary)
    {
        byte[] boundaryBytes = Encoding.UTF8.GetBytes("--" + boundary);
        byte[] headerEnd = Encoding.UTF8.GetBytes("\r\n\r\n");

        int pos = IndexOf(data, boundaryBytes, 0);
        if (pos < 0) return null;
        pos += boundaryBytes.Length;

        if (pos + 1 < data.Length && data[pos] == '\r' && data[pos + 1] == '\n')
            pos += 2;

        int headerEndPos = IndexOf(data, headerEnd, pos);
        if (headerEndPos < 0) return null;

        string headers = Encoding.UTF8.GetString(data, pos, headerEndPos - pos);
        int contentStart = headerEndPos + headerEnd.Length;

        if (!headers.Contains("name=\"file\""))
            return null;

        byte[] endMarker = Encoding.UTF8.GetBytes("\r\n--" + boundary);
        int contentEnd = IndexOf(data, endMarker, contentStart);
        if (contentEnd < 0) return null;

        int length = contentEnd - contentStart;
        byte[] result = new byte[length];
        Array.Copy(data, contentStart, result, 0, length);
        return result;
    }

    private static int IndexOf(byte[] source, byte[] pattern, int start)
    {
        for (int i = start; i <= source.Length - pattern.Length; i++)
        {
            bool match = true;
            for (int j = 0; j < pattern.Length; j++)
            {
                if (source[i + j] != pattern[j])
                {
                    match = false;
                    break;
                }
            }
            if (match) return i;
        }
        return -1;
    }
}