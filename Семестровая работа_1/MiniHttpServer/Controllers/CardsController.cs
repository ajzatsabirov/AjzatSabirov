using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Models;
using MiniHttpServer.ORM;

namespace MiniHttpServer.Controllers;

[Controller(route: "cards")]
public class CardsController : BaseController
{
    private string ConnectionString =>
        ConfigurationManager.Instance.Settings.ConnectionString;

    [Get(route: "index")]
    public IHttpResult Index()
    {
        var orm = new OrmContext(ConnectionString);
        var cards = orm.GetAllAsync<Card>("card")
            .GetAwaiter().GetResult();

        return Page("static/index.html", new { Cards = cards });
    }

    [Get(route: "details")]
    public IHttpResult Details(int id)
    {
        var orm = new OrmContext(ConnectionString);
        var cards = orm.GetAllAsync<Card>("card")
            .GetAwaiter().GetResult();

        var card = cards.FirstOrDefault(c => c.Id == id);

        if (card == null)
        {
            return Html("<h1>404 - Карта не найдена</h1>", 404);
        }

        return Page("static/card.html", card);
    }
}