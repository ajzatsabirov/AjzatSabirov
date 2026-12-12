using System.Net;
using System.Text.Json;

namespace MiniHttpServer.Framework.Results;

public sealed class JsonResult : IHttpResult
{
    private readonly object _data;
    private readonly int _statusCode;

    public JsonResult(object data, int statusCode = 200)
    {
        _data = data;
        _statusCode = statusCode;
    }
    
    public object Data => _data;
    public int StatusCode => _statusCode;
    public string ContentType => "application/json; charset=utf-8";
    public byte[] GetBuffer() => JsonSerializer.SerializeToUtf8Bytes(_data);

    public async Task ExecuteAsync(HttpListenerResponse response, CancellationToken cancellationToken = default)
    {
        byte[] buffer = GetBuffer();
        response.StatusCode = _statusCode;
        response.ContentType = ContentType;
        response.ContentLength64 = buffer.Length;
        await response.OutputStream.WriteAsync(buffer, cancellationToken);
    }
}