using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.UnitTests.Content;

[TestClass]
public class MimeTypeProviderTests
{
    [TestMethod]
    public void GetMimeType_HtmlExtension_ReturnsTextHtml()
    {
        // Arrange
        string extension = ".html";

        // Act
        string result = MimeTypeProvider.GetMimeType(extension);

        // Assert
        Assert.AreEqual("text/html; charset=utf-8", result);
    }

    [TestMethod]
    public void GetMimeType_HtmExtension_ReturnsTextHtml()
    {
        // Arrange
        string extension = ".htm";

        // Act
        string result = MimeTypeProvider.GetMimeType(extension);

        // Assert
        Assert.AreEqual("text/html; charset=utf-8", result);
    }

    [TestMethod]
    public void GetMimeType_CssExtension_ReturnsTextCss()
    {
        // Arrange
        string extension = ".css";

        // Act
        string result = MimeTypeProvider.GetMimeType(extension);

        // Assert
        Assert.AreEqual("text/css; charset=utf-8", result);
    }

    [TestMethod]
    public void GetMimeType_JsExtension_ReturnsTextJavascript()
    {
        // Arrange
        string extension = ".js";

        // Act
        string result = MimeTypeProvider.GetMimeType(extension);

        // Assert
        Assert.AreEqual("text/javascript; charset=utf-8", result);
    }

    [TestMethod]
    public void GetMimeType_JsonExtension_ReturnsApplicationJson()
    {
        // Arrange
        string extension = ".json";

        // Act
        string result = MimeTypeProvider.GetMimeType(extension);

        // Assert
        Assert.AreEqual("application/json; charset=utf-8", result);
    }

    [TestMethod]
    public void GetMimeType_PngExtension_ReturnsImagePng()
    {
        // Arrange
        string extension = ".png";

        // Act
        string result = MimeTypeProvider.GetMimeType(extension);

        // Assert
        Assert.AreEqual("image/png", result);
    }

    [TestMethod]
    public void GetMimeType_JpgExtension_ReturnsImageJpeg()
    {
        // Arrange
        string extension = ".jpg";

        // Act
        string result = MimeTypeProvider.GetMimeType(extension);

        // Assert
        Assert.AreEqual("image/jpeg", result);
    }

    [TestMethod]
    public void GetMimeType_JpegExtension_ReturnsImageJpeg()
    {
        // Arrange
        string extension = ".jpeg";

        // Act
        string result = MimeTypeProvider.GetMimeType(extension);

        // Assert
        Assert.AreEqual("image/jpeg", result);
    }

    [TestMethod]
    public void GetMimeType_UnknownExtension_ReturnsOctetStream()
    {
        // Arrange
        string extension = ".xyz";

        // Act
        string result = MimeTypeProvider.GetMimeType(extension);

        // Assert
        Assert.AreEqual("application/octet-stream", result);
    }

    [TestMethod]
    public void GetMimeType_NullExtension_ReturnsOctetStream()
    {
        // Arrange
        string extension = null;

        // Act
        string result = MimeTypeProvider.GetMimeType(extension);

        // Assert
        Assert.AreEqual("application/octet-stream", result);
    }

    [TestMethod]
    public void GetMimeType_EmptyExtension_ReturnsOctetStream()
    {
        // Arrange
        string extension = "";

        // Act
        string result = MimeTypeProvider.GetMimeType(extension);

        // Assert
        Assert.AreEqual("application/octet-stream", result);
    }

    [TestMethod]
    public void GetMimeType_WithoutDot_WorksCorrectly()
    {
        // Arrange
        string extension = "html";

        // Act
        string result = MimeTypeProvider.GetMimeType(extension);

        // Assert
        Assert.AreEqual("text/html; charset=utf-8", result);
    }
}