#nullable enable
using Serilog;
using Serilog.Sinks.SentrySDK;
using Xunit;

namespace Serilog.Sinks.SentrySDK.Tests
{
    public class SentrySinkExtensionsTests
    {
        [Fact]
        public void Sentry_Extension_WiresSinkAndOptionalCallbacks()
        {
            var configureCalled = false;
            using var logger = new LoggerConfiguration()
                .WriteTo.Sentry(
                    "https://key@o.ingest.sentry.io/1",
                    configureSentryOptions: _ => configureCalled = true,
                    beforeSend: (e, _) => e,
                    enableTracing: false)
                .CreateLogger();

            Assert.True(configureCalled);
        }

        /// <summary>
        /// The short form shown in the README. It stops compiling (CS0121) if the package depends again on
        /// another library that adds a <c>WriteTo.Sentry(string, ...)</c> method.
        /// </summary>
        [Fact]
        public void Sentry_Extension_AcceptsOnlyADsn()
        {
            using var logger = new LoggerConfiguration()
                .WriteTo.Sentry("https://key@localhost/1")
                .CreateLogger();

            Assert.True(logger.IsEnabled(Serilog.Events.LogEventLevel.Error));
        }
    }
}
