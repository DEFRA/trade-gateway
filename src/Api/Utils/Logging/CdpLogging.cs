using System.Diagnostics.CodeAnalysis;
using Elastic.Serilog.Enrichers.Web;
using Serilog;
using Serilog.Events;

namespace Api.Utils.Logging;

public static class CdpLogging
{
    [ExcludeFromCodeCoverage]
    public static void Configuration(HostBuilderContext ctx, LoggerConfiguration config)
    {
        var httpAccessor = ctx.Configuration.Get<HttpContextAccessor>();
        var traceIdHeader = ctx.Configuration.GetValue<string>("TraceHeader");
        var serviceVersion = Environment.GetEnvironmentVariable("SERVICE_VERSION") ?? "";

        config
            .ReadFrom.Configuration(ctx.Configuration)
            .Enrich.WithEcsHttpContext(httpAccessor!)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("service.version", serviceVersion)
            .Filter.ByExcluding(IsIgnoredFrameworkWarning);

        if (traceIdHeader != null)
        {
            config.Enrich.WithCorrelationId(traceIdHeader);
        }
    }

    // ASP.NET Core hosting warns when the base image's ASPNETCORE_HTTP_PORTS is overridden by the platform's
    // ASPNETCORE_URLS. That override is expected, so the warning is noise.
    internal static bool IsIgnoredFrameworkWarning(LogEvent logEvent) =>
        logEvent.Level == LogEventLevel.Warning
        && logEvent.MessageTemplate.Text.StartsWith("Overriding HTTP_PORTS", StringComparison.Ordinal);
}
