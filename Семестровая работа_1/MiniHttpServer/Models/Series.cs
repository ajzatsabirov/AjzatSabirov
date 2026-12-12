namespace MiniHttpServer.Models;

public class Series
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? TotalCards { get; set; }
}