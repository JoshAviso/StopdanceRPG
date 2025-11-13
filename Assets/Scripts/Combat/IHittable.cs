using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class IHittable : MonoBehaviour
{
    public EHittableLayer HittableLayers = EHittableLayer.None;
    void OnTriggerEnter(Collider other)
    {
        GameObject gameObj = other.gameObject;
        if (!IsValidHitbox(gameObject, out var hitbox)) return; 
        OnHit(hitbox);
    }
    void OnCollisionEnter(Collision collision)
    {
        GameObject gameObj = collision.gameObject;
        if (!IsValidHitbox(gameObject, out var hitbox)) return;
        OnHit(hitbox);
    }
    private bool IsValidHitbox(GameObject gameObj, out Hitbox hitbox)
    {
        hitbox = null;
        return
            gameObj != null &&
            gameObj.activeSelf &&
            gameObj.TryGetComponent<Hitbox>(out hitbox) &&
            (HittableLayers & hitbox.HittableLayers) != 0 &&
            hitbox.OnHit(this);
    }
    protected virtual void OnHit(Hitbox hitbox) { LogUtils.LogWarning(this, "IHittable OnHit not overridden."); }
}
