// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ErrorReporter : MonoBehaviour
{
    private static ErrorReporter _instance;
    private readonly object _lock = new object();
    private readonly HashSet<string> _seenErrors = new HashSet<string>();
    private string _logFilePath;
    private string _currentScene = "Unknown";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        if (_instance != null) return;
        GameObject go = new GameObject("[ErrorReporter]");
        _instance = go.AddComponent<ErrorReporter>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        try
        {
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "ErrorLogs");
            Directory.CreateDirectory(dir);
            string fileName = $"Errors_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";
            _logFilePath = Path.Combine(dir, fileName);
        }
        catch
        {
            string dir = Path.Combine(Application.persistentDataPath, "ErrorLogs");
            Directory.CreateDirectory(dir);
            _logFilePath = Path.Combine(dir, $"Errors_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");
        }

        _currentScene = SceneManager.GetActiveScene().name;
        SceneManager.sceneLoaded += OnSceneLoaded;

        WriteLine($"=== START LOG {DateTime.Now:yyyy-MM-dd HH:mm:ss} | Graphics: {SystemInfo.graphicsDeviceType} ({SystemInfo.graphicsDeviceName}) ===");

        Application.logMessageReceivedThreaded += HandleLog;
        AppDomain.CurrentDomain.UnhandledException += HandleUnhandledException;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _currentScene = scene.name;
        WriteLine($"[{DateTime.Now:HH:mm:ss}] --- Scene Loaded: {_currentScene} ---");
    }

    private void HandleLog(string condition, string stackTrace, LogType type)
    {
        if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert)
            return;

        string key = type + "|" + condition + "|" + stackTrace;
        lock (_lock)
        {
            if (!_seenErrors.Add(key))
                return;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"[{DateTime.Now:HH:mm:ss}] [{type}] [Scene: {_currentScene}] {condition}");
            if (!string.IsNullOrEmpty(stackTrace))
            {
                sb.AppendLine(stackTrace.TrimEnd());
            }
            sb.AppendLine(new string('-', 60));

            AppendToFile(sb.ToString());
        }
    }

    private void HandleUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        Exception ex = e.ExceptionObject as Exception;
        lock (_lock)
        {
            AppendToFile($"[{DateTime.Now:HH:mm:ss}] [FATAL UNHANDLED] {ex}\n{new string('=', 60)}\n");
        }
    }

    private void WriteLine(string text)
    {
        lock (_lock)
        {
            AppendToFile(text + Environment.NewLine);
        }
    }

    private void AppendToFile(string text)
    {
        try
        {
            File.AppendAllText(_logFilePath, text, Encoding.UTF8);
        }
        catch { }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            Application.logMessageReceivedThreaded -= HandleLog;
            AppDomain.CurrentDomain.UnhandledException -= HandleUnhandledException;
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}