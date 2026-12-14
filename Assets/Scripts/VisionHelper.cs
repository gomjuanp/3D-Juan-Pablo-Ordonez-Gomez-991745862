using UnityEngine;

public static class VisionHelper
{
    public static bool CanSeeTarget(Transform observer, Transform target, float range, float fovAngle = 90f)
    {
        if (observer == null || target == null) return false;

        Vector3 toTarget = target.position - observer.position;
        toTarget.y = 0f;

        if (toTarget.sqrMagnitude > range * range) return false;

        float angle = Vector3.Angle(observer.forward, toTarget.normalized);
        return angle <= fovAngle * 0.5f;
    }
}