using BepInEx.Logging;
using System;
using System.Collections.Generic;

namespace FifthChorus.Util
{
    public enum LogLevelFlag
    {
        Info,
        Warn,
        Error,
        Debug,
        Message,
        Fatal
    }

    internal static class ModLog
    {
        private static ManualLogSource _source;

        // If empty => all types are allowed
        private static readonly HashSet<Type> _allowedTypes = new HashSet<Type>();

        // Per-level enable flags
        private static bool _infoEnabled = true;
        private static bool _warnEnabled = true;
        private static bool _errorEnabled = true;
        private static bool _debugEnabled = true;
        private static bool _messageEnabled = true;
        private static bool _fatalEnabled = true;

        private static bool _initialized;

        private enum Level
        {
            Info,
            Warn,
            Error,
            Debug,
            Message,
            Fatal
        }

        /// <summary>
        /// Initialize central logger.
        /// 
        /// allowedTypes:
        ///   - null or empty => all types allowed
        ///   - otherwise only log from these types
        /// 
        /// disabledLevels:
        ///   - Any level in this set will be completely suppressed (for all types).
        /// </summary>
        public static void Init(
            ManualLogSource src,
            IEnumerable<Type> allowedTypes = null,
            IEnumerable<LogLevelFlag> disabledLevels = null)
        {
            _source = src;
            _allowedTypes.Clear();

            if (allowedTypes != null)
            {
                foreach (var t in allowedTypes)
                {
                    if (t != null)
                        _allowedTypes.Add(t);
                }
            }

            // default: everything on
            _infoEnabled = true;
            _warnEnabled = true;
            _errorEnabled = true;
            _debugEnabled = true;
            _messageEnabled = true;
            _fatalEnabled = true;

            if (disabledLevels != null)
            {
                foreach (var lvl in disabledLevels)
                {
                    switch (lvl)
                    {
                        case LogLevelFlag.Info: _infoEnabled = false; break;
                        case LogLevelFlag.Warn: _warnEnabled = false; break;
                        case LogLevelFlag.Error: _errorEnabled = false; break;
                        case LogLevelFlag.Debug: _debugEnabled = false; break;
                        case LogLevelFlag.Message: _messageEnabled = false; break;
                        case LogLevelFlag.Fatal: _fatalEnabled = false; break;
                    }
                }
            }

            _initialized = true;
        }

        private static bool ShouldLog(Type from, Level level)
        {
            if (!_initialized) return true;
            if (from == null) return true;

            // Global per-level toggle
            switch (level)
            {
                case Level.Info: if (!_infoEnabled) return false; break;
                case Level.Warn: if (!_warnEnabled) return false; break;
                case Level.Error: if (!_errorEnabled) return false; break;
                case Level.Debug: if (!_debugEnabled) return false; break;
                case Level.Message: if (!_messageEnabled) return false; break;
                case Level.Fatal: if (!_fatalEnabled) return false; break;
            }

            // Type whitelist (if specified)
            if (_allowedTypes.Count > 0 && !_allowedTypes.Contains(from))
                return false;

            return true;
        }

        private static string Format(Type from, string msg)
        {
            var name = from?.Name ?? "Unknown";
            return $"[{name}] {msg}";
        }

        // -----------------------
        // INFO
        // -----------------------
        public static void Info<T>(string msg) => Info(typeof(T), msg);

        public static void Info(Type from, string msg)
        {
            if (!ShouldLog(from, Level.Info)) return;
            _source?.LogInfo(Format(from, msg));
        }

        // -----------------------
        // WARNING
        // -----------------------
        public static void Warn<T>(string msg) => Warn(typeof(T), msg);

        public static void Warn(Type from, string msg)
        {
            if (!ShouldLog(from, Level.Warn)) return;
            _source?.LogWarning(Format(from, msg));
        }

        // -----------------------
        // ERROR
        // -----------------------
        public static void Error<T>(string msg) => Error(typeof(T), msg);

        public static void Error(Type from, string msg)
        {
            if (!ShouldLog(from, Level.Error)) return;
            _source?.LogError(Format(from, msg));
        }

        // -----------------------
        // DEBUG
        // -----------------------
        public static void Debug<T>(string msg) => Debug(typeof(T), msg);

        public static void Debug(Type from, string msg)
        {
            if (!ShouldLog(from, Level.Debug)) return;
            _source?.LogDebug(Format(from, msg));
        }

        // -----------------------
        // MESSAGE
        // -----------------------
        public static void Message<T>(string msg) => Message(typeof(T), msg);

        public static void Message(Type from, string msg)
        {
            if (!ShouldLog(from, Level.Message)) return;
            _source?.LogMessage(Format(from, msg));
        }

        // -----------------------
        // FATAL
        // -----------------------
        public static void Fatal<T>(string msg) => Fatal(typeof(T), msg);

        public static void Fatal(Type from, string msg)
        {
            if (!ShouldLog(from, Level.Fatal)) return;
            _source?.LogFatal(Format(from, msg));
        }
    }
}
