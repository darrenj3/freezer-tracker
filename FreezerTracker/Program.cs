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
    return RenderItemResponse(id, item, repo);
});

app.MapPost("/i/{id}/add", async (string id, HttpRequest request, FreezerRepository repo) =>
{
    var form = await request.ReadFormAsync();
    var rawName = form["name"].ToString();
    var trimmedName = rawName.Trim();
    var quantityValid = TryParseQuantity(form, out var quantity, out var rawQuantity);
    var dateValid = TryParseOptionalDate(form, out var date, out var rawDate);

    if (string.IsNullOrWhiteSpace(trimmedName))
    {
        return RenderItemResponse(
            id,
            repo.GetItem(id),
            repo,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            dateOverride: rawDate,
            errorMessage: "Please enter a name.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    if (!quantityValid)
    {
        return RenderItemResponse(
            id,
            repo.GetItem(id),
            repo,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            dateOverride: rawDate,
            errorMessage: "Please enter a whole number 0 or greater for quantity.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    if (!dateValid)
    {
        return RenderItemResponse(
            id,
            repo.GetItem(id),
            repo,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            dateOverride: rawDate,
            errorMessage: "Please enter a valid date (YYYY-MM-DD, YYYYMMDD, or YYMMDD).",
            statusCode: StatusCodes.Status400BadRequest);
    }

    var result = repo.AddItem(id, trimmedName, quantity, date);
    if (result.Status == MutationStatus.AlreadyExists)
    {
        return RenderItemResponse(
            id,
            result.Item,
            repo,
            errorMessage: "This item already exists.",
            statusCode: StatusCodes.Status409Conflict);
    }

    return SeeOtherHome($"Added {trimmedName}");
});

app.MapPost("/i/{id}/update", async (string id, HttpRequest request, FreezerRepository repo) =>
{
    var form = await request.ReadFormAsync();
    var rawName = form["name"].ToString();
    var trimmedName = rawName.Trim();
    var quantityValid = TryParseQuantity(form, out var quantity, out var rawQuantity);
    var dateValid = TryParseOptionalDate(form, out var date, out var rawDate);

    if (string.IsNullOrWhiteSpace(trimmedName))
    {
        return RenderItemResponse(
            id,
            repo.GetItem(id),
            repo,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            dateOverride: rawDate,
            errorMessage: "Please enter a name.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    if (!quantityValid)
    {
        return RenderItemResponse(
            id,
            repo.GetItem(id),
            repo,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            dateOverride: rawDate,
            errorMessage: "Please enter a whole number 0 or greater for quantity.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    if (!dateValid)
    {
        return RenderItemResponse(
            id,
            repo.GetItem(id),
            repo,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            dateOverride: rawDate,
            errorMessage: "Please enter a valid date (YYYY-MM-DD, YYYYMMDD, or YYMMDD).",
            statusCode: StatusCodes.Status400BadRequest);
    }

    var result = repo.UpdateItem(id, trimmedName, quantity, date);
    if (result.Status == MutationStatus.NotFound)
    {
        return RenderItemResponse(
            id,
            null,
            repo,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            dateOverride: rawDate,
            errorMessage: "Item not found.",
            statusCode: StatusCodes.Status404NotFound);
    }

    if (result.Status == MutationStatus.InvalidState)
    {
        return RenderItemResponse(
            id,
            result.Item,
            repo,
            errorMessage: "Only items currently in the freezer can be updated.",
            statusCode: StatusCodes.Status409Conflict);
    }

    return SeeOtherHome($"Updated {trimmedName}");
});

app.MapPost("/i/{id}/remove", (string id, FreezerRepository repo) =>
{
    var result = repo.RemoveItem(id);
    if (result.Status == MutationStatus.NotFound)
    {
        return RenderItemResponse(
            id,
            null,
            repo,
            errorMessage: "Item not found.",
            statusCode: StatusCodes.Status404NotFound);
    }

    if (result.Status == MutationStatus.InvalidState)
    {
        return RenderItemResponse(
            id,
            result.Item,
            repo,
            errorMessage: "This item is already removed from the freezer.",
            statusCode: StatusCodes.Status409Conflict);
    }

    return SeeOtherHome($"Removed {result.Item!.Name}");
});

app.MapPost("/i/{id}/readd", async (string id, HttpRequest request, FreezerRepository repo) =>
{
    var form = await request.ReadFormAsync();
    var rawName = form["name"].ToString();
    var trimmedName = rawName.Trim();
    var quantityValid = TryParseQuantity(form, out var quantity, out var rawQuantity);
    var dateValid = TryParseOptionalDate(form, out var date, out var rawDate);

    if (string.IsNullOrWhiteSpace(trimmedName))
    {
        return RenderItemResponse(
            id,
            repo.GetItem(id),
            repo,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            dateOverride: rawDate,
            errorMessage: "Please enter a name.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    if (!quantityValid)
    {
        return RenderItemResponse(
            id,
            repo.GetItem(id),
            repo,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            dateOverride: rawDate,
            errorMessage: "Please enter a whole number 0 or greater for quantity.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    if (!dateValid)
    {
        return RenderItemResponse(
            id,
            repo.GetItem(id),
            repo,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            dateOverride: rawDate,
            errorMessage: "Please enter a valid date (YYYY-MM-DD, YYYYMMDD, or YYMMDD).",
            statusCode: StatusCodes.Status400BadRequest);
    }

    var result = repo.ReaddItem(id, trimmedName, quantity, date);
    if (result.Status == MutationStatus.NotFound)
    {
        return RenderItemResponse(
            id,
            null,
            repo,
            nameOverride: rawName,
            quantityOverride: rawQuantity,
            dateOverride: rawDate,
            errorMessage: "Item not found.",
            statusCode: StatusCodes.Status404NotFound);
    }

    if (result.Status == MutationStatus.InvalidState)
    {
        return RenderItemResponse(
            id,
            result.Item,
            repo,
            errorMessage: "This item is already in the freezer.",
            statusCode: StatusCodes.Status409Conflict);
    }

    return SeeOtherHome($"Re-added {trimmedName}");
});

app.Run();

static IResult RenderItemResponse(
    string id,
    FreezerItem? item,
    FreezerRepository repo,
    string? nameOverride = null,
    string? quantityOverride = null,
    string? dateOverride = null,
    string? errorMessage = null,
    int statusCode = StatusCodes.Status200OK)
{
    var events = repo.GetItemEvents(id);
    var html = HtmlPages.RenderItemPage(
        id,
        item,
        nameOverride: nameOverride,
        quantityOverride: quantityOverride,
        dateOverride: dateOverride,
        errorMessage: errorMessage,
        events: events);
    return HtmlResult(html, statusCode);
}

static bool TryParseQuantity(IFormCollection form, out int quantity, out string rawQuantity)
{
    rawQuantity = form["quantity"].ToString();
    return int.TryParse(rawQuantity.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out quantity)
        && quantity >= 0;
}

static bool TryParseOptionalDate(IFormCollection form, out DateOnly? date, out string rawDate)
{
    rawDate = form["date"].ToString();
    var trimmed = rawDate.Trim();
    if (string.IsNullOrEmpty(trimmed))
    {
        date = null;
        return true;
    }

    var candidate = trimmed.Length == 6 && trimmed.All(char.IsAsciiDigit)
        ? "20" + trimmed
        : trimmed;

    if (DateOnly.TryParseExact(
        candidate,
        ["yyyy-MM-dd", "yyyyMMdd"],
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out var parsed))
    {
        date = parsed;
        return true;
    }

    date = null;
    return false;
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
