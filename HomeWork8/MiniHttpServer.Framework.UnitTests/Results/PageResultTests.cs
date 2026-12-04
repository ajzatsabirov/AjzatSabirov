using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public class PageResultTests
{
    [TestMethod]
    public void PageResult_Constructor_SavesAllParameters()
    {
        // Arrange
        string templatePath = "Templates/index.html";
        var model = new { Name = "Айзат" };
        FakeTemplateRenderer renderer = new FakeTemplateRenderer();

        // Act
        PageResult result = new PageResult(templatePath, model, renderer, 200);

        // Assert
        Assert.AreEqual(templatePath, result.TemplatePath);
        Assert.AreSame(model, result.DataModel);
        Assert.AreSame(renderer, result.Renderer);
        Assert.AreEqual(200, result.StatusCode);
    }

    [TestMethod]
    public void PageResult_DefaultStatusCode_Is200()
    {
        // Arrange
        FakeTemplateRenderer renderer = new FakeTemplateRenderer();

        // Act
        PageResult result = new PageResult("test.html", new { }, renderer);

        // Assert
        Assert.AreEqual(200, result.StatusCode);
    }

    [TestMethod]
    public void PageResult_RenderHtml_CallsRendererWithCorrectArgs()
    {
        // Arrange
        string templatePath = "Templates/index.html";
        var model = new { Name = "Айзат" };
        FakeTemplateRenderer renderer = new FakeTemplateRenderer();
        renderer.SetResult("<h1>Привет, Айзат!</h1>");
        PageResult result = new PageResult(templatePath, model, renderer);

        // Act
        string html = result.RenderHtml();

        // Assert
        Assert.AreEqual(templatePath, renderer.LastTemplatePath);
        Assert.AreSame(model, renderer.LastModel);
        Assert.AreEqual(1, renderer.CallCount);
        Assert.AreEqual("<h1>Привет, Айзат!</h1>", html);
    }

    [TestMethod]
    public void PageResult_RenderHtml_ReturnsRendererResult()
    {
        // Arrange
        FakeTemplateRenderer renderer = new FakeTemplateRenderer();
        renderer.SetResult("<h1>Тест</h1>");
        PageResult result = new PageResult("test.html", new { }, renderer);

        // Act
        string html = result.RenderHtml();

        // Assert
        Assert.AreEqual("<h1>Тест</h1>", html);
    }
}