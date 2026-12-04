using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Controllers;

namespace MiniHttpServer.Framework.UnitTests.Controllers;

[TestClass]
public class ParameterParserTests
{
    // Тестовый метод, параметры которого мы привязываем.
    private static void SampleAction(int id, string name, int page = 1) { }

    [TestMethod]
    public void ParseQueryString_SingleParameter_ReturnsDictionary()
    {
        // Arrange
        string query = "?id=5";

        // Act
        var result = ParameterParser.ParseQueryString(query);

        // Assert
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("5", result["id"]);
    }

    [TestMethod]
    public void ParseQueryString_MultipleParameters_ReturnsAll()
    {
        // Arrange
        string query = "?id=5&name=Alex";

        // Act
        var result = ParameterParser.ParseQueryString(query);

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("5", result["id"]);
        Assert.AreEqual("Alex", result["name"]);
    }

    [TestMethod]
    public void ParseQueryString_NullOrEmpty_ReturnsEmpty()
    {
        // Act
        var nullResult = ParameterParser.ParseQueryString(null);
        var emptyResult = ParameterParser.ParseQueryString("");

        // Assert
        Assert.AreEqual(0, nullResult.Count);
        Assert.AreEqual(0, emptyResult.Count);
    }

    [TestMethod]
    public void ParseQueryString_UrlEncodedCyrillic_Decodes()
    {
        // Arrange
        string query = "?name=" + Uri.EscapeDataString("Айзат");

        // Act
        var result = ParameterParser.ParseQueryString(query);

        // Assert
        Assert.AreEqual("Айзат", result["name"]);
    }

    [TestMethod]
    public void ParseFormBody_PlusDecodedToSpace()
    {
        // Arrange
        string body = "name=Ivan+Petrov";

        // Act
        var result = ParameterParser.ParseFormBody(body);

        // Assert
        Assert.AreEqual("Ivan Petrov", result["name"]);
    }

    [TestMethod]
    public void ParseFormBody_MultiplePairs_ReturnsAll()
    {
        // Arrange
        string body = "login=admin&password=123";

        // Act
        var result = ParameterParser.ParseFormBody(body);

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("admin", result["login"]);
        Assert.AreEqual("123", result["password"]);
    }

    [TestMethod]
    public void ParseFormBody_Empty_ReturnsEmpty()
    {
        // Act
        var result = ParameterParser.ParseFormBody("");

        // Assert
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void Merge_BodyOverridesQuery()
    {
        // Arrange
        var query = new Dictionary<string, string> { ["id"] = "1" };
        var body = new Dictionary<string, string> { ["id"] = "2" };

        // Act
        var merged = ParameterParser.Merge(query, body);

        // Assert
        Assert.AreEqual("2", merged["id"]);
    }

    [TestMethod]
    public void BindParameters_CorrectTypes_ReturnsArgs()
    {
        // Arrange
        MethodInfo method = typeof(ParameterParserTests)
            .GetMethod(nameof(SampleAction), BindingFlags.NonPublic | BindingFlags.Static);
        var values = new Dictionary<string, string> { ["id"] = "5", ["name"] = "Alex" };

        // Act
        object[] args = ParameterParser.BindParameters(method, values);

        // Assert
        Assert.AreEqual(5, args[0]);
        Assert.AreEqual("Alex", args[1]);
        Assert.AreEqual(1, args[2]); // default page
    }

    [TestMethod]
    public void BindParameters_InvalidInt_Throws()
    {
        // Arrange
        MethodInfo method = typeof(ParameterParserTests)
            .GetMethod(nameof(SampleAction), BindingFlags.NonPublic | BindingFlags.Static)!;
        var values = new Dictionary<string, string> { ["id"] = "abc", ["name"] = "Alex" };

        // Act & Assert
        var ex = Assert.ThrowsExactly<ParameterBindingException>(
            () => ParameterParser.BindParameters(method, values));
        Assert.IsTrue(ex.Message.Contains("id"));
    }

    [TestMethod]
    public void BindParameters_MissingRequired_Throws()
    {
        // Arrange
        MethodInfo method = typeof(ParameterParserTests)
            .GetMethod(nameof(SampleAction), BindingFlags.NonPublic | BindingFlags.Static)!;
        var values = new Dictionary<string, string>();

        // Act & Assert
        var ex = Assert.ThrowsExactly<ParameterBindingException>(
            () => ParameterParser.BindParameters(method, values));
        Assert.IsTrue(ex.Message.Contains("id"));
    }
}