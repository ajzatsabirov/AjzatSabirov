namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;

[TestClass]
public class RenderFromStringTests
{
    private HtmlTemplateRenderer _renderer;
    
     [TestInitialize]
    public void Setup()
    {
        _renderer = new HtmlTemplateRenderer();
    }

    [TestMethod]
    public void RenderFromString_SimpleVariable_ShouldReplace()
    {
        // Arrange
        string template = "Привет, ${Name}!";
        var model = new { Name = "Айзат" };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("Привет, Айзат!", result);
    }

    [TestMethod]
    public void RenderFromString_MultipleVariables_ShouldReplaceAll()
    {
        // Arrange
        string template = "${Greeting}, ${Name}! Тебе ${Age} лет.";
        var model = new { Greeting = "Привет", Name = "Айзат", Age = 19 };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("Привет, Айзат! Тебе 19 лет.", result);
    }

    [TestMethod]
    public void RenderFromString_NestedProperty_ShouldReplace()
    {
        // Arrange
        string template = "${User.Name}";
        var model = new { User = new { Name = "Мария" } };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("Мария", result);
    }

    [TestMethod]
    public void RenderFromString_VariableNotFound_ShouldReturnEmpty()
    {
        // Arrange
        string template = "Привет, ${Unknown}!";
        var model = new { Name = "Айзат" };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("Привет, !", result);
    }

    [TestMethod]
    public void RenderFromString_HtmlEncode_ShouldEscapeSpecialChars()
    {
        // Arrange
        string template = "${Name}";
        var model = new { Name = "<script>alert(1)</script>" };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("&lt;script&gt;alert(1)&lt;/script&gt;", result);
    }

    [TestMethod]
    public void RenderFromString_EmptyTemplate_ShouldReturnEmpty()
    {
        // Arrange
        // Act
        string result = _renderer.RenderFromString("", new { Name = "Айзат" });

        // Assert
        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void RenderFromString_NullTemplate_ShouldReturnEmpty()
    {
        // Arrange
        // Act
        string result = _renderer.RenderFromString(null, new { Name = "Айзат" });

        // Assert
        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void RenderFromString_NullModel_ShouldReturnTemplate()
    {
        // Arrange
        string template = "Привет, ${Name}!";

        // Act
        string result = _renderer.RenderFromString(template, null);

        // Assert
        Assert.AreEqual(template, result);
    }
    
    [TestMethod]
    public void IfBlock_TrueBoolean_ShouldShowContent()
    {
        // Arrange
        string template = "$if(Active)Да$endif";
        var model = new { Active = true };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("Да", result);
    }

    [TestMethod]
    public void IfBlock_FalseBoolean_ShouldHideContent()
    {
        // Arrange
        string template = "$if(Active)Да$endif";
        var model = new { Active = false };

        // Act
        string result = _renderer.RenderFromString(template, model);
        
        // Assert
        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void IfBlock_WithElse_True_ShouldShowIfBranch()
    {
        // Arrange
        string template = "$if(Active)Да$elseНет$endif";
        var model = new { Active = true };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("Да", result);
    }

    [TestMethod]
    public void IfBlock_WithElse_False_ShouldShowElseBranch()
    {
        // Arrange
        string template = "$if(Active)Да$elseНет$endif";
        var model = new { Active = false };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("Нет", result);
    }

    [TestMethod]
    public void IfBlock_NullString_ShouldHideContent()
    {
        // Arrange
        string template = "$if(Name)Имя есть$endif";
        var model = new { Name = (string)null };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void IfBlock_ZeroNumber_ShouldHideContent()
    {
        // Arrange
        string template = "$if(Age)Возраст есть$endif";
        var model = new { Age = 0 };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void ForeachBlock_Strings_ShouldIterate()
    {
        // Arrange
        string template = "$foreach(var item in Items)${item} $endfor";
        var model = new { Items = new[] { "A", "B", "C" } };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("A B C ", result);
    }

    [TestMethod]
    public void ForeachBlock_Objects_ShouldAccessProperties()
    {
        // Arrange
        string template = "$foreach(var item in Grades)${item.Subject}:${item.Score} $endfor";
        var model = new
        {
            Grades = new[]
            {
                new { Subject = "C#", Score = 5 },
                new { Subject = "Алгоритмы", Score = 4 }
            }
        };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("C#:5 Алгоритмы:4 ", result);
    }

    [TestMethod]
    public void ForeachBlock_EmptyCollection_ShouldReturnEmpty()
    {
        // Arrange
        string template = "$foreach(var item in Items)${item}$endfor";
        var model = new { Items = new string[] { } };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("", result);
    }

    [TestMethod]
    public void Nested_IfInsideForeach_ShouldWork()
    {
        // Arrange
        string template = "$foreach(var item in Items)$if(item.Show)${item.Name} $endif$endfor";
        var model = new
        {
            Items = new[]
            {
                new { Name = "A", Show = true },
                new { Name = "B", Show = false },
                new { Name = "C", Show = true }
            }
        };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("A C ", result);
    }

    [TestMethod]
    public void Nested_ForeachInsideIf_ShouldWork()
    {
        // Arrange
        string template = "$if(Show)$foreach(var item in Items)${item} $endfor$endif";
        var model = new
        {
            Show = true,
            Items = new[] { "X", "Y" }
        };

        // Act
        string result = _renderer.RenderFromString(template, model);

        // Assert
        Assert.AreEqual("X Y ", result);
    }
}