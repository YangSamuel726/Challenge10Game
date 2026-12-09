// 작성일: 26.12.08
// 책임: 에디터에서만 게임 상태 값을 화면에 표시하고 치트 버튼을 제공하는 클래스

using UnityEngine;

public class DebugOverlay : MonoBehaviour
{
    [SerializeField] private GameDifficultController _difficulty;
    [SerializeField] private GamePlayingTimer _timer;
    [SerializeField] private BallSpawnTimer _spawnTimer;

    // 클래스 전체가 아니라 몸통만 감싸야 빌드에서 씬의 컴포넌트가 Missing Script가 되지 않음
#if UNITY_EDITOR
    private static readonly float[] TimeScales = { 0f, 0.5f, 1f, 2f, 4f };

    private bool _visible = true;

    private void OnGUI()
    {
        if (GUI.Button(new Rect(10, 10, 80, 30), _visible ? "Hide" : "Debug"))
        {
            _visible = !_visible;
        }

        if (_visible == false) return;

        GUILayout.BeginArea(new Rect(10, 50, 280, 400), GUI.skin.box);

        if (_difficulty != null)
        {
            GUILayout.Label($"Elapsed Time: {_timer.ElapsedGameTime:F1}s");
            GUILayout.Label($"Difficulty: {_difficulty.GetCurrentDifficult():F2}");
        }

        if (_spawnTimer != null)
        {
            GUILayout.Label($"Spawn Interval: {_spawnTimer.CurrentInterval:F2}s");
        }

        GUILayout.Label($"Move Input: {InputModule.State.Move}");
        // timeScale을 바꿔도 실제 프레임 속도를 보도록 unscaled 사용
        GUILayout.Label($"FPS: {1f / Time.unscaledDeltaTime:F0}");

        GUILayout.Space(10);
        GUILayout.Label($"TimeScale: x{Time.timeScale}");
        GUILayout.BeginHorizontal();
        foreach (float scale in TimeScales)
        {
            if (GUILayout.Button($"x{scale}"))
            {
                Time.timeScale = scale;
            }
        }
        GUILayout.EndHorizontal();

        GUILayout.EndArea();
    }
#endif
}
