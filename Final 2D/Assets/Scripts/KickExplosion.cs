using UnityEngine;

internal static class KickExplosion
{
    public const float VisibleDuration = 0.5f;

    public static void Play(Vector3 position)
    {
        GameObject prefab = Resources.Load<GameObject>("KickExplosion");
        Object.Instantiate(prefab, position, Quaternion.identity);
    }
}
