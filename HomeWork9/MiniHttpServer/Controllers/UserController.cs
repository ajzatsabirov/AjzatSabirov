using System.IO;
using System.Text;
using System.Text.Json;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.ORM;
using MiniHttpServer.Models;

namespace MiniHttpServer.Controllers;

[Controller(route: "user")]
public class UserController : BaseController
{
    private string ConnectionString =>
        ConfigurationManager.Instance.Settings.ConnectionString;

    [Get(route: "profile")]
    public IHttpResult Profile()
    {
        var user = new
        {
            Name = "Айзат",
            Age = 19,
            Email = "ajzat2007@mail.ru",
            IsActive = true,
            users = new[]
            {
                new { Name = "Сергей", Age = 20 },
                new { Name = "Дмитрий", Age = 21 },
                new { Name = "Анна", Age = 19 }
            }
        };

        return Page(templatePath: "Templates/User/Profile.html", user);
    }

    [Get(route: "list")]
    public IHttpResult GetAll()
    {
        var orm = new OrmContext(ConnectionString);
        var users = orm.GetAllAsync<User>("users")
            .GetAwaiter().GetResult();
        return Json(users);
    }

    [Get(route: "get")]
    public IHttpResult GetById(int id)
    {
        var orm = new OrmContext(ConnectionString);
        var users = orm.GetAllAsync<User>("users")
            .GetAwaiter().GetResult();
        var user = users.FirstOrDefault(u => u.Id == id);

        if (user == null)
            return Json(new { error = "User not found" }, 404);
        
        return Page("Templates/User/Profile.html", user); 
    }
    
    [Get(route: "all")]
    public IHttpResult All()
    {
        var orm = new OrmContext(ConnectionString);
        var users = orm.GetAllAsync<User>("users")
            .GetAwaiter().GetResult();
        
        return Page("Templates/User/List.html", new { users = users });
    }
    
    [Post(route: "create")]
    public IHttpResult Create()
    {
        var body = ReadBody();
        var user = JsonSerializer.Deserialize<User>(body)
            ?? throw new InvalidDataException("Не удалось разобрать тело запроса");

        var orm = new OrmContext(ConnectionString);
        orm.InsertAsync("users", user)
            .GetAwaiter().GetResult();
        return Json(new { success = true }, 201);
    }
    
    [Post(route: "update")]
    public IHttpResult Update(int id)
    {
        var body = ReadBody();
        var user = JsonSerializer.Deserialize<User>(body)
            ?? throw new InvalidDataException("Не удалось разобрать тело запроса");

        var orm = new OrmContext(ConnectionString);
        orm.UpdateAsync("users", id, user)
            .GetAwaiter().GetResult();
        return Json(new { success = true });
    }
    
    [Post(route: "delete")]
    public IHttpResult Delete(int id)
    {
        var orm = new OrmContext(ConnectionString);
        orm.DeleteAsync("users", id)
            .GetAwaiter().GetResult();
        return Json(new { success = true });
    }

    private string ReadBody()
    {
        using var reader = new StreamReader(
            Context.Request.InputStream, Encoding.UTF8);
        return reader.ReadToEnd();
    }
}