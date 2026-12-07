// - 작성일: 26.12.08
// - 책임: 지정한 2D 콜라이더의 영역을 기즈모로 그려주는 클래스

using UnityEngine;

public class ColliderGizmo : MonoBehaviour
{
    [SerializeField] private Collider2D _collider;
    [SerializeField] private Color _color = Color.cyan;

    // 콜라이더 영역 안의 기준점. (0,0)=왼쪽 아래, (1,1)=오른쪽 위, RectTransform의 pivot과 같은 방식
    [SerializeField] private Vector2 _pivot = new(0.5f, 0.5f);

    // shortcut: 원형, 회전된 콜라이더도 축 정렬 박스(bounds) 기준, 정확한 모양이 필요하면 콜라이더 타입별로 분기
    public Vector2 PivotPosition
    {
        get
        {
            if (_collider == null) return transform.position;

            Bounds bounds = _collider.bounds;
            return (Vector2)bounds.min + Vector2.Scale(bounds.size, _pivot);
        }
    }

    private void OnDrawGizmos()
    {
        if (_collider == null) return;

        Gizmos.color = _color;
        Bounds bounds = _collider.bounds;
        Gizmos.DrawWireCube(bounds.center, bounds.size);
        Gizmos.DrawWireSphere(PivotPosition, 0.2f);
    }
}
