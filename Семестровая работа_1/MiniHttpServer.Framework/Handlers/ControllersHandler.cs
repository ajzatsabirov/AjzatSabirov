using System.Net;
using System.Text;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.Handlers;

public class ControllersHandler : RequestHandler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;

        string prefix = "/" + ConfigurationManager.Instance.Settings.Path.Trim('/') + "/";
        string absolutePath = request.Url?.AbsolutePath ?? "/";
        string relativePath = absolutePath.StartsWith(prefix)
            ? absolutePath.Substring(prefix.Length)
            : absolutePath.TrimStart('/');

        string routeKey = $"{request.HttpMethod}:{relativePath}";

        if (!RouteRegistry.Routes.TryGetValue(routeKey, out var endpoint))
        {
            await HandleNextAsync(context);
            return;
        }

        try
        {
            var controllerInstance = Activator.CreateInstance(endpoint.ControllerType);

            if (controllerInstance is BaseController baseController)
            {
                baseController.SetContext(context);
            }
            
            var queryValues = ParameterParser.ParseQueryString(request.Url?.Query ?? "");
            var bodyValues = new Dictionary<string, string>();

            if (request.HttpMethod == "POST" &&
                request.ContentType != null &&
                request.ContentType.StartsWith("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase))
            {
                using var reader = new StreamReader(request.InputStream, request.ContentEncoding);
                string body = await reader.ReadToEndAsync();
                bodyValues = ParameterParser.ParseFormBody(body);
            }

            var values = ParameterParser.Merge(queryValues, bodyValues);

            object[] args;
            try
            {
                args = ParameterParser.BindParameters(endpoint.ActionMethod, values);
            }
            catch (ParameterBindingException ex)
            {
                await SendErrorAsync(response, 400, ex.Message);
                return;
            }

            var result = endpoint.ActionMethod.Invoke(controllerInstance, args);

            if (result is IHttpResult httpResult)
            {
                await httpResult.ExecuteAsync(response);
            }
            else if (result is string htmlContent)
            {
                var fallback = new HtmlResult(htmlContent);
                await fallback.ExecuteAsync(response);
            }
            else
            {
                await SendErrorAsync(response, 500, "Метод контроллера должен возвращать IHttpResult или string");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Router] Ошибка контроллера: {ex.InnerException?.Message ?? ex.Message}");
            await SendErrorAsync(response, 500, ex.InnerException?.Message ?? ex.Message);
        }
        finally
        {
            response.Close();
        }
    }

    private static async Task SendErrorAsync(HttpListenerResponse response, int code, string message)
    {
        byte[] buffer = Encoding.UTF8.GetBytes($"<h1>{code}</h1><p>{message}</p>");
        response.StatusCode = code;
        response.ContentType = "text/html; charset=utf-8";
        response.ContentLength64 = buffer.Length;
        await response.OutputStream.WriteAsync(buffer);
    }
}