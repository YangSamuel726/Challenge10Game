// 작성일: 26.12.12
// 책임: 플레이어의 상태를 애니메이터와 렌더러에 갱신하는 스크립트

using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private PlayerMove _move;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _renderer;

    private static readonly int IsDead = Animator.StringToHash("IsDead");

    private void Update()
    {
        _renderer.flipX = _move.IsLookLeft;
        _animator.SetBool(IsDead, _player.IsDead);
    }
}
