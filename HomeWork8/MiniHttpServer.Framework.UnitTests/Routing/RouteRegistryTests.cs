using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing;

[TestClass]
public class RouteRegistryTests
{
    [TestMethod]
    public void RouteRegistry_IsNotEmpty()
    {
        // Assert
        Assert.IsNotEmpty(RouteRegistry.Routes);
    }

    [TestMethod]
    public void RouteRegistry_ContainsGetRoute()
    {
        // Assert
        Assert.IsTrue(RouteRegistry.Routes.ContainsKey("GET:testapi/data"));
    }

    [TestMethod]
    public void RouteRegistry_ContainsPostRoute()
    {
        // Assert
        Assert.IsTrue(RouteRegistry.Routes.ContainsKey("POST:testapi/submit"));
    }

    [TestMethod]
    public void RouteRegistry_GetRoute_StoresControllerType()
    {
        // Act
        var entry = RouteRegistry.Routes["GET:testapi/data"];

        // Assert
        Assert.AreEqual(typeof(TestableController), entry.ControllerType);
    }

    [TestMethod]
    public void RouteRegistry_GetRoute_StoresActionMethod()
    {
        // Act
        var entry = RouteRegistry.Routes["GET:testapi/data"];

        // Assert
        Assert.AreEqual("GetData", entry.ActionMethod.Name);
    }

    [TestMethod]
    public void RouteRegistry_PostRoute_StoresActionMethod()
    {
        // Act
        var entry = RouteRegistry.Routes["POST:testapi/submit"];

        // Assert
        Assert.AreEqual("Submit", entry.ActionMethod.Name);
    }

    [TestMethod]
    public void RouteRegistry_NonExistentRoute_ReturnsFalse()
    {
        // Assert
        Assert.IsFalse(RouteRegistry.Routes.ContainsKey("GET:testapi/unknown"));
    }

    [TestMethod]
    public void RouteRegistry_IsCaseInsensitive()
    {
        // Assert
        Assert.IsTrue(RouteRegistry.Routes.ContainsKey("get:TESTAPI/DATA"));
    }
}