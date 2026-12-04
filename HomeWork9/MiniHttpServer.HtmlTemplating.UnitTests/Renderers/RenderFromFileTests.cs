using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;

[TestClass]
public class RenderFromFileTests
{
    private HtmlTemplateRenderer _renderer;

    [TestInitialize]
    public void Setup()
    {
        _renderer = new HtmlTemplateRenderer();
    }
    
    [TestMethod]
    public void RenderFromFile_ExistingFile_ShouldRender()
    {
        // Arrange
        string tempFile = Path.GetTempFileName();
        File.WriteAllText(tempFile, "Привет, ${Name}!");
        var model = new { Name = "Айзат" };

        try
        {
            // Act
            string result = _renderer.RenderFromFile(tempFile, model);

            // Assert
            Assert.AreEqual("Привет, Айзат!", result);
        }
        finally
        {
            File.Delete(tempFile);
        }
    }
}