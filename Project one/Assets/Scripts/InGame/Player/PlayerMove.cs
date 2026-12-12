// - 작성일: 26.12.07
// - 책임: 입력을 가져와 Rigidbody2d로 오브젝트를 움직이는 클래스

using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5;

    [SerializeField] private Rigidbody2D _rigidbody;

    private bool _canMove = true;
    public bool CanMove => _canMove;

    public void FixedUpdate()
    {
        InputState input = InputModule.State;

        if (_canMove == true)
        {
            float moveX = new Vector2(input.Move.x, 0).normalized.x;
            Move(moveX);
        }
    }

    private void Move(float moveX)
    {
        _rigidbody.linearVelocityX = moveX * _moveSpeed;
    }

    public void BeginMove()
    {
        _canMove = true;
    }

    public void StopMove()
    {
        _canMove = false;

        _rigidbody.linearVelocityX = 0;
    }
}
