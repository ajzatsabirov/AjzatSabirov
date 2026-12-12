namespace MiniHttpServer.Models;

public class Card
{
    public int Id { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CardType { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Rarity { get; set; } = string.Empty;
    public int? Life { get; set; }
    public int? Cost { get; set; }
    public int? Power { get; set; }
    public int? Counter { get; set; }
    public string? Attribute { get; set; }
    public string? Traits { get; set; }
    public string? Effect { get; set; }
    public int? BlockIcon { get; set; }
    public string? ImageUrl { get; set; }
    public int? SeriesId { get; set; }
    public DateTime CreatedAt { get; set; }

    public string AttributeIcon
    {
        get
        {
            if (string.IsNullOrEmpty(Attribute))
                return string.Empty;

            return Attribute.ToLower() switch
            {
                "strike" => "imagesForCard/cardlist/attribute/ico_type01.png",
                "slash" => "imagesForCard/cardlist/attribute/ico_type02.png",
                "special" => "imagesForCard/cardlist/attribute/ico_type03.png",
                "ranged" => "imagesForCard/cardlist/attribute/ico_type04.png",
                "wisdom" => "imagesForCard/cardlist/attribute/ico_type05.png",
                "counter" => "imagesForCard/cardlist/attribute/ico_type06.png",
                "type07" => "imagesForCard/cardlist/attribute/ico_type07.png",
                "type08" => "imagesForCard/cardlist/attribute/ico_type08.png",
                "type09" => "imagesForCard/cardlist/attribute/ico_type09.png",
                _ => string.Empty
            };
        }
    }
}