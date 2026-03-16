using Microsoft.EntityFrameworkCore;
using EncurtadorLinks.Api.Dominio;
using EncurtadorLinks.Api.Infraestrutura;

namespace EncurtadorLinks.Api.Endpoints;

public static class UrlEndpoints
{
    public static void AdicionarEndpointsUrl(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("");

        grupo.MapPost("/api/encurtar", Encurtar);
        grupo.MapGet("/{codigo:regex(^[a-zA-Z0-9]{{6}}$)}", Redirecionar);
    }

    private static async Task<IResult> Encurtar(RequisicaoEncurtar requisicao, DbPrincipal db, IConfiguration config, HttpContext http)
    {
        if (string.IsNullOrWhiteSpace(requisicao.UrlOriginal))
            return Results.BadRequest("A URL original é obrigatória.");

        if (!Uri.TryCreate(requisicao.UrlOriginal, UriKind.Absolute, out _))
            return Results.BadRequest("Formato de URL inválido.");

        var codigo = GerarCodigo();

        var novaUrl = new UrlEncurtada
        {
            UrlOriginal = requisicao.UrlOriginal,
            CodigoCurto = codigo,
            CriadoEm = DateTime.UtcNow
        };

        db.Urls.Add(novaUrl);
        await db.SaveChangesAsync();

        var baseUrl = config["BaseUrl"];
        if (string.IsNullOrEmpty(baseUrl))
        {
            baseUrl = $"{http.Request.Scheme}://{http.Request.Host}";
        }

        var urlCompleta = $"{baseUrl}/{codigo}";

        return Results.Ok(new
        {
            CodigoCurto = codigo,
            UrlOriginal = novaUrl.UrlOriginal,
            UrlCurta = urlCompleta
        });
    }

    private static async Task<IResult> Redirecionar(string codigo, DbPrincipal db)
    {
        var urlEncurtada = await db.Urls.FirstOrDefaultAsync(u => u.CodigoCurto == codigo);

        if (urlEncurtada is null)
        {
            return Results.NotFound();
        }

        return Results.Redirect(urlEncurtada.UrlOriginal);
    }

    private static string GerarCodigo()
    {
        const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var rng = new Random();
        var buffer = new char[6];
        for (int i = 0; i < 6; i++)
        {
            buffer[i] = caracteres[rng.Next(caracteres.Length)];
        }
        return new string(buffer);
    }
}

public record RequisicaoEncurtar(string UrlOriginal);
