using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.UnitTests.Results;

// Тестовая заглушка IHtmlTemplateRenderer.
// Не читает файлы — просто возвращает заранее заданную строку.
// Позволяет тестировать PageResult без файловой системы.
public class FakeTemplateRenderer : IHtmlTemplateRenderer
{
    private string _resultToReturn = "";
    private string _lastTemplatePath = "";
    private object _lastModel;
    private int RenderCallCount { get; set; }

    // Метод, который тест использует, чтобы задать, что вернёт рендерер
    public void SetResult(string result)
    {
        _resultToReturn = result;
    }

    // Свойства для проверки, что PageResult вызвал рендерер с правильными аргументами
    public string LastTemplatePath => _lastTemplatePath;
    public object LastModel => _lastModel;
    public int CallCount => RenderCallCount;

    public string RenderFromFile(string templatePath, object model)
    {
        _lastTemplatePath = templatePath;
        _lastModel = model;
        RenderCallCount++;
        return _resultToReturn;
    }

    public string RenderFromString(string template, object model)
    {
        return _resultToReturn;
    }

    public string RenderToFile(string templatePath, string outputPath, object model)
    {
        return _resultToReturn;
    }
}