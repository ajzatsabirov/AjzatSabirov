using System.Text;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public class JsonResultTests
{
    [TestMethod]
    public void JsonResult_DefaultConstructor_SetsDataAndStatusCode()
    {
        // Arrange
        var data = new { Name = "Айзат", Age = 19 };

        // Act
        JsonResult result = new JsonResult(data);

        // Assert
        Assert.AreSame(data, result.Data);
        Assert.AreEqual(200, result.StatusCode);
    }

    [TestMethod]
    public void JsonResult_CustomStatusCode_SetsCorrectly()
    {
        // Arrange
        var data = new { Error = "Не найдено" };

        // Act
        JsonResult result = new JsonResult(data, 404);

        // Assert
        Assert.AreEqual(404, result.StatusCode);
    }

    [TestMethod]
    public void JsonResult_ContentType_IsApplicationJson()
    {
        // Arrange
        JsonResult result = new JsonResult(new { });

        // Act
        string contentType = result.ContentType;

        // Assert
        Assert.AreEqual("application/json; charset=utf-8", contentType);
    }

    [TestMethod]
    public void JsonResult_GetBuffer_ReturnsValidJson()
    {
        // Arrange
        var data = new { Name = "Айзат", Age = 19 };
        JsonResult result = new JsonResult(data);

        // Act
        byte[] buffer = result.GetBuffer();
        string json = Encoding.UTF8.GetString(buffer);

        // Assert 
        var element = JsonSerializer.Deserialize<JsonElement>(json);
        Assert.AreEqual("Айзат", element.GetProperty("Name").GetString());
        Assert.AreEqual(19, element.GetProperty("Age").GetInt32());
    }

    [TestMethod]
    public void JsonResult_GetBuffer_CanBeDeserialized()
    {
        // Arrange
        var data = new { Name = "Айзат", Age = 19 };
        JsonResult result = new JsonResult(data);

        // Act
        byte[] buffer = result.GetBuffer();
        var deserialized = JsonSerializer.Deserialize<JsonElement>(buffer);

        // Assert
        Assert.AreEqual("Айзат", deserialized.GetProperty("Name").GetString());
        Assert.AreEqual(19, deserialized.GetProperty("Age").GetInt32());
    }
}