
using UnityEngine;

public class LogUtils
{
    public static void Log(string message) { Debug.Log($"[INF]: {message}"); }
    public static void LogWarning(string message) { Debug.LogWarning($"[WRN]: {message}"); }
    public static void LogError(string message) { Debug.LogError($"[ERR]: {message}"); }
    public static void Log(MonoBehaviour source, string message) { Debug.Log($"[INF]({source.gameObject}, {source}): {message}"); }
    public static void LogWarning(MonoBehaviour source, string message) { Debug.LogWarning($"[WRN]({source.gameObject}, {source}): {message}"); }
    public static void LogError(MonoBehaviour source, string message) { Debug.LogError($"[ERR]({source.gameObject}, {source}): {message}"); }
}
