using System;
using System.Collections.Generic;
using System.Reflection;

namespace MiniHttpServer.Framework.Controllers;

public static class ParameterParser
{
    public static Dictionary<string, string> ParseQueryString(string rawQuery)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrEmpty(rawQuery))
        {
            return result;
        }
        
        if (rawQuery.StartsWith("?"))
        {
            rawQuery = rawQuery.Substring(1);
        }

        foreach (var pair in rawQuery.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            string key = Uri.UnescapeDataString(parts[0]);
            string value = parts.Length == 2
                ? Uri.UnescapeDataString(parts[1].Replace('+', ' '))
                : "";
            result[key] = value;
        }

        return result;
    }

    public static Dictionary<string, string> ParseFormBody(string body)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrEmpty(body))
        {
            return result;
        }

        foreach (var pair in body.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            if (parts.Length == 2)
            {
                result[Uri.UnescapeDataString(parts[0])] =
                    Uri.UnescapeDataString(parts[1].Replace('+', ' '));
            }
        }

        return result;
    }

    public static Dictionary<string, string> Merge(
        Dictionary<string, string> query,
        Dictionary<string, string> body)
    {
        var merged = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (query != null)
        {
            foreach (var kv in query) merged[kv.Key] = kv.Value;
        }

        if (body != null)
        {
            foreach (var kv in body) merged[kv.Key] = kv.Value;
        }

        return merged;
    }

    public static object[] BindParameters(MethodInfo method, Dictionary<string, string> values)
    {
        var parameters = method.GetParameters();
        var args = new object[parameters.Length];

        for (int i = 0; i < parameters.Length; i++)
        {
            var param = parameters[i];

            if (values != null && values.TryGetValue(param.Name, out string rawValue))
            {
                try
                {
                    args[i] = Convert.ChangeType(rawValue, param.ParameterType);
                }
                catch
                {
                    throw new ParameterBindingException(
                        $"Некорректное значение параметра '{param.Name}'");
                }
            }
            else if (param.HasDefaultValue)
            {
                args[i] = param.DefaultValue;
            }
            else
            {
                throw new ParameterBindingException(
                    $"Отсутствует обязательный параметр '{param.Name}'");
            }
        }

        return args;
    }
}

public class ParameterBindingException : Exception
{
    public ParameterBindingException(string message) : base(message) { }
}