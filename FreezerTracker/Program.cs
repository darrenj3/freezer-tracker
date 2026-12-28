using System.Globalization;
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
    var showAll = string.Equals(request.Query["all"].ToString(), "true", StringComparison.OrdinalIgnoreCase);
    var items = showAll ? repo.GetAllItems() : repo.GetInFreezerItems();
    var html = HtmlPages.RenderHomePage(items, string.IsNullOrWhiteSpace(msg) ? null : msg, showAll);
    return HtmlResult(html);
});

app.MapGet("/i/{id}", (string id, FreezerRepository repo) =>
{
    var item = repo.GetItem(id);
    var timestamps = item is not null ? repo.GetItemTimestamps(id) : null;
    var html = HtmlPages.RenderItemPage(id, item, timestamps);
    return HtmlResult(html);
});

app.MapPost("/i/{id}/add", async (string id, HttpRequest request, FreezerRepository repo) =>
{
    var form = await request.ReadFormAsync();
    var rawName = form["name"].ToString();
    var trimmedName = rawName.Trim();
    var quantityValid = TryParseQuantity(form, out var quantity, out var rawQuantity);

    if (string.IsNullOrWhiteSpace(trimmedName))
    {
        var current = repo.GetItem(id);
        var timestamps = current is not null ? repo.GetItemTimestamps(id) : null;
        var html = HtmlPages.RenderItemPage(
            id,
            current,
            timestamps,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            errorMessage: "Please enter a name.");
        return HtmlResult(html, StatusCodes.Status400BadRequest);
    }

    if (!quantityValid)
    {
        var current = repo.GetItem(id);
        var timestamps = current is not null ? repo.GetItemTimestamps(id) : null;
        var html = HtmlPages.RenderItemPage(
            id,
            current,
            timestamps,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            errorMessage: "Please enter a whole number 0 or greater for quantity.");
        return HtmlResult(html, StatusCodes.Status400BadRequest);
    }

    var result = repo.AddItem(id, trimmedName, quantity);
    if (result.Status == MutationStatus.AlreadyExists)
    {
        var timestamps = repo.GetItemTimestamps(id);
        var html = HtmlPages.RenderItemPage(
            id,
            result.Item,
            timestamps,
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
    var quantityValid = TryParseQuantity(form, out var quantity, out var rawQuantity);

    if (string.IsNullOrWhiteSpace(trimmedName))
    {
        var current = repo.GetItem(id);
        var timestamps = current is not null ? repo.GetItemTimestamps(id) : null;
        var html = HtmlPages.RenderItemPage(
            id,
            current,
            timestamps,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            errorMessage: "Please enter a name.");
        return HtmlResult(html, StatusCodes.Status400BadRequest);
    }

    if (!quantityValid)
    {
        var current = repo.GetItem(id);
        var timestamps = current is not null ? repo.GetItemTimestamps(id) : null;
        var html = HtmlPages.RenderItemPage(
            id,
            current,
            timestamps,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            errorMessage: "Please enter a whole number 0 or greater for quantity.");
        return HtmlResult(html, StatusCodes.Status400BadRequest);
    }

    var result = repo.UpdateItem(id, trimmedName, quantity);
    if (result.Status == MutationStatus.NotFound)
    {
        var html = HtmlPages.RenderItemPage(
            id,
            null,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            errorMessage: "Item not found.");
        return HtmlResult(html, StatusCodes.Status404NotFound);
    }

    if (result.Status == MutationStatus.InvalidState)
    {
        var timestamps = repo.GetItemTimestamps(id);
        var html = HtmlPages.RenderItemPage(
            id,
            result.Item,
            timestamps,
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
        var timestamps = repo.GetItemTimestamps(id);
        var html = HtmlPages.RenderItemPage(
            id,
            result.Item,
            timestamps,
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
    var quantityValid = TryParseQuantity(form, out var quantity, out var rawQuantity);

    if (string.IsNullOrWhiteSpace(trimmedName))
    {
        var current = repo.GetItem(id);
        var timestamps = current is not null ? repo.GetItemTimestamps(id) : null;
        var html = HtmlPages.RenderItemPage(
            id,
            current,
            timestamps,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            errorMessage: "Please enter a name.");
        return HtmlResult(html, StatusCodes.Status400BadRequest);
    }

    if (!quantityValid)
    {
        var current = repo.GetItem(id);
        var timestamps = current is not null ? repo.GetItemTimestamps(id) : null;
        var html = HtmlPages.RenderItemPage(
            id,
            current,
            timestamps,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            errorMessage: "Please enter a whole number 0 or greater for quantity.");
        return HtmlResult(html, StatusCodes.Status400BadRequest);
    }

    var result = repo.ReaddItem(id, trimmedName, quantity);
    if (result.Status == MutationStatus.NotFound)
    {
        var html = HtmlPages.RenderItemPage(
            id,
            null,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            errorMessage: "Item not found.");
        return HtmlResult(html, StatusCodes.Status404NotFound);
    }

    if (result.Status == MutationStatus.InvalidState)
    {
        var timestamps = repo.GetItemTimestamps(id);
        var html = HtmlPages.RenderItemPage(
            id,
            result.Item,
            timestamps,
            errorMessage: "This item is already in the freezer.");
        return HtmlResult(html, StatusCodes.Status409Conflict);
    }

    return SeeOtherHome($"Re-added {trimmedName}");
});

app.Run();

static bool TryParseQuantity(IFormCollection form, out int quantity, out string rawQuantity)
{
    rawQuantity = form["quantity"].ToString();
    return int.TryParse(rawQuantity.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out quantity)
        && quantity >= 0;
}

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
