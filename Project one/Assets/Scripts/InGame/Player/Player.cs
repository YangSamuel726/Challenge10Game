using UnityEngine;

public class Player : MonoBehaviour, IBallHittable
{
    public void BallHit()
    {
        Debug.Log($"[{GetType()}]: Player hitted by ball");
    }
}
