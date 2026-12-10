using Api.Utils.Logging;
using AwesomeAssertions;
using Serilog.Events;
using Serilog.Parsing;

namespace Api.Tests.Config;

public class CdpLoggingTests
{
    private const string PortsOverridden =
        "Overriding HTTP_PORTS '{http}' and HTTPS_PORTS '{https}'. Binding to values defined by URLS instead '{urls}'.";

    [Fact]
    public void IsIgnoredFrameworkWarning_PortsOverriddenWarning_IsIgnored()
    {
        CdpLogging.IsIgnoredFrameworkWarning(Event(LogEventLevel.Warning, PortsOverridden)).Should().BeTrue();
    }

    [Theory]
    [InlineData(LogEventLevel.Warning, "Request resulted in {StatusCode}")]
    [InlineData(LogEventLevel.Error, PortsOverridden)]
    public void IsIgnoredFrameworkWarning_OtherEvents_AreKept(LogEventLevel level, string template)
    {
        CdpLogging.IsIgnoredFrameworkWarning(Event(level, template)).Should().BeFalse();
    }

    private static LogEvent Event(LogEventLevel level, string template) =>
        new(DateTimeOffset.UtcNow, level, null, new MessageTemplateParser().Parse(template), []);
}
