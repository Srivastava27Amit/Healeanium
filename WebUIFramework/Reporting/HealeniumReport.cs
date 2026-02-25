using System;
using System.Threading;
using System.Web;

public static class HealeniumReport
{
    /// <summary>
    /// Healenium report UI for a single session. Example:
    /// </summary>
    public static string BuildReportUrl(string backendBase, string sessionId)
        => $"{backendBase.TrimEnd('/')}/healenium/report/{HttpUtility.UrlEncode(sessionId)}";

    /// <summary>
    /// Selenium Grid sessions page
    /// </summary>
    public static string BuildGridSessionsUrl(string gridUiBase , string sessionId)
        => $"{gridUiBase.TrimEnd('/')}/ui/#/{sessionId}";
}
