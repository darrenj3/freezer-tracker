using System.Globalization;
using System.Net;
using System.Text;
using FreezerTracker.Data;

namespace FreezerTracker.Ui;

public static class HtmlPages
{
    private const string Styles = """
        :root {
            color-scheme: light;
            --bg: #f5f6f8;
            --card: #ffffff;
            --text: #111827;
            --muted: #6b7280;
            --border: #d1d5db;
            --primary: #007aff;
            --primary-active: #0062cc;
            --danger-bg: #fef2f2;
            --danger-border: #fecaca;
            --danger-text: #b91c1c;
            --neutral-bg: #e5e7eb;
            --neutral-text: #1f2937;
            --success-bg: #ecfdf5;
            --success-border: #a7f3d0;
            --success-text: #065f46;
            --notice-bg: #f3f4f6;
            --notice-border: #d1d5db;
            --notice-text: #374151;
        }
        * {
            box-sizing: border-box;
        }
        html, body {
            margin: 0;
            padding: 0;
            background: var(--bg);
            color: var(--text);
            font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, Arial, sans-serif;
            -webkit-text-size-adjust: 100%;
        }
        body {
            padding:
                max(20px, env(safe-area-inset-top))
                max(16px, env(safe-area-inset-right))
                max(28px, env(safe-area-inset-bottom))
                max(16px, env(safe-area-inset-left));
        }
        .container {
            max-width: 480px;
            margin: 0 auto;
        }
        header {
            margin-bottom: 16px;
            text-align: center;
        }
        h1 {
            margin: 0 0 4px 0;
            font-size: 24px;
            line-height: 1.25;
            text-align: center;
        }
        .item-id {
            margin: 0;
            font-size: 14px;
            color: var(--muted);
            word-break: break-all;
        }
        .item-id code {
            font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
            font-size: 14px;
            color: var(--text);
            background: #e5e7eb;
            padding: 2px 6px;
            border-radius: 6px;
        }
        .card {
            background: var(--card);
            border: 1px solid var(--border);
            border-radius: 14px;
            padding: 16px;
        }
        .banner {
            padding: 12px 14px;
            border-radius: 12px;
            margin-bottom: 16px;
            font-size: 15px;
            line-height: 1.4;
            word-break: break-word;
        }
        .banner-success {
            background: var(--success-bg);
            border: 1px solid var(--success-border);
            color: var(--success-text);
        }
        .banner-error {
            background: var(--danger-bg);
            border: 1px solid var(--danger-border);
            color: var(--danger-text);
        }
        .banner-notice {
            background: var(--notice-bg);
            border: 1px solid var(--notice-border);
            color: var(--notice-text);
        }
        .field {
            margin-bottom: 16px;
        }
        .item-dates {
            margin: -4px 0 16px 0;
            padding: 10px 12px;
            background: var(--notice-bg);
            border: 1px solid var(--notice-border);
            border-radius: 10px;
            font-size: 14px;
            line-height: 1.5;
            color: var(--notice-text);
        }
        .item-date {
            margin: 0;
        }
        .item-date-label {
            font-weight: 600;
            color: var(--text);
        }
        label {
            display: block;
            margin-bottom: 6px;
            font-size: 15px;
            font-weight: 600;
        }
        input[type="text"] {
            width: 100%;
            min-height: 48px;
            padding: 12px 14px;
            font-size: 16px;
            line-height: 1.3;
            color: var(--text);
            background: #ffffff;
            border: 1px solid var(--border);
            border-radius: 12px;
            -webkit-appearance: none;
            appearance: none;
        }
        input[type="text"]:focus {
            outline: 2px solid var(--primary);
            outline-offset: 1px;
            border-color: var(--primary);
        }
        .actions {
            display: flex;
            flex-direction: column;
            gap: 12px;
        }
        .secondary-form {
            margin-top: 12px;
        }
        .cancel-wrap {
            margin-top: 12px;
        }
        .btn {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 100%;
            min-height: 48px;
            padding: 12px 16px;
            font-size: 17px;
            font-weight: 600;
            line-height: 1.2;
            border-radius: 12px;
            border: 1px solid transparent;
            text-decoration: none;
            cursor: pointer;
            -webkit-tap-highlight-color: transparent;
        }
        .btn-primary {
            background: var(--primary);
            color: #ffffff;
        }
        .btn-primary:active:not(:disabled) {
            background: var(--primary-active);
        }
        .btn-danger {
            background: var(--danger-bg);
            border-color: var(--danger-border);
            color: var(--danger-text);
        }
        .btn-neutral {
            background: var(--neutral-bg);
            color: var(--neutral-text);
        }
        .btn:disabled {
            opacity: 0.45;
            cursor: not-allowed;
        }
        .item-list {
            list-style: none;
            margin: 0;
            padding: 0;
            display: flex;
            flex-direction: column;
            gap: 10px;
        }
        .item-link {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            min-height: 52px;
            padding: 12px 14px;
            background: var(--card);
            border: 1px solid var(--border);
            border-radius: 12px;
            color: var(--text);
            text-decoration: none;
        }
        .item-link-removed {
            background: #e5e7eb;
            border-color: #d1d5db;
            color: var(--muted);
        }
        .item-link-removed .item-name,
        .item-link-removed .item-meta {
            color: var(--muted);
        }
        .item-name {
            font-size: 17px;
            font-weight: 600;
            word-break: break-word;
        }
        .item-meta {
            font-size: 13px;
            color: var(--muted);
            font-family: ui-monospace, SFMono-Regular, Menlo, monospace;
            flex-shrink: 0;
        }
        .empty {
            margin: 0;
            color: var(--muted);
            font-size: 15px;
            line-height: 1.5;
        }
        .footer-toggle {
            margin-top: 20px;
            text-align: center;
        }
        .toggle-link {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-height: 44px;
            padding: 8px 14px;
            font-size: 15px;
            font-weight: 500;
            color: var(--primary);
            text-decoration: none;
        }
        .toggle-link:hover,
        .toggle-link:active {
            text-decoration: underline;
        }
        """;

    private const string ItemScript = """
        <script>
        (function () {
            var nameInput = document.getElementById('item-name');
            var nameButtons = Array.prototype.slice.call(document.querySelectorAll('button[data-requires-name="true"]'));
            var submitButtons = Array.prototype.slice.call(document.querySelectorAll('button[type="submit"]'));
            var forms = Array.prototype.slice.call(document.querySelectorAll('form'));
            var submitting = false;

            function syncNameButtons() {
                if (submitting) {
                    return;
                }
                var isBlank = !nameInput || nameInput.value.trim().length === 0;
                for (var i = 0; i < nameButtons.length; i++) {
                    nameButtons[i].disabled = isBlank;
                }
            }

            if (nameInput) {
                nameInput.addEventListener('input', syncNameButtons);
            }

            for (var i = 0; i < forms.length; i++) {
                (function (form) {
                    form.addEventListener('submit', function (event) {
                        if (submitting) {
                            event.preventDefault();
                            return;
                        }
                        if (form.getAttribute('data-requires-name') === 'true' &&
                            (!nameInput || nameInput.value.trim().length === 0)) {
                            event.preventDefault();
                            syncNameButtons();
                            return;
                        }
                        submitting = true;
                        for (var j = 0; j < submitButtons.length; j++) {
                            submitButtons[j].disabled = true;
                        }
                    });
                })(forms[i]);
            }

            window.addEventListener('pageshow', function () {
                submitting = false;
                for (var j = 0; j < submitButtons.length; j++) {
                    submitButtons[j].disabled = false;
                }
                syncNameButtons();
            });

            function pad2(n) {
                return (n < 10 ? '0' : '') + n;
            }

            var timeElements = document.querySelectorAll('time.local-time[datetime]');
            for (var t = 0; t < timeElements.length; t++) {
                var el = timeElements[t];
                var iso = el.getAttribute('datetime');
                var d = iso ? new Date(iso) : null;
                if (d && !isNaN(d.getTime())) {
                    var hours24 = d.getHours();
                    var period = hours24 >= 12 ? 'PM' : 'AM';
                    var hours12 = hours24 % 12 || 12;
                    el.textContent =
                        pad2(d.getMonth() + 1) + '-' +
                        pad2(d.getDate()) + '-' +
                        d.getFullYear() + ' ' +
                        hours12 + ':' +
                        pad2(d.getMinutes()) + ' ' +
                        period;
                }
            }

            syncNameButtons();
        })();
        </script>
        """;

    public static string RenderHomePage(
        IReadOnlyList<FreezerItem> items,
        string? confirmationMessage,
        bool showAll = false)
    {
        var body = new StringBuilder();
        body.AppendLine("<header>");
        body.AppendLine("  <h1>Freezer Tracker</h1>");
        body.AppendLine("</header>");

        if (!string.IsNullOrWhiteSpace(confirmationMessage))
        {
            var encodedMsg = WebUtility.HtmlEncode(confirmationMessage);
            body.AppendLine($"""<div class="banner banner-success" role="status">{encodedMsg}</div>""");
        }

        if (items.Count == 0)
        {
            var emptyText = showAll
                ? "No items recorded yet. Scan an item tag to add one."
                : "No items currently in the freezer. Scan an item tag to add one.";
            body.AppendLine($"""
                <div class="card">
                  <p class="empty">{emptyText}</p>
                </div>
                """);
        }
        else
        {
            body.AppendLine("""<ul class="item-list">""");
            foreach (var item in items)
            {
                var href = WebUtility.HtmlEncode($"/i/{Uri.EscapeDataString(item.Id)}");
                var encodedName = WebUtility.HtmlEncode(item.Name);
                var encodedId = WebUtility.HtmlEncode(item.Id);
                var linkClass = item.State == ItemState.Removed
                    ? "item-link item-link-removed"
                    : "item-link";
                body.AppendLine($"""
                      <li>
                        <a class="{linkClass}" href="{href}">
                          <span class="item-name">{encodedName}</span>
                          <span class="item-meta">{encodedId}</span>
                        </a>
                      </li>
                    """);
            }
            body.AppendLine("</ul>");
        }

        var toggleHref = showAll ? "/" : "/?all=true";
        var toggleText = showAll
            ? "Show in-freezer items only"
            : "View all items (including removed)";
        body.AppendLine($"""
            <div class="footer-toggle">
              <a class="toggle-link" href="{toggleHref}">{toggleText}</a>
            </div>
            """);

        return RenderDocument("Freezer Tracker", body.ToString(), script: null);
    }

    public static string RenderItemPage(
        string id,
        FreezerItem? existingItem,
        ItemTimestamps? timestamps = null,
        string? nameOverride = null,
        string? errorMessage = null)
    {
        var encodedId = WebUtility.HtmlEncode(id);
        var escapedId = Uri.EscapeDataString(id);
        var inputNameValue = WebUtility.HtmlEncode(nameOverride ?? existingItem?.Name ?? string.Empty);
        var datesHtml = RenderTimestampsBlock(existingItem, timestamps);

        var body = new StringBuilder();
        body.AppendLine("<header>");
        body.AppendLine("  <h1>Item</h1>");
        body.AppendLine($"""  <p class="item-id">ID: <code>{encodedId}</code></p>""");
        body.AppendLine("</header>");

        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            var encodedError = WebUtility.HtmlEncode(errorMessage);
            body.AppendLine($"""<div class="banner banner-error" role="alert">{encodedError}</div>""");
        }

        if (existingItem?.State == ItemState.Removed)
        {
            body.AppendLine("""<div class="banner banner-notice">This item was previously in the freezer.</div>""");
        }

        body.AppendLine("""<div class="card">""");

        if (existingItem is null)
        {
            var addAction = WebUtility.HtmlEncode($"/i/{escapedId}/add");
            body.AppendLine($"""
                  <form method="post" action="{addAction}" data-requires-name="true">
                    <div class="field">
                      <label for="item-name">Name</label>
                      <input id="item-name" name="name" type="text" value="{inputNameValue}" autocomplete="off" autocapitalize="sentences" enterkeyhint="done" />
                    </div>
                    <div class="actions">
                      <button type="submit" class="btn btn-primary" data-requires-name="true">Add</button>
                    </div>
                  </form>
                """);
        }
        else if (existingItem.State == ItemState.InFreezer)
        {
            var updateAction = WebUtility.HtmlEncode($"/i/{escapedId}/update");
            var removeAction = WebUtility.HtmlEncode($"/i/{escapedId}/remove");
            body.AppendLine($"""
                  <form method="post" action="{updateAction}" data-requires-name="true">
                    <div class="field">
                      <label for="item-name">Name</label>
                      <input id="item-name" name="name" type="text" value="{inputNameValue}" autocomplete="off" autocapitalize="sentences" enterkeyhint="done" />
                    </div>
                {datesHtml}
                    <div class="actions">
                      <button type="submit" class="btn btn-primary" data-requires-name="true">Update</button>
                    </div>
                  </form>
                  <form class="secondary-form" method="post" action="{removeAction}">
                    <div class="actions">
                      <button type="submit" class="btn btn-danger">Remove</button>
                    </div>
                  </form>
                """);
        }
        else
        {
            var readdAction = WebUtility.HtmlEncode($"/i/{escapedId}/readd");
            body.AppendLine($"""
                  <form method="post" action="{readdAction}" data-requires-name="true">
                    <div class="field">
                      <label for="item-name">Name</label>
                      <input id="item-name" name="name" type="text" value="{inputNameValue}" autocomplete="off" autocapitalize="sentences" enterkeyhint="done" />
                    </div>
                {datesHtml}
                    <div class="actions">
                      <button type="submit" class="btn btn-primary" data-requires-name="true">Re-add</button>
                    </div>
                  </form>
                """);
        }

        body.AppendLine("""
              <div class="cancel-wrap">
                <a class="btn btn-neutral" href="/">Cancel</a>
              </div>
            </div>
            """);

        var title = $"Item {id} - Freezer Tracker";
        return RenderDocument(title, body.ToString(), ItemScript);
    }

    private static string RenderTimestampsBlock(FreezerItem? existingItem, ItemTimestamps? timestamps)
    {
        if (existingItem is null || timestamps is null)
        {
            return string.Empty;
        }

        var showDateAdded = timestamps.DateAdded.HasValue;
        var showDateRemoved = timestamps.DateRemoved.HasValue &&
            (existingItem.State == ItemState.Removed ||
             (timestamps.DateAdded.HasValue && timestamps.DateRemoved.Value > timestamps.DateAdded.Value));

        if (!showDateAdded && !showDateRemoved)
        {
            return string.Empty;
        }

        var sb = new StringBuilder();
        sb.AppendLine("""    <div class="item-dates">""");
        if (showDateAdded)
        {
            sb.AppendLine($"""      <p class="item-date"><span class="item-date-label">Date Added:</span> {RenderTimeElement(timestamps.DateAdded!.Value)}</p>""");
        }
        if (showDateRemoved)
        {
            sb.AppendLine($"""      <p class="item-date"><span class="item-date-label">Date Removed:</span> {RenderTimeElement(timestamps.DateRemoved!.Value)}</p>""");
        }
        sb.Append("    </div>");
        return sb.ToString();
    }

    private static string RenderTimeElement(DateTimeOffset timestamp)
    {
        var utc = timestamp.ToUniversalTime();
        var isoUtc = WebUtility.HtmlEncode(utc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture));
        var fallback = WebUtility.HtmlEncode(utc.ToString("MM-dd-yyyy h:mm tt 'UTC'", CultureInfo.InvariantCulture));
        return $"""<time class="local-time" datetime="{isoUtc}">{fallback}</time>""";
    }

    private static string RenderDocument(string title, string bodyHtml, string? script)
    {
        var encodedTitle = WebUtility.HtmlEncode(title);
        return $$"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="utf-8" />
              <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
              <title>{{encodedTitle}}</title>
              <style>
            {{Styles}}
              </style>
            </head>
            <body>
              <main class="container">
            {{bodyHtml}}
              </main>
            {{script ?? string.Empty}}
            </body>
            </html>
            """;
    }
}
