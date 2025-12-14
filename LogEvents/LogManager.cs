using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace LogEvents
{
    // Niveau de log
    public enum LogLevel { Info, Warning, Error, Debug }

    // Objet représentant un événement
    public class LogEvent
    {
        public DateTime Timestamp { get; set; }
        public string Message { get; set; } = "";
        public LogLevel Level { get; set; }
        public string Source { get; set; } = "";
    }

    // Singleton de gestion des logs
    public sealed class LogManager
    {
        // Instance unique
        private static readonly Lazy<LogManager> _instance =
            new Lazy<LogManager>(() => new LogManager());

        public static LogManager Instance => _instance.Value;

        // Collection interne d'events
        private readonly List<LogEvent> _events = new();
        private readonly ReaderWriterLockSlim _lock = new();

        // Fichier de sortie
        private readonly string _filePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs.txt");

        // Event pour la GUI (ListBox WPF, etc.)
        public event Action<LogEvent>? OnNewEvent;

        // Constructeur privé
        private LogManager() { }

        // PUSH : ajoute un event en mémoire
        public void Push(string source, string message, LogLevel level = LogLevel.Info)
        {
            var evt = new LogEvent
            {
                Timestamp = DateTime.Now,
                Source = source,
                Message = message,
                Level = level
            };

            _lock.EnterWriteLock();
            try
            {
                _events.Add(evt);
            }
            finally
            {
                _lock.ExitWriteLock();
            }

            OnNewEvent?.Invoke(evt);
        }

        // FLUSH : écrit tous les events dans le fichier, dans un thread séparé
        public void Flush()
        {
            Thread t = new Thread(() =>
            {
                List<LogEvent> snapshot;

                _lock.EnterWriteLock();
                try
                {
                    // Copie des events puis vidage de la collection
                    if (_events.Count == 0) return;
                    snapshot = new List<LogEvent>(_events);
                    _events.Clear();
                }
                finally
                {
                    _lock.ExitWriteLock();
                }

                try
                {
                    using StreamWriter sw = new StreamWriter(_filePath, append: true);
                    sw.WriteLine($"--- Flush {DateTime.Now:yyyy-MM-dd HH:mm:ss} ---");
                    foreach (var e in snapshot)
                    {
                        sw.WriteLine($"[{e.Timestamp:HH:mm:ss}] [{e.Level}] {e.Source} : {e.Message}");
                    }
                }
                catch (Exception ex)
                {
                    // Si la persistance échoue, on ne relance pas d'exception dans le flush thread
                    Console.WriteLine($"Log Flush error: {ex.Message}");
                }
            });

            t.IsBackground = true;
            t.Start();
        }
    }
}

