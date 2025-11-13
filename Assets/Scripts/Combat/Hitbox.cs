using UnityEngine;

public class Hitbox : MonoBehaviour
{
    public EHittableLayer HittableLayers;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="hittable"></param>
    /// <returns>If the hittable should still process its OnHit</returns>
    public bool OnHit(IHittable hittable)
    {
        return true;
    }
}
