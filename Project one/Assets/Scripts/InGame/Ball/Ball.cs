// 작성일: 26.12.08
// 책임: 공 상태를 관리하고 그에 맞게 활성화/비활성화 하는 스크립트

using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private BallMove _ballMoveComponent;
    [SerializeField] private Collider2D _ballColliderComponent;
    [SerializeField] private SpriteRenderer _ballSpriteComponent;

    [SerializeField] private ParticleSystem _ballDestroyVFX;
    [SerializeField] private float _destroyDelay = 3f;

    private void Awake()
    {
        _destroyDelay = Mathf.Max(0.1f, _destroyDelay);
    }

    public void BallSetup(float ballMoveSpeed)
    {
        _ballMoveComponent.SetBallMoveSpeed(ballMoveSpeed);
    }

    [ContextMenu("Ball Activate")]
    public void ActivateBall()
    {
        _ballMoveComponent.enabled = true;
        _ballColliderComponent.enabled = true;
        _ballSpriteComponent.enabled = true;
    }

    [ContextMenu("Ball Deactivate")]
    public void DeactivateBall()
    {
        _ballMoveComponent.enabled = false;
        _ballColliderComponent.enabled = false;
        _ballSpriteComponent.enabled = false;

        _ballDestroyVFX.gameObject.SetActive(true);

        Destroy(gameObject, _destroyDelay);
    }
}
