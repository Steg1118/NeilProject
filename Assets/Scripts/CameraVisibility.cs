using UnityEngine;

// Computes how far a camera can actually see at a given depth, so spawn
// systems can keep new content outside the real visible area instead of
// guessing a distance and hoping it's enough.
public static class CameraVisibility
{
    public static float GetHalfDiagonalExtent(Camera cam, float depth)
    {
        float halfHeight = cam.orthographic
            ? cam.orthographicSize
            : depth * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float halfWidth = halfHeight * cam.aspect;
        return new Vector2(halfWidth, halfHeight).magnitude;
    }
}
