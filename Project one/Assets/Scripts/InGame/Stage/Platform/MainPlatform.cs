using UnityEngine;

public class MainPlatform : MonoBehaviour, IBallHittable
{
    public void BallHit()
    {
        Debug.Log($"[{GetType()}]: Hitted by ball");
    }
}
