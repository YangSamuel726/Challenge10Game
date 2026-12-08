// - 작성일: 26.12.07
// - 책임: 정해진 길이로 좌우, 위아래 영역을 정하고 시각화해주는 클래스

using UnityEngine;

public class PlayAreaModifier : MonoBehaviour
{
    [Header("Area Limit")]
    [SerializeField] private Vector2 _size = new(16f, 25f);   // 전체 가로, 세로

    // 영역의 중심 = 이 오브젝트 위치. 옮기려면 transform을 옮김
    public Rect Area => new Rect((Vector2)transform.position - _size * 0.5f, _size);

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(Area.center, Area.size);
    }
}
