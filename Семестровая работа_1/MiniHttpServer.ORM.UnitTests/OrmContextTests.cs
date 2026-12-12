using NUnit.Framework;
using MiniHttpServer.ORM;

namespace MiniHttpServer.ORM.UnitTests;

[TestFixture]
public class OrmContextTests
{
    [TestCase("users", "\"users\"")]
    [TestCase("Products", "\"products\"")]
    [TestCase("my_table", "\"my_table\"")]
    public void SafeIdentifier_ValidName_ReturnsQuotedLowercase(
        string input, string expected)
    {
        string result = OrmContext.Naming.SafeIdentifier(input);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase("users; DROP TABLE users")]
    [TestCase("table' OR '1'='1")]
    [TestCase("123invalid")]
    public void SafeIdentifier_InvalidName_ThrowsArgumentException(
        string input)
    {
        Assert.Throws<ArgumentException>(
            () => OrmContext.Naming.SafeIdentifier(input));
    }

    [TestCase("Name", "name")]
    [TestCase("FirstName", "first_name")]
    [TestCase("Email", "email")]
    [TestCase("id", "id")]
    public void ToColumnName_PascalCase_ReturnsSnakeCase(
        string input, string expected)
    {
        string result = OrmContext.Naming.ToColumnName(input);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void SelectAll_ReturnsCorrectSql()
    {
        var (sql, parameters) = OrmContext.QueryBuilder.SelectAll("users");
        Assert.That(sql, Is.EqualTo("SELECT * FROM \"users\""));
        Assert.That(parameters, Is.Empty);
    }

    [Test]
    public void Insert_SkipsIdProperty()
    {
        var user = new TestUser { Id = 5, Name = "Alex", Age = 20 };
        var (sql, parameters) =
            OrmContext.QueryBuilder.Insert("users", user);

        Assert.That(sql, Does.Contain("INSERT INTO \"users\""));
        Assert.That(sql, Does.Not.Contain("@Id"));
        Assert.That(parameters, Does.Not.ContainKey("@Id"));
        Assert.That(parameters["@Name"], Is.EqualTo("Alex"));
    }

    [Test]
    public void Insert_NoProperties_Throws()
    {
        var empty = new EmptyModel();
        Assert.Throws<InvalidOperationException>(
            () => OrmContext.QueryBuilder.Insert("t", empty));
    }

    [Test]
    public void Update_DoesNotChangeIdInSetClause()
    {
        var user = new TestUser { Id = 99, Name = "Bob", Age = 25 };
        var (sql, parameters) =
            OrmContext.QueryBuilder.Update("users", 1, user);

        Assert.That(sql, Does.Contain("UPDATE \"users\" SET"));
        Assert.That(sql, Does.Contain("WHERE id = @Id"));
        Assert.That(parameters["@Id"], Is.EqualTo(1));
        Assert.That(parameters["@Name"], Is.EqualTo("Bob"));
    }

    [Test]
    public void Delete_CorrectSqlAndParameter()
    {
        var (sql, parameters) =
            OrmContext.QueryBuilder.Delete("users", 42);

        Assert.That(sql, Is.EqualTo("DELETE FROM \"users\" WHERE id = @Id"));
        Assert.That(parameters["@Id"], Is.EqualTo(42));
    }
    
    [TestCase("")]
    [TestCase("   ")]
    public void Constructor_EmptyConnectionString_ThrowsArgumentException(
        string? connectionString)
    {
        Assert.Throws<ArgumentException>(
            () => new OrmContext(connectionString));
    }
    
    [Test]
    public void Constructor_NullConnectionString_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new OrmContext(null));
    }

    [Test]
    public void Insert_WorksWithDifferentModels()
    {
        var user = new TestUser { Name = "A", Age = 1 };
        var product = new TestProduct { Name = "B", Price = 9.99m };

        var (sql1, _) = OrmContext.QueryBuilder.Insert("users", user);
        var (sql2, _) = OrmContext.QueryBuilder.Insert("products", product);

        Assert.That(sql1, Does.Contain("\"users\""));
        Assert.That(sql2, Does.Contain("\"products\""));
        Assert.That(sql1, Is.Not.EqualTo(sql2));
    }

    public class TestUser
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
    }

    public class TestProduct
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class EmptyModel { }
}