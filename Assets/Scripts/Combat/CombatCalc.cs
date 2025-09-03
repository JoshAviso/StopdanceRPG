using UnityEngine;

public class CombatCalc
{

    public static int CalcMovePower(MoveScriptable move, CombatantStats user)
    {
        int userCurrPower = move.MoveType == EMoveType.Physical ? user.CurrentAtk : user.CurrentSpA;
        int movePower = move.BasePower + move.CustomUserPowerCalc(user);
        return userCurrPower + movePower;
    }
    public static int CalcDefensePower(CombatantStats defender, EMoveType moveType)
    {
        int userCurrDefPower = moveType == EMoveType.Physical ? defender.CurrentAtk : defender.CurrentSpA;
        return userCurrDefPower;
    }
    public static float EvaluateMoveStage(CombatantStats user, CombatantStats target, MoveScriptable move)
    {
        int movePower = CalcMovePower(move, user);
        int defensePower = CalcDefensePower(target, move.MoveType);
        return EvaluateMod(movePower - defensePower);
    }
    public static float EvaluateMod(int stat)
    {
        /* Stat value range Heuristics
        *   100 - midline
        *   [0 - 200] - standard
        *   [-300 - 500] - beyond standard, capped
        */
        stat = Mathf.Clamp(stat, -300, 500);
        /*  Mod Heuristics
        *   0.0 - Base amount
        *   1.0 - 150% of base
        *   2.0 - 200% of base
        *   3.0 - 250% of base
        *   4.0 - 300% of base
        *   -1.0 - 50% of base
        *   -2.0 - 25% of base
        *   -3.0 - 12.5% of base
        *   -4.0 - 6.25% of base
        */
        return (float)(stat - 100) / 100.0f;
    }
    public static int CalcStat(int statBase, int statBoost)
    {
        return 0;
    }
}
