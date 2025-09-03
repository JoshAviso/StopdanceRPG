using UnityEngine;

[CreateAssetMenu(fileName = "CombatantScriptable", menuName = "ScriptableObjects/Combat/CombatantScriptable", order = 1)]
public class CombatantScriptable : ScriptableObject
{
    public int BaseAtk;
    public int BaseSpA;
    public int BaseDef;
    public int BaseSpD;
    public int BaseSpe;
}
