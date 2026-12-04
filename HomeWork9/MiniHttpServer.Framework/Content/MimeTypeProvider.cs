using System.Net;

namespace MiniHttpServer.Framework.Content;

public static class MimeTypeProvider
{
    public static string GetMimeType(string extension)
    {
        if (string.IsNullOrEmpty(extension))
        {
            return "application/octet-stream";
        }

        string ext = extension.ToLower();
        if (ext.StartsWith("."))
        {
            ext = ext.Substring(1);
        }

        switch (ext)
        {
            case "html":
            case "htm":
                return "text/html; charset=utf-8";
            case "css":
                return "text/css; charset=utf-8";
            case "js":
                return "text/javascript; charset=utf-8";
            case "json":
                return "application/json; charset=utf-8";
            case "png":
                return "image/png";
            case "jpg":
            case "jpeg":
                return "image/jpeg";
            case "gif":
                return "image/gif";
            case "svg":
                return "image/svg+xml";
            case "ico":
                return "image/x-icon";
            case "woff":
                return "font/woff";
            case "woff2":
                return "font/woff2";
            case "pdf":
                return "application/pdf";
            default:
                return "application/octet-stream";
        }
    }
    
    public static void CheckType(HttpListenerResponse response, FileInfo fileInfo)
    {
        response.ContentType = GetMimeType(fileInfo.Extension);
    }
}