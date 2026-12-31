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
            --bg-top: #d9eeff;
            --bg-mid: #edf6ff;
            --bg-bottom: #f9fcff;
            --card: rgba(255, 255, 255, 0.78);
            --card-border: rgba(186, 218, 247, 0.9);
            --card-shadow: 0 4px 16px rgba(30, 64, 120, 0.06);
            --text: #0f2942;
            --muted: #5b7083;
            --border: #bfd9f2;
            --primary: #007aff;
            --primary-active: #0062cc;
            --danger-bg: rgba(254, 242, 242, 0.9);
            --danger-border: #fecaca;
            --danger-text: #b91c1c;
            --neutral-bg: rgba(226, 236, 246, 0.9);
            --neutral-text: #1e3a52;
            --success-bg: rgba(236, 253, 245, 0.9);
            --success-border: #a7f3d0;
            --success-text: #065f46;
            --notice-bg: rgba(235, 245, 255, 0.82);
            --notice-border: rgba(186, 218, 247, 0.95);
            --notice-text: #2c4a66;
        }
        * {
            box-sizing: border-box;
        }
        [hidden] {
            display: none !important;
        }
        html {
            min-height: 100%;
            background-color: var(--bg-top);
        }
        html, body {
            margin: 0;
            padding: 0;
            color: var(--text);
            font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, Arial, sans-serif;
            -webkit-text-size-adjust: 100%;
        }
        body {
            min-height: 100vh;
            min-height: 100dvh;
            background-color: var(--bg-mid);
            background-image:
                url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='120' height='120' viewBox='0 0 120 120'%3E%3Cg fill='none' stroke='%233b82c4' stroke-opacity='0.11' stroke-width='1.4' stroke-linecap='round' stroke-linejoin='round'%3E%3Cg transform='translate(32,32)'%3E%3Cpath d='M0 -14 V14 M-3.5 -10 L0 -6.5 L3.5 -10 M-3.5 10 L0 6.5 L3.5 10'/%3E%3Cpath transform='rotate(60)' d='M0 -14 V14 M-3.5 -10 L0 -6.5 L3.5 -10 M-3.5 10 L0 6.5 L3.5 10'/%3E%3Cpath transform='rotate(120)' d='M0 -14 V14 M-3.5 -10 L0 -6.5 L3.5 -10 M-3.5 10 L0 6.5 L3.5 10'/%3E%3C/g%3E%3Cg transform='translate(92,92) scale(0.68)'%3E%3Cpath d='M0 -14 V14 M-3.5 -10 L0 -6.5 L3.5 -10 M-3.5 10 L0 6.5 L3.5 10'/%3E%3Cpath transform='rotate(60)' d='M0 -14 V14 M-3.5 -10 L0 -6.5 L3.5 -10 M-3.5 10 L0 6.5 L3.5 10'/%3E%3Cpath transform='rotate(120)' d='M0 -14 V14 M-3.5 -10 L0 -6.5 L3.5 -10 M-3.5 10 L0 6.5 L3.5 10'/%3E%3C/g%3E%3C/g%3E%3C/svg%3E"),
                radial-gradient(circle at 15% 0%, rgba(147, 207, 255, 0.35), transparent 52%),
                radial-gradient(circle at 90% 18%, rgba(186, 224, 255, 0.32), transparent 48%),
                linear-gradient(180deg, var(--bg-top) 0%, var(--bg-mid) 45%, var(--bg-bottom) 100%);
            background-size: 120px 120px, auto, auto, auto;
            background-repeat: repeat, no-repeat, no-repeat, no-repeat;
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
            background: rgba(255, 255, 255, 0.72);
            border: 1px solid var(--card-border);
            padding: 2px 6px;
            border-radius: 6px;
        }
        .card {
            background: var(--card);
            border: 1px solid var(--card-border);
            border-radius: 16px;
            padding: 16px;
            box-shadow: var(--card-shadow);
            -webkit-backdrop-filter: blur(12px);
            backdrop-filter: blur(12px);
        }
        .banner {
            padding: 12px 14px;
            border-radius: 12px;
            margin-bottom: 16px;
            font-size: 15px;
            line-height: 1.4;
            word-break: break-word;
            -webkit-backdrop-filter: blur(10px);
            backdrop-filter: blur(10px);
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
        label {
            display: block;
            margin-bottom: 6px;
            font-size: 15px;
            font-weight: 600;
        }
        input[type="text"],
        input[type="search"],
        input[type="number"] {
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
        input[type="text"]:focus,
        input[type="search"]:focus,
        input[type="number"]:focus {
            outline: 2px solid var(--primary);
            outline-offset: 1px;
            border-color: var(--primary);
        }
        .search-wrap {
            margin-bottom: 16px;
        }
        input[type="search"].search-input {
            padding-left: 40px;
            background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='18' height='18' viewBox='0 0 24 24' fill='none' stroke='%235b7083' stroke-width='2' stroke-linecap='round' stroke-linejoin='round'%3E%3Ccircle cx='11' cy='11' r='7'/%3E%3Cpath d='M20 20l-3.5-3.5'/%3E%3C/svg%3E");
            background-repeat: no-repeat;
            background-position: 13px center;
            background-size: 18px 18px;
            box-shadow: var(--card-shadow);
        }
        .qty-control {
            display: flex;
            align-items: stretch;
            gap: 8px;
        }
        .qty-control input[type="number"] {
            flex: 1;
            min-width: 0;
            text-align: center;
            font-variant-numeric: tabular-nums;
            -webkit-appearance: auto;
            appearance: auto;
        }
        .qty-btn {
            display: flex;
            align-items: center;
            justify-content: center;
            min-width: 48px;
            min-height: 48px;
            padding: 0 12px;
            font-size: 22px;
            font-weight: 600;
            line-height: 1;
            color: var(--text);
            background: #ffffff;
            border: 1px solid var(--border);
            border-radius: 12px;
            cursor: pointer;
            user-select: none;
            -webkit-tap-highlight-color: transparent;
        }
        .qty-btn:active:not(:disabled) {
            background: var(--neutral-bg);
        }
        .qty-btn:disabled {
            opacity: 0.4;
            cursor: not-allowed;
        }
        .date-control {
            display: flex;
            align-items: stretch;
            gap: 8px;
        }
        .date-control input[type="text"] {
            flex: 1;
            min-width: 0;
            font-variant-numeric: tabular-nums;
        }
        .date-btn {
            display: flex;
            align-items: center;
            justify-content: center;
            min-height: 48px;
            padding: 0 14px;
            font-size: 15px;
            font-weight: 600;
            line-height: 1;
            color: var(--primary);
            background: #ffffff;
            border: 1px solid var(--border);
            border-radius: 12px;
            cursor: pointer;
            white-space: nowrap;
            user-select: none;
            -webkit-tap-highlight-color: transparent;
        }
        .date-btn:active:not(:disabled) {
            background: var(--neutral-bg);
        }
        .date-btn:disabled {
            opacity: 0.4;
            cursor: not-allowed;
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
            border: 1px solid var(--card-border);
            border-radius: 14px;
            box-shadow: var(--card-shadow);
            -webkit-backdrop-filter: blur(12px);
            backdrop-filter: blur(12px);
            color: var(--text);
            text-decoration: none;
        }
        .item-link-removed {
            background: rgba(226, 232, 240, 0.78);
            border-color: rgba(203, 213, 225, 0.9);
            box-shadow: none;
            color: var(--muted);
        }
        .item-link-removed .item-name,
        .item-link-removed .item-meta,
        .item-link-removed .item-date,
        .item-link-removed .item-qty {
            color: var(--muted);
        }
        .item-name {
            font-size: 17px;
            font-weight: 600;
            word-break: break-word;
            min-width: 0;
        }
        .item-trailing {
            display: flex;
            align-items: center;
            gap: 8px;
            flex-shrink: 0;
        }
        .item-date {
            font-size: 13px;
            color: var(--muted);
            font-variant-numeric: tabular-nums;
            white-space: nowrap;
        }
        .item-qty {
            font-size: 13px;
            font-weight: 600;
            padding: 2px 8px;
            border-radius: 999px;
            background: var(--notice-bg);
            border: 1px solid var(--notice-border);
            color: var(--text);
            font-variant-numeric: tabular-nums;
            flex-shrink: 0;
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
        .history-section {
            margin-top: 16px;
        }
        .history-toggle {
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 6px;
            min-height: 44px;
            padding: 8px 14px;
            font-size: 15px;
            font-weight: 500;
            color: var(--primary);
            cursor: pointer;
            list-style: none;
            user-select: none;
            -webkit-tap-highlight-color: transparent;
        }
        .history-toggle::-webkit-details-marker {
            display: none;
        }
        .history-toggle::after {
            content: "";
            display: inline-block;
            width: 7px;
            height: 7px;
            border-right: 2px solid currentColor;
            border-bottom: 2px solid currentColor;
            transform: rotate(45deg);
            margin-top: -3px;
            transition: transform 0.15s ease;
        }
        .history-section[open] > .history-toggle::after {
            transform: rotate(-135deg);
            margin-top: 3px;
        }
        .history-toggle:hover,
        .history-toggle:active {
            text-decoration: underline;
        }
        .history-body {
            margin-top: 8px;
        }
        .history-list {
            list-style: none;
            margin: 0;
            padding: 0;
            display: flex;
            flex-direction: column;
            gap: 10px;
        }
        .history-row {
            padding: 10px 12px;
            background: rgba(255, 255, 255, 0.72);
            border: 1px solid var(--card-border);
            border-radius: 12px;
        }
        .history-top {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 8px;
            flex-wrap: wrap;
        }
        .history-badges {
            display: flex;
            align-items: center;
            gap: 6px;
            flex-wrap: wrap;
        }
        .history-type {
            display: inline-block;
            font-size: 12px;
            font-weight: 700;
            padding: 2px 8px;
            border-radius: 999px;
            background: var(--notice-bg);
            border: 1px solid var(--notice-border);
            color: var(--text);
        }
        .history-type-added,
        .history-type-reused {
            background: var(--success-bg);
            border-color: var(--success-border);
            color: var(--success-text);
        }
        .history-type-removed {
            background: var(--danger-bg);
            border-color: var(--danger-border);
            color: var(--danger-text);
        }
        .history-qty {
            font-size: 13px;
            font-weight: 600;
            color: var(--text);
            font-variant-numeric: tabular-nums;
        }
        .history-time {
            font-size: 12px;
            color: var(--muted);
            font-variant-numeric: tabular-nums;
        }
        .history-note {
            margin: 6px 0 0 0;
            font-size: 13px;
            line-height: 1.4;
            color: var(--notice-text);
            word-break: break-word;
        }
        """;

    private const string HomeScript = """
        <script>
        (function () {
            var searchInput = document.getElementById('item-search');
            var itemList = document.getElementById('item-list');
            var emptyState = document.getElementById('search-empty');
            if (!searchInput || !itemList) {
                return;
            }

            var listItems = Array.prototype.slice.call(itemList.children);
            var entries = [];
            for (var i = 0; i < listItems.length; i++) {
                var li = listItems[i];
                var nameEl = li.querySelector('.item-name');
                var name = nameEl ? nameEl.textContent : '';
                entries.push({
                    el: li,
                    nameLower: name.toLowerCase()
                });
            }

            function applyFilter() {
                var query = searchInput.value.toLowerCase();
                var visibleCount = 0;
                for (var i = 0; i < entries.length; i++) {
                    var entry = entries[i];
                    var matches = query.length === 0 || entry.nameLower.indexOf(query) !== -1;
                    entry.el.hidden = !matches;
                    if (matches) {
                        visibleCount++;
                    }
                }

                itemList.hidden = visibleCount === 0;
                if (emptyState) {
                    emptyState.hidden = visibleCount > 0;
                }
            }

            searchInput.addEventListener('input', applyFilter);
            searchInput.addEventListener('search', applyFilter);
            window.addEventListener('pageshow', applyFilter);

            applyFilter();
        })();
        </script>
        """;

    private const string ItemScript = """
        <script>
        (function () {
            var nameInput = document.getElementById('item-name');
            var qtyInput = document.getElementById('item-quantity');
            var qtyDecBtn = document.getElementById('qty-dec');
            var qtyIncBtn = document.getElementById('qty-inc');
            var dateInput = document.getElementById('item-date');
            var dateTodayBtn = document.getElementById('date-today');
            var nameButtons = Array.prototype.slice.call(document.querySelectorAll('button[data-requires-name="true"]'));
            var submitButtons = Array.prototype.slice.call(document.querySelectorAll('button[type="submit"]'));
            var forms = Array.prototype.slice.call(document.querySelectorAll('form'));
            var submitting = false;

            function pad2(n) {
                return (n < 10 ? '0' : '') + n;
            }

            function syncDateButtons() {
                if (dateTodayBtn) {
                    dateTodayBtn.disabled = submitting;
                }
            }

            if (dateTodayBtn && dateInput) {
                dateTodayBtn.addEventListener('click', function () {
                    if (submitting) {
                        return;
                    }
                    var now = new Date();
                    dateInput.value =
                        pad2(now.getMonth() + 1) + '-' +
                        pad2(now.getDate()) + '-' +
                        now.getFullYear();
                });
            }

            function parseQty() {
                if (!qtyInput) {
                    return 0;
                }
                var parsed = parseInt(qtyInput.value, 10);
                return isNaN(parsed) ? 0 : Math.max(0, parsed);
            }

            function syncQtyButtons() {
                if (!qtyInput || !qtyDecBtn) {
                    return;
                }
                qtyDecBtn.disabled = submitting || parseQty() <= 0;
                if (qtyIncBtn) {
                    qtyIncBtn.disabled = submitting;
                }
            }

            function stepQty(delta) {
                if (!qtyInput || submitting) {
                    return;
                }
                var next = Math.max(0, parseQty() + delta);
                qtyInput.value = String(next);
                syncQtyButtons();
            }

            if (qtyDecBtn) {
                qtyDecBtn.addEventListener('click', function () { stepQty(-1); });
            }
            if (qtyIncBtn) {
                qtyIncBtn.addEventListener('click', function () { stepQty(1); });
            }
            if (qtyInput) {
                qtyInput.addEventListener('input', syncQtyButtons);
                qtyInput.addEventListener('change', function () {
                    var parsed = parseInt(qtyInput.value, 10);
                    if (!isNaN(parsed) && parsed < 0) {
                        qtyInput.value = '0';
                    }
                    syncQtyButtons();
                });
            }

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
                        syncQtyButtons();
                        syncDateButtons();
                    });
                })(forms[i]);
            }

            window.addEventListener('pageshow', function () {
                submitting = false;
                for (var j = 0; j < submitButtons.length; j++) {
                    submitButtons[j].disabled = false;
                }
                syncNameButtons();
                syncQtyButtons();
                syncDateButtons();
            });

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
            syncQtyButtons();
            syncDateButtons();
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

        body.AppendLine("""
            <div class="search-wrap">
              <input id="item-search" class="search-input" type="search" placeholder="Search items..." aria-label="Search items" autocomplete="off" autocapitalize="none" spellcheck="false" enterkeyhint="search" />
            </div>
            """);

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
            body.AppendLine("""<ul class="item-list" id="item-list">""");
            foreach (var item in items)
            {
                var href = WebUtility.HtmlEncode($"/i/{Uri.EscapeDataString(item.Id)}");
                var encodedName = WebUtility.HtmlEncode(item.Name);
                var linkClass = item.State == ItemState.Removed
                    ? "item-link item-link-removed"
                    : "item-link";
                var dateHtml = item.Date.HasValue
                    ? $"""<span class="item-date">{WebUtility.HtmlEncode(item.Date.Value.ToString("MM-dd-yyyy", CultureInfo.InvariantCulture))}</span>"""
                    : string.Empty;
                body.AppendLine($"""
                      <li>
                        <a class="{linkClass}" href="{href}">
                          <span class="item-name">{encodedName}</span>
                          <span class="item-trailing">
                            {dateHtml}<span class="item-qty">&times;{item.Quantity}</span>
                          </span>
                        </a>
                      </li>
                    """);
            }
            body.AppendLine("</ul>");
            body.AppendLine("""
                <div class="card" id="search-empty" hidden>
                  <p class="empty">No matching items.</p>
                </div>
                """);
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

        return RenderDocument("Freezer Tracker", body.ToString(), script: HomeScript);
    }

    public static string RenderItemPage(
        string id,
        FreezerItem? existingItem,
        string? nameOverride = null,
        string? quantityOverride = null,
        string? dateOverride = null,
        string? errorMessage = null,
        IReadOnlyList<ItemEventRecord>? events = null)
    {
        var encodedId = WebUtility.HtmlEncode(id);
        var escapedId = Uri.EscapeDataString(id);
        var inputNameValue = WebUtility.HtmlEncode(nameOverride ?? existingItem?.Name ?? string.Empty);
        var defaultQuantity = (existingItem?.Quantity ?? 1).ToString(CultureInfo.InvariantCulture);
        var inputQuantityValue = WebUtility.HtmlEncode(quantityOverride ?? defaultQuantity);
        var defaultDate = existingItem?.Date?.ToString("MM-dd-yyyy", CultureInfo.InvariantCulture) ?? string.Empty;
        var inputDateValue = WebUtility.HtmlEncode(dateOverride ?? defaultDate);
        var quantityFieldHtml = RenderQuantityField(inputQuantityValue);
        var dateFieldHtml = RenderDateField(inputDateValue);
        var historyHtml = RenderHistorySection(events);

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
                {quantityFieldHtml}
                {dateFieldHtml}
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
                {quantityFieldHtml}
                {dateFieldHtml}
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
                {quantityFieldHtml}
                {dateFieldHtml}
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

        body.AppendLine(historyHtml);

        var title = $"Item {id} - Freezer Tracker";
        return RenderDocument(title, body.ToString(), ItemScript);
    }

    private static string RenderHistorySection(IReadOnlyList<ItemEventRecord>? events)
    {
        var sb = new StringBuilder();
        sb.AppendLine("""<details class="history-section">""");
        sb.AppendLine("""  <summary class="history-toggle">View history</summary>""");
        sb.AppendLine("""  <div class="history-body card">""");

        if (events is null || events.Count == 0)
        {
            sb.AppendLine("""    <p class="empty">No history recorded for this item yet.</p>""");
        }
        else
        {
            sb.AppendLine("""    <ul class="history-list">""");
            foreach (var ev in events)
            {
                var (typeLabel, typeCss) = FormatEventType(ev.EventType);
                var qtySummary = FormatEventQuantity(ev);
                var displayNote = CleanEventNote(ev.Note, hasQtyDisplay: qtySummary is not null);
                var timeHtml = ev.OccurredAt.HasValue
                    ? RenderTimeElement(ev.OccurredAt.Value)
                    : "Unknown time";

                sb.AppendLine("""      <li class="history-row">""");
                sb.AppendLine("""        <div class="history-top">""");
                sb.AppendLine("""          <span class="history-badges">""");
                sb.AppendLine($"""            <span class="history-type {typeCss}">{WebUtility.HtmlEncode(typeLabel)}</span>""");
                if (qtySummary is not null)
                {
                    sb.AppendLine($"""            <span class="history-qty">{qtySummary}</span>""");
                }
                sb.AppendLine("""          </span>""");
                sb.AppendLine($"""          <span class="history-time">{timeHtml}</span>""");
                sb.AppendLine("""        </div>""");

                if (!string.IsNullOrWhiteSpace(displayNote))
                {
                    sb.AppendLine($"""        <p class="history-note">{WebUtility.HtmlEncode(displayNote)}</p>""");
                }

                sb.AppendLine("""      </li>""");
            }
            sb.AppendLine("""    </ul>""");
        }

        sb.AppendLine("""  </div>""");
        sb.Append("""</details>""");
        return sb.ToString();
    }

    private static (string Label, string CssClass) FormatEventType(ItemEventType eventType) => eventType switch
    {
        ItemEventType.Added => ("Added", "history-type-added"),
        ItemEventType.Removed => ("Removed", "history-type-removed"),
        ItemEventType.Updated => ("Updated", "history-type-updated"),
        ItemEventType.Reused => ("Re-added", "history-type-reused"),
        _ => (eventType.ToString(), "history-type-updated")
    };

    private static string? FormatEventQuantity(ItemEventRecord ev)
    {
        if (ev.Quantity is null && ev.Delta is null)
        {
            return null;
        }

        if (ev.Quantity is int qty && ev.Delta is int delta && delta != 0)
        {
            var deltaText = delta > 0
                ? $"+{delta.ToString(CultureInfo.InvariantCulture)}"
                : $"&minus;{Math.Abs(delta).ToString(CultureInfo.InvariantCulture)}";
            return $"Qty: {qty.ToString(CultureInfo.InvariantCulture)} ({deltaText})";
        }

        if (ev.Quantity is int onlyQty)
        {
            return $"Qty: {onlyQty.ToString(CultureInfo.InvariantCulture)}";
        }

        var d = ev.Delta!.Value;
        var sign = d > 0 ? "+" : d < 0 ? "&minus;" : "";
        return $"Qty: {sign}{Math.Abs(d).ToString(CultureInfo.InvariantCulture)}";
    }

    private static string? CleanEventNote(string? note, bool hasQtyDisplay)
    {
        if (string.IsNullOrWhiteSpace(note))
        {
            return null;
        }

        if (!hasQtyDisplay)
        {
            return note;
        }

        // Avoid repeating "qty: X -> Y" when the badge already shows "Qty: Y (±Δ)".
        var parts = note.Split("; ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var kept = new List<string>(parts.Length);
        foreach (var part in parts)
        {
            if (!part.StartsWith("qty:", StringComparison.OrdinalIgnoreCase))
            {
                kept.Add(part);
            }
        }

        return kept.Count == 0 ? null : string.Join("; ", kept);
    }

    private static string RenderQuantityField(string encodedValue) => $"""
            <div class="field">
              <label for="item-quantity">Quantity</label>
              <div class="qty-control">
                <button type="button" class="qty-btn" id="qty-dec" aria-label="Decrease quantity">&minus;</button>
                <input id="item-quantity" name="quantity" type="number" min="0" step="1" inputmode="numeric" value="{encodedValue}" />
                <button type="button" class="qty-btn" id="qty-inc" aria-label="Increase quantity">+</button>
              </div>
            </div>
        """;

    private static string RenderDateField(string encodedValue) => $"""
            <div class="field">
              <label for="item-date">Date</label>
              <div class="date-control">
                <input id="item-date" name="date" type="text" placeholder="MM-DD-YYYY" inputmode="numeric" value="{encodedValue}" autocomplete="off" enterkeyhint="done" />
                <button type="button" class="date-btn" id="date-today">Today</button>
              </div>
            </div>
        """;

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
              <meta name="theme-color" content="#d9eeff" />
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
