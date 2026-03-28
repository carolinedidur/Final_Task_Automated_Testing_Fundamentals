using log4net;
using log4net.Config;
using System.Reflection;

namespace CoreLayer
{
    public static class Logger
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(Logger));

        static Logger()
        {
            var assembly = Assembly.GetEntryAssembly()
            ?? throw new InvalidOperationException("Entry assembly could not be found.");

            var repository = LogManager.GetRepository(assembly);

            XmlConfigurator.Configure(repository, new FileInfo("log4net.config"));
        }
        public static ILog GetLogger(Type type) => LogManager.GetLogger(type);

        public static void Info(string message) => _log.Info(message);
        public static void Warn(string message) => _log.Warn(message);
        public static void Error(string message) => _log.Error(message);
        public static void Debug(string message) => _log.Debug(message);
    }
}