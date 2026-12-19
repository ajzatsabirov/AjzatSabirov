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
    public IHttpResult Index(string? search = null, string? color = null, string? type = null, string? rarity = null,
        int page = 1)
    {
        const int pageSize = 20;
        var orm = new OrmContext(ConnectionString);

        string[]? colors = string.IsNullOrWhiteSpace(color)
            ? null
            : color.Split(',', StringSplitOptions.RemoveEmptyEntries);
        string[]? types = string.IsNullOrWhiteSpace(type)
            ? null
            : type.Split(',', StringSplitOptions.RemoveEmptyEntries);
        string[]? rarities = string.IsNullOrWhiteSpace(rarity)
            ? null
            : rarity.Split(',', StringSplitOptions.RemoveEmptyEntries);

        int totalCount = orm.CountFilteredAsync("card", search, colors, types, rarities).GetAwaiter().GetResult();

        int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages == 0) totalPages = 1;
        if (page < 1) page = 1;
        if (page > totalPages) page = totalPages;

        var cards = orm.GetFilteredPagedAsync<Card>("card", search, colors, types, rarities, page, pageSize)
            .GetAwaiter().GetResult();

        // Формируем query-строку с фильтрами
        var queryParams = new List<string>();
        if (!string.IsNullOrWhiteSpace(search)) queryParams.Add($"search={Uri.EscapeDataString(search)}");
        if (!string.IsNullOrWhiteSpace(color)) queryParams.Add($"color={Uri.EscapeDataString(color)}");
        if (!string.IsNullOrWhiteSpace(type)) queryParams.Add($"type={Uri.EscapeDataString(type)}");
        if (!string.IsNullOrWhiteSpace(rarity)) queryParams.Add($"rarity={Uri.EscapeDataString(rarity)}");

        string filterParam = queryParams.Count > 0 ? "&" + string.Join("&", queryParams) : "";

        var pages = new List<PageButton>();
        for (int i = 1; i <= totalPages; i++)
        {
            pages.Add(new PageButton
            {
                Number = i,
                IsActive = i == page,
                Url = $"cards/index?page={i}{filterParam}"
            });
        }

        bool hasPrev = page > 1;
        bool hasNext = page < totalPages;
        string prevUrl = hasPrev ? $"cards/index?page={page - 1}{filterParam}" : "#";
        string nextUrl = hasNext ? $"cards/index?page={page + 1}{filterParam}" : "#";

        return Page("static/index.html", new
        {
            Cards = cards,
            TotalCount = totalCount,
            Pages = pages,
            HasPrev = hasPrev,
            HasNext = hasNext,
            PrevUrl = prevUrl,
            NextUrl = nextUrl,
            Search = search,
            Color = color,
            Type = type,
            Rarity = rarity
        });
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