namespace EncurtadorLinks.Api.Dominio;

public class UrlEncurtada
{
    public int Id { get; set; }
    public string UrlOriginal { get; set; } = string.Empty;
    public string CodigoCurto { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
