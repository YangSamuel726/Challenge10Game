// 작성일: 26.12.08
// 책임: Rigidbody2d로 공을 움직이는 스크립트

using UnityEngine;

public class BallMove : MonoBehaviour
{
    [SerializeField] private float _ballMoveSpeed = 5;
    [SerializeField] private Rigidbody2D _rigidbody;

    private void OnEnable()
    {
        _rigidbody.linearVelocityY = -1 * _ballMoveSpeed;
    }

    private void OnDisable()
    {
        _rigidbody.linearVelocityY = 0;
    }

    public void SetBallMoveSpeed(float speed)
    {
        if (speed < 1.0f)
        {
            speed = 1;
        }

        _ballMoveSpeed = speed;
    }
}
