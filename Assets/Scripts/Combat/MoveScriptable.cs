using UnityEngine;

[CreateAssetMenu(fileName = "MoveScriptable", menuName = "ScirptableObjects/Combat/MoveScriptable", order = 0)]
public class MoveScriptable : ScriptableObject
{
    public string MoveName;
    public EMoveType MoveType;
    public int BasePower;
    public string Descrption;

    public virtual int CustomUserPowerCalc(CombatantStats user) { return 0; }
    public virtual int CustomTargetPowerCalc(CombatantStats target) { return 0; }
}

public enum EMoveType { Physical, Special }
