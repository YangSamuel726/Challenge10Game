using UnityEngine;
using UnityEngine.UIElements;

public class ResolutionCamera : MonoBehaviour
{
    [SerializeField] private Camera _currentCamera;
    [SerializeField] private PlayAreaModifier _playArea;
    [SerializeField] private Vector2 _offset; // 양쪽 합친 여백
    private const float ZDistance = -10;

    public void Start()
    {
        Rect area = _playArea.Area;
        SetCameraOrthographicSizeAndPosition(area.center, area.height, area.width);
    }

    private void SetCameraOrthographicSizeAndPosition(Vector3 position, float minHeight, float minWidth)
    {
        Camera camera = _currentCamera;

        position.z = position.z + ZDistance;
        camera.transform.position = position;

        float preferredHeight = minHeight + _offset.y;
        float preferredWidth = minWidth + _offset.x;

        camera.orthographicSize = Mathf.Max(preferredHeight / 2f, preferredWidth / (2f * camera.aspect));

    }
}
