using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public class HtmlResultTests
{
    [TestMethod]
    public void HtmlResult_DefaultConstructor_SetsHtmlAndStatusCode()
    {
        // Arrange
        string html = "<h1>Привет</h1>";

        // Act
        HtmlResult result = new HtmlResult(html);

        // Assert
        Assert.AreEqual(html, result.Html);
        Assert.AreEqual(200, result.StatusCode);
    }

    [TestMethod]
    public void HtmlResult_CustomStatusCode_SetsCorrectly()
    {
        // Arrange
        string html = "<h1>Ошибка</h1>";

        // Act
        HtmlResult result = new HtmlResult(html, 404);

        // Assert
        Assert.AreEqual(404, result.StatusCode);
    }

    [TestMethod]
    public void HtmlResult_ContentType_IsTextHtml()
    {
        // Arrange
        HtmlResult result = new HtmlResult("<h1>Тест</h1>");

        // Act
        string contentType = result.ContentType;

        // Assert
        Assert.AreEqual("text/html; charset=utf-8", contentType);
    }

    [TestMethod]
    public void HtmlResult_GetBuffer_ReturnsUtf8Bytes()
    {
        // Arrange
        string html = "Привет";
        HtmlResult result = new HtmlResult(html);

        // Act
        byte[] buffer = result.GetBuffer();

        // Assert
        string decoded = Encoding.UTF8.GetString(buffer);
        Assert.AreEqual(html, decoded);
    }

    [TestMethod]
    public void HtmlResult_EmptyHtml_ReturnsEmptyBuffer()
    {
        // Arrange
        HtmlResult result = new HtmlResult("");

        // Act
        byte[] buffer = result.GetBuffer();

        // Assert
        Assert.AreEqual(0, buffer.Length);
    }
}