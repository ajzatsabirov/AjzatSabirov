using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.UnitTests.Attributes;

[TestClass]
public class AttributeTests
{
    [TestMethod]
    public void GetAttribute_Constructor_StoresRoute()
    {
        // Arrange
        string route = "/users";

        // Act
        GetAttribute attr = new GetAttribute(route);

        // Assert
        Assert.AreEqual("/users", attr.Route);
    }

    [TestMethod]
    public void PostAttribute_Constructor_StoresRoute()
    {
        // Arrange
        string route = "/login";

        // Act
        PostAttribute attr = new PostAttribute(route);

        // Assert
        Assert.AreEqual("/login", attr.Route);
    }

    [TestMethod]
    public void ControllerAttribute_Constructor_StoresRoute()
    {
        // Arrange
        string route = "api/user";

        // Act
        ControllerAttribute attr = new ControllerAttribute(route);

        // Assert
        Assert.AreEqual("api/user", attr.Route);
    }

    [TestMethod]
    public void GetAttribute_CanBeAppliedToMethod()
    {
        // Act
        AttributeUsageAttribute usage =
            typeof(GetAttribute).GetCustomAttribute<AttributeUsageAttribute>();

        // Assert
        Assert.AreEqual(AttributeTargets.Method, usage.ValidOn);
    }

    [TestMethod]
    public void PostAttribute_CanBeAppliedToMethod()
    {
        // Act
        AttributeUsageAttribute usage =
            typeof(PostAttribute).GetCustomAttribute<AttributeUsageAttribute>();

        // Assert
        Assert.AreEqual(AttributeTargets.Method, usage.ValidOn);
    }

    [TestMethod]
    public void ControllerAttribute_CanBeAppliedToClass()
    {
        // Act
        AttributeUsageAttribute usage =
            typeof(ControllerAttribute).GetCustomAttribute<AttributeUsageAttribute>();

        // Assert
        Assert.AreEqual(AttributeTargets.Class, usage.ValidOn);
    }

    [TestMethod]
    public void GetAttribute_IsSealed()
    {
        // Assert
        Assert.IsTrue(typeof(GetAttribute).IsSealed);
    }

    [TestMethod]
    public void ControllerAttribute_IsSealed()
    {
        // Assert
        Assert.IsTrue(typeof(ControllerAttribute).IsSealed);
    }
}