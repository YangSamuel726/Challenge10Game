// 작성일: 26.12.21
// 책임: 입력을 가져와 Rigidbody2d로 오브젝트를 움직이는 클래스

using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5;

    [SerializeField] private Rigidbody _rigidbody;

    private bool _canMove = true;
    public bool CanMove => _canMove;

    

    private void FixedUpdate()
    {
        InputState input = InputModule.State;

        if (_canMove == true)
        {
            Move(input.Move);
        }
    }

    private void Move(Vector2 move)
    {
        Vector3 velocity = new Vector3(move.x, 0, move.y);
        _rigidbody.linearVelocity = velocity * _moveSpeed;
    }

    public void BeginMove()
    {
        _canMove = true;
    }

    public void StopMove()
    {
        _canMove = false;

        _rigidbody.linearVelocity = default;
    }
}
