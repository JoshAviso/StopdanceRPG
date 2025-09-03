using UnityEngine;

public class GameUtils
{
    #region Timescale
    private float _timescalePriority = 0;
    public static bool SetTimescale(float timescale, float priority)
    {
        if (priority >= Instance._timescalePriority)
        {
            Time.timeScale = timescale;
            if(timescale == 1.0f) Instance._timescalePriority = 0.0f;
            else Instance._timescalePriority = priority;
            return true;
        }
        return false;
    }
    #endregion Timescale

    #region Singleton
    private static GameUtils _instance = null;
    private static GameUtils Instance { get {
            _instance ??= new GameUtils();
            return _instance;
        } }
    #endregion Singleton
}
