var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World! Hello anywhere!");
//app.UseWelcomePage();

//app.Run(async (contex) => await contex.Response.WriteAsync("Hello IT-Step"));

//app.Run(HendleRequest);
int x = 1;
//app.Run(HendlerIncrement);

//app.Run(HendlerTestResponce);

//app.Run(HendlerTestRequestPath);

//app.Run(HendlerFileSend);

//app.Run(HendlerFileHtml);

app.Run(HendleFileHtml);

app.Run();

async Task HendlerFileSend(HttpContext context)
{
    await context.Response.SendFileAsync("hard-work.png");
}

async Task HendlerFileHtml(HttpContext context)
{
    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.SendFileAsync("html/index.html");
}

async Task HendleFileHtml(HttpContext context)
{
    var path = context.Request.Path;
    var fullPath = $"html/{path}";
    var response = context.Response;

    response.ContentType = "text/html; charset=utf-8";

    if (File.Exists(fullPath))
    {
        await response.SendFileAsync(fullPath);
    }
    else
    {
        response.StatusCode = 404;
        await response.SendFileAsync("html/NotPage.html");
    }
}

async Task HendlerIncrement(HttpContext context)
{
    x = x * 2;
    await context.Response.WriteAsync($"Result: {x}");
}

async Task HendleRequest(HttpContext context)
{
    await context.Response.WriteAsync("Hello Anywhere!");
}

//async Task HendlerTestResponce(HttpContext context)
//{
//    var response = context.Response;
//    response.Headers.ContentLanguage = "en-US";
//    response.Headers.ContentType = "text/plain; charset=utf-8";
//    response.Headers.Append("secret-id", "256");
//    await context.Response.WriteAsync($"<h2>Hello!</h2>");
//}

async Task HendlerTestResponce(HttpContext context)
{
    context.Response.ContentType = "text/html; charset=utf-8";
    var stringBuilder = new System.Text.StringBuilder("<table>");
    foreach (var header in context.Request.Headers)
    {
        stringBuilder.Append($"<tr><td>{header.Key}</td><td>{header.Value}</td></tr>");
    }

    stringBuilder.Append("</table>");
    await context.Response.WriteAsync(stringBuilder.ToString());
}

async Task HendlerTestRequestPath(HttpContext context)
{
    var path = context.Request.Path;
    var now = DateTime.Now;
    var response = context.Response;

    if (path == "/date")
    {
        await response.WriteAsync($"Date now {now.ToShortDateString()}");
    }
    else if (path == "/time")
    {
        await response.WriteAsync($"Time now {now.ToShortTimeString()}");
    }
    else
    {
        await response.WriteAsync("Hello PV413");
    }
}
