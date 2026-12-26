// 작성일: 26.12.22
// 책임: 마우스로 집어 던질 수 있는 주사위. 멈춘 뒤 윗면의 값을 알려주는 스크립트

using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Rigidbody))]
public class Dice : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public const int Back = 0;
    public const int Canceled = -1;

    private const float StillTime = 0.3f;
    private const float MaxRollTime = 5f;
    private const float FlatDot = 0.98f;
    // 클립 앞부분의 무음. 건너뛰어야 닿는 순간과 소리가 맞는다
    private const float RollSoundStartTime = 0.09f;

    // _faces와 같은 순서의 로컬 방향
    private static readonly Vector3[] FaceDirections =
    {
        Vector3.up, Vector3.down, Vector3.right, Vector3.left, Vector3.forward, Vector3.back
    };

    [Tooltip("위, 아래, 오른쪽, 왼쪽, 앞, 뒤 순서. BACK 면은 0")]
    [SerializeField] private int[] _faces = new int[6];
    [Tooltip("주사위가 움직일 수 있는 범위")]
    [SerializeField] private BoxCollider _area;
    [Tooltip("던질 수 있을 때만 켜지는 테두리")]
    [SerializeField] private GameObject _outline;

    [Space(20)]
    [SerializeField] private float _liftHeight = 0.5f;
    [SerializeField] private float _followSpeed = 15f;
    [SerializeField] private float _maxThrowSpeed = 4f;
    [SerializeField] private float _spinSpeed = 20f;

    [Space(20)]
    [SerializeField] private float _showDistance = 0.7f;
    [SerializeField] private float _showTime = 0.8f;
    [SerializeField] private float _flyTime = 0.3f;

    [Space(20)]
    [SerializeField] private AudioSource _rollPlayer;

    private Rigidbody _rigidbody;
    private TaskCompletionSource<int> _rollResult;
    private PointerEventData _pointer;
    private bool _canGrab;
    private bool _isWaitingLanding;
    private Vector3 _homePosition;
    private Quaternion _homeRotation;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.maxAngularVelocity = _spinSpeed;

        _homePosition = transform.localPosition;
        _homeRotation = transform.localRotation;
        SetPhysics(false);
        SetCanGrab(false);
    }

    // 플레이어가 집어 던질 때까지 기다렸다가 나온 값을 반환. CancelRoll이 불리면 Canceled
    public Task<int> Roll()
    {
        _rollResult = new TaskCompletionSource<int>();
        SetCanGrab(true);
        return _rollResult.Task;
    }

    // 아직 집지 않았을 때만 취소된다
    public void CancelRoll()
    {
        if (_canGrab == false)
        {
            return;
        }

        SetCanGrab(false);
        _rollResult.SetResult(Canceled);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_canGrab == false || eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        SetCanGrab(false);
        _pointer = eventData;
        SetPhysics(true);
        _rigidbody.useGravity = false;
        _rigidbody.angularVelocity = Random.onUnitSphere * _spinSpeed;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_pointer == null || eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        _pointer = null;
        Throw(_rigidbody.linearVelocity);
    }

    private void SetCanGrab(bool canGrab)
    {
        _canGrab = canGrab;
        _outline.SetActive(canGrab);
    }

    // 쓰지 않는 주사위는 다른 주사위에 밀리지 않게 물리를 끈다
    private void SetPhysics(bool isOn)
    {
        _rigidbody.isKinematic = isOn == false;
        _rigidbody.interpolation = isOn ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None;
    }

    private void FixedUpdate()
    {
        if (_pointer != null)
        {
            FollowPointer();
        }
    }

    private void FollowPointer()
    {
        Bounds bounds = _area.bounds;
        float height = bounds.min.y + _liftHeight;

        Ray ray = Camera.main.ScreenPointToRay(_pointer.position);
        if (new Plane(Vector3.up, new Vector3(0f, height, 0f)).Raycast(ray, out float distance) == false)
        {
            return;
        }

        Vector3 target = bounds.ClosestPoint(ray.GetPoint(distance));
        _rigidbody.linearVelocity = (target - _rigidbody.position) * _followSpeed;
    }

    // 방향을 완전히 랜덤으로 섞어야 모든 면이 같은 확률로 나온다
    private void Throw(Vector3 velocity)
    {
        _rigidbody.useGravity = true;
        _rigidbody.rotation = Random.rotationUniform;
        _rigidbody.linearVelocity = Vector3.ClampMagnitude(velocity, _maxThrowSpeed);
        _rigidbody.angularVelocity = Random.onUnitSphere * _spinSpeed;
        _isWaitingLanding = true;
        StartCoroutine(WaitForResult());
    }

    private void OnCollisionEnter(Collision collision)
    {
        PlayLandingSound(collision);
    }

    // 바닥에 닿은 채로 놓으면 Enter가 다시 불리지 않는다
    private void OnCollisionStay(Collision collision)
    {
        PlayLandingSound(collision);
    }

    // 구르는 소리 전체가 담긴 클립이라 던질 때마다 처음 닿는 순간에 한 번만 재생한다
    private void PlayLandingSound(Collision collision)
    {
        if (_isWaitingLanding == false || collision.GetContact(0).normal.y < 0.5f)
        {
            return;
        }

        _isWaitingLanding = false;
        _rollPlayer.pitch = Random.Range(0.9f, 1.1f);
        _rollPlayer.Play();
        _rollPlayer.time = RollSoundStartTime;
    }

    private IEnumerator WaitForResult()
    {
        WaitForFixedUpdate wait = new WaitForFixedUpdate();
        float stillTime = 0f;
        float rollTime = 0f;
        while (stillTime < StillTime && rollTime < MaxRollTime)
        {
            yield return wait;
            rollTime += Time.fixedDeltaTime;

            bool isMoving = _rigidbody.linearVelocity.sqrMagnitude > 0.0001f || _rigidbody.angularVelocity.sqrMagnitude > 0.01f;
            stillTime = isMoving ? 0f : stillTime + Time.fixedDeltaTime;
        }

        // 기울어진 채 멈췄거나 범위를 벗어났으면 다시 떨어뜨린다
        bool isInArea = _area.bounds.Contains(_rigidbody.position);
        if (stillTime < StillTime || isInArea == false || TryGetTopFace(out int faceIndex) == false)
        {
            _rigidbody.position = _area.bounds.center;
            Throw(Vector3.zero);
            yield break;
        }

        SetPhysics(false);

        // 나온 면이 똑바로 보이도록 카메라 앞에 잠시 띄운다
        Vector3 faceUp = faceIndex < 2 ? Vector3.forward : Vector3.up;
        Quaternion faceRotation = Quaternion.LookRotation(FaceDirections[faceIndex], faceUp);
        Quaternion showRotation = Quaternion.LookRotation(Vector3.back, Vector3.up) * Quaternion.Inverse(faceRotation);
        yield return Fly(Camera.main.transform, Vector3.forward * _showDistance, showRotation, _showTime);
        yield return Fly(transform.parent, _homePosition, _homeRotation, 0f);

        _rollResult.SetResult(_faces[faceIndex]);
    }

    // target 기준 위치로 날아가 holdTime 동안 머문다. target이 움직이면 따라간다
    private IEnumerator Fly(Transform target, Vector3 localPosition, Quaternion localRotation, float holdTime)
    {
        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;

        float elapsedTime = 0f;
        while (elapsedTime < _flyTime + holdTime)
        {
            yield return null;
            elapsedTime += Time.deltaTime;

            float t = Mathf.SmoothStep(0f, 1f, elapsedTime / _flyTime);
            Vector3 endPosition = target.position + target.rotation * localPosition;
            transform.SetPositionAndRotation(
                Vector3.Lerp(startPosition, endPosition, t),
                Quaternion.Slerp(startRotation, target.rotation * localRotation, t));
        }
    }

    private bool TryGetTopFace(out int faceIndex)
    {
        for (int i = 0; i < FaceDirections.Length; i++)
        {
            if (Vector3.Dot(transform.TransformDirection(FaceDirections[i]), Vector3.up) > FlatDot)
            {
                faceIndex = i;
                return true;
            }
        }

        faceIndex = -1;
        return false;
    }
}
