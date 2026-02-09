using System.Net;
using System.Text.Json;

namespace auth.Presentation.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            // İsteği bir sonraki adıma (Controller'a) gönderiyoruz
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            // Bir hata (throw) gelirse burada yakalayıp paketliyoruz
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        // Madem frontend !res.ok bekliyor, tüm hatalara 400 (Bad Request) dönelim.
        // Böylece senin frontend'deki 'catch' bloğu anında tetiklenir.
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

        // Sadece mesajı içeren en basit obje
        var response = new { message = exception.Message };

        var json = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(json);
    }
}