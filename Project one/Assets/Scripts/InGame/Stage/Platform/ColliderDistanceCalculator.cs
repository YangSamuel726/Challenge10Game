// 작성일: 26.12.10
// 책임: 범위 안에 들어온 콜라이더와 기준 콜라이더 사이의 x 거리를 재서 이벤트로 알리는 클래스

using UnityEngine;
using UnityEngine.Events;

public class ColliderDistanceCalculator : MonoBehaviour, IBallHittable
{
    [SerializeField] private Collider2D _standardCollider;
    [SerializeField] private UnityEvent<float> _onColliderDetected; // float: distance

    public void BallHit(Collider2D collision)
    {
        Bounds other = collision.bounds;
        Bounds std = _standardCollider.bounds;

        bool isOtherLeft = other.center.x < std.center.x;
        float gap = isOtherLeft ? std.min.x - other.max.x : other.min.x - std.max.x;

        Debug.Log($"공 닿음, Distance =>{gap}");

        // 가로로 겹친 채 지나간 경우는 간격 0으로 처리
        _onColliderDetected.Invoke(Mathf.Max(0f, gap));
    }
}
