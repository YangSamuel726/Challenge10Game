// - 작성일: 26.12.08
// - 책임: PlayAreaWallPlacer 인스펙터에 벽 재배치 버튼을 추가하는 에디터 클래스

using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PlayAreaWallPlacer))]
[CanEditMultipleObjects]
public class PlayAreaWallPlacerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space();
        if (GUILayout.Button("제한 영역으로 재배치"))
        {
            // 여러 오브젝트를 선택한 경우 모두 처리
            foreach (Object t in targets)
                ((PlayAreaWallPlacer)t).Relocate();
        }
    }
}
