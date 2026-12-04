namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;

[TestClass]
public class RenderToFileTests
{
    private HtmlTemplateRenderer _renderer;

    [TestInitialize]
    public void Setup()
    {
        _renderer = new HtmlTemplateRenderer();
    }
    
    [TestMethod]
    public void RenderToFile_ShouldCreateFile()
    {
        // Arrange
        string inputFile = Path.GetTempFileName();
        string outputFile = Path.GetTempFileName();
        File.WriteAllText(inputFile, "Привет, ${Name}!");
        var model = new { Name = "Айзат" };

        try
        {
            // Act
            _renderer.RenderToFile(inputFile, outputFile, model);

            // Assert
            string result = File.ReadAllText(outputFile);
            Assert.AreEqual("Привет, Айзат!", result);
        }
        finally
        {
            File.Delete(inputFile);
            File.Delete(outputFile);
        }
    }
}