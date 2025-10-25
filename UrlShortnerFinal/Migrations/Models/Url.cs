using System.ComponentModel.DataAnnotations;

namespace UrlShortnerFinal.Migrations.Models;

public class Url
{
    [Key]
    public int Id { get; set; }
    public string ShortUrl { get; set; }
    public string LongUrl { get; set; }
}