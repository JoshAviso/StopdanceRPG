using System;
using UnityEngine;

[Serializable]
public class CombatantStats
{
    [SerializeReference] private CombatantScriptable BaseStats;

    public int CurrentAtk => CombatCalc.CalcStat(BaseStats.BaseAtk + AtkSpec, AtkBoost);
    public int CurrentSpA => CombatCalc.CalcStat(BaseStats.BaseSpA + SpASpec, SpABoost);
    public int CurrentDef => CombatCalc.CalcStat(BaseStats.BaseDef + DefSpec, DefBoost);
    public int CurrentSpD => CombatCalc.CalcStat(BaseStats.BaseSpD + SpDSpec, SpDBoost);
    public int CurrentSpe => CombatCalc.CalcStat(BaseStats.BaseSpe + SpeSpec, SpeBoost);
    private int AtkSpec, SpASpec, DefSpec, SpDSpec, SpeSpec;
    private int AtkBoost, SpABoost, DefBoost, SpDBoost, SpeBoost;
}
