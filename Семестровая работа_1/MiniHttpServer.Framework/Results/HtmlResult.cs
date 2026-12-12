using System.Net;
using System.Text;

namespace MiniHttpServer.Framework.Results;

public sealed class HtmlResult : IHttpResult
{
    private readonly string _html;
    private readonly int _statusCode;

    public HtmlResult(string html, int statusCode = 200)
    {
        _html = html;
        _statusCode = statusCode;
    }
    
    public string Html => _html;
    public int StatusCode => _statusCode;
    public string ContentType => "text/html; charset=utf-8";
    public byte[] GetBuffer() => Encoding.UTF8.GetBytes(_html);

    public async Task ExecuteAsync(HttpListenerResponse response, CancellationToken cancellationToken = default)
    {
        byte[] buffer = GetBuffer();
        response.StatusCode = _statusCode;
        response.ContentType = ContentType;
        response.ContentLength64 = buffer.Length;
        await response.OutputStream.WriteAsync(buffer, cancellationToken);
    }
}