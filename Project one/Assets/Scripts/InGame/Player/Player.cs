using UnityEngine;

public class Player : MonoBehaviour, IBallHittable
{
    public void BallHit(Collider2D ballCollider)
    {
        Debug.Log($"[{GetType()}]: Player hitted by ball");
    }
}
