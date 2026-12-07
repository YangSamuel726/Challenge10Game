// - 작성일: 26.12.07
// - 책임: 입력을 가져와 Rigidbody2d로 오브젝트를 움직이는 클래스

using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5;

    [SerializeField] private Rigidbody2D _rigidbody;

    public void FixedUpdate()
    {
        InputState input = InputModule.State;

        float moveX = new Vector2(input.Move.x, 0).normalized.x;
        _rigidbody.linearVelocityX = moveX * _moveSpeed;
    }
}
