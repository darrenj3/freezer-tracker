using System.Net;
using FreezerTracker.Data;
using FreezerTracker.Ui;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<FreezerDb>();
builder.Services.AddSingleton<FreezerRepository>();

var app = builder.Build();

app.Services.GetRequiredService<FreezerDb>().Initialize();

app.MapGet("/", (HttpRequest request, FreezerRepository repo) =>
{
    var msg = request.Query["msg"].ToString();
    var items = repo.GetInFreezerItems();
    var html = HtmlPages.RenderHomePage(items, string.IsNullOrWhiteSpace(msg) ? null : msg);
    return HtmlResult(html);
});

app.MapGet("/i/{id}", (string id, FreezerRepository repo) =>
{
    var item = repo.GetItem(id);
    var html = HtmlPages.RenderItemPage(id, item);
    return HtmlResult(html);
});

app.MapPost("/i/{id}/add", async (string id, HttpRequest request, FreezerRepository repo) =>
{
    var form = await request.ReadFormAsync();
    var rawName = form["name"].ToString();
    var trimmedName = rawName.Trim();

    if (string.IsNullOrWhiteSpace(trimmedName))
    {
        var current = repo.GetItem(id);
        var html = HtmlPages.RenderItemPage(id, current, nameOverride: rawName, errorMessage: "Please enter a name.");
        return HtmlResult(html, StatusCodes.Status400BadRequest);
    }

    var result = repo.AddItem(id, trimmedName);
    if (result.Status == MutationStatus.AlreadyExists)
    {
        var html = HtmlPages.RenderItemPage(
            id,
            result.Item,
            errorMessage: "This item already exists.");
        return HtmlResult(html, StatusCodes.Status409Conflict);
    }

    return SeeOtherHome($"Added {trimmedName}");
});

app.MapPost("/i/{id}/update", async (string id, HttpRequest request, FreezerRepository repo) =>
{
    var form = await request.ReadFormAsync();
    var rawName = form["name"].ToString();
    var trimmedName = rawName.Trim();

    if (string.IsNullOrWhiteSpace(trimmedName))
    {
        var current = repo.GetItem(id);
        var html = HtmlPages.RenderItemPage(id, current, nameOverride: rawName, errorMessage: "Please enter a name.");
        return HtmlResult(html, StatusCodes.Status400BadRequest);
    }

    var result = repo.UpdateItem(id, trimmedName);
    if (result.Status == MutationStatus.NotFound)
    {
        var html = HtmlPages.RenderItemPage(id, null, nameOverride: rawName, errorMessage: "Item not found.");
        return HtmlResult(html, StatusCodes.Status404NotFound);
    }

    if (result.Status == MutationStatus.InvalidState)
    {
        var html = HtmlPages.RenderItemPage(
            id,
            result.Item,
            errorMessage: "Only items currently in the freezer can be updated.");
        return HtmlResult(html, StatusCodes.Status409Conflict);
    }

    return SeeOtherHome($"Updated {trimmedName}");
});

app.MapPost("/i/{id}/remove", (string id, FreezerRepository repo) =>
{
    var result = repo.RemoveItem(id);
    if (result.Status == MutationStatus.NotFound)
    {
        var html = HtmlPages.RenderItemPage(id, null, errorMessage: "Item not found.");
        return HtmlResult(html, StatusCodes.Status404NotFound);
    }

    if (result.Status == MutationStatus.InvalidState)
    {
        var html = HtmlPages.RenderItemPage(
            id,
            result.Item,
            errorMessage: "This item is already removed from the freezer.");
        return HtmlResult(html, StatusCodes.Status409Conflict);
    }

    return SeeOtherHome($"Removed {result.Item!.Name}");
});

app.MapPost("/i/{id}/readd", async (string id, HttpRequest request, FreezerRepository repo) =>
{
    var form = await request.ReadFormAsync();
    var rawName = form["name"].ToString();
    var trimmedName = rawName.Trim();

    if (string.IsNullOrWhiteSpace(trimmedName))
    {
        var current = repo.GetItem(id);
        var html = HtmlPages.RenderItemPage(id, current, nameOverride: rawName, errorMessage: "Please enter a name.");
        return HtmlResult(html, StatusCodes.Status400BadRequest);
    }

    var result = repo.ReaddItem(id, trimmedName);
    if (result.Status == MutationStatus.NotFound)
    {
        var html = HtmlPages.RenderItemPage(id, null, nameOverride: rawName, errorMessage: "Item not found.");
        return HtmlResult(html, StatusCodes.Status404NotFound);
    }

    if (result.Status == MutationStatus.InvalidState)
    {
        var html = HtmlPages.RenderItemPage(
            id,
            result.Item,
            errorMessage: "This item is already in the freezer.");
        return HtmlResult(html, StatusCodes.Status409Conflict);
    }

    return SeeOtherHome($"Re-added {trimmedName}");
});

app.Run();

static IResult HtmlResult(string html, int statusCode = StatusCodes.Status200OK) =>
    Results.Content(html, "text/html; charset=utf-8", statusCode: statusCode);

static IResult SeeOtherHome(string message) =>
    new SeeOtherResult($"/?msg={WebUtility.UrlEncode(message)}");

file sealed class SeeOtherResult(string location) : IResult
{
    public Task ExecuteAsync(HttpContext httpContext)
    {
        httpContext.Response.StatusCode = StatusCodes.Status303SeeOther;
        httpContext.Response.Headers.Location = location;
        return Task.CompletedTask;
    }
}
