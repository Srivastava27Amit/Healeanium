using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

//public static class HealeniumSummary
//{
//    public static string TryGet(string backendBase, string sessionId)
//    {
//        try
//        {
//            var baseUrl = backendBase?.TrimEnd('/') ?? "http://localhost:7878";

//            // Try multiple known shapes/paths
//            var candidates = new[]
//            {
//                $"{baseUrl}/healenium/report/api/report/{sessionId}",
//                $"{baseUrl}/healenium/report/api/reports/{sessionId}",
//                $"{baseUrl}/healenium/api/report/{sessionId}"
//            };

//            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };

//            foreach (var url in candidates)
//            {
//                try
//                {
//                    var json = http.GetStringAsync(url).GetAwaiter().GetResult();
//                    using var doc = JsonDocument.Parse(json);
//                    var root = doc.RootElement;

//                    if (root.TryGetProperty("records", out var records) && records.ValueKind == JsonValueKind.Array)
//                    {
//                        int total = 0, success = 0;
//                        foreach (var r in records.EnumerateArray())
//                        {
//                            total++;
//                            if (r.TryGetProperty("successHealing", out var sh) && sh.ValueKind == JsonValueKind.True)
//                                success++;
//                        }
//                        return total > 0 ? $"records={total}, successful={success}" : "no healing records";
//                    }

//                    if (root.TryGetProperty("healed", out var healedProp) &&
//                        (healedProp.ValueKind == JsonValueKind.True || healedProp.ValueKind == JsonValueKind.False))
//                    {
//                        var healed = healedProp.GetBoolean();
//                        var score = root.TryGetProperty("score", out var s) && s.ValueKind == JsonValueKind.Number
//                            ? s.GetDouble()
//                            : (double?)null;
//                        return score.HasValue ? $"healed={healed}, score={score:0.000}" : $"healed={healed}";
//                    }
//                }
//                catch
//                {
//                }
//            }
//            return null;
//        }
//        catch
//        {
//            return null;
//        }
//    }
//}



//public static class HealeniumSummary
//{
//    /// <summary>
//    /// Attempts to fetch minimal healing summary for ongoing session.
//    /// Returns null if the endpoint is not reachable or format is unknown.
//    /// </summary>
//    public static string TryGet(string backendBase, string sessionId)
//    {
//        try
//        {
//            // Healenium backends comonly expose API endpoints behind /healenium/report/api
//            var url = $"{backendBase.TrimEnd('/')}/healenium/report/api/report/{sessionId}";
//            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
//            var json = http.GetStringAsync(url).GetAwaiter().GetResult();

//            using var doc = JsonDocument.Parse(json);
//            var root = doc.RootElement;

//            // Try a couple of common shapes:
//            // A) { "score": 0.63, "healed": true, "records": [...] }
//            // B) { "records": [ { "successHealing": true, ... }, ... ] }
//            if (root.TryGetProperty("records", out var records) && records.ValueKind == JsonValueKind.Array)
//            {
//                int total = records.GetArrayLength();
//                int success = 0;
//                foreach (var r in records.EnumerateArray())
//                {
//                    if (r.TryGetProperty("successHealing", out var sh) && sh.ValueKind == JsonValueKind.True)
//                        success++;
//                }
//                return total > 0 ? $"records={total}, successful={success}" : "no healing records";
//            }

//            if (root.TryGetProperty("healed", out var healedProp) && healedProp.ValueKind is JsonValueKind.True or JsonValueKind.False)
//            {
//                var healed = healedProp.GetBoolean();
//                var score = root.TryGetProperty("score", out var s) && s.ValueKind == JsonValueKind.Number ? s.GetDouble() : (double?)null;
//                return score.HasValue ? $"healed={healed}, score={score:0.000}" : $"healed={healed}";
//            }

//            return null;
//        }
//        catch
//        {
//            return null;
//        }
//    }
//}



//public static class HealeniumSummary
//{
//    public static string TryGetDetailed(string backendBase, string sessionId)
//    {
//        try
//        {
//            var url = $"{backendBase.TrimEnd('/')}/healenium/report/data/{sessionId}";
//            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
//            var json = http.GetStringAsync(url).GetAwaiter().GetResult();

//            using var doc = JsonDocument.Parse(json);
//            var root = doc.RootElement;

//            if (root.TryGetProperty("data", out var records) && records.ValueKind == JsonValueKind.Array)
//            {
//                var sb = new System.Text.StringBuilder();
//                sb.Append("<h6 style='color:blue'>Self-Healing Locators:</h6>");
//                sb.Append("<table class='healing'><tr><th>Failed Locator</th><th>Healed Locator</th><th>Score</th><th>Screenshot</th></tr>");

//                foreach (var r in records.EnumerateArray())
//                {
//                    var failLocator = $"{r.GetProperty("failedLocatorType").GetString()} - {r.GetProperty("failedLocatorValue").GetString()}";
//                    var healedLocator = $"{r.GetProperty("healedLocatorType").GetString()} - {r.GetProperty("healedLocatorValue").GetString()}";
//                    var score = r.GetProperty("score").GetDouble().ToString("0.000");
//                    var screenshotPath = r.TryGetProperty("screenShotPath", out var sp) ? sp.GetString() : null;

//                    sb.Append("<tr>");
//                    sb.Append($"<td>{failLocator}</td>");
//                    sb.Append($"<td>{healedLocator}</td>");
//                    sb.Append($"<td>{score}</td>");
//                    if (!string.IsNullOrEmpty(screenshotPath))
//                    {
//                        sb.Append($"<td><a href='{screenshotPath}' target='_blank'>Screenshot</a></td>");
//                    }
//                    else
//                    {
//                        sb.Append("<td>-</td>");
//                    }
//                    sb.Append("</tr>");
//                }

//                sb.Append("</table>");
//                return sb.ToString();
//            }

//            return "No healing records";
//        }
//        catch (Exception ex)
//        {
//            return $"Error fetching healing report: {ex.Message}";
//        }
//    }
//}

public static class HealeniumSummary
{
    private static readonly JsonSerializerOptions JsonOpt = new()
    {
        PropertyNameCaseInsensitive = true // tolerate field-case differences
    };

    /// <summary>
    /// Fetch detailed healing rows for a given Selenium session and render as an HTML table.
    /// Tries multiple known endpoints: /report/data/{sid}, /report/api/report/{sid}, /api/report/{sid}
    /// </summary>
    public static async Task<string> GetDetailedHtmlAsync(string backendBase, string sessionId, CancellationToken ct = default)
{
if (string.IsNullOrWhiteSpace(backendBase)) backendBase = "http://localhost:7878";
backendBase = backendBase.TrimEnd('/');

var candidates = new[]
{
        $"{backendBase}/healenium/report/data/{sessionId}",
        $"{backendBase}/healenium/report/api/report/{sessionId}",
        $"{backendBase}/healenium/api/report/{sessionId}"
    };

using var http = new HttpClient() { Timeout = TimeSpan.FromSeconds(8) };
http.DefaultRequestHeaders.Accept.ParseAdd("application/json");

foreach (var url in candidates)
{
try
{
var json = await http.GetStringAsync(url, ct).ConfigureAwait(false);
if (string.IsNullOrWhiteSpace(json)) continue;

// Try to extract "data": [ ... ]
using var doc = JsonDocument.Parse(json);
if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
continue;

var rows = ParseRows(data);
if (rows.Count == 0) continue;

return RenderHtmlTable(rows);
}
catch
{
// try next candidate
}
}

return "<em>No healing records found or backend not reachable.</em>";
}

private static List<Row> ParseRows(JsonElement dataArray)
{
var list = new List<Row>();
foreach (var item in dataArray.EnumerateArray())
{
// Fields in Healenium 3.4.x UI JSON:
// failedLocatorType, failedLocatorValue, healedLocatorType, healedLocatorValue, score, screenShotPath
if (!item.TryGetProperty("failedLocatorType", out var flt)) continue;
if (!item.TryGetProperty("failedLocatorValue", out var flv)) continue;
if (!item.TryGetProperty("healedLocatorType", out var hlt)) continue;
if (!item.TryGetProperty("healedLocatorValue", out var hlv)) continue;

var row = new Row
{
Failed = $"{flt.GetString()} - {flv.GetString()}",
Healed = $"{hlt.GetString()} - {hlv.GetString()}",
Score = item.TryGetProperty("score", out var s) && s.ValueKind == JsonValueKind.Number ? s.GetDouble() : (double?)null,
Screenshot = item.TryGetProperty("screenShotPath", out var sp) && sp.ValueKind == JsonValueKind.String ? sp.GetString() : null
};
list.Add(row);
}
return list;
}

private static string RenderHtmlTable(List<Row> rows)
{
var enc = HtmlEncoder.Default;
var sb = new StringBuilder();
sb.Append("<h6 style='color:#0b5ed7;margin:0 0 6px 0'>Self-Healing Locators</h6>");
sb.Append("<table style='border-collapse:collapse;width:100%'>");
sb.Append("<thead><tr>");
sb.Append("<th style='text-align:left;border-bottom:1px solid #ddd;padding:6px'>Failed Locator</th>");
sb.Append("<th style='text-align:left;border-bottom:1px solid #ddd;padding:6px'>Healed Locator</th>");
sb.Append("<th style='text-align:left;border-bottom:1px solid #ddd;padding:6px'>Score</th>");
sb.Append("<th style='text-align:left;border-bottom:1px solid #ddd;padding:6px'>Screenshot</th>");
sb.Append("</tr></thead><tbody>");

foreach (var r in rows)
{
sb.Append("<tr>");
sb.Append($"<td style='padding:6px'>{enc.Encode(r.Failed ?? "-")}</td>");
sb.Append($"<td style='padding:6px'>{enc.Encode(r.Healed ?? "-")}</td>");
sb.Append($"<td style='padding:6px'>{(r.Score.HasValue ? r.Score.Value.ToString("0.000") : "-")}</td>");
if (!string.IsNullOrWhiteSpace(r.Screenshot))
sb.Append($"<td style='padding:6px'><a href='{enc.Encode(r.Screenshot)}' target='_blank'>Screenshot</a></td>");
else
sb.Append("<td style='padding:6px'>-</td>");
sb.Append("</tr>");
}

sb.Append("</tbody></table>");
return sb.ToString();
}

private sealed class Row
{
    public string Failed { get; set; }
    public string Healed { get; set; }
    public double? Score { get; set; }
    public string Screenshot { get; set; }
}
}
