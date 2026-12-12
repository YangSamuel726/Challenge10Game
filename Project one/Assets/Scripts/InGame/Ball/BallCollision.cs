// - 작성일: 26.12.08
// - 책임: 콜라이더 충돌을 감지하여 이벤트를 알리는 역할

using UnityEngine;
using UnityEngine.Events;

public interface IBallHittable
{
    public void BallHit(Collider2D ballCollider);
}

public class BallCollision : MonoBehaviour
{
    [SerializeField] private Collider2D _collider;

    [SerializeField] private UnityEvent _onHit;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IBallHittable hittable) == true)
        {
            hittable.BallHit(_collider);
            _onHit.Invoke();
        }
    }
}