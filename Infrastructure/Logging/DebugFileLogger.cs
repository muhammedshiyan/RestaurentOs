using Microsoft.Extensions.Logging;

namespace RestaurantOS.Infrastructure.Logging;

public sealed class DebugFileLoggerProvider : ILoggerProvider
{
    private readonly string _path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RestaurantOS", "Logs", "application.log");
    private readonly object _sync = new();
    public DebugFileLoggerProvider() => Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
    public ILogger CreateLogger(string categoryName) => new FileLogger(categoryName, _path, _sync);
    public void Dispose() { }
    private sealed class FileLogger(string category, string path, object sync) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel)) return;
            var line = $"{DateTimeOffset.Now:O} [{logLevel}] {category}: {formatter(state, exception)} {exception}".TrimEnd();
            lock (sync) File.AppendAllText(path, line + Environment.NewLine);
        }
    }
}

public static class LoggingBuilderExtensions
{
    public static ILoggingBuilder AddFileLogger(this ILoggingBuilder builder)
    {
        builder.Services.AddSingleton<ILoggerProvider, DebugFileLoggerProvider>();
        return builder;
    }
}
