// 작성일: 26.12.21
// 책임: 위치를 받아서 기물을 움직이는 스크립트

using System.Threading.Tasks;
using UnityEngine;

public class PieceMovement : MonoBehaviour
{
    [SerializeField] private float _moveTime = 1f;
    public async Task Move(Vector3 startPos, Vector3 endPos)
    {
        float elapsedTime = 0f;
        while (elapsedTime < _moveTime)
        {
            elapsedTime += Time.deltaTime;

            // 실험용 움직임
            float t = Mathf.InverseLerp(0, _moveTime, elapsedTime);
            t = Mathf.Clamp01(t);

            Vector3 curPos = Vector3.Lerp(startPos, endPos, t);
            transform.position = curPos;

            await Awaitable.NextFrameAsync();
        }
    }
}
