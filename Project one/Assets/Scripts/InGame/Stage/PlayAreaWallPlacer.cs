// - 작성일: 26.12.08
// - 책임: 플레이 영역의 위아래, 좌우 경계 위치로 벽 오브젝트를 재배치하는 클래스

using UnityEngine;

public class PlayAreaWallPlacer : MonoBehaviour
{
    [SerializeField] private PlayAreaModifier _playArea;

    [Header("Walls")]
    [SerializeField] private ColliderGizmo _top;
    [SerializeField] private ColliderGizmo _bottom;
    [SerializeField] private ColliderGizmo _left;
    [SerializeField] private ColliderGizmo _right;

    [ContextMenu("제한 영역으로 재배치")]
    public void Relocate()
    {
        if (_playArea == null)
        {
            Debug.LogWarning("PlayAreaModifier가 연결되지 않았습니다.", this);
            return;
        }

        // 옮긴 직후의 콜라이더 bounds는 갱신 전 값일 수 있어 피벗 계산 전에 동기화
        Physics2D.SyncTransforms();

        Rect area = _playArea.Area;

        Place(_top, new Vector2(area.center.x, area.yMax));
        Place(_bottom, new Vector2(area.center.x, area.yMin));
        Place(_left, new Vector2(area.xMin, area.center.y));
        Place(_right, new Vector2(area.xMax, area.center.y));
    }

    private static void Place(ColliderGizmo wall, Vector2 position)
    {
        if (wall == null) return;

        Transform target = wall.transform;
        // 피벗이 경계 위치에 오도록, 오브젝트 위치와 피벗 사이 거리만큼 보정
        Vector2 pivotOffset = (Vector2)target.position - wall.PivotPosition;
        Vector2 newPosition = position + pivotOffset;
#if UNITY_EDITOR
        // 에디터에서 코드로 옮기면 씬이 변경됨으로 표시되지 않아 저장이 안 되므로 Undo로 기록
        UnityEditor.Undo.RecordObject(target, "Relocate Play Area Wall");
#endif
        target.position = new Vector3(newPosition.x, newPosition.y, target.position.z);
    }
}
